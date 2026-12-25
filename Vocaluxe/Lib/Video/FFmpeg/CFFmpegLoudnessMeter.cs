#region license
// This file is part of Vocaluxe.
// 
// Vocaluxe is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// Vocaluxe is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with Vocaluxe. If not, see <http://www.gnu.org/licenses/>.
#endregion

using System;
using System.Globalization;
using System.Runtime.InteropServices;
using FFmpeg.AutoGen.Abstractions;

namespace Vocaluxe.Lib.Video.FFmpeg
{
    /// <summary>
    ///     Measures the integrated loudness (LUFS) and the sample peak or the true peak (linear) with the ebur128 filter of FFmpeg
    /// </summary>
    sealed unsafe class CFFmpegLoudnessMeter : IDisposable
    {
        private readonly bool _TruePeak;

        private AVFilterGraph* _Graph;
        private AVFilterContext* _Source;
        private AVFilterContext* _Sink;
        private AVFrame* _Output;

        private int _Format;
        private int _SampleRate;
        private AVChannelLayout _Layout;

        private long _Samples;
        private double _Loudness = double.NaN;
        private double _Peak = double.NaN;

        private double _LongestSeconds;
        private double _LongestLoudness = double.NaN;
        private double _MaxPeak;

        /// <param name="truePeak">Measure the true peak instead of the sample peak, this takes about three times as long</param>
        public CFFmpegLoudnessMeter(bool truePeak)
        {
            _TruePeak = truePeak;
        }

        public static bool IsAvailable(out string reason)
        {
            try
            {
                foreach (var name in new[] { "abuffer", "aformat", "aresample", "apad", "ebur128", "abuffersink" })
                {
                    _FindFilter(name);
                }
            }
            catch (Exception e)
            {
                reason = e.Message;
                return false;
            }

            reason = null;
            return true;
        }

        public void AddFrame(AVFrame* frame)
        {
            // The filter can't change the format of its input. Some files do so (e.g. HE-AAC after the first frames), measure the parts separately then
            if (_Graph != null && !_HasSameFormat(frame))
            {
                _FinishPart();
            }

            if (_Graph == null)
            {
                _Init(frame);
            }

            frame->pts = _Samples;
            _Samples += frame->nb_samples;
            _Check(ffmpeg.av_buffersrc_write_frame(_Source, frame));
            _ReadOutput();
        }

        /// <summary>
        ///     Ends the measurement. If the format changed within the file the loudness of the longest part is returned.
        /// </summary>
        public bool Finish(out double loudness, out double peak)
        {
            if (_Graph != null)
            {
                _FinishPart();
            }

            loudness = _LongestLoudness;
            peak = _MaxPeak;
            return double.IsFinite(loudness);
        }

        private bool _HasSameFormat(AVFrame* frame)
        {
            if (frame->format != _Format || frame->sample_rate != _SampleRate)
            {
                return false;
            }

            _SetDefaultLayout(frame);
            fixed (AVChannelLayout* layout = &_Layout)
            {
                return ffmpeg.av_channel_layout_compare(&frame->ch_layout, layout) == 0;
            }
        }

        private static void _SetDefaultLayout(AVFrame* frame)
        {
            if (frame->ch_layout.order == AVChannelOrder.AV_CHANNEL_ORDER_UNSPEC)
            {
                ffmpeg.av_channel_layout_default(&frame->ch_layout, frame->ch_layout.nb_channels);
            }
        }

        private void _Init(AVFrame* frame)
        {
            _Samples = 0;
            _Loudness = double.NaN;
            _Peak = double.NaN;

            _SetDefaultLayout(frame);
            _Format = frame->format;
            _SampleRate = frame->sample_rate;
            fixed (AVChannelLayout* layout = &_Layout)
            {
                _Check(ffmpeg.av_channel_layout_copy(layout, &frame->ch_layout));
            }

            _Graph = ffmpeg.avfilter_graph_alloc();
            _Output = ffmpeg.av_frame_alloc();
            if (_Graph == null || _Output == null)
            {
                throw new OutOfMemoryException();
            }

            _Graph->nb_threads = 1;
            _Source = ffmpeg.avfilter_graph_alloc_filter(_Graph, _FindFilter("abuffer"), "source");
            var parameters = ffmpeg.av_buffersrc_parameters_alloc();
            if (_Source == null || parameters == null)
            {
                ffmpeg.av_free(parameters);
                throw new OutOfMemoryException();
            }

            try
            {
                parameters->format = frame->format;
                parameters->sample_rate = frame->sample_rate;
                parameters->time_base = new AVRational { num = 1, den = frame->sample_rate };
                parameters->ch_layout = frame->ch_layout;
                _Check(ffmpeg.av_buffersrc_parameters_set(_Source, parameters));
                _Check(ffmpeg.avfilter_init_str(_Source, null));
            }
            finally
            {
                ffmpeg.av_free(parameters);
            }

            // Limit the samples to 16 bit like the playback does, otherwise a few damaged frames with huge values ruin the result
            var limiter = _CreateFilter("aformat", "sample_fmts=s16");
            // The meter only reports every 100 ms, the added silence makes sure that the end of the file is included
            var pad = _CreateFilter("apad", "pad_dur=0.1");
            var meter = _CreateFilter("ebur128", "metadata=1:dualmono=true:peak=" + (_TruePeak ? "true" : "sample"));
            _Sink = _CreateFilter("abuffersink", null);
            _Check(ffmpeg.avfilter_link(_Source, 0, limiter, 0));
            _Check(ffmpeg.avfilter_link(limiter, 0, pad, 0));
            _Check(ffmpeg.avfilter_link(pad, 0, meter, 0));
            _Check(ffmpeg.avfilter_link(meter, 0, _Sink, 0));
            _Check(ffmpeg.avfilter_graph_config(_Graph, null));
        }

        private AVFilterContext* _CreateFilter(string name, string options)
        {
            AVFilterContext* filter;
            _Check(ffmpeg.avfilter_graph_create_filter(&filter, _FindFilter(name), name, options, null, _Graph));
            return filter;
        }

        private static AVFilter* _FindFilter(string name)
        {
            var filter = ffmpeg.avfilter_get_by_name(name);
            if (filter == null)
            {
                throw new InvalidOperationException("FFmpeg does not provide the filter " + name);
            }

            return filter;
        }

        private void _FinishPart()
        {
            _Check(ffmpeg.av_buffersrc_close(_Source, _Samples, 0));
            _ReadOutput();

            var seconds = (double)_Samples / _SampleRate;
            if (double.IsFinite(_Loudness) && seconds > _LongestSeconds)
            {
                _LongestSeconds = seconds;
                _LongestLoudness = _Loudness;
            }

            if (double.IsFinite(_Peak))
            {
                _MaxPeak = Math.Max(_MaxPeak, _Peak);
            }

            _FreeGraph();
        }

        private void _ReadOutput()
        {
            int result;
            while ((result = ffmpeg.av_buffersink_get_frame(_Sink, _Output)) >= 0)
            {
                // Both values cover everything since the start, so the last ones are the result
                _ReadMetadata("lavfi.r128.I", ref _Loudness);
                _ReadMetadata(_TruePeak ? "lavfi.r128.true_peak" : "lavfi.r128.sample_peak", ref _Peak);
                ffmpeg.av_frame_unref(_Output);
            }

            if (result != ffmpeg.AVERROR(ffmpeg.EAGAIN) && result != ffmpeg.AVERROR_EOF)
            {
                _Check(result);
            }
        }

        private void _ReadMetadata(string key, ref double value)
        {
            var entry = ffmpeg.av_dict_get(_Output->metadata, key, null, 0);
            if (entry != null && double.TryParse(Marshal.PtrToStringUTF8((IntPtr)entry->value), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
            {
                value = parsed;
            }
        }

        private static void _Check(int result)
        {
            if (result < 0)
            {
                throw new InvalidOperationException("FFmpeg loudness measurement failed (" + result + ")");
            }
        }

        private void _FreeGraph()
        {
            var output = _Output;
            var graph = _Graph;
            ffmpeg.av_frame_free(&output);
            ffmpeg.avfilter_graph_free(&graph);
            _Output = null;
            _Graph = null;
            _Source = null;
            _Sink = null;

            fixed (AVChannelLayout* layout = &_Layout)
            {
                ffmpeg.av_channel_layout_uninit(layout);
            }
        }

        public void Dispose()
        {
            _FreeGraph();
        }
    }
}

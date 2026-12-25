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
using System.IO;
using Vocaluxe.Lib.Video.FFmpeg;

namespace Vocaluxe.Lib.Sound
{
    static unsafe class CLoudnessMeter
    {
        private const double _SilenceLoudness = -70.0;
        private const int _MaxDecodeTries = 10;

        /// <summary>
        ///     Checks once if FFmpeg can measure at all, e.g. libavfilter is a separate package in some Linux distributions
        /// </summary>
        public static bool IsAvailable(out string reason)
        {
            CFFmpegDecoder.Initialize();
            return CFFmpegLoudnessMeter.IsAvailable(out reason);
        }

        /// <summary>
        ///     Throws an exception if the file can't be read or decoded
        /// </summary>
        /// <param name="needsTruePeak">
        ///     Gets the loudness and the sample peak. The true peak takes most of the time, so it is only measured (in a second pass) if this returns true.
        /// </param>
        /// <returns>False if cancelled or if the file has no measurable loudness (silent or too short)</returns>
        public static bool Measure(string fileName, Func<bool> cancel, Func<float, float, bool> needsTruePeak, out float loudness, out float peak)
        {
            if (!_Measure(fileName, cancel, false, out loudness, out peak))
            {
                return false;
            }

            if (!needsTruePeak(loudness, peak))
            {
                return true;
            }

            if (!_Measure(fileName, cancel, true, out _, out var truePeak))
            {
                return false;
            }

            // The oversampling filter can slightly reduce the peak
            peak = Math.Max(peak, truePeak);
            return true;
        }

        private static bool _Measure(string fileName, Func<bool> cancel, bool truePeak, out float loudness, out float peak)
        {
            loudness = 0f;
            peak = 0f;

            using (var decoder = new CFFmpegDecoder(EFFmpegStreamType.Audio))
            {
                if (!decoder.Open(fileName))
                {
                    throw new InvalidDataException("Could not open the audio file");
                }

                using (var meter = new CFFmpegLoudnessMeter(truePeak))
                {
                    var failedTries = 0;
                    while (true)
                    {
                        if (cancel())
                        {
                            return false;
                        }

                        var frame = decoder.GetAudioFrame();
                        if (frame != null)
                        {
                            failedTries = 0;
                            meter.AddFrame(frame);
                            continue;
                        }

                        if (decoder.ReadError)
                        {
                            throw new IOException("Could not read the whole file");
                        }

                        if (decoder.EndOfFile)
                        {
                            break;
                        }

                        if (++failedTries >= _MaxDecodeTries)
                        {
                            throw new InvalidDataException("Could not decode the audio file");
                        }
                    }

                    if (!meter.Finish(out var integrated, out var measuredPeak) || integrated <= _SilenceLoudness)
                    {
                        return false;
                    }

                    loudness = (float)integrated;
                    peak = (float)measuredPeak;
                    return true;
                }
            }
        }
    }
}

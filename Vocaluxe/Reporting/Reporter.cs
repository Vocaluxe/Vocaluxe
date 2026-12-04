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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Vocaluxe.Base;
using Vocaluxe.Lib;
using VocaluxeLib.Log;

namespace Vocaluxe.Reporting
{
    public class CReporter
    {
        // Init string with defaults for the case that loading localizations caused the problem
        private string _TitleText = "We are sorry";
        private string _MessageCrashText =
            "that Vocaluxe ran into an error and crashed.\r\nTo help us fix the problem, please report it on GitHub (requires a GitHub account).\r\nOpen the log to check it and remove possibly sensitive information before submitting.";
        private string _MessageNoCrashText =
            "that you experienced an error.\r\nTo help us fix the problem, please report it on GitHub (requires a GitHub account).\r\nOpen the log to check it and remove possibly sensitive information before submitting.";
        private string _ReportText = "Open a new issue on GitHub that already contains the end of the log";
        private string _OpenLogText = "Open the log to check or edit it";
        private string _CloseText = "Close without reporting (you can still copy the error message above)";
        private string _ReportButtonText = "Report";
        private string _OpenLogButtonText = "Open log";
        private string _CloseButtonText = "Close";
        private string _AttachLogText =
            "Your browser will now open a new issue on GitHub.\nIf possible, please attach the file Report.log to the issue (drag and drop it into the text field). The folder with the file will be opened as well:";
        private string _SubmitStep2ExitText = "Exit";
        private string _SubmitStep2ContinueText = "Continue";
        private string _LastErrorTitleText = "Last error";
        private string _LastErrorNa = "Not available";
        private string _IssueTemplate =
            "Describe your issue here.\n\n### Steps to reproduce\nTell us how to reproduce this issue.\n\n### Vocaluxe version\n{0}\n\n### Last error\n```\n{1}\n```\n\n### End of the log\n```\n{2}\n```\n\n### Log file\nIf possible, please attach the file Report.log from the Vocaluxe logs folder here.";

        private readonly bool _Crash;
        private readonly string _VocaluxeVersionTag;
        private readonly bool _ShowContinue;
        private string _LastError;
        private string _LogFile;
        private string _Log;

        private const string _NewIssueUrl = "https://github.com/Vocaluxe/Vocaluxe/issues/new?body=";
        private const int _MaxIssueUrlLength = 6000;
        private const int _MaxIssueErrorLength = 1000;

        public static ShowReporterDelegate ShowReporterFunc
        {
            get { return _ShowReporter; }
        }

        /// <summary>
        /// Shows a new instance of the log file reporter.
        /// </summary>
        /// <param name="crash">True if we are submitting a crash, false otherwise (e.g. error).</param>
        /// <param name="showContinue">True if the reporter show show a continue message, false if it should show an exit message.</param>
        /// <param name="vocaluxeVersionTag">The full version tag of this instance (like it is diplayed in the main menu).</param>
        /// <param name="log">The log to submit.</param>
        /// <param name="lastError">The last error message.</param>
        private static void _ShowReporter(bool crash, bool showContinue, string vocaluxeVersionTag, string log, string lastError)
        {
            new CReporter(crash, showContinue, vocaluxeVersionTag, log, lastError)._Show();
        }

        /// <summary>
        /// Creates a new instance of the log file reporter.
        /// </summary>
        /// <param name="crash">True if we are submitting a crash, false otherwise (e.g. error).</param>
        /// <param name="showContinue">True if the reporter show show a continue message, false if it should show an exit message.</param>
        /// <param name="vocaluxeVersionTag">The full version tag of this instance (like it is diplayed in the main menu).</param>
        /// <param name="log">The log to submit.</param>
        /// <param name="lastError">The last error message.</param>
        public CReporter(bool crash, bool showContinue, string vocaluxeVersionTag, string log, string lastError)
        {
            _Crash = crash;
            _ShowContinue = showContinue;
            _VocaluxeVersionTag = vocaluxeVersionTag;
            _Init(log, lastError);
        }

        /// <summary>
        /// Initilaize the gui.
        /// </summary>
        /// <param name="log">The Log to submit.</param>
        /// <param name="lastError">The last error message.</param>
        private void _Init(string log, string lastError)
        {
            // Try to load localized strings
            try
            {
                _TitleText = CLanguage.Translate("TR_REPORTER_TITLE_TEXT");
                _MessageCrashText = CLanguage.Translate("TR_REPORTER_MESSAGE_CRASH_TEXT").Replace("\\n", "\n").Replace("\\r", "\r");
                _MessageNoCrashText = CLanguage.Translate("TR_REPORTER_MESSAGE_NO_CRASH_TEXT").Replace("\\n", "\n").Replace("\\r", "\r");
                _ReportText = CLanguage.Translate("TR_REPORTER_REPORT_TEXT");
                _OpenLogText = CLanguage.Translate("TR_REPORTER_OPEN_LOG_TEXT");
                _CloseText = CLanguage.Translate("TR_REPORTER_CLOSE_TEXT");
                _ReportButtonText = CLanguage.Translate("TR_REPORTER_REPORT_BUTTON");
                _OpenLogButtonText = CLanguage.Translate("TR_REPORTER_OPEN_LOG_BUTTON");
                _CloseButtonText = CLanguage.Translate("TR_REPORTER_CLOSE_BUTTON");
                _AttachLogText = CLanguage.Translate("TR_REPORTER_ATTACH_LOG_TEXT").Replace("\\n", "\n");
                _SubmitStep2ExitText = CLanguage.Translate("TR_REPORTER_SUBMIT_STEP2_EXIT_TEXT");
                _SubmitStep2ContinueText = CLanguage.Translate("TR_REPORTER_SUBMIT_STEP2_CONTINUE_TEXT");
                _LastErrorTitleText = CLanguage.Translate("TR_REPORTER_LAST_ERROR_TITLE_TEXT");
                _LastErrorNa = CLanguage.Translate("TR_REPORTER_LAST_ERROR_NA");
                _IssueTemplate = CLanguage.Translate("TR_REPORTER_ISSUE_BODY").Replace("\\n", "\n").Replace("\\r", "\r");
            }
            catch (Exception e)
            {
#if DEBUG
                Console.WriteLine($"Unable to load translation for report assistant: {e.Message}");
#endif
            }

            _LastError = string.IsNullOrWhiteSpace(lastError) ? _LastErrorNa : lastError;
            _Log = log ?? "";
            _LogFile = Path.Combine(CSettings.DataFolder, CSettings.FolderNameLogs, "Report.log");
            try
            {
                File.WriteAllText(_LogFile, log.Replace("\n", Environment.NewLine));
            }
            catch (Exception e)
            {
                _LogFile = null;
                CLog.Error(e, "Couldn't write the report log");
            }
        }

        private void _Show()
        {
            const int report = 0;
            const int openLog = 1;
            const int close = 2;
            var options = new List<int> { report };
            if (_LogFile != null)
            {
                options.Add(openLog);
            }

            options.Add(close);
            var buttonTexts = new[] { _ReportButtonText, _OpenLogButtonText, _CloseButtonText };
            var descriptions = new[] { _ReportText, _OpenLogText, _CloseText };

            var message = (_Crash ? _MessageCrashText : _MessageNoCrashText).Replace("\r\n", "\n") + "\n\n" + _LastErrorTitleText + ":\n" + _LastError + "\n";
            foreach (var option in options)
            {
                message += "\n" + buttonTexts[option] + ": " + descriptions[option];
            }

            while (true)
            {
                var selected = CSdl.ShowMessage(_TitleText, message, true, options.Select(option => buttonTexts[option]).ToArray());
                if (selected < 0 || options[selected] == close)
                {
                    return;
                }

                if (options[selected] == openLog)
                {
                    CSdl.OpenUrl(new Uri(_LogFile).AbsoluteUri);
                    continue;
                }

                _StartIssue();
                return;
            }
        }

        private void _StartIssue()
        {
            var lastError = _LastError.Length > _MaxIssueErrorLength ? _LastError.Substring(0, _MaxIssueErrorLength) + "…" : _LastError;
            var lines = _Log.Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Trim().Length > 0 && !line.StartsWith("{")).ToList();
            var tail = new List<string>();
            var url = _GetIssueUrl(lastError, tail);
            for (var i = lines.Count - 1; i >= 0; i--)
            {
                tail.Insert(0, lines[i]);
                var longerUrl = _GetIssueUrl(lastError, tail);
                if (longerUrl.Length > _MaxIssueUrlLength)
                {
                    break;
                }

                url = longerUrl;
            }

            if (_LogFile != null)
            {
                CSdl.ShowMessage(_TitleText, _AttachLogText + "\n" + _LogFile, false, _ShowContinue ? _SubmitStep2ContinueText : _SubmitStep2ExitText);
                CSdl.OpenUrl(new Uri(Path.GetDirectoryName(_LogFile) + Path.DirectorySeparatorChar).AbsoluteUri);
            }

            CSdl.OpenUrl(url);
        }

        private string _GetIssueUrl(string lastError, IEnumerable<string> logTail)
        {
            return _NewIssueUrl + Uri.EscapeDataString(string.Format(_IssueTemplate, _VocaluxeVersionTag, lastError, string.Join("\n", logTail)));
        }
    }
}
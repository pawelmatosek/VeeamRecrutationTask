//  =========================================================================
//
//                             INTEL CONFIDENTIAL
//                            Copyright 2005 - 2015
//                    Intel Corporation All Rights Reserved.
//
//  =========================================================================
//  The source code contained or described herein and all documents
//  related to the source code ("Material") are owned by Intel Corporation
//  or its suppliers or licensors. Title to the Material remains with
//  Intel Corporation or its suppliers and licensors. The Material contains
//  trade secrets and proprietary and confidential information of Intel or
//  its suppliers and licensors. The Material is protected by worldwide
//  copyright and trade secret laws and treaty provisions. No part of the
//  Material may be used, copied, reproduced, modified, published, uploaded,
//  posted, transmitted, distributed, or disclosed in any way without Intel's
//  prior express written permission.
//
//  No license under any patent, copyright, trade secret or other intellectual
//  property right is granted to or conferred upon you by disclosure or
//  delivery of the Materials, either expressly, by implication, inducement,
//  estoppel or otherwise. Any license under such intellectual property rights
//  must be express and approved by Intel in writing.
//  ==========================================================================


using ExceptionManager;
using log4net;
using ProcessManager;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace ProcessManager
{
    /// <inheritdoc/>
    public class ProcessManager : IProcessManager
    {
        #region Private fields

        private static ILog _log;
        private DateTime _endTime;
        private int? _exitCode;
        private int? _id;
        private readonly AutoResetEvent _outputWaitHandle = new AutoResetEvent(false);
        private readonly AutoResetEvent _errorWaitHandle = new AutoResetEvent(false);
        private Process _currentProcess;
        private bool _exitedEventHandled = false;
        private string _outputString = "";
        private string _errorData = "";
        private bool _silent = false;

        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the processManager class to launch another program and wait for it to complete.
        /// </summary>
        internal ProcessManager(string fileName, ILog logger = null)
        {
            _log = logger ?? LogManager.GetLogger(typeof(ProcessManager));

            _currentProcess = new Process
            {
                StartInfo =
                        {
                            FileName = fileName,
                            UseShellExecute = false,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            CreateNoWindow = true
                        },
                EnableRaisingEvents = true
            };
        }
        #endregion

        #region IProcessManager

        /// <inheritdoc/>
        public int ExitCode
        {
            get
            {
                if (_exitCode.HasValue)
                    return _exitCode.Value;

                throw new Exception("Process hasn't exited yet and the exit code hasn't been set yet.");
            }
        }

        /// <inheritdoc/>
        public int Id
        {
            get
            {
                if (_id.HasValue)
                    return _id.Value;

                throw new Exception("Process hasn't started yet and the ID hasn't been set yet.");
            }
        }

        /// <inheritdoc/>
        public bool HasExited { get; private set; }

        /// <inheritdoc/>
        public IProcessManager WithArguments(string arguments)
        {
            _currentProcess.StartInfo.Arguments = arguments;
            return this;
        }

        /// <inheritdoc/>
        public IProcessManager WithArguments(IEnumerable<string> arguments)
        {
            _currentProcess.StartInfo.Arguments = String.Join(" ", arguments);
            return this;
        }

        /// <inheritdoc/>
        public IProcessManager AddArgument(string argument)
        {
            _currentProcess.StartInfo.Arguments += " " + argument;
            return this;
        }

        /// <inheritdoc/>
        public IProcessManager InWorkingDirectory(string workingDirectory)
        {
            if (!Directory.Exists(workingDirectory))
                throw new DirectoryNotFoundException(String.Format("Directory {0} does not exist.", workingDirectory));

            _currentProcess.StartInfo.FileName = Path.Combine(workingDirectory, _currentProcess.StartInfo.FileName);
            _currentProcess.StartInfo.WorkingDirectory = workingDirectory;
            return this;
        }

        /// <inheritdoc/>
        public IProcessManager UseShellExecute()
        {
            _currentProcess.StartInfo.UseShellExecute = true;
            _currentProcess.StartInfo.RedirectStandardOutput = false;
            _currentProcess.StartInfo.RedirectStandardError = false;
            return this;
        }

        public IProcessManager AsUser(string userName, string password)
        {
            var securePassword = new SecureString();
            foreach (var c in password)
                securePassword.AppendChar(c);
            _currentProcess.StartInfo.UserName = userName;
            _currentProcess.StartInfo.Password = securePassword;
            return this;
        }

        /// <inheritdoc/>
        public IProcessManager SetAffinity(long processorMask)
        {
            _currentProcess.ProcessorAffinity = (IntPtr)processorMask;

            foreach (ProcessThread thread in _currentProcess.Threads)
                thread.ProcessorAffinity = (IntPtr)processorMask;

            return this;
        }

        public IProcessManager RedirectStandardInput()
        {
            _currentProcess.StartInfo.RedirectStandardInput = true;
            return this;
        }

        public void WriteToInputStream(string input = "")
        {
            LogInfo($"Write to input stream: {input}");
            _currentProcess.StandardInput.WriteLine(input);
            _currentProcess.StandardInput.Flush();
        }

        /// <inheritdoc/>
        public void Start()
        {
            _currentProcess.OutputDataReceived += (sender, e) =>
            {
                if (e.Data == null)
                {
                    _outputWaitHandle.Set();
                }
                else
                {
                    _outputString += Environment.NewLine + e.Data;
                    LogInfo(e.Data);
                }
            };
            _currentProcess.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data == null)
                {
                    _errorWaitHandle.Set();
                }
                else
                {
                    _errorData += Environment.NewLine + e.Data;
                    LogError(e.Data);
                }
            };

            _currentProcess.Exited += (sender, e) =>
            {
                _endTime = _currentProcess.ExitTime;
                _exitCode = _currentProcess.ExitCode;
                HasExited = true;
                if (!_silent)
                    LogProcessCompletionInfo();
                _exitedEventHandled = true;
            };

            LogDebug($"Starting process: {_currentProcess.StartInfo.FileName} with arguments: {_currentProcess.StartInfo.Arguments}");
            _currentProcess.Start();
            _id = _currentProcess.Id;
            LogDebug($"Process started");
            if (_currentProcess.StartInfo.RedirectStandardOutput)
                _currentProcess.BeginOutputReadLine();
            if (_currentProcess.StartInfo.RedirectStandardError)
                _currentProcess.BeginErrorReadLine();
        }

        /// <inheritdoc/>
        public void Wait(TimeSpan timeout)
        {
            if ((!_currentProcess.WaitForExit((int)timeout.TotalMilliseconds) || !_outputWaitHandle.WaitOne(timeout) || !_errorWaitHandle.WaitOne(timeout)) && _currentProcess.HasExited == false)
                throw new ProcessManagerException("Current Process exceeded the Wait time of {0:dd\\.hh\\:mm\\:ss}.", timeout);

            if (!_exitedEventHandled.CheckWithTimeout(() => _exitedEventHandled, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(1)))
                throw new ProcessManagerException("Process exited event never fired.");
        }

        /// <inheritdoc/>
        public void Wait()
        {
            _outputWaitHandle.WaitOne();
            _errorWaitHandle.WaitOne();
            _currentProcess.WaitForExit();

            if (!_exitedEventHandled.CheckWithTimeout(() => _exitedEventHandled, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(1)))
                throw new ProcessManagerException("Process exited event never fired.");
        }

        public IProcessManager Silent()
        {
            _silent = true;
            return this;
        }

        /// <inheritdoc/>
        public string OutputData
        {
            get { return _outputString; }
            private set { _outputString = value; }
        }

        /// <inheritdoc/>
        public string ErrorData
        {
            get { return _errorData; }
            private set { _errorData = value; }
        }
        #endregion

        #region Private

        [DllImport("User32.dll")]
        private static extern int SetForegroundWindow(IntPtr point);

        private void LogProcessCompletionInfo()
        {
            var runTime = _endTime.Subtract(_currentProcess.StartTime);
            LogInfo($"Process {_currentProcess.StartInfo.FileName} Completed in: {runTime.ToString("dd\\.hh\\:mm\\:ss")} with exit code: {_exitCode}");
        }

        private void LogDebug(string message)
        {
            if (!_silent)
                _log.Debug(message);
        }

        private void LogError(string message)
        {
            if (!_silent)
                _log.Error(message);
        }

        private void LogInfo(string message)
        {
            if (!_silent)
                _log.Info(message);
        }
        #endregion Private

        #region IDisposable

        /// <summary>
        /// Cleans up the object.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes of the class.
        /// </summary>
        /// <param name="disposing">If true, managed and unmanaged resources can be disposed.
        /// If false, the method has been called by the runtime from inside the finalizer and
        /// you should not reference other objects.  Only unmanaged resources can be disposed.
        ///</param>
        private void Dispose(bool disposing)
        {
            if (!disposing)
                return;
            _currentProcess.Close();
            _currentProcess = null;
        }

        #endregion
    }
}

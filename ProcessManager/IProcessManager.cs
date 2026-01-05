using System;
using System.Collections.Generic;
using JetBrains.Annotations;
//using TestSuite.PlatformControl.Exceptions;

namespace ProcessManager
{
    /// <summary>
    /// Manages the execution of an external executable
    /// </summary>
    public interface IProcessManager : IDisposable
    {
        /// <summary>
        /// Start the process asynchronously.  Call Wait() to wait for the process to complete
        /// </summary>
        void Start();

        /// <summary>
        /// Waits for the current process to exit
        /// </summary>
        /// <param name="timeout">The time to wait for the current process to end.</param>
        /// <exception cref="ProcessManagerException">Thrown if the timeout is exceeded and the process has not completed.</exception>
        void Wait(TimeSpan timeout);

        /// <summary>
        /// Wait indefinitely for the current process to exit.  This can cause an application to stop responding.  see http://msdn.microsoft.com/en-us/library/fb4aw7b8.aspx
        /// </summary>
        void Wait();

        /// <summary>
        /// Process exit code.
        /// </summary>
        int ExitCode { get; }

        /// <summary>
        /// Process ID.
        /// </summary>
        int Id { get; }

        /// <summary>
        /// Gets a value indicating whether the associated process has been terminated.
        /// </summary>
        bool HasExited { get; }

        /// <summary>
        /// Used to specify the arguments to be used when starting the process
        /// </summary>
        /// <param name="arguments">Collection of arguments for the process</param>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        IProcessManager WithArguments(IEnumerable<string> arguments);

        /// <summary>
        /// Used to specify the argument string to be used when starting the process
        /// </summary>
        /// <param name="arguments">A string containing the pre-formatted argument list for the process</param>
        /// <returns>IProcessManager</returns>
        IProcessManager WithArguments(string arguments);

        /// <summary>
        /// Used to add an argument to the end of the argument string
        /// </summary>
        /// <param name="argument">Argument to add</param>
        /// <returns>IProcessManager</returns>
        IProcessManager AddArgument(string argument);

        /// <summary>
        /// Specifies the relative path to the new process
        /// </summary>
        /// <param name="workingDirectory">The working directory of the process that will be started</param>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        IProcessManager InWorkingDirectory(string workingDirectory);

        /// <summary>
        /// Process will run w/o logs
        /// </summary>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        IProcessManager Silent();

        /// <summary>
        /// Use system shell to execute the process
        /// </summary>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        IProcessManager UseShellExecute();

        /// <summary>
        /// Use specific user credentials to execute the process
        /// </summary>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        IProcessManager AsUser(string userName, string password);

        /// <summary>
        /// Sets the processors on which the threads in this process can be scheduled to run
        /// </summary>
        /// <param name="affinityMask">Eligible processors bitmask</param>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        IProcessManager SetAffinity(long affinityMask);

        [PublicAPI]
        IProcessManager RedirectStandardInput();

        [PublicAPI]
        void WriteToInputStream(string input = "");

        /// <summary>
        /// Return process output string
        /// </summary>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        string OutputData { get; }

        /// <summary>
        /// Return process error output string
        /// </summary>
        /// <returns>IProcessManager</returns>
        [PublicAPI]
        string ErrorData { get; }
    }
}

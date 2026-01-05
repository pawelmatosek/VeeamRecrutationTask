

using System.Diagnostics;

namespace ProcessManager
{
    /// <summary>
    /// Factory that creates ProcessManager
    /// </summary>
    public class ProcessManagerFactory : IProcessManagerFactory
    {
        /// <inheritdoc/>
        public IProcessManager Create(string fileName)
        {
            return new ProcessManager(fileName);
        }

        /// <inheritdoc/>
        public void KillByName(string processName)
        {
            if (!string.IsNullOrWhiteSpace(processName))
                Process.GetProcessesByName(processName).FirstOrDefault()?.Kill();
        }
    }
}

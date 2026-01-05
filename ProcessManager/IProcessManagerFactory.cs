
namespace ProcessManager
{
    /// <summary>
    /// Process Manger Factory interface
    /// </summary>
    public interface IProcessManagerFactory
    {
        /// <summary>
        /// File Name to be created
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns>IProcessManager</returns>
        IProcessManager Create(string fileName);

        /// <summary>
        /// Kill by name
        /// </summary>
        /// <param name="processName">process that will be deleted Name</param>
        void KillByName(string processName);
    }
}


namespace ExecutionManager
{
    /// <summary>
    /// Directory Extensions
    /// </summary>
    public static class DirectoryExtenstion
    {
        /// <summary>
        /// Get files located in
        /// </summary>
        /// <param name="locationToCheck">Location to check</param>
        /// <returns>Array of files</returns>
        public static string[] GetFilesIn(string locationToCheck) => Directory.GetFiles(locationToCheck, "*.*", SearchOption.AllDirectories);
    }
}

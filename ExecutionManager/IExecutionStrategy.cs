
namespace ExecutionManager
{
    /// <summary>
    /// Execution Strategy used for copying files from Source to Target
    /// </summary>
    public interface IExecutionStrategy
    {
        /// <summary>
        /// Prepare Source Directory
        /// </summary>
        void PrepareSourceDirectory();

        /// <summary>
        /// Prepare files on Source automatically or manually 
        /// </summary>
        void PrepareFilesOnSource();

        /// <summary>
        /// Prepare Target Directory
        /// </summary>
        void PrepareTargetDirectory();

        /// <summary>
        /// Copy files from source to target
        /// </summary>
        void CopyFilesToTarget();

        /// <summary>
        /// Get Source Md5 source value
        /// </summary>
        /// <returns>Get Source Md5</returns> 
        List<string> GetSourceMd5s();

        /// <summary>
        /// Get Taget Md5 source values
        /// </summary>
        /// <returns>Get Target Md5s</returns> 
        List<string> GetTargetMd5s();
    }
}

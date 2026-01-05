using FileHandler;
using InputHandler;

namespace ExecutionManager
{
    /// <summary>
    /// Execution Strategy
    /// </summary>
    public abstract class ExecutionStrategy
    {
        protected InputDefinition _inputDefinition;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="inputDefinition">Input definition</param>
        public ExecutionStrategy(InputDefinition inputDefinition)
        {
            _inputDefinition = inputDefinition;
        }

        /// <summary>
        /// Copy files to target
        /// </summary>
        public virtual void CopyFilesToTarget()
        {
            new DirectorySynchronizer(_inputDefinition).CopyTools();
        }

        /// <summary>
        /// Prepare Source Directory
        /// </summary>
        public virtual void PrepareSourceDirectory()
        {
            if (Directory.Exists(_inputDefinition.SourceLocation))
                return;

            Directory.CreateDirectory(_inputDefinition.SourceLocation);
        }

        /// <summary>
        /// Prepare Target Directory
        /// </summary>
        public virtual void PrepareTargetDirectory()
        {
            if (Directory.Exists(_inputDefinition.DestinationLocation))
                return;

            Directory.CreateDirectory(_inputDefinition.DestinationLocation);
        }

        /// <summary>
        /// Get Target Md5 in automated execution strategy
        /// </summary>
        /// <returns>Target Md5 value</returns>
        public virtual List<string> GetTargetMd5s()
        {
            var listOfFilesOnTarget = DirectoryExtenstion.GetFilesIn(_inputDefinition.DestinationLocation);
            List<string> md5OnTarget = GetMd5Values(listOfFilesOnTarget);
            return md5OnTarget;
        }

        /// <summary>
        /// Get Source Md5 in automated execution strategy
        /// </summary>
        /// <returns>Source Md5 value</returns>
        public virtual List<string> GetSourceMd5s()
        {
            var listOfFilesOnSource = DirectoryExtenstion.GetFilesIn(_inputDefinition.SourceLocation);
            List<string> md5OnSource = GetMd5Values(listOfFilesOnSource);
            return md5OnSource;
        }

        /// <summary>
        /// Get Md5 Values
        /// </summary>
        /// <param name="listOfFiles">List Of Files</param>
        /// <returns>List of md5 values on target</returns>
        public List<string> GetMd5Values(string[] listOfFiles)
        {
            List<string> md5OnTarget = [];
            foreach (var fileOnTarget in listOfFiles)
                md5OnTarget.Add(Md5Handler.ReadFileMD5CheckSum(fileOnTarget));

            return md5OnTarget;
        }
    }
}

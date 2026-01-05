using InputHandler;
using LogSaver;

namespace ExecutionManager
{
    /// <summary>
    /// Automated Execution Strategy
    /// </summary>
    public class AutomatedExecutionStrategy : ExecutionStrategy, IExecutionStrategy
    {
        public AutomatedExecutionStrategy(InputDefinition inputDefinition) : base(inputDefinition) { }

        /// <summary>
        /// Copy files to target
        /// </summary>
        public override void CopyFilesToTarget()
        {
            FileAppenderHandler.LogInfo("Copy Files to Target in automated execution strategy");
            base.CopyFilesToTarget();
        }

        /// <summary>
        /// Get Source Md5 in automated execution strategy
        /// </summary>
        /// <returns>Source Md5 value</returns>
        public override List<string> GetSourceMd5s()
        {
            FileAppenderHandler.LogInfo("Get Source Md5 in automated execution strategy");
            return base.GetSourceMd5s();
        }

        /// <summary>
        /// Get Target Md5 in automated execution strategy
        /// </summary>
        /// <returns>Target Md5 value</returns>
        public override List<string> GetTargetMd5s()
        {
            FileAppenderHandler.LogInfo("Get Target Md5s in automated execution strategy");
            return base.GetTargetMd5s();
        }

        /// <summary>
        /// Prepare files on Source
        /// </summary>
        public void PrepareFilesOnSource()
        {
            Guid guid = Guid.NewGuid();
            FileAppenderHandler.LogInfo($"Prepare new file in source directory with name: TestFile_{guid}");
            var sampleData = GetRandomData(sizeInMb: new Random().Next(minValue: 1, maxValue: 10));
            File.WriteAllBytes(path: Path.Combine(_inputDefinition.SourceLocation, $"TestFile_{guid}"), sampleData);
        }

        /// <summary>
        /// Get Random Data
        /// </summary>
        /// <param name="sizeInMb">Size In Mb</param>
        /// <returns>Byte Array with Random values</returns>
        private static byte[] GetRandomData(long sizeInMb)
        {
            byte[] data = new byte[sizeInMb * 1024 * 1024];
            new Random().NextBytes(data);
            return data;
        }
    }
}

using InputHandler;
using LogSaver;

namespace ExecutionManager
{
    /// <summary>
    /// Manual Execution Strategy
    /// </summary>
    public class ManualExecutionStrategy : ExecutionStrategy, IExecutionStrategy
    {
        public ManualExecutionStrategy(InputDefinition inputDefinition) : base(inputDefinition) { }

        /// <summary>
        /// Copy Files to Target from manual execution strategy
        /// </summary>
        public override void CopyFilesToTarget()
        {
            FileAppenderHandler.LogInfo("Copying Files to Target in manual execution strategy");
            base.CopyFilesToTarget();
        }

        /// <summary>
        /// Get Source Md5 from manual execution strategy
        /// </summary>
        /// <returns>Source Md5s value</returns>
        public override List<string> GetSourceMd5s()
        {
            FileAppenderHandler.LogInfo("Get Source Md5 in manual execution strategy");
            return base.GetSourceMd5s();
        }

        /// <summary>
        /// Get Target Md5 from manual execution strategy
        /// </summary>
        /// <returns>Target Md5 value</returns>
        public override List<string> GetTargetMd5s()
        {
            FileAppenderHandler.LogInfo("Get Target Md5 in manual execution strategy");
            return base.GetTargetMd5s();
        }

        /// <summary>
        /// Prepare Files on Source in manual execution strategy
        /// </summary>
        public void PrepareFilesOnSource()
        {
            FileAppenderHandler.LogInfo($"Please manually add Files in {_inputDefinition.SourceLocation} as a part of manual execution strategy");
        }
    }
}

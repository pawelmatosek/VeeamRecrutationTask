using ExceptionManager;
using InputHandler;
using LogSaver;

namespace ExecutionManager
{
    /// <summary>
    /// Execution Strategy Context
    /// </summary>
    public class ExecutionStrategyContext
    {
        private IExecutionStrategy _executionStrategy;
        private InputDefinition _inputDefinition;

        /// <summary>
        /// Execution Strategy Context
        /// </summary>
        /// <param name="inputDefinition">Input Definition</param>
        public ExecutionStrategyContext(InputDefinition inputDefinition)
        {
            _inputDefinition = inputDefinition;
        }

        /// <summary>
        /// Copy files from Source to Target
        /// </summary>
        public void CopyFilesFromSourceToTarget()
        {
            SetStrategy(_inputDefinition);

            var copyingFrequency = 60 / _inputDefinition.CopyingFrequency;
            FileAppenderHandler.LogInfo($"Performing {_inputDefinition.NumberOfIterations} iterations of copying files from " +
                $"{_inputDefinition.SourceLocation} to {_inputDefinition.DestinationLocation} every: {copyingFrequency} seconds");

            _executionStrategy.PrepareSourceDirectory();
            _executionStrategy.PrepareTargetDirectory();

            for (int i = 0; i < _inputDefinition.NumberOfIterations; i++)
            {
                _executionStrategy.PrepareFilesOnSource();
                _executionStrategy.CopyFilesToTarget();

                var sourceMd5s = _executionStrategy.GetSourceMd5s();
                var targetMd5s = _executionStrategy.GetTargetMd5s();
                sourceMd5s.SequenceEqual(targetMd5s);

                FileAppenderHandler.LogInfo($"{i} iteration performed correctly");
                Thread.Sleep(TimeSpan.FromSeconds(copyingFrequency));
            }
        }

        /// <summary>
        /// Set proper strategy that will define how Source files will be created during tool execution. 
        /// Should it be created automatically or manually by user
        /// </summary>
        /// <param name="inputDefinition">Input definition</param>
        private void SetStrategy(InputDefinition inputDefinition)
        {
            if (inputDefinition == null)
                throw new SystemConfigException("Provided Input Definition is not initialized correctly");

            switch (_inputDefinition.FileGeneration)
            {
                case FileGenerationType.Manual:
                    this._executionStrategy = new ManualExecutionStrategy(_inputDefinition);
                    break;
                case FileGenerationType.Automated:
                    this._executionStrategy = new AutomatedExecutionStrategy(_inputDefinition);
                    break;
                default:
                    throw new SystemConfigException("Unable to parse File Generation Type to define proper execution strategy");
            }
        }
    }
}

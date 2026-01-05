using LogSaver;

namespace InputHandler
{
    //TODO if this needs further improvements implement state pattern for getting to next steps
    /// <summary>
    /// Collect data from user
    /// </summary>
    public class InputCollector
    {
        private InputDefinition _inputDefinition = new InputDefinition();
        private InputDescriptionValidator _inputDefinitionValidator = new InputDescriptionValidator();

        public InputCollector()
        {
            FileAppenderHandler fileAppenderHandler = FileAppenderHandler.Instance;
        }

        public InputDefinition GatherInputValues()
        {
            ShowGreetingMessage()
                .GetSourceDirectory()
                .GetDestinationDirectory()
                .GetFileGenerationType()
                .GetCopyingFrequency();

            _inputDefinitionValidator.Validate(_inputDefinition);

            return _inputDefinition;
        }

        #region PrivateMethods
        /// <summary>
        /// Show Greeting Message
        /// </summary>
        /// <returns>Input Collector</returns>
        private InputCollector ShowGreetingMessage()
        {
            FileAppenderHandler.LogInfo("This application is used for synchonizing files between 2 " +
                "Dictionaries. To proceed please answer a few questions");

            return this;
        }

        /// <summary>
        /// Get Source Directory
        /// </summary>
        /// <returns>Input Collector</returns>
        private InputCollector GetSourceDirectory()
        {
            FileAppenderHandler.LogInfo(@"First question is to define Source Directory location like: C:\SampleSourceDirectory. 
                Please don't use empty value or invalid characters");

            _inputDefinition.SourceLocation = FileAppenderHandler.GetInfo();
            return this;
        }

        /// <summary>
        /// Get Destination Directory
        /// </summary>
        /// <returns>Input Collector</returns>
        private InputCollector GetDestinationDirectory()
        {
            FileAppenderHandler.LogInfo(@"Second question is to define Target Directory location like: C:\SampleDestinationDirectory. 
                Please don't use empty value or invalid characters");

            _inputDefinition.DestinationLocation = FileAppenderHandler.GetInfo();
            return this;
        }

        /// <summary>
        /// Get File Generation Type
        /// </summary>
        /// <returns>Input Collector</returns>
        private InputCollector GetFileGenerationType()
        {

            FileAppenderHandler.LogInfo(@"Third question is to define File Generation Type: Automated where programm will create new files 
                on his own or manual where user needs to create it on his own");

            FileGenerationType fileGeneration = (FileGenerationType)Enum.Parse(typeof(FileGenerationType), FileAppenderHandler.GetInfo(), true);
            _inputDefinition.FileGeneration = fileGeneration;

            return this;
        }

        /// <summary>
        /// Get Copying Frequency
        /// </summary>
        /// <returns>Input Collector</returns>
        private InputCollector GetCopyingFrequency()
        {
            FileAppenderHandler.LogInfo(@"Fourth question is to define copying frequency. Correct values are from 1 to 12 per minute");

            _inputDefinition.CopyingFrequency = FileAppenderHandler.GetValue();
            return this;
        }
        #endregion
    }
}

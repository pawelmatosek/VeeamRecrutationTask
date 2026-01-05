using ExceptionManager;
using InputHandler;
using LogSaver;

namespace FileHandler
{
    /// <summary>
    /// Class used for synchronizing Dictionaries by copying files from Source to Replica Files
    /// </summary>
    public class DirectorySynchronizer
    {
        private InputDefinition _inputDefinition;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="inputDefinition">Input Definition</param>
        public DirectorySynchronizer(InputDefinition inputDefinition)
        {
            _inputDefinition = inputDefinition;
        }

        ///<summary>
        /// Copy tools from default location
        /// </summary>
        public async void CopyTools()
        {
            try
            {
                FileAppenderHandler.LogInfo($"Copy Files from: {_inputDefinition.SourceLocation} to {_inputDefinition.DestinationLocation}");
                await DirectoryHandler.CopyFilesAsync(_inputDefinition.SourceLocation, _inputDefinition.DestinationLocation);

                do
                {
                    Thread.Sleep(TimeSpan.FromMilliseconds(500));
                }
                while (FilesAreStillCopying());
                FileAppenderHandler.LogInfo("Copying Files finished successfully");
            }
            catch (Exception e)
            {
                throw new FileHandlerException($"Exception occurs during copying Files from {_inputDefinition.SourceLocation} to {_inputDefinition.DestinationLocation} with exception: {e}");
            }
        }

        private bool FilesAreStillCopying()
        {
            var DestinationFilesArrayLength = Directory.GetFiles(_inputDefinition.DestinationLocation, "*.*", SearchOption.AllDirectories).Length;
            var SourceFilesArrayLength = Directory.GetFiles(@"\\?\" + _inputDefinition.SourceLocation, "*.*", SearchOption.AllDirectories).Length;

            return DestinationFilesArrayLength < SourceFilesArrayLength;
        }
    }
}

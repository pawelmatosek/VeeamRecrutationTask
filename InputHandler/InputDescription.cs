
namespace InputHandler
{
    /// <summary>
    /// Program Input Definition
    /// </summary>
    /// <param name="copyingFrequency">Copying frequency</param>
    /// <param name="sourceLocation">Source location</param>
    /// <param name="destinationLocation">Destination location</param>
    /// <param name="fileGenerationType">File generation type</param>
    public class InputDefinition(int copyingFrequency = 1, string sourceLocation = @"C:\Source", string destinationLocation = @"C:\Destination", FileGenerationType fileGenerationType = FileGenerationType.Automated)
    {
        /// <summary>
        /// Copying Frequency per minute
        /// </summary>
        public int CopyingFrequency { get; set; } = copyingFrequency;

        /// <summary>
        /// Source Location
        /// </summary>
        public string SourceLocation { get; set; } = sourceLocation;

        /// <summary>
        /// Destination Location
        /// </summary>
        public string DestinationLocation { get; set; } = destinationLocation;

        /// <summary>
        /// File Generation Type used while program is running
        /// </summary>
        public FileGenerationType FileGeneration { get; set; } = fileGenerationType;

        /// <summary>
        /// This is number of Iterations performed by this program
        /// Defined as 10 to make testing easier
        /// </summary>
        public int NumberOfIterations { get; set; } = 10;
    }
}

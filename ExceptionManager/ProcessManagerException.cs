
namespace ExceptionManager
{
    /// <summary>
    /// Process Manager Exception
    /// </summary>
    public class ProcessManagerException : Exception
    {
        /// <summary>
        /// Initialize a new instance of the <see cref="ProcessManagerException"/> class.
        /// </summary>
        public ProcessManagerException() { }

        /// <summary>
        /// Initialize a new instance of the <see cref="ProcessManagerException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public ProcessManagerException(string message) : base(message) { }

        /// <summary>
        /// Initialize a new instance of the <see cref="ProcessManagerException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="args">The additional args</param>
        public ProcessManagerException(string message, params object[] args) : base(String.Format(message, args)) { }

        /// <summary>
        /// Initialize a new instance of the <see cref="ProcessManagerException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="e">Exception data</param>
        public ProcessManagerException(string message, Exception e) : base(message, e) { }

    }
}

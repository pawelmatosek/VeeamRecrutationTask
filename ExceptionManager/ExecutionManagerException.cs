using JetBrains.Annotations;

namespace ExceptionManager
{
    ///<summary>
    /// Exception class to be used when a normal exception thrown could mean a pass for a negative test
    ///</summary>
    public class ExecutionManagerException : Exception
    {
        /// <summary>
        /// Execution Manager Constructor
        /// </summary>
        public ExecutionManagerException() { }

        /// <summary>
        /// Execution Manager Constructor
        /// </summary>
        /// <param name="message">message</param>
        public ExecutionManagerException(string message) : base(message) { }

        /// <summary>
        /// Execution Manager Exception Constructor
        /// </summary>
        /// <param name="message">message</param>
        /// <param name="args">arguments</param>
        [StringFormatMethod("message")]
        public ExecutionManagerException(string message, params object[] args) : base(String.Format(message, args)) { }

        /// <summary>
        /// Execution Manager Exception Constructor
        /// </summary>
        /// <param name="message">message</param>
        /// <param name="e">exception</param>
        public ExecutionManagerException(string message, Exception e) : base(message, e) { }
    }
}

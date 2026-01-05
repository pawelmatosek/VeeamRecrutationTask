using JetBrains.Annotations;

namespace ExceptionManager
{
    ///<summary>
    /// Exception class to be used when test does not find the needed hardware to run the test.
    ///</summary>
    public class SystemConfigException : Exception
    {
        /// <summary>
        /// System Configuration Exception Constructor
        /// </summary>
        public SystemConfigException() { }
        /// <summary>
        /// System Configuration Exception Constructor
        /// </summary>
        public SystemConfigException(string message) : base(message) { }
        /// <summary>
        /// System Configuration Exception Constructor
        /// </summary>
        [StringFormatMethod("message")]
        public SystemConfigException(string message, params object[] args) : base(String.Format(message, args)) { }
        /// <summary>
        /// System Configuration Exception Constructor
        /// </summary>
        public SystemConfigException(string message, Exception e) : base(message, e) { }
    }
}

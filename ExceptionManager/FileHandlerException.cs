using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionManager
{
    ///<summary>
    /// Exception class to be used when a normal exception thrown could mean a pass for File Handler
    ///</summary>
    public class FileHandlerException : Exception
    {
        /// <summary>
        /// File Handler Constructor
        /// </summary>
        public FileHandlerException() { }

        /// <summary>
        /// File Handler Constructor
        /// </summary>
        /// <param name="message">message</param>
        public FileHandlerException(string message) : base(message) { }
    }
}

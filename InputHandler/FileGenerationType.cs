
using System.ComponentModel;

namespace InputHandler
{
    /// <summary>
    /// Defines how files will be created while using this program
    /// </summary>
    public enum FileGenerationType : int
    {
        /// <summary>
        /// In this type user will create File in Source directory manually on his own
        /// This is default option
        /// </summary>
        [Description("Manual Generation")]
        Manual,

        /// <summary>
        /// Program will automaticaly create a file in Source directory in every iteration
        /// </summary>
        [Description("Automated Generation")]
        Automated
    }
}

using System.Security.Cryptography;

namespace ExecutionManager
{
    /// <summary>
    /// Md5 Handler
    /// </summary>
    public class Md5Handler
    {
        /// <summary>
        /// Retrieve md5 checksum from specified file
        /// </summary>
        /// <param name="filename">filename</param>
        /// <returns>string checksum</returns>
        public static string ReadFileMD5CheckSum(string filename)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filename))
                {
                    return Convert.ToBase64String(md5.ComputeHash(stream));
                }
            }
        }
    }
}

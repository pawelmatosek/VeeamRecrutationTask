namespace FileHandler
{
    public class DirectoryHandler
    {
        /// <summary>
        /// Copy source directory to replica directory asynchronously
        /// </summary>
        /// <param name="source">Source directory</param>
        /// <param name="target">Replica directory</param>
        /// <param name="overwrite">Defines if file should be overwritten</param>
        /// <returns>Task</returns>
        public static async Task CopyFilesAsync(string source, string target, bool overwrite = true)
        {
            string targetPath = CheckIfTargetExists(target);

            DirectoryInfo directoryInfo = GetDirectoryInfo(source);
            FileInfo[] files = directoryInfo.GetFiles();

            Task[] fileTasks = new Task[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                FileInfo file = files[i];
                string destFile = Path.Combine(targetPath, file.Name);
                fileTasks[i] = Task.Run(() => file.CopyTo(destFile, overwrite));
            }

            await Task.WhenAll(fileTasks);
        }

        /// <summary>
        /// Copy Directory Async
        /// </summary>
        /// <param name="source">Source from where files will be copied</param>
        /// <param name="target">Target where files will be copies</param>
        /// <param name="overwrite">Should files be overwritten</param>
        /// <returns>Task</returns>
        public static async Task CopyDirectoryAsync(string source, string target, bool overwrite = false)
        {
            DirectoryInfo directoryInfo = GetDirectoryInfo(source);

            DirectoryInfo[] directories = directoryInfo.GetDirectories();
            foreach (DirectoryInfo directory in directories)
            {
                string sourceSubDir = Path.Combine(source, directory.Name);
                string targetSubDir = Path.Combine(target, directory.Name);
                await CopyDirectoryAsync(sourceSubDir, targetSubDir, overwrite);
            }
        }

        #region privateMethods
        private static string CheckIfTargetExists(string target)
        {
            string targetPath = @"\\?\" + target;
            if (!Directory.Exists(targetPath))
                Directory.CreateDirectory(targetPath);

            return targetPath;
        }

        private static DirectoryInfo GetDirectoryInfo(string Directoryname) => new DirectoryInfo(@"\\?\" + Directoryname);
        #endregion
    }
}

using JetBrains.Annotations;

namespace ProcessManager
{
    /// <summary>
    /// Extension methods which apply to Object class
    /// </summary>
    public static class GenericExtensions
    {
        /// <summary>
        /// Repeatedly checks the boolean delegate until the condition is either true or the timeout occurs.
        /// </summary>
        /// <typeparam name="T1"></typeparam>
        /// <param name="x"></param>
        /// <param name="condition">Delegate which returns boolean value</param>
        /// <param name="timeout">TimeSpan used for max time allowed before timeout occurs</param>
        /// <param name="pollInterval">TimeSpan used as an interval check.</param>
        /// <returns>True if the delegate returns true, false if the timeout was exceeded</returns>
        /// <example>
        /// <code>
        /// someObject.CheckWithTimeout(() => AreEqual(value1, value2), TimeSpan.FromMinutes(1), TimeSpan.FromSeconds(5))
        /// </code>
        /// </example>
        [PublicAPI]
        public static bool CheckWithTimeout<T1>(this T1 x, Func<bool> condition, TimeSpan timeout, TimeSpan pollInterval)
        {
            var maxIterations = (timeout.Ticks / pollInterval.Ticks) + 1;
            for (var i = 0; i < maxIterations; i++)
            {
                if (condition())
                    return true;
                Thread.Sleep(pollInterval);
            }
            return false;
        }
    }
}
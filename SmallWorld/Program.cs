namespace SmallWorld.ConsoleApp
{
    /// <summary>
    /// Console application entry point for the SmallWorld application.
    /// </summary>
    /// <remarks>
    /// The <see cref="Program"/> class is responsible for creating the application root (<see cref="SmallWorld"/>)
    /// and invoking its <c>Start</c> method to begin processing. This class contains only the static
    /// <c>Main</c> method and is not intended to be instantiated.
    /// </remarks>
    /// <seealso cref="SmallWorld"/>
    class Program
    {
        /// <summary>
        /// Application entry point invoked by the runtime.
        /// </summary>
        /// <param name="args">
        /// Command-line arguments passed to the application. This application does not currently
        /// use command-line arguments; the parameter is provided to match the runtime entry point signature.
        /// </param>
        static void Main(string[] args)
        {
            new SmallWorld().Start();
        }
    }
}

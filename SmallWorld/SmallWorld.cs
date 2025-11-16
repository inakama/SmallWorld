using System;
using System.Collections.Generic;
using System.Configuration;
using SmallWorld.Service.Dtos;
using SmallWorld.Service.IServices;
using SmallWorld.Service.Services;

namespace SmallWorld
{
    public class SmallWorld
    {
        private readonly CSVManager csvManager;
        private readonly ISmallWorldService smallWorldService;

        public SmallWorld()
        {
            this.csvManager = new CSVManager();
            this.smallWorldService = new SmallWorldService();
        }

        public void Start()
        {
            var pointers = this.csvManager.GetPoints(ConfigurationManager.AppSettings["CSVPath"]);
            var closestPoints = smallWorldService.GetClosestPoints(pointers);
            DisplayClosestPoints(closestPoints);
        }

        /* Pseudocode / Plan (detailed):
           1. Add XML documentation comments to the existing Stop method so tools and IDEs can show
              meaningful documentation to developers.
           2. The documentation should include:
              - A concise <summary> describing the purpose: pause application to allow console review.
              - <remarks> explaining behavior: writes a prompt, calls Console.ReadKey(intercept: true),
                and that the pressed key is not echoed.
              - An <example> showing typical usage.
              - Optionally reference Console.ReadKey via <see/>.
           3. Ensure the XML comments appear immediately above the method signature
              and do not alter runtime behavior.
           4. Leave the method body unchanged except for preserving existing inline comment.
        */

        /// <summary>
        /// Pauses program execution and waits for the user to press a key so console output can be reviewed
        /// before the application exits.
        /// </summary>
        /// <remarks>
        /// This method displays a prompt to the console and then calls <see cref="Console.ReadKey(bool)"/>
        /// with <c>intercept: true</c>, causing the method to wait for a single key press without
        /// echoing the pressed key to the console. It is intended for use in console applications
        /// to prevent immediate termination so output can be examined by the user.
        /// </remarks>
        /// <example>
        /// // Typical usage in Program.Main:
        /// var app = new SmallWorld();
        /// app.Start();
        /// app.Stop(); // Waits for a key press before exiting
        /// </example>
        public void Stop()
        {
            // Gracefully wait for user input before exiting so console output can be reviewed.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(intercept: true);
        }


        private void DisplayClosestPoints(List<PointOutputDto> closestPoints)
        {
            foreach (var point in closestPoints)
            {
                Console.Write(point.PointId + " - ");

                foreach (var closePoint in point.ClosestPoints)
                {
                    Console.Write(closePoint + " ");
                }

                Console.WriteLine();
            }
        }
    }
}

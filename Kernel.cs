using System;
using Sys = Cosmos.System;

namespace ArcOS
{
    public class Kernel : Sys.Kernel
    {

        protected override void BeforeRun()
        {
            Console.WriteLine("\n\nBooting...\n\n");
        }

        protected override void Run()
        {
            Console.WriteLine("---== ArcOS ==---");

            Console.Write(@"
---------------
System ready.
---------------


Options:
__________
[1] Ping Pong
[2] Shutdown

User Input: 
");
            char input = Console.ReadKey().KeyChar;
            if (input == '1')
            {
                Console.Clear();
                for(int i =0; i< 10; i++)
                {
                    Console.WriteLine("Pong!");
                }
            }
            else if (input == '2')
            {
                Console.Clear();
                Console.WriteLine("\n\nShutting down...");
                Sys.Power.Shutdown();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("\n\nInvalid input. Please try again.");
            }
        }
    }
}
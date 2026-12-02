

/* using System;

namespace WindowsSystemHealthMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Title = "WindowsSystemHealthMonitor";

            Console.ForegroundColor = ConsoleColor.Green;


            Console.WriteLine("============================");
            Console.WriteLine("    WINDOWS SYSTEM HEALTH MONITOR");
            Console.WriteLine("============================");

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine($"Computer: {Environment.MachineName}");
            Console.WriteLine($"User: {Environment.UserName}");
            Console.WriteLine($"OperatingSystem: {Environment.OSVersion}");
            Console.WriteLine($"Processors: {Environment.ProcessorCount}");

            Console.WriteLine();
            Console.WriteLine("System monitoring initialized.");

            Console.WriteLine();
            Console.WriteLine("Press ENTER to exit.");

            Console.WriteLine();
        }

    }
    };
*/


using System;

namespace WindowsSystemHealthMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Windows System Health Monitor";

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("======================================");
            Console.WriteLine("    WINDOWS SYSTEM HEALTH MONITOR");
            Console.WriteLine("======================================");

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine($"Computer: {Environment.MachineName}");
            Console.WriteLine($"User: {Environment.UserName}");
            Console.WriteLine($"Operating System: {Environment.OSVersion}");
            Console.WriteLine($"Processors: {Environment.ProcessorCount}");

            Console.WriteLine();
            Console.WriteLine("System monitoring initialized.");

            Console.WriteLine();
            Console.WriteLine("Press ENTER to exit.");

            Console.ReadLine();
        }
    }
}

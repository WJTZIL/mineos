using System;
using System.Threading;

namespace MineOS
{
    class _Console
    {
        static string mineOS_InstallType = "live";

        static void Main()
        {
            Console.Clear(); // Clears the console

            if (mineOS_InstallType == "live")
            {
                Console.WriteLine($"MineOS {PublicValues.version} Live CD");
            }
            else
            {
                Console.WriteLine($"MineOS {PublicValues.version}");
                Console.WriteLine($"Signing in as: {PublicValues.user}@{PublicValues.machine}");
                Thread.Sleep(1500);
            }

            // Loads console interface
            MainConsole();
        }

        // Console
        static void MainConsole()
        {
            Console.Write($"{PublicValues.user}@{PublicValues.machine}~ ");
            PublicValues.consoleInput = Console.ReadLine();
            ConvertInputToCommand();
        }

        // Converts input to command (all existing commands work)
        static void ConvertInputToCommand()
        {
            if (PublicValues.consoleInput == "whoami")
            {
                Console.WriteLine($"{PublicValues.user}@{PublicValues.machine}");
                MainConsole();
            }
            else if (PublicValues.consoleInput == "ver")
            {
                Console.WriteLine($"MineOS {PublicValues.version}");
                MainConsole();
            }
            else if (PublicValues.consoleInput == "install")
            {
                // Clears the console
                Console.Clear();

                Console.WriteLine($"MineOS {PublicValues.version} Installer");
                Console.WriteLine($"To install MineOS {PublicValues.version}, type install");
                Console.WriteLine($"To cancel MineOS {PublicValues.version} installation, type cancel");
                string input = Console.ReadLine();

                if (input == "install")
                {
                    Console.WriteLine($"Installing MineOS {PublicValues.version}");
                    Thread.Sleep(2000); // Wait 2 seconds
                    Console.WriteLine($"MineOS {PublicValues.version} is succesufully installed.");
                    mineOS_InstallType = "installed";

                    // Setup
                    Console.Write("Enter your username:");
                    PublicValues.user = Console.ReadLine();
                    Console.Write("Enter your machine's name:");
                    PublicValues.machine = Console.ReadLine();
                    Console.WriteLine("Rebooting...");
                    Thread.Sleep(3000);

                    // Reboot
                    Main();
                }
                else
                {
                    MainConsole();
                }
            }
            else if (PublicValues.consoleInput == "reboot")
            {
                Main();
            }
            else
            {
                Console.WriteLine("Incorrect command.");
                MainConsole();
            }
        }
    }
}

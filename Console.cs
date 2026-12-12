using System;
using System.Threading;
using System.IO;

namespace MineOS
{
    class _Console
    {
        static string mineOS_InstallType = "live";
        static bool isInstallTypeCorrupted = false;
        static string installType;
        static string user;
        static string machine;

        static void Main()
        {
            Console.Clear(); // Clears the console

            if (!Directory.Exists(PublicValues.mineOSPath))
            {
                Directory.CreateDirectory(PublicValues.mineOSPath);
            }

            if (File.Exists(PublicValues.installTypePath))
            {
                installType = File.ReadAllText(PublicValues.installTypePath);
                if (installType == "live")
                {
                    mineOS_InstallType = installType;
                }
                else if (installType == "installed")
                {
                    user = File.ReadAllText(PublicValues.userPath);
                    machine = File.ReadAllText(PublicValues.machinePath);

                    mineOS_InstallType = installType;
                    PublicValues.user = user;
                    PublicValues.machine = machine;
                }
                else
                {
                    Console.WriteLine("installType file has unknown or corrupted content.");
                    mineOS_InstallType = "rollback";
                }
            }

            if (mineOS_InstallType == "live")
            {
                Console.WriteLine($"MineOS {PublicValues.version} Live CD");
            }
            else if (mineOS_InstallType == "rollback")
            {
                Console.WriteLine($"MineOS {PublicValues.version}");
                Console.WriteLine("Your installType file is unknown or corrupted.");
                RecoveryMode();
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
                if (installType == "installed")
                {
                    Console.WriteLine("MineOS is currently installed.");
                    MainConsole();
                }
                else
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
                        InstallMineOS();

                        // Reboot
                        Main();
                    }
                    else
                    {
                        MainConsole();
                    }
                }
            }
            else if (PublicValues.consoleInput == "reboot")
            {
                Main();
            }
            else if (PublicValues.consoleInput == "exit")
            {
                return;
            }
            else
            {
                Console.WriteLine("Incorrect command.");
                MainConsole();
            }
        }

        static void InstallMineOS()
        {
            System.IO.File.WriteAllText(
                System.IO.Path.Combine(PublicValues.mineOSPath, "installType"),
                mineOS_InstallType
            );

            System.IO.File.WriteAllText(
                System.IO.Path.Combine(PublicValues.mineOSPath, "user"),
                PublicValues.user
            );

            System.IO.File.WriteAllText(
                System.IO.Path.Combine(PublicValues.mineOSPath, "machine"),
                PublicValues.machine
            );
        }

        static void RecoveryMode()
        {
            Console.WriteLine($"MineOS {PublicValues.version} Recovery Mode");
            Console.WriteLine("What happened?");
            if (isInstallTypeCorrupted)
            {
                Console.WriteLine("installType file has unknown or corrupted content.");
            }
            else
            {
                Console.WriteLine("Unknown reason.");
            }

            Console.ReadLine();
        }
    }
}

using System;
using System.Threading;
using System.IO;
using System.Threading.Tasks;

namespace MineOS
{
    class _Console
    {
        static string mineOS_InstallType = "live";
        static bool isInstallTypeCorrupted = false;
        static bool doesUserFileExists = false;
        static bool doesMachineFileExists = false;
        static string installType;
        static string user;
        static string machine;

        static void Main()
        {
            if (!Directory.Exists(PublicValues.mineOSPath))
            {
                Directory.CreateDirectory(PublicValues.mineOSPath);
            }

            // Writes/overwrites version file
            System.IO.File.WriteAllText(
               System.IO.Path.Combine(PublicValues.mineOSPath, "version"),
               PublicValues.version
            );

            if (File.Exists(PublicValues.installTypePath))
            {
                installType = File.ReadAllText(PublicValues.installTypePath);
                if (installType == "live")
                {
                    mineOS_InstallType = installType;
                }
                else if (installType == "installed")
                {
                    mineOS_InstallType = installType;

                    UserMachineCheck();
                }
                else
                {
                    Console.WriteLine("installType file has unknown or corrupted content.");
                    mineOS_InstallType = "rollback";
                    isInstallTypeCorrupted = true;

                    UserMachineCheck();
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

            // Main console
            MainConsole();
        }
        
        static void UserMachineCheck()
        {
            // User file check
            if (!File.Exists(PublicValues.userPath))
            {
                Console.WriteLine("Cannot find specifed user name file.");
            }
            else
            {
                doesUserFileExists = true;
                user = File.ReadAllText(PublicValues.userPath);

                if (string.IsNullOrWhiteSpace(user))
                {
                    Console.WriteLine("User file found, but its contents are empty.");
                }
                else
                {
                    PublicValues.user = user;
                }
            }

            // Machine file check
            if (!File.Exists(PublicValues.machinePath))
            {
                Console.WriteLine("Cannot find specifed machine name file.");
            }
            else
            {
                doesMachineFileExists = true;
                machine = File.ReadAllText(PublicValues.machinePath);

                if (string.IsNullOrWhiteSpace(machine))
                {
                    Console.WriteLine("Machine file found, but its contents are empty");
                }
                else
                {
                    PublicValues.machine = machine;
                }
            }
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
            else if (PublicValues.consoleInput == "help")
            {
                Console.WriteLine(
                    $"MineOS {PublicValues.version} All Commands\n\n" +
                    "whoami - Displays user and machine name\n" +
                    "ver - Displays MineOS version\n" +
                    "reset - Resets MineOS.\n" +
                    "install - Installs MineOS (command avaliable only in Live CD.)\n" +
                    "reboot - Reboots MineOS\n" +
                    "exit - Exits MineOS\n"
                );
                MainConsole();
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
            Console.Clear();

            Console.WriteLine($"MineOS {PublicValues.version} Recovery Mode");
            Console.WriteLine("What happened?");

            if (isInstallTypeCorrupted)
            {
                Console.WriteLine("installType file has unknown or corrupted content.");
                Console.WriteLine("Restore installType file by typing restore");
                
                string input = Console.ReadLine();

                if (input == "restore")
                {
                    if (doesUserFileExists && doesMachineFileExists)
                    {
                        mineOS_InstallType = "installed";
                    }
                    else
                    {
                        mineOS_InstallType = "live";
                    }

                    System.IO.File.WriteAllText(
                       System.IO.Path.Combine(PublicValues.mineOSPath, "installType"),
                       mineOS_InstallType
                    );

                    Console.WriteLine($"installType file restored with a state of {mineOS_InstallType}, type anything to reboot MineOS.");
                    Console.ReadLine();

                    Main();
                }
                else
                {
                    RecoveryMode();
                }
            }
            else
            {
                Console.WriteLine("Unknown reason.");
                Console.ReadLine();
            }
        }
    }
}

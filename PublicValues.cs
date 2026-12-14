using System;
using System.IO;

namespace MineOS
{
    class PublicValues
    {
        // Public values
        public static string consoleInput;
        public static string user = "mineos";
        public static string machine = "mineos";
        public static string version = "1.3";

        // Public path values
        public static string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        public static string mineOSPath = System.IO.Path.Combine(appDataPath, "MineOS");
        public static string installTypePath = System.IO.Path.Combine(mineOSPath, "installType");
        public static string userPath = System.IO.Path.Combine(mineOSPath, "user");
        public static string machinePath = System.IO.Path.Combine(mineOSPath, "machine");
    }
}

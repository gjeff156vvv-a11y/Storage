using System.IO;
using System.Reflection;

namespace StorageLib
{
    public static class Storage
    {
        private static readonly string _dirPath;

        static Storage()
        {
            _dirPath = GetPath();
        }

        public static string GetPath()
        {
            string appName = Assembly.GetEntryAssembly()?.GetName().Name ?? "AppName";
            string? Home = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            if (Home != null) return  Path.Combine(Home, appName);
            else return  Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), appName);
        }

        public static void SaveAll(string fileContent, string fileName)
        {
            Directory.CreateDirectory(_dirPath);
            string path = Path.Combine(_dirPath, fileName);
            File.WriteAllText(path, fileContent);
        }

        public static string? ReadAll(string fileName)
        {
            string path = Path.Combine(_dirPath, fileName);
            if (File.Exists(path))
            {
                return File.ReadAllText(path);
            }
            return null;
        }
    }
}

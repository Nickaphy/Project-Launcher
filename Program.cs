using System.Drawing;
using System.Runtime.InteropServices;

namespace ProjectLauncher
{
    class ProjectLauncher 
    {
        static void Main()
        {
            char operatingSystem = OsDetector(); //Solves your OS
            SetupCheck(); //Creates/Checks for manditory directoires
        }
        
        
        
        
        
        
        
        
        
        
        

        static char OsDetector()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return 'W';
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                return 'L';
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                return 'M';
            }
            return '?';
        }

        static void SetupCheck()
        {
            string projectsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "MyProjects"
            );

            if (Directory.Exists(projectsPath))
            {
                Console.Clear();
            }
            else
            {
                Directory.CreateDirectory(projectsPath);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"The project directory was not found at {projectsPath}");
                Console.WriteLine("The directory was created for you from now on all the projects \n" +
                                  "you want indexed goes in this directory");
                Console.WriteLine("[Press any key to continue...]");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}


/*
 * Status:
 * We have made automatic indexing of folders within MyProjects parents folders.
 * Autoatic upating indexing numbers and indexing of folders.
 *
 * Whats next is figuring out a way allow project choosing in a dynamic way.
 * There can be 100's of projects and you still need to be able to choose an index number no matter how big.
 * After that figure out a way to run the c# project.
 */
using System.Drawing;
using System.Runtime.InteropServices;

namespace ProjectLauncher
{
    class ProjectLauncher 
    {
        static void Main()
        {
            char operatingSystem = OsDetector(); //Solves your OS
            string projectPath = SetupCheck(); //Creates/Checks for manditory directoires
            Indexing(projectPath);
        }


        static void Indexing(string projectPathIndex)
        {
            int indexNum = 0;
            string[] projectDirectories = Directory.GetDirectories(projectPathIndex); //Get subdirs/projects

            foreach (string subDirs in projectDirectories)
            {
                string projectName = Path.GetFileName(subDirs); //Boils the full path down to the project dir name
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"[{indexNum}]");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{projectName}\n");
                Console.ResetColor();
                indexNum++;
            }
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

        static string SetupCheck()
        {
            string projectsPathInternal = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "MyProjects"
            );

            if (Directory.Exists(projectsPathInternal))
            {
                Console.Clear();
                return projectsPathInternal;
            }
            else
            {
                Directory.CreateDirectory(projectsPathInternal);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"The project directory was not found at {projectsPathInternal}");
                Console.WriteLine("The directory was created for you from now on all the projects \n" +
                                  "you want indexed goes in this directory");
                Console.WriteLine("[Press any key to continue...]");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();

                return projectsPathInternal;
            }
        }
    }
}


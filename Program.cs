/*
 * Status:
 * Enhanced with dynamic project selection and launching capabilities
 * Supports hundreds of projects with robust input validation
 * Added project launching functionality for different project types
 */
using System.Drawing;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace ProjectLauncher
{
    class ProjectLauncher 
    {
        static void Main()
        {
            char operatingSystem = OsDetector(); //Solves your OS
            string projectPath = SetupCheck(); //Creates/Checks for mandatory directories
            
            while (true)
            {
                var projects = GetProjectDirectories(projectPath);
                
                if (projects.Length == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No projects found in MyProjects directory.");
                    Console.WriteLine("Add some projects and restart the application.");
                    Console.ResetColor();
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                    break;
                }
                
                DisplayProjects(projects);
                
                int selectedIndex = GetUserSelection(projects.Length);
                
                if (selectedIndex == -1) // User chose to exit
                    break;
                
                LaunchProject(projects[selectedIndex], operatingSystem);
                
                Console.WriteLine("\nPress any key to return to project selection or 'q' to quit...");
                var key = Console.ReadKey();
                if (key.KeyChar == 'q' || key.KeyChar == 'Q')
                    break;
                    
                Console.Clear();
            }
        }

        static string[] GetProjectDirectories(string projectPath)
        {
            return Directory.GetDirectories(projectPath);
        }

        static void DisplayProjects(string[] projectDirectories)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== PROJECT LAUNCHER ===");
            Console.WriteLine($"Found {projectDirectories.Length} project(s):\n");
            Console.ResetColor();
            
            for (int i = 0; i < projectDirectories.Length; i++)
            {
                string projectName = Path.GetFileName(projectDirectories[i]);
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"[{i}] ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{projectName}");
                Console.ResetColor();
            }
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Enter 'q' to quit");
            Console.ResetColor();
        }

        static int GetUserSelection(int maxIndex)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"Select project (0-{maxIndex - 1}) or 'q' to quit: ");
                Console.ResetColor();
                
                string input = Console.ReadLine()?.Trim();
                
                if (string.IsNullOrEmpty(input))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please enter a valid selection.");
                    Console.ResetColor();
                    continue;
                }
                
                if (input.ToLower() == "q")
                    return -1;
                
                if (int.TryParse(input, out int selection))
                {
                    if (selection >= 0 && selection < maxIndex)
                    {
                        return selection;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Please enter a number between 0 and {maxIndex - 1}.");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid input. Please enter a number or 'q' to quit.");
                    Console.ResetColor();
                }
            }
        }

        static void LaunchProject(string projectPath, char operatingSystem)
        {
            string projectName = Path.GetFileName(projectPath);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nLaunching project: {projectName}");
            Console.ResetColor();
            
            // Try to detect and launch different project types
            if (TryLaunchCSharpProject(projectPath, operatingSystem))
                return;
            
            if (TryLaunchNodeProject(projectPath, operatingSystem))
                return;
            
            if (TryLaunchPythonProject(projectPath, operatingSystem))
                return;
            
            // If no specific project type detected, open the folder
            OpenProjectFolder(projectPath, operatingSystem);
        }

        static bool TryLaunchCSharpProject(string projectPath, char operatingSystem)
        {
            // Look for .csproj, .sln files
            var csprojFiles = Directory.GetFiles(projectPath, "*.csproj");
            var slnFiles = Directory.GetFiles(projectPath, "*.sln");
            
            if (csprojFiles.Length > 0 || slnFiles.Length > 0)
            {
                Console.WriteLine("Detected C# project...");
                Console.WriteLine("Choose launch method:");
                Console.WriteLine("[1] Run in terminal (dotnet run)");
                Console.WriteLine("[2] Open in IDE (Visual Studio/Rider/VS Code)");
                Console.Write("Select (1 or 2): ");
                
                string choice = Console.ReadLine()?.Trim();
                
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.WorkingDirectory = projectPath;
                    
                    if (choice == "2" && slnFiles.Length > 0)
                    {
                        // Try to open in Visual Studio or default IDE
                        if (operatingSystem == 'W') // Windows
                        {
                            // Try Visual Studio first, then fall back to default
                            startInfo.FileName = "devenv.exe";
                            startInfo.Arguments = $"\"{slnFiles[0]}\"";
                            startInfo.UseShellExecute = true;
                            
                            try
                            {
                                Process.Start(startInfo);
                            }
                            catch
                            {
                                // Fall back to default program association
                                startInfo.FileName = slnFiles[0];
                                startInfo.Arguments = "";
                                startInfo.UseShellExecute = true;
                                Process.Start(startInfo);
                            }
                        }
                        else
                        {
                            // For Linux/Mac, use default program association
                            startInfo.FileName = slnFiles[0];
                            startInfo.UseShellExecute = true;
                            Process.Start(startInfo);
                        }
                        
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Solution opened in IDE!");
                        Console.ResetColor();
                    }
                    else
                    {
                        // Launch in new console window with dotnet run
                        if (operatingSystem == 'W') // Windows
                        {
                            startInfo.FileName = "cmd.exe";
                            startInfo.Arguments = $"/c start \"C# Project - {Path.GetFileName(projectPath)}\" cmd.exe /k \"cd /d \"{projectPath}\" && dotnet run\"";
                            startInfo.UseShellExecute = true;
                            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                        }
                        else if (operatingSystem == 'L') // Linux
                        {
                            startInfo.FileName = "gnome-terminal";
                            startInfo.Arguments = $"--title=\"C# Project - {Path.GetFileName(projectPath)}\" --working-directory=\"{projectPath}\" -- bash -c \"dotnet run; read -p 'Press Enter to close...'\"";
                            startInfo.UseShellExecute = false;
                        }
                        else if (operatingSystem == 'M') // macOS
                        {
                            startInfo.FileName = "osascript";
                            startInfo.Arguments = $"-e \"tell application \\\"Terminal\\\" to do script \\\"cd '{projectPath}' && dotnet run\\\"\"";
                            startInfo.UseShellExecute = false;
                        }
                        
                        Process.Start(startInfo);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("C# project launched in separate terminal window!");
                        Console.ResetColor();
                    }
                    
                    return true;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Failed to launch C# project: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }
            
            return false;
        }

        static bool TryLaunchNodeProject(string projectPath, char operatingSystem)
        {
            // Look for package.json
            string packageJsonPath = Path.Combine(projectPath, "package.json");
            
            if (File.Exists(packageJsonPath))
            {
                Console.WriteLine("Detected Node.js project...");
                
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    
                    if (operatingSystem == 'W') // Windows
                    {
                        startInfo.FileName = "cmd.exe";
                        startInfo.Arguments = $"/c start \"Node.js Project - {Path.GetFileName(projectPath)}\" cmd.exe /k \"cd /d \"{projectPath}\" && npm start\"";
                        startInfo.UseShellExecute = true;
                        startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    }
                    else if (operatingSystem == 'L') // Linux
                    {
                        startInfo.FileName = "gnome-terminal";
                        startInfo.Arguments = $"--title=\"Node.js Project - {Path.GetFileName(projectPath)}\" --working-directory=\"{projectPath}\" -- bash -c \"npm start; read -p 'Press Enter to close...'\"";
                        startInfo.UseShellExecute = false;
                    }
                    else if (operatingSystem == 'M') // macOS
                    {
                        startInfo.FileName = "osascript";
                        startInfo.Arguments = $"-e \"tell application \\\"Terminal\\\" to do script \\\"cd '{projectPath}' && npm start\\\"\"";
                        startInfo.UseShellExecute = false;
                    }
                    
                    Process.Start(startInfo);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Node.js project launched in separate window!");
                    Console.ResetColor();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Failed to launch Node.js project: {ex.Message}");
                    Console.ResetColor();
                    return false;
                }
            }
            
            return false;
        }

        static bool TryLaunchPythonProject(string projectPath, char operatingSystem)
        {
            // Look for main.py or app.py
            var pythonFiles = new[] { "main.py", "app.py", "run.py" };
            
            foreach (var fileName in pythonFiles)
            {
                string filePath = Path.Combine(projectPath, fileName);
                if (File.Exists(filePath))
                {
                    Console.WriteLine("Detected Python project...");
                    
                    try
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo();
                        
                        if (operatingSystem == 'W') // Windows
                        {
                            startInfo.FileName = "cmd.exe";
                            startInfo.Arguments = $"/c start \"Python Project - {Path.GetFileName(projectPath)}\" cmd.exe /k \"cd /d \"{projectPath}\" && python {fileName}\"";
                            startInfo.UseShellExecute = true;
                            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                        }
                        else if (operatingSystem == 'L') // Linux
                        {
                            startInfo.FileName = "gnome-terminal";
                            startInfo.Arguments = $"--title=\"Python Project - {Path.GetFileName(projectPath)}\" --working-directory=\"{projectPath}\" -- bash -c \"python3 {fileName}; read -p 'Press Enter to close...'\"";
                            startInfo.UseShellExecute = false;
                        }
                        else if (operatingSystem == 'M') // macOS
                        {
                            startInfo.FileName = "osascript";
                            startInfo.Arguments = $"-e \"tell application \\\"Terminal\\\" to do script \\\"cd '{projectPath}' && python3 {fileName}\\\"\"";
                            startInfo.UseShellExecute = false;
                        }
                        
                        Process.Start(startInfo);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Python project launched in separate window!");
                        Console.ResetColor();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Failed to launch Python project: {ex.Message}");
                        Console.ResetColor();
                        return false;
                    }
                }
            }
            
            return false;
        }

        static void OpenProjectFolder(string projectPath, char operatingSystem)
        {
            Console.WriteLine("No specific project type detected. Opening project folder...");
            
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                
                switch (operatingSystem)
                {
                    case 'W': // Windows
                        startInfo.FileName = "explorer";
                        startInfo.Arguments = $"\"{projectPath}\"";
                        break;
                    case 'L': // Linux
                        startInfo.FileName = "xdg-open";
                        startInfo.Arguments = $"\"{projectPath}\"";
                        break;
                    case 'M': // macOS
                        startInfo.FileName = "open";
                        startInfo.Arguments = $"\"{projectPath}\"";
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Unknown operating system. Cannot open folder.");
                        Console.ResetColor();
                        return;
                }
                
                startInfo.UseShellExecute = true;
                Process.Start(startInfo);
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Project folder opened successfully!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Failed to open project folder: {ex.Message}");
                Console.ResetColor();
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
                Console.WriteLine("The directory was created for you. From now on, all the projects");
                Console.WriteLine("you want indexed go in this directory.");
                Console.WriteLine("[Press any key to continue...]");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();

                return projectsPathInternal;
            }
        }
    }
}
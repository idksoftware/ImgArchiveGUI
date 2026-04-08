using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;

namespace iawizardlib
{
    public class LaunchAdmin
    {
        public enum Status
        {
            Running,
            Completed,
            Error
        };

        public enum ExitCode
        {
            Success = 0,
            Warnings = -1,
            Errors = -2,
            Fatal = -3
        };

        private static int elapsedTime;
        //static bool eventHandled = false;

        static readonly LaunchAdmin instance = new LaunchAdmin();

        public delegate void StatusEventHandler(Status param);
        public static StatusEventHandler StatusChanged;

        private Process ImgaProcess;
        private TaskCompletionSource<bool> eventHandled;
        string arguments;
        string path;
        string exePath;
        string filePath;
        string output;
        string errorMessage;
        ExitCode exitCode = ExitCode.Fatal;
        // Explicit static constructor to tell C# compiler
        // not to mark type as beforefieldinit
        static LaunchAdmin()
        {
        }

        LaunchAdmin()
        {

        }

        public string Arguments
        {
            get
            {
                return arguments;
            }
            set
            {
                arguments = value;
            }
        }
        public string Path
        {
            get
            {
                return path;
            }
            set
            {
                path = value;
            }
        }
        public string ExePath
        {
            get
            {
                return exePath;
            }
            set
            {
                exePath = value;
            }
        }

        public string FilePath
        {
            get
            {
                return filePath;
            }
            set
            {
                filePath = value;
            }
        }
        public static LaunchAdmin Instance
        {
            get
            {
                return instance;
            }
        }

        

        public int ElapsedTime
        {
            get
            {
                return elapsedTime;
            }
        }


        public ExitCode ProcessExitCode
        {
            get
            {
                return exitCode;
            }
        }

        public string ErrorMessage { get => errorMessage; }

        public string Output { get => output; set => output = value; }

        /*
        private void SetProcessExitCode(string output)
        {
            char[] delims = new[] { '\r', '\n' };
            string[] strings = output.Split(delims, StringSplitOptions.RemoveEmptyEntries);
            string exitCodeString = strings[strings.Length - 1];

            int pos = exitCodeString.IndexOf(':');
            if (pos == -1)
            {
                exitCode = ExitCode.Fatal;
                return;
            }
            String exitCodeName = exitCodeString.Substring(0, pos - 1);
            if (output.Contains("Success"))
            {
                exitCode = ExitCode.Success;
                return;
            }
            else if (output.Contains("Warning"))
            {
                exitCode = ExitCode.Warnings;
                return;
            }
            else if (output.Contains("Error"))
            {
                exitCode = ExitCode.Errors;
                return;
            }
            else
            {
                exitCode = ExitCode.Fatal;
                return;
            }


        }
        */
        /// <summary>
        /// Launch the legacy application with some options set.
        /// </summary>
        public async Task LaunchCommand()
        {
            eventHandled = new TaskCompletionSource<bool>();

            using (ImgaProcess = new Process())
            {
                try
                {
                    // Use ProcessStartInfo class.
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.CreateNoWindow = true;
                    startInfo.UseShellExecute = false;
                    startInfo.RedirectStandardOutput = true;
                    startInfo.RedirectStandardError = true; // Set BEFORE starting process
                    startInfo.WorkingDirectory = path;
                    String command = this.ExePath + "\\iaadmin.exe";
                    startInfo.FileName = command;
                    startInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    startInfo.Arguments = arguments;

                    System.Diagnostics.Debug.WriteLine("Arguments: " + arguments);

                    Process process = Process.Start(startInfo);
                    process.EnableRaisingEvents = true;
                    process.Exited += new EventHandler(OnProcessExited);
                    
                    // Read output asynchronously to avoid blocking
                    //output = await process.StandardOutput.ReadToEndAsync();
                    
                    // Wait for process to exit properly
                    process.WaitForExitAsync();
                    try
                    {
                        output = process.StandardOutput.ReadToEnd();
                    } catch (Exception ex)
                    {
                        return;
                    }
                    // Validate output length before substring operations
                    if (string.IsNullOrEmpty(output))
                    {
                        exitCode = ExitCode.Fatal;
                        if (StatusChanged != null)
                        {
                            StatusChanged(Status.Error);
                        }
                        return;
                    }
                    
                    // Find XML header position
                    int pos = output.IndexOf("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                    
                    // If not quiet output console logging i.e. debug logging on then look for xml header.
                    if (pos > 0 && pos < output.Length)
                    {
                        output = output.Substring(pos);
                    }
                    
                    // Validate XML header with proper length check
                    const string xmlHeader = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>";
                    if (output.Length < xmlHeader.Length || !output.StartsWith(xmlHeader))
                    {
                        exitCode = ExitCode.Fatal;
                        if (StatusChanged != null)
                        {
                            StatusChanged(Status.Error);
                        }
                        return;
                    }

                    System.Diagnostics.Debug.WriteLine("Output: " + output);
                    SetProcessExitCode(process.ExitCode);
                    
                    if (StatusChanged != null)
                    {
                        StatusChanged(Status.Completed);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error in LaunchCommand: " + ex.Message);
                    errorMessage = ex.Message;
                    exitCode = ExitCode.Fatal;
                    if (StatusChanged != null)
                    {
                        StatusChanged(Status.Error);
                    }
                    return;
                }
                
                // Wait for Exited event, but not more than 30 seconds.
                await Task.WhenAny(eventHandled.Task, Task.Delay(30000));
            }
        }

        private void SetProcessExitCode(int ec)
        {
            exitCode = (ExitCode)ec;
        }

        // Handle Exited event and display process information.
        private void OnProcessExited(object sender, System.EventArgs e)
        {
            if (StatusChanged != null)
            {
                StatusChanged(Status.Completed);
            }
            eventHandled.TrySetResult(true);
            //eventHandled = true;
            //Console.WriteLine("Exit time:    {0}\r\n" +
            //    "Exit code:    {1}\r\nElapsed time: {2}", myProcess.ExitTime, myProcess.ExitCode, elapsedTime);
        }



    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace on_picture
{
    class UseDcraw
    {
        static public void makePreviewFromRAW(string iainstallFolder, string file)
        {
            FileInfo image = new FileInfo(file);
            string toolsPath = iainstallFolder + "\\tools";
            makePreviewFromRAW(toolsPath, image);
        }

        static public void makePreviewFromRAW(string workingPath, FileInfo image)
        {
            string inputImagePath = image.FullName;
            string outputImagePath = image.DirectoryName + "\\.imga\\" + Path.GetFileNameWithoutExtension(image.Name) +
                                     "_preview.jpg"; //+ image.Extension;

            runDcraw(workingPath, inputImagePath, outputImagePath);
        }
        public static async void runDcrawThumbnail(string exePath, string inputImagePath, string outputImagePath)
        {
            string dcrawPath = exePath + "\\dcraw.exe";
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            startInfo.FileName = dcrawPath;
            string commandArg1 = string.Format("\"{0}\"", outputImagePath);
            string commandArg2 = string.Format("\"{0}\"", inputImagePath);
            startInfo.Arguments = "-u ";
            startInfo.Arguments += commandArg1;
            startInfo.Arguments += " -e ";
            startInfo.Arguments += commandArg2;
            startInfo.Arguments += " -T";
            using (Process exeProcess = Process.Start(startInfo))
            {
                exeProcess.WaitForExit();
                string stdout = exeProcess.StandardOutput.ReadToEnd();
                string stderr = exeProcess.StandardError.ReadToEnd();
                Console.WriteLine("Exit code : {0}", exeProcess.ExitCode);
            }
        }
        public static async void runDcraw(string exePath, string inputImagePath, string outputImagePath)
        {
            string dcrawPath = exePath + "\\dcraw.exe";
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            //startInfo.WorkingDirectory = outputImagePath;
            startInfo.FileName = dcrawPath;
            string commandArg1 = inputImagePath; //string.Format("\"{0}\"", inputImagePath);
            //string commandArg2 = string.Format("\"{0}\"", outputImagePath);

            if (!File.Exists(inputImagePath))
            {
                return;
            }

            if (!File.Exists(dcrawPath))
            {
                return;
            }

            FileInfo tempOutImage = new FileInfo(outputImagePath);
            if (!Directory.Exists(tempOutImage.DirectoryName))
            {
                return;
            }

            startInfo.Arguments = "-e ";
            startInfo.Arguments += commandArg1;
            //startInfo.Arguments += " ";
            //startInfo.Arguments += commandArg2;
            //startInfo.Arguments += " -T";
            using (Process exeProcess = Process.Start(startInfo))
            {
                exeProcess.WaitForExit();
                string stdout = exeProcess.StandardOutput.ReadToEnd();
                string stderr = exeProcess.StandardError.ReadToEnd();

                Console.WriteLine("arguments {0}", startInfo.Arguments);
                Console.WriteLine("stdout {0}", stdout);
                Console.WriteLine("stderr {0}", stderr);
                Console.WriteLine("Exit code : {0}", exeProcess.ExitCode);
            }

            FileInfo image = new FileInfo(inputImagePath);
            string tempImagePath = image.DirectoryName + "\\" + Path.GetFileNameWithoutExtension(image.Name) + ".thumb.jpg"; //+ image.Extension;
            if (File.Exists(tempImagePath))
            {
                FileInfo thumbImage = new FileInfo(tempImagePath);
                thumbImage.MoveTo(outputImagePath);
            }
        }
    }
}

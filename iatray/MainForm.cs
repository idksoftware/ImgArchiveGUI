
using iabase;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using static iabase.ImportQueueForm;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace iatray
{
    public partial class MainForm : Form
    {
        public delegate void ProgressEventHandler();
        public static ProgressEventHandler ProgressChanged;

        static string m_cloudBackupPath = string.Empty;
        static string m_path0 = string.Empty;
        static string m_path1 = string.Empty;
        static string m_path2 = string.Empty;
        static bool m_running;
        string m_exePath;
        string m_workingPath;
        string m_output;
        string m_workspacePath;
        string m_picturePath;

        static string m_cloudBackupDevices = "";
        bool m_workToBeDone = false;
        bool m_toggle = true;


        static MainForm mainForm = null;

        public MainForm(string cloudBackupPath, string cloudBackupDevices, string exePath, string workingPath, string installPath, string workspacePath, string picturePath)
        {
            mainForm = this;
            if (cloudBackupPath == null)
            {
                m_path0 = installPath + @"\cloud\dev\0\job\pending";
                m_path1 = installPath + @"\cloud\dev\1\job\pending";
                m_path2 = installPath + @"\cloud\dev\2\job\pending";
            }
            else
            {
                m_cloudBackupPath = cloudBackupPath;
                m_path0 = m_cloudBackupPath + @"\dev\0\job\pending";
                m_path1 = m_cloudBackupPath + @"\dev\1\job\pending";
                m_path2 = m_cloudBackupPath + @"\dev\2\job\pending";
            }

            m_exePath = exePath;
            m_workingPath = workingPath;
            m_cloudBackupDevices = cloudBackupDevices;
            m_workspacePath = workspacePath;
            m_picturePath = picturePath;

            InitializeComponent();
            timer_background.Start();
            OnStart();
            fileSystemWatcher();

        }

        static void fileSystemWatcher()
        {
            if (m_cloudBackupPath == string.Empty)
            {
                return;
            }
            if (m_cloudBackupDevices == string.Empty)
            {
                return;
            }

            string[] devices = m_cloudBackupDevices.Split(";");
            if (devices.Length != 3)
            {
                return;
            }
            if (devices[0] != "None")
            {
                FileSystemWatcher watcher0 = new FileSystemWatcher(m_path0);

                watcher0.NotifyFilter = NotifyFilters.Attributes
                                     | NotifyFilters.CreationTime
                                     | NotifyFilters.DirectoryName
                                     | NotifyFilters.FileName
                                     | NotifyFilters.LastAccess
                                     | NotifyFilters.LastWrite
                                     | NotifyFilters.Security
                                     | NotifyFilters.Size;

                watcher0.Changed += OnChanged;
                watcher0.Created += OnCreated;
                watcher0.Deleted += OnDeleted;
                watcher0.Renamed += OnRenamed;
                watcher0.Error += OnError;

                watcher0.Filter = "*.dat";
                watcher0.IncludeSubdirectories = true;
                watcher0.EnableRaisingEvents = true;
            }

            if (devices[1] != "None")
            {

                FileSystemWatcher watcher1 = new FileSystemWatcher(m_path1);

                watcher1.NotifyFilter = NotifyFilters.Attributes
                                     | NotifyFilters.CreationTime
                                     | NotifyFilters.DirectoryName
                                     | NotifyFilters.FileName
                                     | NotifyFilters.LastAccess
                                     | NotifyFilters.LastWrite
                                     | NotifyFilters.Security
                                     | NotifyFilters.Size;

                watcher1.Changed += OnChanged;
                watcher1.Created += OnCreated;
                watcher1.Deleted += OnDeleted;
                watcher1.Renamed += OnRenamed;
                watcher1.Error += OnError;

                watcher1.Filter = "*.dat";
                watcher1.IncludeSubdirectories = true;
                watcher1.EnableRaisingEvents = true;
            }

            if (devices[2] != "None")
            {
                FileSystemWatcher watcher2 = new FileSystemWatcher(m_path2);

                watcher2.NotifyFilter = NotifyFilters.Attributes
                                     | NotifyFilters.CreationTime
                                     | NotifyFilters.DirectoryName
                                     | NotifyFilters.FileName
                                     | NotifyFilters.LastAccess
                                     | NotifyFilters.LastWrite
                                     | NotifyFilters.Security
                                     | NotifyFilters.Size;

                watcher2.Changed += OnChanged;
                watcher2.Created += OnCreated;
                watcher2.Deleted += OnDeleted;
                watcher2.Renamed += OnRenamed;
                watcher2.Error += OnError;

                watcher2.Filter = "*.dat";
                watcher2.IncludeSubdirectories = true;
                watcher2.EnableRaisingEvents = true;
            }

        }



        private static void OnChanged(object sender, FileSystemEventArgs e)
        {
            mainForm.OnStart();
            Console.WriteLine($"Changed: {e.FullPath}");
        }

        private static void OnCreated(object sender, FileSystemEventArgs e)
        {
            mainForm.OnStart();
            string value = $"Created: {e.FullPath}";
            Console.WriteLine(value);
        }

        private static void OnDeleted(object sender, FileSystemEventArgs e)
        {
            mainForm.OnStart();
            Debug.WriteLine($"Deleted: {e.FullPath}");
        }

        private static void OnRenamed(object sender, RenamedEventArgs e)
        {
            mainForm.OnStart();
            Console.WriteLine($"Renamed:");
            Console.WriteLine($"    Old: {e.OldFullPath}");
            Console.WriteLine($"    New: {e.FullPath}");
        }

        private static void OnError(object sender, ErrorEventArgs e)
        {
            PrintException(e.GetException());
        }
        private static void PrintException(Exception? ex)
        {
            if (ex != null)
            {
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine("Stacktrace:");
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine();
                PrintException(ex.InnerException);
            }
        }


        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutForm form = new AboutForm();
            form.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void propertiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            (new CloudBackupPropertiesForm(m_cloudBackupDevices)).ShowDialog();
        }

        private void statusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            (new CloudBackupStatusForm()).ShowDialog();
        }
        private void workspaceToolStripMenuItem_Click(object sender, EventArgs e)
        {


            if (m_workspacePath != null)
            {
                Trace.WriteLine(m_workspacePath);
                try
                {
                    Process.Start(@"explorer.exe", m_workspacePath);
                }
                catch (Win32Exception win32Exception)
                {
                    //The system cannot find the file specified...
                    Trace.WriteLine(win32Exception.Message);
                }

                //explorer /n /e,/root c:\Users\iferg\ImgArchive\Pictures\2004\2004-09-09 /select,DSC_0009.jpg
            }
        }
        private void pictureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (m_picturePath != null)
            {
                Trace.WriteLine(m_picturePath);
                try
                {
                    Process.Start(@"explorer.exe", m_picturePath);
                }
                catch (Win32Exception win32Exception)
                {
                    //The system cannot find the file specified...
                    Trace.WriteLine(win32Exception.Message);
                }

                //explorer /n /e,/root c:\Users\iferg\ImgArchive\Pictures\2004\2004-09-09 /select,DSC_0009.jpg
            }
        }


        // Called in app start to see if the iarbk app has work to do 
        void OnStart()
        {
            EndTask();
            Thread.Sleep(250);



            foreach (string file in Directory.EnumerateFiles(m_path0, "*.dat"))
            {
                //string contents = File.ReadAllText(file);
                m_workToBeDone = true;
            }
            foreach (string file in Directory.EnumerateFiles(m_path1, "*.dat"))
            {
                //string contents = File.ReadAllText(file);
                m_workToBeDone = true;
            }
            foreach (string file in Directory.EnumerateFiles(m_path2, "*.dat"))
            {
                //string contents = File.ReadAllText(file);
                m_workToBeDone = true;
            }

            if (m_workToBeDone)
            {

                StartBackup();
            }
        }

        void StartBackup()
        {
            if (m_running)
            {
                return;
            }
            m_running = true;
            string msg = "Cloud backup starting";
            notifyIcon.ShowBalloonTip(500, "ImgArchive Cloud backup", msg, ToolTipIcon.Info);
            cloudBackgroundWorker.RunWorkerAsync(50000);
        }

        void BackupStoped()
        {
            m_running = false;
            string msg = "Cloud backup completed";
            notifyIcon.ShowBalloonTip(500, "ImgArchive Cloud backup", msg, ToolTipIcon.Info);

            IntPtr ImgArchiveHicon = Resource.ImgArchive.GetHicon();
            notifyIcon.Icon = Icon.FromHandle(ImgArchiveHicon); //iatray.Properties.Resources.ImgArchive;

            //notifyIcon.Icon = new Icon("ImgArchive.ico"); // make sure last icon is this
            System.Diagnostics.Debug.WriteLine("My text");
        }

        /*
        public async Task<int> RunIARbk()
        {


            LaunchCommandLine launchCommandLine = LaunchCommandLine.Instance;
            launchCommandLine.SetExeName("iarbk.exe");
            launchCommandLine.ExePath = m_exePath;
            launchCommandLine.Path = m_workingPath;

            LaunchCommandLine.StatusChanged += OnStatusChanged;
            ProgressChanged += OnProgressChanged;


            TimeSpan elapsed;
            //await Task.Delay(2000);



            string address;
            string name;

            launchCommandLine.Arguments = " run"; //"log --scope=\"" + fileAddress + "\" --format-type=xml --quiet";
            Debug.WriteLine("Arguments:" + launchCommandLine.Arguments);
            await launchCommandLine.LaunchCommand();

            //LaunchCommandLine.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            m_output = launchCommandLine.Output;
            Debug.WriteLine("Output:" + m_output);

            ProgressChanged();


            return 42;
        }
        */
        public class CloudBackupOutputHandler : OutputHandler
        {
            public static string m_output;
            public static string m_Status;
            public static string m_Summary;

            public static bool m_running = false;

            public CloudBackupOutputHandler()
            {

            }

            public override void HandleOutput(string s)
            {
                if (s == null || s.Length == 0)
                {
                    return;
                }
                if (s.StartsWith("[") == false)
                {
                    return;
                }

                string msg = s.Substring(0, 13);
                m_output = s.Substring(13, s.Length - 13);
                Debug.WriteLine(s);
                if (msg.Equals("[   SUMMARY ]") == true)
                {

                    m_Summary = m_output;
                }
                if (msg.Equals("[    STATUS ]") == true)
                {
                    m_Status = m_output;
                }
                if (msg.Equals("[  WARNING  ]") == true)
                {

                    //m_folderImportForm.labelOutput.Text = s;
                }

            }
        }

        private void OnStatusChanged(LaunchCmdStdout.Status param)
        {
            //throw new NotImplementedException();
            //timerImportRun.Stop();
            //ListViewItem item = listViewImportFiles.Items[0];
            //item.ImageIndex = 0;
            CloudBackupOutputHandler.m_running = false;
            Debug.WriteLine("Status:" + param);
        }
        public async Task<int> RunIarbkStdout()
        {

            LaunchCmdStdout launchCommandLine = LaunchCmdStdout.Instance;
            launchCommandLine.SetExeName("iarbk.exe");
            launchCommandLine.ExePath = m_exePath;
            launchCommandLine.Path = m_workingPath;

            LaunchCmdStdout.StatusChanged += OnStatusChanged;
            ProgressChanged += OnProgressChanged;
            CloudBackupOutputHandler importOutputHandler = new CloudBackupOutputHandler();

            LaunchCmdStdout.setOutputHandler(importOutputHandler);

            TimeSpan elapsed;
            //await Task.Delay(2000);
            //string address;
            //string name;
            //string fileAddress = path;
            //string fileAddress = "D:\\Pictures";
            launchCommandLine.Arguments = " run"; //"log --scope=\"" + fileAddress + "\" --format-type=xml --quiet";
            Debug.WriteLine("Arguments:" + launchCommandLine.Arguments);
            CloudBackupOutputHandler.m_running = true;
            await launchCommandLine.LaunchCommand();
            CloudBackupOutputHandler.m_running = false;
            LaunchCmdStdout.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            ProgressChanged();


            return 42;
        }

        /*
        void OnStatusChanged(LaunchCommandLine.Status param)
        {
            switch (param)
            {
                case LaunchCommandLine.Status.Running:
                    break;
                case LaunchCommandLine.Status.Completed:
                    //if (StatusChanged != null)
                    //{
                    //    StatusChanged(Action.Complete);
                    //}

                    break;
                case LaunchCommandLine.Status.Error:
                    break;
            }
        }
        */
        void OnProgressChanged()
        {
            //ActionLabel.Text = progressBar.Value + "% complete";
            //timeRemainingLabel.Text = m_timeRemaining;
            //this.nameLabel.Text = m_currentFile;

        }

        private void backgroundWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            // Do not access the form's BackgroundWorker reference directly.
            // Instead, use the reference provided by the sender parameter.
            BackgroundWorker bw = sender as BackgroundWorker;

            // Extract the argument.
            int arg = (int)e.Argument;

            // Start the time-consuming operation.
            e.Result = TimeConsumingOperation(bw, arg);

            // If the operation was canceled by the user,
            // set the DoWorkEventArgs.Cancel property to true.
            if (bw.CancellationPending)
            {
                e.Cancel = true;
            }
        }

        private void backgroundWorker_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {

        }

        private void backgroundWorker_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            BackupStoped();
        }

        private int TimeConsumingOperation(
            BackgroundWorker bw,
            int sleepPeriod)
        {
            //RunIARbk();
            RunIarbkStdout();
            return 0;
        }

        private void timer_background_Tick(object sender, EventArgs e)
        {
            if (m_running == false)
            {
                return;
            }
            if (m_toggle == false)
            {
                m_toggle = true;
                IntPtr ImgArchiveHicon = Resource.ImgArchive.GetHicon();
                notifyIcon.Icon = Icon.FromHandle(ImgArchiveHicon); //iatray.Properties.Resources.ImgArchive;

            }
            else
            {
                m_toggle = false;
                IntPtr ImgArchiveGreenHicon = Resource.iagreen.GetHicon();
                notifyIcon.Icon = Icon.FromHandle(ImgArchiveGreenHicon);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        public void EndTask()
        {
            foreach (Process process in Process.GetProcessesByName("iavault"))
            {
                Debug.WriteLine(process.Id);
                process.Kill();
            }
        }

        
    }
}

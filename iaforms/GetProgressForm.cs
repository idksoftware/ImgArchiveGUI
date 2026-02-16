
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iabase;

namespace iaforms
{
    public partial class GetProgressForm : Form
    {
        public delegate void ProgressEventHandler();
        public static ProgressEventHandler ProgressChanged;
        String m_timeRemaining;
        string m_scope;
        private bool m_workspace;
        private bool m_pictures;

        string m_exePath;
        string m_workingPath;
        string m_currentFile;
        private int m_filesCount;
        public GetProgressForm(string scope, string exePath, string workingPath, bool workspace, bool pictures)
        {
            InitializeComponent();
            m_scope = scope;
            m_workspace = workspace;
            m_pictures = pictures;
            m_exePath = exePath;
            m_workingPath = workingPath;
            this.labelProcess.Text = "Check-out";
            this.Name = "Check-out Calculating...";

            progressBar.Maximum = 100;
            
            ActionLabel.Text = progressBar.Value + "% complete";
            timeRemainingLabel.Text = "Calculating...";
            timerStartProcess.Start();


        }
        
        public async Task<int> ProgressData()
        {

            //float step = 100 / m_filesCount;
            //float progress;

            LaunchCommandLine launchCommandLine = LaunchCommandLine.Instance;
            launchCommandLine.ExePath = m_exePath;
            launchCommandLine.Path = m_workingPath;
            
            LaunchCommandLine.StatusChanged += OnStatusChanged;
            ProgressChanged += OnProgressChanged;

            this.progressBar.Maximum = 100;
            TimeSpan elapsed;
            //await Task.Delay(2000);
            int idx = 0;
            int itemsToByProcessed = m_filesCount;
            ActionLabel.Text = progressBar.Value + "% complete";
            timeRemainingLabel.Text = "Calculating...";
            
            var timer = System.Diagnostics.Stopwatch.StartNew();
            timer.Restart();
            string address;
            string args = "get --scope=\"" + m_scope + "\" --user-space=workspace";
            //GetAddress(file, out address);


            //launchCommandLine.FilePath = fileAddress;
            launchCommandLine.Arguments = args;
            await launchCommandLine.LaunchCommand();

            LaunchCommandLine.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            labelComment.Text = launchCommandLine.ProcessReturnString;
                
            switch (exitCode)
            {
                case LaunchCommandLine.ExitCode.Success:
                        
                    labelResult.Text = "Success";
                    
                    break;
                case LaunchCommandLine.ExitCode.Warnings:
                        
                    labelResult.Text = "Warnings";
                    break;
                case LaunchCommandLine.ExitCode.Errors:
                        
                    labelResult.Text = "Errors";
                    break;
                case LaunchCommandLine.ExitCode.Fatal:
                        
                    labelResult.Text = "Fatal";
                    break;
                default:
                        
                    labelResult.Text = "Unknown";
                    break;
            }
               
                
            //progress = step * (idx + 1);
            //progressBar.Value = (int)progress;
            ActionLabel.Text = progressBar.Value + "% complete";
            idx++;
            timer.Stop();
            elapsed = timer.Elapsed;
            double TimeRemaining = elapsed.TotalSeconds * (itemsToByProcessed - idx+1);
            TimeSpan TimeSpanRemaining = TimeSpan.FromSeconds(TimeRemaining);
            String timeStr = TimeSpanRemaining.ToReadableString();
            m_timeRemaining = "About " + timeStr;
                
            ProgressChanged();

            
            timeRemainingLabel.Text = "Complete";
            progressBar.Value = 100;
            ActionLabel.Text = "Complete";
            return 42;
        }

        // Called on process state only.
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


        void OnProgressChanged()
        {
            ActionLabel.Text = progressBar.Value + "% complete";
            timeRemainingLabel.Text = m_timeRemaining;
            this.nameLabel.Text = m_currentFile;
            Refresh();
            System.Diagnostics.Debug.WriteLine(m_currentFile);
        }
        public static void GetAddress(string path, out string address)
        {
            string firstPart;
            string addressPart;
            addressPart = path.Substring(0, path.LastIndexOf('\\'));
            firstPart = addressPart.Substring(0, addressPart.LastIndexOf('\\'));

            address = addressPart.Substring(firstPart.Length + 1, 10);
        }
        public static void GetAddressFile(string path, out string address, out string file)
        {
            FileInfo fileinfo = new FileInfo(path);
            string dir = fileinfo.DirectoryName;
            address = dir.Substring(dir.Length - 10, 10);
            file = fileinfo.Name;
            //file = path.Substring(path.LastIndexOf('\\')+1, path.Length - path.LastIndexOf('\\')-1);   
        }

        private string ParseWarning(string output)
        {
            string[] lines = output.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                if (line == null || line.Length == 0)
                {
                    continue;
                }
                if (line.StartsWith("[") == false)
                {
                    continue;
                }

                string msg = line.Substring(0, 13);
                string warning = line.Substring(13, line.Length - 13);
                Debug.WriteLine(line);
                if (msg.Equals("[  WARNING  ]") == true)
                {
                    return warning;
                }
            }
            return "Unknown Warning";
        }

       
        
        private void OnLoad(object sender, EventArgs e)
        {
           
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            timerStartProcess.Stop();
            //await ProgressData(); 
        }
    }

    /*
    internal static class COTimeSpanExt
    {
        public static string ToReadableString(this TimeSpan span)
        {
            string formatted = string.Format("{0}{1}{2}{3}",
                span.Duration().Days > 0 ? string.Format("{0:0} day{1}, ", span.Days, span.Days == 1 ? string.Empty : "s") : string.Empty,
                span.Duration().Hours > 0 ? string.Format("{0:0} hour{1}, ", span.Hours, span.Hours == 1 ? string.Empty : "s") : string.Empty,
                span.Duration().Minutes > 0 ? string.Format("{0:0} minute{1}, ", span.Minutes, span.Minutes == 1 ? string.Empty : "s") : string.Empty,
                span.Duration().Seconds > 0 ? string.Format("{0:0} second{1}", span.Seconds, span.Seconds == 1 ? string.Empty : "s") : string.Empty);

            if (formatted.EndsWith(", ")) formatted = formatted.Substring(0, formatted.Length - 2);

            if (string.IsNullOrEmpty(formatted)) formatted = "0 seconds";

            return formatted;
        }
    }
    */
    
}

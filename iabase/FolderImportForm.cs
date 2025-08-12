using iaforms;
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
using System.Web;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace iabase
{
    public partial class FolderImportForm : Form
    {
        public delegate void ProgressEventHandler();
        public static ProgressEventHandler ProgressChanged;

        bool toggle = false;
        string m_exePath;
        string m_workingPath;
        string currentUserpath;
        private string userPath;
        string chkinFilePath;
        string importQueueFile;
        List<string> fileIist = new List<string>();
        int timeCount = 0;

        public FolderImportForm(string workingPath, string exePath)
        {
            m_exePath = exePath;
            m_workingPath = workingPath;

            InitializeComponent();
            imageListImportQueueList.Images.Add(Image.FromFile("notCheckout64.bmp"));
            imageListImportQueueList.Images.Add(Image.FromFile("checkout64.bmp"));
            update();

            ImportOutputHandler.m_folderImportForm = this;
        }

        private void update()
        {
            CreateLocalAppPath();
            importQueueFile = currentUserpath;
            importQueueFile += "\\ImportQueue.txt";
            ReadImportListFile(importQueueFile, fileIist);
            //addNoDups(file);
            save();
            AddImportItems(fileIist);
        }


        private void buttonBrowse_Click(object sender, EventArgs e)
        {

            DialogResult result = this.folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string foldername = this.folderBrowserDialog.SelectedPath;
                //foreach (string f in Directory.GetFiles(foldername))
                //    this.listBox1.Items.Add(f); 
                Debug.Print(
                    "folder name:{0, 15}",
                    foldername);
                this.importFolder.Text = foldername;
            }

        }

        private void buttonBulkMetadata_Click(object sender, EventArgs e)
        {

            BulkMetadataForm form = new BulkMetadataForm(m_workingPath, m_exePath);
            DialogResult res = form.ShowDialog();
            if (res == DialogResult.Cancel)
            {
                return;
            }

        }

        private void buttonQueue_Click(object sender, EventArgs e)
        {
            //ImportQueue.Instance.Add(this.importFolder.Text, this.checkBoxSubFolders.Checked);
            //(new ImportQueueForm(importFolder.Text, m_exePath, m_workingPath, "")).ShowDialog();
            addNoDups(importFolder.Text);
            save();
            fileIist.Clear();
            listViewImportFiles.Items.Clear();
            update();
        }

        public void AddImportItems(List<string> fileIist)
        {
            int count = 1;
            listViewImportFiles.SmallImageList = imageListImportQueueList;

            foreach (string item in fileIist)
            {
                ListViewItem lvi = new ListViewItem(Convert.ToString(count, 10));

                lvi.ImageIndex = 0;

                lvi.SubItems.Add(item);
                //lvi.SubItems.Add(item.Extension);
                //lvi.SubItems.Add(item.Length.ToString());
                //lvi.SubItems.Add(item.DirectoryName);
                listViewImportFiles.Items.Add(lvi);
                count++;
            }
        }
        public bool ReadImportListFile(string path, List<string> fileIist)
        {
            //string box_msg = path;
            //string box_title = "Image Archive";
            //MessageBox.Show(box_msg, box_title);
            if (File.Exists(path))
            {
                // Read all the content in one string 
                // and display the string 
                bool first = true;
                string[] lines = File.ReadAllLines(path);
                foreach (string ln in lines)
                {
                    if (ln.Length == 0)
                    {
                        continue;
                    }
                    if (first)
                    {
                        fileIist.Add(ln);
                        first = false;
                    }
                    addNoDups(ln);
                }

            }
            else
            {
                using (File.Create(path)) { }
            }

            return true;
        }

        private void addNoDups(string s)
        {
            // bit ineffient but small number of items
            if (s.Length == 0)
            {
                return;
            }
            foreach (string fln in fileIist)
            {
                if (fln.Equals(s) == true)
                {
                    return;
                }
            }
            fileIist.Add(s);
        }

        private void CreateLocalAppPath()
        {
            currentUserpath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            currentUserpath += "\\IDK-Software";
            if (!Directory.Exists(currentUserpath))
            {
                Directory.CreateDirectory(currentUserpath);
            }
            currentUserpath += "\\ImgArchive";
            if (!Directory.Exists(currentUserpath))
            {
                Directory.CreateDirectory(currentUserpath);
            }
            currentUserpath += "\\ImportQueue";
            if (!Directory.Exists(currentUserpath))
            {
                Directory.CreateDirectory(currentUserpath);
            }
        }

        private void save()
        {
            using (StreamWriter outputFile = new StreamWriter(importQueueFile))
            {
                foreach (string line in fileIist)
                    outputFile.WriteLine(line);
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            //timerImportRun.Interval = 1000;
            timerImportRun.Start();
            ListViewItem item = listViewImportFiles.Items[0];
            item.ImageIndex = 1;
            string path = item.SubItems[1].Text;
            //ListViewItem.ListViewSubItemCollection sup = item.SubItems;
            Debug.WriteLine("path: " + path);
            backgroundWorkerImport.RunWorkerAsync(path);
            labelOutput.Enabled = true;
            labelOutput.Visible = true;
            labelStage.Enabled = true;
            labelStage.Visible = true;
            labelFilesAndFolders.Enabled = true;
            labelFilesAndFolders.Visible = true;
            buttonWarnings.Visible = false;
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            DisplayImportComplete();
            EndTask();

        }



        private void backgroundWorkerImport_DoWork(object sender, DoWorkEventArgs e)
        {
            string arg = (string)e.Argument;
            RunIAVault(arg);
            ImportOutputHandler.m_running = false;
        }

        public class ImportOutputHandler : OutputHandler
        {
            public static string m_output;
            public static string m_stage;
            public static string m_job;
            public static int m_warnings;
            public static int m_errors;
            public static FolderImportForm m_folderImportForm;
            public static bool m_running = false;
            public static List<string> m_warningsList;
            public ImportOutputHandler()
            {
                m_warnings = 0;
                m_errors = 0;
                m_warningsList = new List<string>();
            }

            public override void HandleOutput(string s)
            {
                if (s == null || s.Length == 0)
                {
                    return;
                }

                string msg = s.Substring(0, 13);
                m_output = s.Substring(13, s.Length - 13);
                Debug.WriteLine(s);
                if (msg.Equals("[   SUMMARY ]") == true)
                {

                    string summary = m_output.Substring(0, 9);
                    //Debug.WriteLine(summary);
                    if (summary.Equals("\tStage 1:"))
                    {
                        m_stage = "Reading folders";
                        //Debug.WriteLine(summary);

                    }
                    if (summary.Equals("\tComplete"))
                    {
                        string jobs = m_output.Substring(0, 19);
                        if (jobs.Equals("\tCompleted Stage 1:"))
                        {
                            m_job = m_output.Substring(20, m_output.Length - 20);
                        }
                        //Debug.WriteLine(summary);

                    }
                    if (summary.Equals("\tImported"))
                    {
                        m_job = m_output.Substring(1, m_output.Length - 1);
                    }
                    if (summary.Equals("\tStage 2:"))
                    {
                        m_stage = "Processing Images";
                        //Debug.WriteLine(summary);

                    }
                    if (summary.Equals("\tStage 3:"))
                    {
                        m_stage = "Archiving images";
                        //Debug.WriteLine(summary);

                    }
                    if (summary.Equals("\tStage 4:"))
                    {
                        m_stage = "Validating images";
                        //Debug.WriteLine(summary);

                    }
                    if (summary.Equals("\tStage 5:"))
                    {
                        m_stage = "Processing Cloud Backup";
                        //Debug.WriteLine(summary);

                    }

                    //Debug.WriteLine(m_stage);
                }
                if (msg.Equals("[  WARNING  ]") == true)
                {
                    m_warnings++;
                    m_warningsList.Add(m_output);
                    //m_folderImportForm.labelOutput.Text = s;
                }
            }
        }


        public async Task<int> RunIAVault(string path)
        {


            LaunchCmdStdout launchCommandLine = LaunchCmdStdout.Instance;
            launchCommandLine.SetExeName("iavault.exe");
            launchCommandLine.ExePath = m_exePath;
            launchCommandLine.Path = m_workingPath;

            LaunchCmdStdout.StatusChanged += OnStatusChanged;
            ProgressChanged += OnProgressChanged;
            ImportOutputHandler importOutputHandler = new ImportOutputHandler();

            LaunchCmdStdout.setOutputHandler(importOutputHandler);

            TimeSpan elapsed;
            //await Task.Delay(2000);



            string address;
            string name;
            string fileAddress = path;
            //string fileAddress = "D:\\Pictures";
            launchCommandLine.Arguments = "import --source-path=\"" + fileAddress + "\""; //"log --scope=\"" + fileAddress + "\" --format-type=xml --quiet";
            Debug.WriteLine("Arguments:" + launchCommandLine.Arguments);
            ImportOutputHandler.m_running = true;
            await launchCommandLine.LaunchCommand();
            ImportOutputHandler.m_running = false;
            LaunchCmdStdout.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            ProgressChanged();


            return 42;
        }
        private void OnStatusChanged(LaunchCmdStdout.Status param)
        {
            //throw new NotImplementedException();
            //timerImportRun.Stop();
            //ListViewItem item = listViewImportFiles.Items[0];
            //item.ImageIndex = 0;
            ImportOutputHandler.m_running = false;
            Debug.WriteLine("Status:" + param);
        }

        private void DisplayImportComplete()
        {
            timerImportRun.Stop();
            ListViewItem item = listViewImportFiles.Items[0];
            item.ImageIndex = 0;
            labelStage.Text = "Complete";
            labelFilesAndFolders.Text = ImportOutputHandler.m_job;
            labelOutput.Text = "";
            
        }

        void OnProgressChanged()
        {
            //ActionLabel.Text = progressBar.Value + "% complete";
            //timeRemainingLabel.Text = m_timeRemaining;
            //this.nameLabel.Text = m_currentFile;

        }

        public void EndTask()
        {
            foreach (Process process in Process.GetProcessesByName("iavault"))
            {
                Debug.WriteLine(process.Id);
                process.Kill();
            }
            ImportOutputHandler.m_running = false;
        }
        private void timerImportRun_Tick(object sender, EventArgs e)
        {
            if (ImportOutputHandler.m_running == false)
            {
                DisplayImportComplete();
            }
            if (timeCount < 5)
            {
                timeCount++;
                return;
            }
            else
            {
                timeCount = 0;
                labelOutput.Text = ImportOutputHandler.m_output;
                labelStage.Text = ImportOutputHandler.m_stage;
                labelFilesAndFolders.Text = ImportOutputHandler.m_job;


                if (ImportOutputHandler.m_warnings > 0)
                {
                    buttonWarnings.Visible = true;
                    buttonWarnings.Text = "Warnings: " + Convert.ToString(ImportOutputHandler.m_warnings);
                }

                ListViewItem item = listViewImportFiles.Items[0];
                if (toggle)
                {
                    item.ImageIndex = 0;
                    toggle = false;
                }
                else
                {
                    item.ImageIndex = 1;
                    toggle = true;
                }
            }

        }

        private void timerImportRun1_Tick(object sender, EventArgs e)
        {

        }

        private void buttonWarnings_Click(object sender, EventArgs e)
        {
            (new WarningsForm(ImportOutputHandler.m_warningsList)).ShowDialog();
        }
    }
}

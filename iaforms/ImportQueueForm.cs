
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using iabase;

namespace iaforms
{


    public partial class ImportQueueForm : Form
    {
        public delegate void ProgressEventHandler();

        public static ProgressEventHandler ProgressChanged;

        bool toggle = false;
        string m_exePath;
        string m_workingPath;
        private string m_installPath;
        string currentUserpath;
        private string userPath;
        string chkinFilePath;
        string importQueueFile = null;
        QueueFileList fileList = null;
        int timeCount = 0;
        private DateTime m_updatedTime;
        private string m_optionString;

        public ImportQueueForm(string installPath, string exePath)
        {
            m_exePath = exePath;
            m_installPath = installPath;

            InitializeComponent();
            //imageListImportQueueList.Images.Add(Image.FromFile("notCheckout64.bmp"));
            //imageListImportQueueList.Images.Add(Image.FromFile("checkout64.bmp"));
            CreateLocalAppPath();
            importQueueFile = currentUserpath;
            importQueueFile += "\\ImportQueue.txt";
            m_updatedTime = DateTime.Now;
            fileList = new QueueFileList(importQueueFile);
            fileList.UpdateEvent += OnUpdateEvent;
            timerFileUpdate.Start();
            fileList.read();
            update();

            ImportOutputHandler.m_folderImportForm = this;
        }

        private void OnUpdateEvent(object sender, string e)
        {
            //progressBarDriveProgress.Value = e;
        }

        private void update()
        {
            fileList.sortList();
            fileList.save();
            AddImportItems(fileList);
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
                //this.importFolder.Text = foldername;
            }

        }

        private void buttonBulkMetadata_Click(object sender, EventArgs e)
        {

            BulkMetadataForm form = new BulkMetadataForm(m_exePath, m_workingPath);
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
            //addNoDups(importFolder.Text);
            fileList.save();
            fileList.Clear();
            listViewImportFiles.Items.Clear();
            update();
        }

        public void AddImportItems(List<QueueJob> fileIist)
        {
            int count = 1;
            listViewImportFiles.Items.Clear();
            listViewImportFiles.SmallImageList = imageListImportQueueList;

            foreach (QueueJob item in fileIist)
            {
                ListViewItem lvi = new ListViewItem(Convert.ToString(count, 10));
                if (item.Status == QueueStatus.Complete)
                {
                    lvi.ImageIndex = 1;
                }
                else
                {
                    lvi.ImageIndex = 0;
                }

                lvi.SubItems.Add(item.Path);
                lvi.SubItems.Add(item.Status.ToString());
                if ((item.Importproperties != null) && (item.Importproperties.Count > 0))
                {
                    lvi.SubItems.Add("Added");
                }

                //lvi.SubItems.Add(item.Length.ToString());
                //lvi.SubItems.Add(item.DirectoryName);
                listViewImportFiles.Items.Add(lvi);
                count++;
            }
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



        private void listViewImportFiles_Click(object sender, EventArgs e)
        {

            if (listViewImportFiles.SelectedIndices.Count != 1)
            {
                return;
            }

            int idx = listViewImportFiles.SelectedIndices[0];
            QueueStatus status = fileList.getStatus(idx);
            if (status == QueueStatus.Complete)
            {
                DialogResult result = MessageBox.Show("Prevously run path. Do you wish to re-run?", "ImaArchive",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
                if (result == DialogResult.Yes)
                {
                    fileList.setStatus(idx, QueueStatus.Current);
                }

                return;
            }

        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (ImportOutputHandler.m_running == true)
            {
                return;
            }

            if (fileList.setCurrentIndex() == false)
            {
                MessageBox.Show(
                    "No images to import, Use the add folders button to select folders with images you wish to import into the archive.",
                    "ImaArchive", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int size = listViewImportFiles.Items.Count;
            if (fileList.CurrentItemIndex >= size)
            {
                MessageBox.Show("No items to run", "ImaArchive", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            timerImportRun.Start();
            ListViewItem item = listViewImportFiles.Items[fileList.CurrentItemIndex];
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
            fileList.save();
            ImportOutputHandler.m_running = false;
        }

        public class ImportOutputHandler : OutputHandler
        {
            public static string m_output;
            public static string m_stage;
            public static string m_job;
            public static int m_warnings;
            public static int m_errors;
            public static ImportQueueForm m_folderImportForm;
            public static bool m_running = false;
            public static List<string> m_warningsList;
            public static List<string> m_errorsList;

            public ImportOutputHandler()
            {
                m_warnings = 0;
                m_errors = 0;
                m_warningsList = new List<string>();
                m_errorsList = new List<string>();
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

                if (msg.Equals("[   ERROR  ]") == true)
                {
                    m_errors++;
                    m_errorsList.Add(m_output);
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
            launchCommandLine.Arguments =
                "import --source-path=\"" + fileAddress +
                "\""; //"log --scope=\"" + fileAddress + "\" --format-type=xml --quiet";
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
            ListViewItem item = listViewImportFiles.Items[fileList.CurrentItemIndex];
            item.ImageIndex = 1;
            labelStage.Text = "Complete";
            labelFilesAndFolders.Text = ImportOutputHandler.m_job;
            labelOutput.Text = "";
            item.SubItems[2].Text = "Complete";
            fileList.setCurrentItemIndexStatus(QueueStatus.Complete);

        }



        private bool setNextCurrent()
        {
            if (fileList.setNextCurrent() == false)
            {
                //MessageBox.Show("No items to run", "ImaArchive", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            Debug.WriteLine("currentItemIndex: " + fileList.CurrentItemIndex);
            ListViewItem item = listViewImportFiles.Items[fileList.CurrentItemIndex];
            item.SubItems[2].Text = "Current";
            return true;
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
                setNextCurrent();
                return;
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

                ListViewItem item = listViewImportFiles.Items[fileList.CurrentItemIndex];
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

        private void buttonErrors_Click(object sender, EventArgs e)
        {
            (new ErrorsForm(ImportOutputHandler.m_errorsList)).ShowDialog();
        }

        private void buttonAddfolders_Click(object sender, EventArgs e)
        {
            using (var form = new FolderImportForm())
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string folderString = form.ImportFolder; //values preserved after close
                    fileList.addNoDups(folderString);
                    fileList.save();
                    
                    listViewImportFiles.Items.Clear();
                    update();
                }
            }
        }



        private void contextMenuStripImportQueue_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            ToolStripItem item = e.ClickedItem;
            string name = item.Name;
            if (name == "toolStripMenuItemDelete")
            {
                //System.Windows.Forms.ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;
                if (listViewImportFiles.SelectedIndices.Count > 0)
                {
                    //var confirmation = MessageBox.Show("Voulez vous vraiment supprimer les stagiaires séléctionnés?", "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    //if (confirmation == DialogResult.Yes)
                    //{
                    for (int i = listViewImportFiles.SelectedIndices.Count - 1; i >= 0; i--)
                    {

                        listViewImportFiles.Items.RemoveAt(listViewImportFiles.SelectedIndices[i]);
                    }

                    //}
                    using (StreamWriter outputFile = new StreamWriter(importQueueFile))
                    {
                        foreach (ListViewItem it in listViewImportFiles.Items)
                        {
                            string path = it.SubItems[1].Text;
                            outputFile.WriteLine(path);
                        }

                    }

                    fileList.Clear();
                    listViewImportFiles.Items.Clear();
                    update();
                }
            }
        }

        private void labelOutput_Click(object sender, EventArgs e)
        {

        }

        private void buttonJounal_Click(object sender, EventArgs e)
        {
            JournalListForm form = new JournalListForm();
            form.ShowDialog();
        }

        private void buttonAttachedDrives_Click(object sender, EventArgs e)
        {
            (new AttachedDrivesForm(m_installPath)).Show();
        }



        private void timerFileUpdate_Tick(object sender, EventArgs e)
        {
            if (importQueueFile == null)
            {
                return;
            }

            FileInfo fi = new FileInfo(importQueueFile);

            if (!fi.Exists)
            {
                return;
            }

            // Get file size
            long size = fi.Length;
            //Debug.WriteLine("File Size in Bytes: {0}", size);
            // File ReadOnly ?

            DateTime creationTime = fi.CreationTime;
            //Debug.WriteLine("Creation time: {0}", creationTime);
            DateTime accessTime = fi.LastAccessTime;
            //Debug.WriteLine("Last access time: {0}", accessTime);
            DateTime updatedTime = fi.LastWriteTime;
            //Debug.WriteLine("Last write time: {0}", updatedTime);
            if (m_updatedTime < fi.LastWriteTime)
            {
                //listViewImportFiles.Items.Clear();
                //update();
                FileInfo nfi = new FileInfo(importQueueFile);
                m_updatedTime = nfi.LastWriteTime;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonMetadata_Click(object sender, EventArgs e)
        {
            AddImportProperties();
        }

        private void toolStripMenuItemProperties_Click(object sender, EventArgs e)
        {
            AddImportProperties();
        }

        private void AddImportProperties()
        {
            string optionString = "";
            if (listViewImportFiles.SelectedIndices.Count > 0)
            {
                foreach (ListViewItem it in listViewImportFiles.SelectedItems)
                {
                    string path = it.SubItems[1].Text;
                    Debug.Print(path);
                    QueueJob qj = fileList.Find(path);
                    if (qj != null)
                    {
                        ImportProperties ip = qj.Importproperties;
                        if (ip != null)
                        {
                            optionString = ip.ToString();
                        }

                        ImportMetadataForm form = new ImportMetadataForm(path, m_exePath, m_installPath, optionString);
                        DialogResult res = form.ShowDialog();
                        if (res == DialogResult.OK)
                        {
                            m_optionString = form.OptionString;
                            fileList.updateProperties(path, m_optionString);
                            fileList.save();
                            fileList.Clear();
                            listViewImportFiles.Items.Clear();
                            update();

                        }
                    }
                }
            }
        }
    }
}

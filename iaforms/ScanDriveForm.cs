using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace iaforms
{
    public partial class ScanDriveForm : Form
    {
        private DriveInfo m_driveInfo = null;
        private string m_installPath;
        private static double progress = 0;
        private List<Folder> folders = null;

        public ScanDriveForm(DriveInfo driveInfo, string installPath)
        {
            InitializeComponent();
            Init(driveInfo, installPath, driveInfo.Name);
        }

        
        public ScanDriveForm(string scanPath, string installPath)
        {
            InitializeComponent();

            string[] pathParts = scanPath.Split(Path.DirectorySeparatorChar);

            Init(new DriveInfo(pathParts[0]), installPath, scanPath);
            

        }

        private void Init(DriveInfo driveInfo, string installPath, string filePath)
        {

            m_driveInfo = driveInfo;
            m_installPath = installPath;


            Titlelabel.Text = "Scan Drive - " + driveInfo.Name;// 
            labelVolume.Text = driveInfo.VolumeLabel;

            textBoxFolderPath.Text = filePath;

        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            folderBrowserDialog.InitialDirectory = textBoxFolderPath.Text;
            //folderBrowserDialog.RootFolder
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                /*
                if (pathLocation != null)
                {
                    folderBrowserDialog.SelectedPath = pathLocation;
                }
                string temp = textBoxMasterBackup2.Text;
                textBoxMasterBackup2.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxMasterBackup2.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
                */
            }
        }

        private void DoScanDrive()
        {
            ImagePathList ipl = new ImagePathList(m_driveInfo.Name, m_installPath);
            progress = 0;
            long usedSpace = m_driveInfo.TotalSize - m_driveInfo.AvailableFreeSpace;
            ipl.UsedSize = usedSpace;
            ipl.percentDone += OnPercentDone;
            ipl.errorFolder += OnEror;
            ipl.newFolder += OnNewFolder;
            ipl.Process();
            folders = ipl.AllFolders;
        }

        private void buttonFindImages_Click(object sender, EventArgs e)
        {

            if (m_driveInfo == null)
            {
                return;
            }

            backgroundWorkerScanDrive.RunWorkerAsync();
        }

        private void OnPercentDone(object sender, double e)
        {
            progress = e;
            backgroundWorkerScanDrive.ReportProgress(1);
        }

        private void OnEror(object sender, string e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                // close the form on the forms thread
                
                labelError.Text = e;
            });

            
        }

        
        private void OnNewFolder(object sender, string e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                // close the form on the forms thread

                labelFolder.Text = e;
            });


        }

        private void backgroundWorkerScanDrive_DoWork(object sender, DoWorkEventArgs e)
        {
            DoScanDrive();
        }

        private void backgroundWorkerScanDrive_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBarScanImages.Value = (int)progress;
        }

        private void backgroundWorkerScanDrive_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBarScanImages.Value = 100;
            (new DriveImagesForm(m_driveInfo, m_installPath, folders)).Show();
           
        }
    }
}

using iabase;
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
using System.Xml.Linq;
using static iaforms.AttachedDrivesForm;

namespace iaforms
{

    public partial class AttachedDrivesForm : Form
    {
        private string m_installPath;
        private DriveInfo[] m_allDrives = null;
        private List<DriveInfoCache> m_DriveInfoCache = null;
        private static DriveInfoCache m_currentDrive = null;
        private static string m_status;
        private static int m_count = 0;
        private static int m_oldcount = 0;
        QueueFileList fileList = null;
        public AttachedDrivesForm(string installPath)
        {
            InitializeComponent();
            m_installPath = installPath;
            //AddDriveItems();
        }

        private void AttachedDrivesForm_Load(object sender, EventArgs e)
        {
            backgroundWorkerAddDrives.ProgressChanged += backgroundWorkerAddDrives_ProgressChanged;
            backgroundWorkerAddDrives.WorkerReportsProgress = true;
            backgroundWorkerAddDrives.RunWorkerAsync();
        }

        public class DriveInfoCache
        {
            private string m_name;
            private string m_driveType;
            private long m_totalSize;
            private long m_availableFreeSpace;

            internal DriveInfoCache(string name, string driveType, long totalSize, long availableFreeSpace)
            {
                m_name = name;
                m_driveType = driveType;
                m_totalSize = totalSize;
                m_availableFreeSpace = availableFreeSpace;
            }

            public string Name
            {
                get => m_name;
            }

            public string DriveType
            {
                get => m_driveType;
            }

            public long TotalSize
            {
                get => m_totalSize;
            }
            public long AvailableFreeSpace
            {
                get => m_availableFreeSpace;
            }
        }

        private void createDriveInfoCache()
        {
            m_allDrives = DriveInfo.GetDrives();
            m_DriveInfoCache = new List<DriveInfoCache>();
            m_count = 0;
            float count = 0;
            float numberOfDrives = m_allDrives.Length;



            foreach (DriveInfo d in m_allDrives)
            {

                Debug.Print("Drive {0}", d.Name);
                Debug.Print("  File type: {0}", d.DriveType);
                DriveInfoCache dic = null;
                if (d.IsReady == true)
                {
                    dic = new DriveInfoCache(d.Name, d.DriveType.ToString(), d.TotalSize, d.AvailableFreeSpace);
                    m_status = d.Name + " " + d.DriveType.ToString() + " " + GetBytesReadable(d.TotalSize) + " " +
                               GetBytesReadable(d.AvailableFreeSpace);
                    m_count++;
                    count++;

                }
                else
                {
                    dic = new DriveInfoCache(d.Name, d.DriveType.ToString(), -1, -1);
                    m_status = d.Name + " " + d.DriveType.ToString() + " Not Ready";
                    m_count++;
                    count++;
                }

                m_currentDrive = dic;
                float proress = (count / numberOfDrives) * 100;
                backgroundWorkerAddDrives.ReportProgress((int)proress);
                m_DriveInfoCache.Add(dic);
            }
        }

        public void AddDriveItems(int start, int end)
        {
            //m_allDrives = DriveInfo.GetDrives();

            for (int idx = start; idx < end; idx++)
            {
                DriveInfoCache d = m_DriveInfoCache[idx];
                Debug.Print("Drive {0}", d.Name);
                Debug.Print("  File type: {0}", d.DriveType);
                ListViewItem lvi = new ListViewItem(d.Name);

                lvi.ImageIndex = 0;
                lvi.SubItems.Add(d.DriveType.ToString());
                if (d.TotalSize >= 0)
                {
                    lvi.SubItems.Add(GetBytesReadable(d.TotalSize));
                    lvi.SubItems.Add(GetBytesReadable(d.AvailableFreeSpace));
                }
                else
                {
                    lvi.SubItems.Add("Not Ready");
                }
                //lvi.SubItems.Add(item.Length.ToString());
                //lvi.SubItems.Add(item.DirectoryName);

                listViewImportFiles.Items.Add(lvi);
            }
        }
        public void AddDriveItems()
        {
            //m_allDrives = DriveInfo.GetDrives();

            foreach (DriveInfoCache d in m_DriveInfoCache)
            {

                Debug.Print("Drive {0}", d.Name);
                Debug.Print("  File type: {0}", d.DriveType);
                ListViewItem lvi = new ListViewItem(d.Name);

                lvi.ImageIndex = 0;
                lvi.SubItems.Add(d.DriveType.ToString());
                if (d.TotalSize >= 0)
                {
                    lvi.SubItems.Add(GetBytesReadable(d.TotalSize));
                    lvi.SubItems.Add(GetBytesReadable(d.AvailableFreeSpace));
                }
                else
                {
                    lvi.SubItems.Add("Not Ready");
                }
                //lvi.SubItems.Add(item.Length.ToString());
                //lvi.SubItems.Add(item.DirectoryName);

                listViewImportFiles.Items.Add(lvi);
            }
        }

        public void AddDriveItem(DriveInfoCache d)
        {
            //m_allDrives = DriveInfo.GetDrives();



            //Debug.Print("Drive {0}", d.Name);
            //Debug.Print("  File type: {0}", d.DriveType);
            ListViewItem lvi = new ListViewItem(d.Name);

            lvi.ImageIndex = 0;
            lvi.SubItems.Add(d.DriveType.ToString());
            if (d.TotalSize >= 0)
            {
                lvi.SubItems.Add(GetBytesReadable(d.TotalSize));
                lvi.SubItems.Add(GetBytesReadable(d.AvailableFreeSpace));
            }
            else
            {
                lvi.SubItems.Add("Not Ready");
            }
            //lvi.SubItems.Add(item.Length.ToString());
            //lvi.SubItems.Add(item.DirectoryName);

            listViewImportFiles.Items.Add(lvi);

        }

        public string GetBytesReadable(long i)
        {
            // Get absolute value
            long absolute_i = (i < 0 ? -i : i);
            // Determine the suffix and readable value
            string suffix;
            double readable;
            if (absolute_i >= 0x1000000000000000) // Exabyte
            {
                suffix = "EB";
                readable = (i >> 50);
            }
            else if (absolute_i >= 0x4000000000000) // Petabyte
            {
                suffix = "PB";
                readable = (i >> 40);
            }
            else if (absolute_i >= 0x10000000000) // Terabyte
            {
                suffix = "TB";
                readable = (i >> 30);
            }
            else if (absolute_i >= 0x40000000) // Gigabyte
            {
                suffix = "GB";
                readable = (i >> 20);
            }
            else if (absolute_i >= 0x100000) // Megabyte
            {
                suffix = "MB";
                readable = (i >> 10);
            }
            else if (absolute_i >= 0x400) // Kilobyte
            {
                suffix = "KB";
                readable = i;
            }
            else
            {
                return i.ToString("0 B"); // Byte
            }
            // Divide by 1024 to get fractional value
            readable = (readable / 1024);
            // Return formatted number with suffix
            return readable.ToString("0.### ") + suffix;
        }

        private void buttonProperties_Click(object sender, EventArgs e)
        {
            ButtonProperties();

        }

        private void ButtonProperties()
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string address;
                string file = item.SubItems[0].Text;
                //string path = item.SubItems[4].Text;
                DriveInfo driveInfo = m_allDrives[item.Index];
                (new DrivePropertiesForm(driveInfo, m_installPath)).Show();
                //GetAddress(path, out address);
                //(new LogForm(address, file, exePath, workPath)).Show();
                //frm.S

            }

        }


        private void listViewImportFiles_Click(object sender, EventArgs e)
        {

        }

        private void listViewImportFiles_DoubleClick(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;
            Trace.WriteLine("buttonMasterBackup2_Click");
            foreach (ListViewItem item in selectedList)
            {
                DriveInfo driveInfo = m_allDrives[item.Index];

                //folderBrowserDialog.RootFolder = Environment.SpecialFolder.Personal;
                string driveName = driveInfo.ToString();
                folderBrowserDialog.InitialDirectory = driveName;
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
        }

        private void toolStripMenuItemExplorer_Click(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;
            foreach (ListViewItem item in selectedList)
            {
                DriveInfo driveInfo = m_allDrives[item.Index];

                //folderBrowserDialog.RootFolder = Environment.SpecialFolder.Personal;
                string driveName = driveInfo.ToString();
                try
                {
                    Process.Start(@"explorer.exe", driveName);
                }
                catch (Win32Exception win32Exception)
                {
                    //The system cannot find the file specified...
                    Trace.WriteLine(win32Exception.Message);
                }
            }
        }

        private void toolStripMenuItemFolder_Click(object sender, EventArgs e)
        {
            using (var form = new FolderImportForm())
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string folderString = form.ImportFolder;            //values preserved after close
                    fileList.addNoDups(folderString);
                    fileList.save();
                    fileList.Clear();
                    listViewImportFiles.Items.Clear();
                    // update(); update import queue form
                }
            }
        }

        private void toolStripMenuItemProperties_Click(object sender, EventArgs e)
        {
            ButtonProperties();
        }

        private void backgroundWorkerAddDrives_DoWork(object sender, DoWorkEventArgs e)
        {
            createDriveInfoCache();
        }

        private void backgroundWorkerAddDrives_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressBarDriveProgress.Value = 100;
            listViewImportFiles.Items.Clear();
            AddDriveItems();
        }

        private void backgroundWorkerAddDrives_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            labelStatus.Text = m_status;
            progressBarDriveProgress.Value = e.ProgressPercentage;

            if (m_count > m_oldcount)
            {
                AddDriveItems(m_oldcount, m_count);
                Debug.Print("  Old Count: {0}", m_oldcount);
                Debug.Print("  Count: {0}", m_count);
                //AddDriveItem(m_currentDrive);
                m_oldcount = m_count;
            }
        }

        private void buttonScanDrfve_Click(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string address;
                string file = item.SubItems[0].Text;
                //string path = item.SubItems[4].Text;
                DriveInfo driveInfo = m_allDrives[item.Index];
                (new ScanDriveForm(driveInfo, m_installPath)).Show();
                //GetAddress(path, out address);
                //(new LogForm(address, file, exePath, workPath)).Show();
                //frm.S

            }

            
        }
    }
}


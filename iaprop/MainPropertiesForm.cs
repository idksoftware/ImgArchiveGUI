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
using System.Windows.Forms;

namespace iaprop
{
    public partial class MainPropertiesForm : Form
    {
        bool m_allowImagesSelection = false;
        string exePath;
        string workPath;
        private string userPath;
        String chkinFilePath;
        IDictionary<string, DateTime> chkinTimes = new Dictionary<string, DateTime>();
        public MainPropertiesForm(string file, string e, string w, string u)
        {
            exePath = e;
            workPath = w;
            userPath = u; 
            InitializeComponent();
            if (file == null || file.Length == 0)
            {
                m_allowImagesSelection = true;
                buttonSelectImages.Visible = true;
            }
            List<FileInfo> fileIist = new List<FileInfo>();
            //string box_msg = file;
            //string box_title = "Image Archive";
            //MessageBox.Show(box_msg, box_title);
            ReadImportListFile(file, fileIist);
            AddImportItems(fileIist);
        }

        public void AddImportItems(List<FileInfo> fileIist)
        {

            foreach (FileInfo item in fileIist)
            {
                ListViewItem lvi = new ListViewItem(item.Name);
                DateTime lastmodified = item.LastWriteTime;
                string dateString = lastmodified.ToString("HH:mm MM/dd/yyyy");
                lvi.ImageIndex = 0;
                DateTime dt;
                if (chkinTimes.TryGetValue(item.Name, out dt))
                {
                    if (DateTime.Compare(lastmodified, dt) > 0)
                    {
                        lvi.ImageIndex = 2;
                    }
                    else
                    {
                        lvi.ImageIndex = 1;
                    }
                }
                lvi.SubItems.Add(dateString);
                lvi.SubItems.Add(item.Extension);
                lvi.SubItems.Add(item.Length.ToString());
                lvi.SubItems.Add(item.DirectoryName);
                listViewImportFiles.Items.Add(lvi);
            }
        }
        public bool ReadImportListFile(string path, List<FileInfo> fileIist)
        {
            //string box_msg = path;
            //string box_title = "Image Archive";
            //MessageBox.Show(box_msg, box_title);
            bool first = true;
            if (File.Exists(path))
            {
                // Read all the content in one string 
                // and display the string 
                string[] lines = File.ReadAllLines(path);
                foreach (string ln in lines)
                {
                    if (File.Exists(ln))
                    {
                        var fileItem = new FileInfo(ln);
                        if (first)
                        {
                            chkinFilePath = fileItem.DirectoryName;
                            chkinFilePath += "\\.imga\\chkout.dat";
                            ReadChkinFile(chkinFilePath);
                            first = false;
                        }
                        fileIist.Add(fileItem);
                    }

                }

            }
            return true;
        }

        public bool ReadChkinFile(string path)
        {
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string ln in lines)
                {
                    int pos = ln.IndexOf(':');
                    if (pos == -1)
                    {
                        continue;
                    }
                    String filename = ln.Substring(0, pos);
                    String timeStr = ln.Substring(pos + 1, ln.Length - (pos + 1));
                    int t = Int32.Parse(timeStr);
                    System.DateTime dt = new System.DateTime(1970, 1, 1).AddSeconds(t);
                    chkinTimes.Add(filename, dt);
                }
            }
            return true;
        }
        private void buttonProperties_Click(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string file = item.SubItems[0].Text;
                string path = item.SubItems[4].Text;
                //string fullPath = path + "\\.imga\\metadata\\" + file + ".xml";
                string year = path.Substring(0, 4);
                string fullPath = userPath;
                fullPath += "\\Workspace\\";
                fullPath += year;
                fullPath += "\\";
                fullPath += path + "\\" + file;
               
                (new PropertiesForm(exePath, workPath, fullPath)).Show();
                //frm.Show();
            }
        }

        private void buttonImport_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public static void GetAddress(string path, out string address)
        {
            string firstPart;
            string addressPart;
            addressPart = path.Substring(0, path.LastIndexOf('\\'));
            firstPart = addressPart.Substring(0, addressPart.LastIndexOf('\\'));

            address = path.Substring(addressPart.Length + 1, 10);
        }
        private void buttonLog_Click(object sender, EventArgs e)
        {
            //XMLLogReader xmlLogReader = new XMLLogReader("C:\\temp\\imga\\test.xml");

            //xmlLogReader.Process();

            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string address;
                string file = item.SubItems[0].Text;
                string path = item.SubItems[4].Text;

                GetAddress(path, out address);
                (new LogForm(address, file, exePath, workPath, userPath)).Show();
                //frm.S

            }
        }

        private void buttonSelectImages_Click(object sender, EventArgs e)
        {
            if (openPropertiesFileDialog.ShowDialog() == DialogResult.OK)
            {
                //Get the path of specified file

                string[] selectedFiles = openPropertiesFileDialog.FileNames;

                Debug.WriteLine("Selected Files:");
                foreach (string file in selectedFiles)
                {
                    Debug.WriteLine(file);
                    FileInfo item = new FileInfo(file);
                    ListViewItem lvi = new ListViewItem(item.Name);
                    DateTime lastmodified = item.LastWriteTime;
                    string dateString = lastmodified.ToString("HH:mm MM/dd/yyyy");
                    lvi.ImageIndex = 0;
                    DateTime dt;
                    if (chkinTimes.TryGetValue(item.Name, out dt))
                    {
                        if (DateTime.Compare(lastmodified, dt) > 0)
                        {
                            lvi.ImageIndex = 2;
                        }
                        else
                        {
                            lvi.ImageIndex = 1;
                        }
                    }
                    lvi.SubItems.Add(dateString);
                    lvi.SubItems.Add(item.Extension);
                    lvi.SubItems.Add(item.Length.ToString());
                    DirectoryInfo dir = new DirectoryInfo(item.DirectoryName);
                    lvi.SubItems.Add(dir.Name);
                    listViewImportFiles.Items.Add(lvi);
                }

            }
        }
    }
}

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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace iaprop
{
    public partial class MainPropertiesForm : Form
    {
        bool m_allowImagesSelection = false;
        string exePath;
        string workPath;
        private string userPath;
        private string workspacePath;
        private string picturePath;
        String chkinFilePath;
        IDictionary<string, DateTime> chkinTimes = new Dictionary<string, DateTime>();
        public MainPropertiesForm(string file, string e, string w, string u, string ws, string ps)
        {

            exePath = e;
            workPath = w;
            workspacePath = ws;
            picturePath = ps;
            userPath = u;

            InitializeComponent();
            if (file == null || file.Length == 0)
            {
                m_allowImagesSelection = true;
                buttonWorkspace.Visible = true;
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
                addItem(item);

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
            selectProperties();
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

                string file = item.SubItems[0].Text;
                string address = item.SubItems[5].Text;

                //GetAddress(path, out address);
                (new LogForm(address, file, exePath, workPath, userPath)).Show();
                //frm.S

            }
        }

        private void buttonPictureImages_Click(object sender, EventArgs e)
        {
            openPropertiesFileDialog.InitialDirectory = picturePath;
            SelectImages_Click();
        }

        private void buttonWorkspaceImages_Click(object sender, EventArgs e)
        {
            openPropertiesFileDialog.InitialDirectory = workspacePath;
            SelectImages_Click();
        }

        private int GetCheckedImageIndex(CheckedType checkedType)
        {
            switch (checkedType)
            {
                // Checked out color must repond to the colour in the shell extention i.e. green is checked out.
                case CheckedType.checkedIn:
                    return 1;
                case CheckedType.checkedOut:
                    return 0;
                case CheckedType.EditedChkOut:
                    return 2;
                case CheckedType.EditedChkIn:
                    return 2;
            }
            return 0;
        }

        private string GetCheckedImageStatus(CheckedType checkedType)
        {
            switch (checkedType)
            {
                // Checked out color must repond to the colour in the shell extention i.e. green is checked out.
                case CheckedType.checkedIn:
                    return "Checked-In";
                case CheckedType.checkedOut:
                    return "Checked-Out";
                case CheckedType.EditedChkOut:
                    return "Edited Chk-Out";
                case CheckedType.EditedChkIn:
                    return "Edited Chk-In";
            }
            return "Unknown";
        }

        private void SelectImages_Click()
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
                    addItem(item);

                }

            }
        }

        private void addItem(FileInfo item)
        {
            ListViewItem lvi = new ListViewItem(item.Name);
            DateTime lastmodified = item.LastWriteTime;
            string dateString = lastmodified.ToString("HH:mm MM/dd/yyyy");
            DirectoryInfo dir = new DirectoryInfo(item.DirectoryName);
            CheckStatusObject.read(dir.Name, workspacePath);


            lvi.ImageIndex = GetCheckedImageIndex(CheckStatusObject.findIsCheckout(dir.Name, item.Name));
            lvi.SubItems.Add(GetCheckedImageStatus(CheckStatusObject.findIsCheckout(dir.Name, item.Name)));
            lvi.SubItems.Add(dateString);
            lvi.SubItems.Add(item.Extension);
            lvi.SubItems.Add(item.Length.ToString());
            lvi.SubItems.Add(dir.Name);
            lvi.SubItems.Add(item.FullName);
            listViewImportFiles.Items.Add(lvi);
        }

        private void toolStripMenuItemProp_Click(object sender, EventArgs e)
        {
            selectProperties();
        }

        private async void toolStripMenuItemCheckin_Click(object sender, EventArgs e)
        {
            List<string> files = new List<string>();
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string fullpath;
                if (item.SubItems.Count == 7)
                {
                    string file = item.SubItems[0].Text;
                    string path = item.SubItems[5].Text;
                    fullpath = item.SubItems[6].Text;
                }
                else
                {
                    return;
                }
                files.Add(fullpath);
                //frm.Show();
            }

            //(new CheckoutProgressForm(files, exePath, workPath)).Show();
            var progressForm = new CheckinProgressForm(files, exePath, workPath);

#pragma warning disable WFO5002 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            var progressFormTask = progressForm.ShowDialogAsync();
#pragma warning restore WFO5002 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

            var data = await progressForm.ProgressData();

            await progressFormTask;
        }

        private async void toolStripMenuItemCheckout_Click(object sender, EventArgs e)
        {
            List<string> files = new List<string>();
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string fullpath;
                if (item.SubItems.Count == 7)
                {
                    string file = item.SubItems[0].Text;
                    string path = item.SubItems[5].Text;
                    fullpath = item.SubItems[6].Text;
                }
                else
                {
                    return;
                }
                files.Add(fullpath);
                //frm.Show();
            }

            //(new CheckoutProgressForm(files, exePath, workPath)).Show();
            var progressForm = new CheckoutProgressForm(files, exePath, workPath);

#pragma warning disable WFO5002 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            var progressFormTask = progressForm.ShowDialogAsync();
#pragma warning restore WFO5002 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

            var data = await progressForm.ProgressData();

            await progressFormTask;
        }

        private void selectProperties()
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;

            foreach (ListViewItem item in selectedList)
            {
                string fullpath;
                if (item.SubItems.Count == 7)
                {
                    string file = item.SubItems[0].Text;
                    string path = item.SubItems[5].Text;
                    fullpath = item.SubItems[6].Text;
                }
                else
                {
                    return;
                }
                (new PropertiesForm(exePath, workPath, fullpath, workspacePath, userPath)).Show();
                //frm.Show();
            }
        }

    }
    internal static class DialogExt
    {
        public static async Task<DialogResult> ShowDialogAsync(this CheckoutProgressForm @this)
        {
            await Task.Yield();
            if (@this.IsDisposed)
                return DialogResult.OK;
            return @this.ShowDialog();
        }

        public static async Task<DialogResult> ShowDialogAsync(this CheckinProgressForm @this)
        {
            await Task.Yield();
            if (@this.IsDisposed)
                return DialogResult.OK;
            return @this.ShowDialog();
        }
    }
}

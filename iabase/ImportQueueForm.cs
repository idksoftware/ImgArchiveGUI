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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace iabase
{
    public partial class ImportQueueForm : Form
    {
        string currentUserpath;
        string exePath;
        string workPath;
        private string userPath;
        string chkinFilePath;
        string importQueueFile;
        List<string> fileIist = new List<string>();
        public ImportQueueForm(string file, string e, string w, string u)
        {
            exePath = e;
            workPath = w;
            userPath = u;
            InitializeComponent();

            //Path = Environment.GetFolderPath(specialFolder)


            //string box_msg = file;
            //string box_title = "Image Archive";
            //MessageBox.Show(box_msg, box_title);
            CreateLocalAppPath();
            importQueueFile = currentUserpath;
            importQueueFile += "\\ImportQueue.txt";
            ReadImportListFile(importQueueFile, fileIist);
            addNoDups(file);
            save();
            AddImportItems(fileIist);
        }

        public void AddImportItems(List<string> fileIist)
        {
            int count = 1;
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
        private void buttonUp_Click(object sender, EventArgs e)
        {

        }

        private void buttonDown_Click(object sender, EventArgs e)
        {

        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection selectedList = listViewImportFiles.SelectedItems;
            foreach (ListViewItem item in selectedList)
            {
                listViewImportFiles.Items.Remove(item);
            }
            save();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iaforms
{
    public partial class JournalListForm : Form
    {
        private string journalPath = "C:\\ProgramData\\IDK-Software\\ImgArchive\\system\\import";
        public JournalListForm()
        {
            InitializeComponent();
        }

        private void JournalListForm_Load(object sender, EventArgs e)
        {
            DirectoryInfo di = new DirectoryInfo(journalPath);
            //toolStripStatusCurrentPath.Text = "Current: Pictures";
            FileInfo[] journaslInfo = di.GetFiles();
            int size = journaslInfo.Length;
            int count = 0;
            foreach (FileInfo file in journaslInfo)
            {
                string ext = file.Extension;
                if (ext == ".log")
                {
                    ListItems.Items.Add(MakeItem(count++, file));
                }
            }
        }

        // ij20250916_0001.log
        public ListViewItem MakeItem(int count, FileInfo item)
        {
            ListViewItem lvi = new ListViewItem((count).ToString());
            lvi.ImageIndex = count;

            string name = item.Name;
            int edate = name.IndexOf("_");
            string date = name.Substring(2, edate - 2);

            lvi.SubItems.Add(formatDate(date));

            lvi.SubItems.Add(name.Substring(edate + 1, 4));
            lvi.SubItems.Add(item.Length.ToString());
            lvi.SubItems.Add(name);
            //lvi.SubItems.Add(item.Description);
            return lvi;
        }

        public string formatDate(string d)
        {
            string fd = d.Substring(0, 4) + "/" + d.Substring(4, 2) + "/" + d.Substring(6, 2);
            d = fd;
            return d;
        }

        private void ListItems_Click(object sender, EventArgs e)
        {
            if (ListItems.SelectedIndices.Count > 0)
            {

                ListView.SelectedListViewItemCollection selectedList = ListItems.SelectedItems;

                foreach (ListViewItem item in selectedList)
                {
                    string filename = item.SubItems[4].Text;
                    FileInfo file = new FileInfo(filename);
                    JournalViewForm form = new JournalViewForm(journalPath, file);
                    form.ShowDialog();
                }

            }
        }
    }
}

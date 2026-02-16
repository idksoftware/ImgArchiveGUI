using iabase;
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
    public partial class WarningsForm : Form
    {
        List<string> m_warningIist = new List<string>();
        public WarningsForm(List<string> list)
        {
            m_warningIist = list;
            InitializeComponent();
        }

        private void WarningsForm_Load(object sender, EventArgs e)
        {
            AddImportItems(m_warningIist);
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

        private void buttonDone_Click(object sender, EventArgs e)
        {
            Close();
        }

    }



}
    

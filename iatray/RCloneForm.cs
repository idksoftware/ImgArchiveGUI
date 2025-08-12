using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iatray
{
    public partial class RCloneForm : Form
    {
        int m_device;
        public RCloneForm(int device)
        {
            m_device = device;
            InitializeComponent();
        }

        private void RCloneForm_Load(object sender, EventArgs e)
        {
            //remotename = onedrive
            //remote root = iapics
            string path = "H:\\temp\\cloudpath\\dev\\0\\config.dat";
            var lines = File.ReadLines(path);
            foreach (var line in lines)
            {
                string[] args = line.Split('=');
                if (args[0].Equals("remotename", StringComparison.OrdinalIgnoreCase))
                {
                    textBoxRCloneName.Text = args[1];
                }
                if (args[0].Equals("remotepath", StringComparison.OrdinalIgnoreCase))
                {
                    textBoxRemotePath.Text = args[1];
                }
            }
        }
    }
}

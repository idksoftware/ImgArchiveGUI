using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iatray
{
    public partial class CloudBackupPropertiesForm : Form
    {
        string m_cloudBackupDevices;
        public CloudBackupPropertiesForm(string cloudBackupDevices)
        {
            InitializeComponent();

            m_cloudBackupDevices = cloudBackupDevices;
        }

        private void CloudBackupPropertiesForm_Load(object sender, EventArgs e)
        {
            if (m_cloudBackupDevices == null)
            {
                m_cloudBackupDevices = "none;none;none";
            }
            Debug.WriteLine("CloudBackupDevices:" + m_cloudBackupDevices);
            //CloudBackupDevices:RClone;None,None
            string[] deviceTypes = m_cloudBackupDevices.Split(';');
            textBoxDevices0.Text = deviceTypes[0];
            textBoxDevices1.Text = deviceTypes[1];
            textBoxDevices2.Text = deviceTypes[2];


            bool res = textBoxDevices0.Text.Equals("none", StringComparison.OrdinalIgnoreCase);
            if (res)
            {
                buttonPropertices0.Enabled = false;
            }
            res = textBoxDevices1.Text.Equals("none", StringComparison.OrdinalIgnoreCase);
            if (res)
            {
                buttonPropertices1.Enabled = false;
            }
            res = textBoxDevices2.Text.Equals("none", StringComparison.OrdinalIgnoreCase);
            if (res)
            {
                buttonPropertices2.Enabled = false;
            }

        }

        

        private void buttonPropertices0_Click(object sender, EventArgs e)
        {
            (new RCloneForm(0)).ShowDialog();
        }

        private void buttonPropertices1_Click(object sender, EventArgs e)
        {
            (new RCloneForm(1)).ShowDialog();
        }

        private void buttonPropertices2_Click(object sender, EventArgs e)
        {
            (new RCloneForm(2)).ShowDialog();
        }
    }
}

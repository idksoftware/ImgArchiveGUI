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
using static iabase.ArchiveObject;

namespace iaadmingui
{
    public partial class CloudBackupUC : UserControl, IViewPage
    {
        bool m_updated = false;
        public CloudBackupUC()
        {
            InitializeComponent();
        }

        public void Apply()
        {
            m_updated = false;
            /*
            if (checkBoxCloudBackupEnabled.Checked != m_vaultObject.Master.Path)
            {
                UpdateArchive("config --folders MasterPath=" + textBoxMasterPath.Text + " --format-type=xml");
                Trace.WriteLine("MasterPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }
            */
        }

        public bool isChanged()
        {
            throw new NotImplementedException();
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}

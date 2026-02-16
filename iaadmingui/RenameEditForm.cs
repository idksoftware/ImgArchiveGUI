using iaforms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iabase;

namespace iaadmingui
{
    public partial class RenameEditForm : Form
    {
        private XMLFileRenameObject m_fileRenameObject;
        public RenameEditForm(XMLFileRenameObject fileRenameObject)
        {
            InitializeComponent();
            m_fileRenameObject = fileRenameObject;
            textBoxImagePrenameString.Text = fileRenameObject.PreName;
            comboBoxRenameType.Text = fileRenameObject.RenameType;
            comboBoxRenamBase.Text = fileRenameObject.RenameBase;
            comboBoxVersion.Text = fileRenameObject.Version;
            buttonOk.DialogResult = DialogResult.OK;
            buttonCancel.DialogResult = DialogResult.Cancel;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            m_fileRenameObject.PreName = textBoxImagePrenameString.Text;
            m_fileRenameObject.RenameType = comboBoxRenameType.Text;
            m_fileRenameObject.RenameBase = comboBoxRenamBase.Text;
            m_fileRenameObject.Version = comboBoxVersion.Text;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public XMLFileRenameObject FileRenameObject { get => m_fileRenameObject; set => m_fileRenameObject = value; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iabrowserlib
{
    public partial class AddAlbumForm : Form
    {
        string m_LibraryPath;
        public AddAlbumForm()
        {
            InitializeComponent();
        }

        public string Title { get => textBoxName.Text; }
        public string Discription { get => textBoxDescription.Text; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LibraryPath { get => m_LibraryPath; set => m_LibraryPath = value; }

        private void buttonOk_Click(object sender, EventArgs e)
        {

        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iatray
{
    public partial class ImportStatusForm : Form
    {
        static string output;
        static ImportStatusForm m_importStatusForm;
        public ImportStatusForm()
        {
            InitializeComponent();
        }

        private void ImportStatusForm_Load(object sender, EventArgs e)
        {
            m_importStatusForm = this;
            timer1.Start();
        }

        public static void ImportStatusHandler(string s)
        {
            if (m_importStatusForm != null)
            {
                m_importStatusForm.writeOutPut(s);
            }
        }

        void writeOutPut(string s)
        {

            output += s;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelOutput.Text = output;
            output = string.Empty;
        }
    }
}

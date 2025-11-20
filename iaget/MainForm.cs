using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iaforms;

namespace iaget
{
    public partial class MainForm : Form
    {
        private string m_exePath;
        private string m_workingPath;
        public MainForm(string exePath, string workingPath)
        {
            InitializeComponent();

            m_exePath = exePath;
            m_workingPath = workingPath;
        }

        private void buttonDateCriteria_Click(object sender, EventArgs e)
        {
            DateForm form = new DateForm();
            form.ShowDialog();
        }

        private void buttonFilenameCriteria_Click(object sender, EventArgs e)
        {
            FilenameForm form = new FilenameForm();
            form.ShowDialog();
        }

        private void checkBoxSelectAll_CheckedChanged(object sender, EventArgs e)
        {

        }

        private async void buttonGet_Click(object sender, EventArgs e)
        {
            


            var progressForm = new GetProgressForm( "*-*-*/*.*", m_exePath, m_workingPath, false, false);

#pragma warning disable WFO5002 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            var progressFormTask = progressForm.ShowDialogAsync();
#pragma warning restore WFO5002 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

            var data = await progressForm.ProgressData();

            await progressFormTask;

            //MessageBox.Show(data.ToString());

        }
    }
}

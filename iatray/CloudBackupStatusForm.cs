using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static iatray.MainForm;

namespace iatray
{
    public partial class CloudBackupStatusForm : Form
    {
        bool m_running = false;
        bool m_lastState = false;
        bool m_toggle = false;
        public CloudBackupStatusForm()
        {
            InitializeComponent();
            timer.Start();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void timer_Tick(object sender, EventArgs e)
        {
            m_running = MainForm.CloudBackupOutputHandler.m_running;
            if (m_running)
            {
                labelStatus.Text = MainForm.CloudBackupOutputHandler.m_Status;
                labelSummary.Text = MainForm.CloudBackupOutputHandler.m_Summary;

                if (m_toggle == false)
                {
                    m_toggle = true;
                    pictureBoxMode.Image = Resource.runningwhite64;
                }
                else
                {
                    m_toggle = false;
                    pictureBoxMode.Image = Resource.runninggreen64;
                }

            } else
            {
                if (m_running)
                {
                    labelSummary.Text = "idle";
                }
               
                labelStatus.Text = "";
                labelSummary.Text = "";
                pictureBoxMode.Image = Resource.stopped64;
            }

            labelMode.Text = (m_running) ? "Running" : "Stopped";
            
        }
    }
}

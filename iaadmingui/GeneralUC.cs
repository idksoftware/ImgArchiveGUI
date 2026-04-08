using iabase;
using iaforms;
using iawizardlib;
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

namespace iaadmingui
{
    public partial class GeneralUC : IAUserControl, IViewPage
    {
        XMLGeneral m_xmlGeneral = null;
        GeneralObject m_GeneralObject = null;
        XMLFolders m_xmlFolders = null;
        FoldersObject m_foldersObject = null;
        XMLNetwork m_xmlNetwork = null;
        NetworkObject m_networkObject = null;
        bool isAppled = false;
        private String pathLocation = null;

        public GeneralUC()
        {
            InitializeComponent();
        }
        public void Reset()
        {
            ResetGeneral();
            ResetFolders();
            ResetNetwork();
        }
        public void Apply()
        {
            ApplyGeneral();
            if (m_updated)
            {
                GetGeneralProperties();
            }
            ApplyFolders();
            if (m_updated)
            {
                GetFoldersProperties();
            }
            ApplyNetwork();
            if (m_updated)
            {
                GetNetworkProperties();
            }
        }
        public bool isChanged()
        {
            return false;
        }
        public void ResetGeneral()
        {
            checkBoxEnabledQuiet.Checked = (m_GeneralObject.m_quietOn == "true");
            checkBoxEnabledSilent.Checked = (m_GeneralObject.m_silentOn == "true");
            comboBoxLoggingLevel.Text = m_GeneralObject.m_loglevel;
            comboBoxConsoleLevel.Text = m_GeneralObject.m_consolelevel;
            //checkBoxEnableCommandsLink.Text = m_GeneralObject.
            checkBoxEnableSQL.Checked = (m_GeneralObject.m_sqlDatabase == "true");
        }

        void ApplyGeneral()
        {
            m_updated = false;
            if (checkBoxEnabledQuiet.Checked != (m_GeneralObject.m_quietOn == "true"))
            {
                UpdateArchive("config --general Quiet=" + ((checkBoxEnabledQuiet.Checked)?"True":"False") + " --format-type=xml");
                Trace.WriteLine("QuietChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }
            if (checkBoxEnabledSilent.Checked != (m_GeneralObject.m_silentOn == "true"))
            {
                UpdateArchive("config --general Silent=" + ((checkBoxEnabledSilent.Checked) ? "True" : "False") + " --format-type=xml");
                Trace.WriteLine("SilentChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (comboBoxLoggingLevel.Text != m_GeneralObject.m_loglevel)
            {
                UpdateArchive("config --logging LogLevel=" + comboBoxLoggingLevel.Text + " --format-type=xml");
                Trace.WriteLine("LoglevelChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            //comboBoxConsoleLevel.Text = m_GeneralObject.m_consolelevel;
            if (comboBoxConsoleLevel.Text != m_GeneralObject.m_consolelevel)
            {
                UpdateArchive("config --logging ConsoleLevel=" + comboBoxConsoleLevel.Text + " --format-type=xml");
                Trace.WriteLine("ConsolelevelChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }


            if (checkBoxEnableSQL.Checked != (m_GeneralObject.m_sqlDatabase == "true"))
            {
                UpdateArchive("config --general Silent=" + ((checkBoxEnableSQL.Checked) ? "True" : "False") + " --format-type=xml");
                Trace.WriteLine("EnableSQLChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }
        }

        void ApplyFolders()
        {
            m_updated = false;
            if (textBoxConfigPath.Text != m_foldersObject.m_configurationPath)
            {
                UpdateArchive("config --folders ConfigPath=" + textBoxConfigPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxSystemPath.Text != m_foldersObject.m_systemPath)
            {
                UpdateArchive("config --folders SystemPath=" + textBoxSystemPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxLogPath.Text != m_foldersObject.m_logPath)
            {
                UpdateArchive("config --folders LogPath=" + textBoxLogPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxToolsPath.Text != m_foldersObject.m_toolsPath)
            {
                UpdateArchive("config --folders ToolsPath=" + textBoxToolsPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxHookScripsPath.Text != m_foldersObject.m_hookPath)
            {
                UpdateArchive("config --folders HookScripsPath=" + textBoxHookScripsPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxHistoryPath.Text != m_foldersObject.m_historyPath)
            {
                UpdateArchive("config --folders HistoryPath=" + textBoxHistoryPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxTemplatesPath.Text != m_foldersObject.m_templatesPath)
            {
                UpdateArchive("config --folders TemplatesPath=" + textBoxTemplatesPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxTempPath.Text != m_foldersObject.m_tempPath)
            {
                UpdateArchive("config --folders TempPath=" + textBoxTempPath.Text + " --format-type=xml");
                Trace.WriteLine("ConfigPathChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }
        }

        void ApplyNetwork()
        {
            m_updated = false;
            if (checkBoxEnableEventsLink.Checked != (m_networkObject.m_EventsOn == "true"))
            {
                UpdateArchive("config --network EventsOn=" + ((checkBoxEnableEventsLink.Checked) ? "True" : "False") + " --format-type=xml");
                Trace.WriteLine("EventsOnChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxEventPort.Text != m_networkObject.m_EventPort)
            {
                UpdateArchive("config --network EventPort=" + textBoxEventPort.Text + " --format-type=xml");
                Trace.WriteLine("EventPortChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxEventAddess.Text != m_networkObject.m_EventAddress)
            {
                UpdateArchive("config --network EventAddress=" + textBoxEventAddess.Text + " --format-type=xml");
                Trace.WriteLine("EventAddressChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (checkBoxEnableCommandsLink.Checked != (m_networkObject.m_CommandOn == "true"))
            {
                UpdateArchive("config --network EventsOn=" + ((checkBoxEnableCommandsLink.Checked) ? "True" : "False") + " --format-type=xml");
                Trace.WriteLine("EnableCommandsChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

            if (textBoxCommandPort.Text != m_networkObject.m_CommandPort)
            {
                UpdateArchive("config --network CommandPort=" + textBoxCommandPort.Text + " --format-type=xml");
                Trace.WriteLine("CommandPortChanged");
                if (!returned)
                {
                    return;
                }
                m_updated = true;
            }

        }
        public void ResetFolders()
        {
            textBoxConfigPath.Text = m_foldersObject.m_configurationPath;
            textBoxSystemPath.Text = m_foldersObject.m_systemPath;
            textBoxLogPath.Text = m_foldersObject.m_logPath;
            textBoxToolsPath.Text = m_foldersObject.m_toolsPath;
            textBoxHookScripsPath.Text = m_foldersObject.m_hookPath;
            textBoxHistoryPath.Text = m_foldersObject.m_historyPath;
            textBoxSQLPath.Text = m_foldersObject.m_sqlDatabasePath;
            textBoxTemplatesPath.Text = m_foldersObject.m_templatesPath;
            textBoxTempPath.Text = m_foldersObject.m_tempPath;
        }

        public void ResetNetwork()
        {
            checkBoxEnableEventsLink.Checked = (m_networkObject.m_EventsOn == "true");
            textBoxEventPort.Text = m_networkObject.m_EventPort;
            textBoxEventAddess.Text = m_networkObject.m_EventAddress;
            checkBoxEnableCommandsLink.Checked = (m_networkObject.m_CommandOn == "true"); 
            textBoxCommandPort.Text = m_networkObject.m_CommandPort;

        }
        private async void GetGeneralProperties()
        {
            iawizardlib.LaunchAdmin launchCommand = iawizardlib.LaunchAdmin.Instance;
            launchCommand.ExePath = UpdateChanges.ExePath;
            launchCommand.Path = UpdateChanges.WorkingPath;
            launchCommand.Arguments = "show --silent --setting=general --format-type=xml";
            launchCommand.FilePath = UpdateChanges.FilePath;

            await launchCommand.LaunchCommand();
            string output = launchCommand.Output;
            if (launchCommand.ProcessExitCode == iawizardlib.LaunchAdmin.ExitCode.Fatal)
            {
                string box_msg = launchCommand.ErrorMessage;

                string box_title = "ImgArchive Error";

                MessageBox.Show(box_msg, box_title, MessageBoxButtons.OK);
                //System.Windows.Forms.Application.Exit();
            }


            m_xmlGeneral = new XMLGeneral(output);
            m_xmlGeneral.Process();
            m_GeneralObject = m_xmlGeneral.General;

            ResetGeneral();
        }

        private void GetFoldersProperties()
        {

            string arguments = "show --setting=folders --format-type=xml --silent";
            PropertiesCommand(arguments);

            m_xmlFolders = new XMLFolders(m_output);
            m_xmlFolders.Process();
            m_foldersObject = m_xmlFolders.Folders;

            ResetFolders();
        }

        private void GetNetworkProperties()
        {

            string arguments = "show --setting=network --format-type=xml --silent";
            PropertiesCommand(arguments);

            m_xmlNetwork = new XMLNetwork(Output);
            m_xmlNetwork.Process();
            m_networkObject = m_xmlNetwork.Network;

            ResetNetwork();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void GeneralUC_Load(object sender, EventArgs e)
        {
            GetGeneralProperties();
            GetFoldersProperties();
            GetNetworkProperties();
        }

        private void buttonConfigPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxConfigPath.Text;
                textBoxConfigPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxConfigPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonToolsPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxToolsPath.Text;
                textBoxToolsPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxToolsPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonHookScripsPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxHookScripsPath.Text;
                textBoxHookScripsPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxHookScripsPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonTempPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxTempPath.Text;
                textBoxTempPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxTempPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonLogPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxLogPath.Text;
                textBoxLogPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxLogPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonSystemPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxSystemPath.Text;
                textBoxSystemPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxSystemPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonHistoryPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxHistoryPath.Text;
                textBoxHistoryPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxHistoryPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonTemplatesPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxTemplatesPath.Text;
                textBoxTemplatesPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxTemplatesPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void buttonSQLPathBrowse_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (pathLocation != null)
                {
                    folderBrowser.SelectedPath = pathLocation;
                }
                string temp = textBoxSQLPath.Text;
                textBoxSQLPath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxSQLPath.Text) != 0)
                {
                    //changesList.MasterBackup2PathChanged = true;
                }
            }
        }
    }
}

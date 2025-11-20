using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using iaforms;

namespace IDK.Gui
{
    /// <summary>
    /// Summary description for Form1.
    /// </summary>
    public class WizardForm : System.Windows.Forms.Form
    {
        private IDK.Gui.Wizard.Wizard ImgArchiveWizard;
        private IDK.Gui.Wizard.WizardPage WelcomePage;
        private IDK.Gui.Wizard.InfoContainer infoContainer1;
        private System.Windows.Forms.Label label7;
        private IDK.Gui.Wizard.WizardPage wpFinish;
        private IDK.Gui.Wizard.InfoContainer infoContainerOptionsPage;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private IDK.Gui.Wizard.WizardPage FMMRegistration;
        private Button buttonShareware;
        private Label label26;
        private TextBox textBox19;
        private TextBox textBox18;
        private TextBox textBox17;
        private TextBox textBox16;
        private TextBox textBox15;
        private Label label25;
        private IDK.Gui.Wizard.Header header9;
        private System.ComponentModel.IContainer components;
        private bool continueOn = false;
        private FolderBrowserDialog folderBrowser;
        private String shutdownOption = null;
        private Wizard.WizardPage wizardPage1;
        private Wizard.WizardPage wpMasterBackups;
        private Wizard.WizardPage wpUserSpace;
        private Wizard.WizardPage wpDerivativeBackups;
        private Wizard.Header header5;
        private Button buttonDerivativeBackup2;
        private Button buttonDerivativeBackup1;
        private TextBox textBoxDerivativeBackup2;
        private Label label3;
        private TextBox textBoxDerivativeBackup1;
        private Label label4;
        private Wizard.Header header3;
        private Button buttonMasterBackup2;
        private Button buttonMasterBackup1;
        private TextBox textBoxMasterBackup2;
        private Label label1;
        private TextBox textBoxMasterBackup1;
        private Label label2;
        private CheckBox checkBoxMasterEnableBackup2;
        private CheckBox checkBoxMasterEnableBackup1;
        private CheckBox checkBoxDerivativeBackup2;
        private CheckBox checkBoxDerivativeBackup1;
        private Label label5;
        private Button buttonUserspace;
        private TextBox textBoxUserSpacePath;
        private Wizard.Header header6;
        private CheckBox checkBoxEnableAutoCheckout;
        private CheckBox checkBoxWorkspaceOn;
        private CheckBox checkBoxWWWOn;
        private CheckBox checkBoxPicturesOn;
        private String location = null;
        private String m_exePath;
        private String m_workingPath;
        private Timer timerProcess;
        private String m_output;
        private Wizard.WizardPage wpSummary;
        private GroupBox groupBox1;
        private Button button2;
        private Button button1;
        private TextBox textBox2;
        private Label label8;
        private TextBox textBox3;
        private Label label10;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private Label label6;
        private TextBox textBox1;
        private Wizard.Header header1;
        private GroupBox groupBox2;
        private Button button3;
        private Button button4;
        private TextBox textBox4;
        private Label label12;
        private TextBox textBox5;
        private Label label13;
        private Wizard.WizardPage wpApply;
        private Wizard.Header header7;
        private GroupBox groupBox5;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button buttonApply;
        private CtrlCheckBoxReadOnly checkBoxWorkspaceCheckout;
        private CtrlCheckBoxReadOnly checkBoxWorkspaceEnabled;
        private CtrlCheckBoxReadOnly checkBoxWWWEnabled;
        private CtrlCheckBoxReadOnly checkBoxPicturesEnabled;
        private Label label14;
        private TextBox textBoxUserSpaceLocation;
        private CtrlCheckBoxReadOnly checkBoxDeivativeBackup1Enabled;
        private CtrlCheckBoxReadOnly checkBoxDeivativeBackup2Enabled;
        private CtrlCheckBoxReadOnly checkBoxMasterBackup1Enabled;
        private CtrlCheckBoxReadOnly checkBoxMasterBackup2Enabled;
        private Button buttonShowDerivativeBackups;
        private Button buttonShowMasterBackups;
        private TextBox textBoxDerivativePath;
        private Label label15;
        private TextBox textBoxMasterPath;
        private Label label16;
        private Button buttonDerivativePathBrowse;
        private TextBox textBoxDerivativeLocation;
        private Label label18;
        private Button buttonMasterLocation;
        private TextBox textBoxMasterLocation;
        private Label label17;
        DefaultParameters m_defaultParameters = new DefaultParameters();



        string filePath;

        ChangesList changesList = null;
        public WizardForm()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            this.TopMost = true;
            //
            // TODO: Add any constructor code after InitializeComponent call
            //
            changesList = new ChangesList();

        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new Container();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(WizardForm));
            folderBrowser = new FolderBrowserDialog();
            timerProcess = new Timer(components);
            ImgArchiveWizard = new IDK.Gui.Wizard.Wizard();
            WelcomePage = new IDK.Gui.Wizard.WizardPage();
            infoContainer1 = new IDK.Gui.Wizard.InfoContainer();
            label11 = new Label();
            label7 = new Label();
            wpFinish = new IDK.Gui.Wizard.WizardPage();
            infoContainerOptionsPage = new IDK.Gui.Wizard.InfoContainer();
            label9 = new Label();
            wpApply = new IDK.Gui.Wizard.WizardPage();
            buttonApply = new Button();
            groupBox5 = new GroupBox();
            checkBoxWorkspaceCheckout = new CtrlCheckBoxReadOnly();
            checkBoxWorkspaceEnabled = new CtrlCheckBoxReadOnly();
            checkBoxWWWEnabled = new CtrlCheckBoxReadOnly();
            checkBoxPicturesEnabled = new CtrlCheckBoxReadOnly();
            label14 = new Label();
            textBoxUserSpaceLocation = new TextBox();
            groupBox3 = new GroupBox();
            checkBoxDeivativeBackup1Enabled = new CtrlCheckBoxReadOnly();
            checkBoxDeivativeBackup2Enabled = new CtrlCheckBoxReadOnly();
            checkBoxMasterBackup1Enabled = new CtrlCheckBoxReadOnly();
            checkBoxMasterBackup2Enabled = new CtrlCheckBoxReadOnly();
            buttonShowDerivativeBackups = new Button();
            buttonShowMasterBackups = new Button();
            textBoxDerivativePath = new TextBox();
            label15 = new Label();
            textBoxMasterPath = new TextBox();
            label16 = new Label();
            groupBox4 = new GroupBox();
            header7 = new IDK.Gui.Wizard.Header();
            wpUserSpace = new IDK.Gui.Wizard.WizardPage();
            checkBoxEnableAutoCheckout = new CheckBox();
            checkBoxWorkspaceOn = new CheckBox();
            checkBoxWWWOn = new CheckBox();
            checkBoxPicturesOn = new CheckBox();
            label5 = new Label();
            buttonUserspace = new Button();
            textBoxUserSpacePath = new TextBox();
            header6 = new IDK.Gui.Wizard.Header();
            wpDerivativeBackups = new IDK.Gui.Wizard.WizardPage();
            buttonDerivativePathBrowse = new Button();
            textBoxDerivativeLocation = new TextBox();
            label18 = new Label();
            checkBoxDerivativeBackup2 = new CheckBox();
            checkBoxDerivativeBackup1 = new CheckBox();
            header5 = new IDK.Gui.Wizard.Header();
            buttonDerivativeBackup2 = new Button();
            buttonDerivativeBackup1 = new Button();
            textBoxDerivativeBackup2 = new TextBox();
            label3 = new Label();
            textBoxDerivativeBackup1 = new TextBox();
            label4 = new Label();
            wpMasterBackups = new IDK.Gui.Wizard.WizardPage();
            buttonMasterLocation = new Button();
            textBoxMasterLocation = new TextBox();
            label17 = new Label();
            checkBoxMasterEnableBackup2 = new CheckBox();
            checkBoxMasterEnableBackup1 = new CheckBox();
            header3 = new IDK.Gui.Wizard.Header();
            buttonMasterBackup2 = new Button();
            buttonMasterBackup1 = new Button();
            textBoxMasterBackup2 = new TextBox();
            label1 = new Label();
            textBoxMasterBackup1 = new TextBox();
            label2 = new Label();
            wpSummary = new IDK.Gui.Wizard.WizardPage();
            groupBox1 = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            textBox2 = new TextBox();
            label8 = new Label();
            textBox3 = new TextBox();
            label10 = new Label();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            label6 = new Label();
            textBox1 = new TextBox();
            header1 = new IDK.Gui.Wizard.Header();
            groupBox2 = new GroupBox();
            button3 = new Button();
            button4 = new Button();
            textBox4 = new TextBox();
            label12 = new Label();
            textBox5 = new TextBox();
            label13 = new Label();
            FMMRegistration = new IDK.Gui.Wizard.WizardPage();
            wizardPage1 = new IDK.Gui.Wizard.WizardPage();
            buttonShareware = new Button();
            label26 = new Label();
            textBox19 = new TextBox();
            textBox18 = new TextBox();
            textBox17 = new TextBox();
            textBox16 = new TextBox();
            textBox15 = new TextBox();
            label25 = new Label();
            header9 = new IDK.Gui.Wizard.Header();
            ImgArchiveWizard.SuspendLayout();
            WelcomePage.SuspendLayout();
            infoContainer1.SuspendLayout();
            wpFinish.SuspendLayout();
            infoContainerOptionsPage.SuspendLayout();
            wpApply.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox3.SuspendLayout();
            wpUserSpace.SuspendLayout();
            wpDerivativeBackups.SuspendLayout();
            wpMasterBackups.SuspendLayout();
            wpSummary.SuspendLayout();
            groupBox1.SuspendLayout();
            header1.SuspendLayout();
            groupBox2.SuspendLayout();
            FMMRegistration.SuspendLayout();
            SuspendLayout();
            // 
            // timerProcess
            // 
            timerProcess.Tick += timerProcess_Tick;
            // 
            // ImgArchiveWizard
            // 
            ImgArchiveWizard.Controls.Add(WelcomePage);
            ImgArchiveWizard.Controls.Add(wpFinish);
            ImgArchiveWizard.Controls.Add(wpApply);
            ImgArchiveWizard.Controls.Add(wpUserSpace);
            ImgArchiveWizard.Controls.Add(wpDerivativeBackups);
            ImgArchiveWizard.Controls.Add(wpMasterBackups);
            ImgArchiveWizard.Controls.Add(wpSummary);
            ImgArchiveWizard.Controls.Add(FMMRegistration);
            ImgArchiveWizard.Dock = DockStyle.Fill;
            ImgArchiveWizard.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ImgArchiveWizard.Location = new Point(0, 0);
            ImgArchiveWizard.Name = "ImgArchiveWizard";
            ImgArchiveWizard.Pages.AddRange(new Wizard.WizardPage[] { WelcomePage, wpMasterBackups, wpDerivativeBackups, wpUserSpace, wpApply, wpFinish });
            ImgArchiveWizard.Size = new Size(1033, 703);
            ImgArchiveWizard.TabIndex = 0;
            ImgArchiveWizard.CloseFromCancel += wizard1_CloseFromCancel;
            ImgArchiveWizard.Load += ImgArchiveWizard_Load;
            // 
            // WelcomePage
            // 
            WelcomePage.Controls.Add(infoContainer1);
            WelcomePage.Dock = DockStyle.Fill;
            WelcomePage.Location = new Point(0, 0);
            WelcomePage.Name = "WelcomePage";
            WelcomePage.Size = new Size(1033, 655);
            WelcomePage.TabIndex = 1;
            // 
            // infoContainer1
            // 
            infoContainer1.BackColor = Color.White;
            infoContainer1.Controls.Add(label11);
            infoContainer1.Controls.Add(label7);
            infoContainer1.Dock = DockStyle.Fill;
            infoContainer1.Location = new Point(0, 0);
            infoContainer1.Name = "infoContainer1";
            infoContainer1.Size = new Size(1033, 655);
            infoContainer1.TabIndex = 0;
            infoContainer1.Load += infoContainer1_Load;
            infoContainer1.Leave += infoContainer1_Leave;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label11.FlatStyle = FlatStyle.System;
            label11.Location = new Point(222, 235);
            label11.Name = "label11";
            label11.Size = new Size(425, 56);
            label11.TabIndex = 8;
            label11.Text = "This wizard helps you setup ImgArchive on your system. ";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.FlatStyle = FlatStyle.System;
            label7.Location = new Point(222, 313);
            label7.Name = "label7";
            label7.Size = new Size(643, 86);
            label7.TabIndex = 10;
            label7.Text = "This settup Wizard will take you through the steps required to setup ImgArchive. Cclick next to continue.";
            // 
            // wpFinish
            // 
            wpFinish.Controls.Add(infoContainerOptionsPage);
            wpFinish.Dock = DockStyle.Fill;
            wpFinish.Location = new Point(0, 0);
            wpFinish.Name = "wpFinish";
            wpFinish.Size = new Size(1026, 599);
            wpFinish.TabIndex = 8;
            // 
            // infoContainerOptionsPage
            // 
            infoContainerOptionsPage.BackColor = Color.White;
            infoContainerOptionsPage.Controls.Add(label9);
            infoContainerOptionsPage.Dock = DockStyle.Fill;
            infoContainerOptionsPage.Location = new Point(0, 0);
            infoContainerOptionsPage.Name = "infoContainerOptionsPage";
            infoContainerOptionsPage.Size = new Size(1026, 599);
            infoContainerOptionsPage.TabIndex = 0;
            infoContainerOptionsPage.Load += FinalPage_Load;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.FlatStyle = FlatStyle.System;
            label9.Location = new Point(214, 217);
            label9.Name = "label9";
            label9.Size = new Size(761, 135);
            label9.TabIndex = 12;
            // 
            // wpApply
            // 
            wpApply.Controls.Add(buttonApply);
            wpApply.Controls.Add(groupBox5);
            wpApply.Controls.Add(groupBox3);
            wpApply.Controls.Add(header7);
            wpApply.Dock = DockStyle.Fill;
            wpApply.Location = new Point(0, 0);
            wpApply.Name = "wpApply";
            wpApply.Size = new Size(1026, 599);
            wpApply.TabIndex = 24;
            wpApply.CloseFromNext += wpApply_CloseFromNext;
            wpApply.ShowFromNext += wpApply_ShowFromNext;
            wpApply.Leave += wpApply_Leave;
            // 
            // buttonApply
            // 
            buttonApply.Location = new Point(864, 572);
            buttonApply.Name = "buttonApply";
            buttonApply.Size = new Size(135, 44);
            buttonApply.TabIndex = 44;
            buttonApply.Text = "Apply";
            buttonApply.UseVisualStyleBackColor = true;
            buttonApply.Click += buttonApply_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(checkBoxWorkspaceCheckout);
            groupBox5.Controls.Add(checkBoxWorkspaceEnabled);
            groupBox5.Controls.Add(checkBoxWWWEnabled);
            groupBox5.Controls.Add(checkBoxPicturesEnabled);
            groupBox5.Controls.Add(label14);
            groupBox5.Controls.Add(textBoxUserSpaceLocation);
            groupBox5.Location = new Point(525, 149);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(480, 407);
            groupBox5.TabIndex = 43;
            groupBox5.TabStop = false;
            groupBox5.Text = "User Space";
            // 
            // checkBoxWorkspaceCheckout
            // 
            checkBoxWorkspaceCheckout.AutoSize = true;
            checkBoxWorkspaceCheckout.Location = new Point(219, 217);
            checkBoxWorkspaceCheckout.Name = "checkBoxWorkspaceCheckout";
            checkBoxWorkspaceCheckout.Size = new Size(197, 25);
            checkBoxWorkspaceCheckout.TabIndex = 53;
            checkBoxWorkspaceCheckout.Text = "Enable Auto checkout";
            checkBoxWorkspaceCheckout.UseVisualStyleBackColor = true;
            // 
            // checkBoxWorkspaceEnabled
            // 
            checkBoxWorkspaceEnabled.AutoSize = true;
            checkBoxWorkspaceEnabled.Location = new Point(16, 217);
            checkBoxWorkspaceEnabled.Name = "checkBoxWorkspaceEnabled";
            checkBoxWorkspaceEnabled.Size = new Size(143, 25);
            checkBoxWorkspaceEnabled.TabIndex = 52;
            checkBoxWorkspaceEnabled.Text = "Workspace On";
            checkBoxWorkspaceEnabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxWWWEnabled
            // 
            checkBoxWWWEnabled.AutoSize = true;
            checkBoxWWWEnabled.Location = new Point(16, 260);
            checkBoxWWWEnabled.Name = "checkBoxWWWEnabled";
            checkBoxWWWEnabled.Size = new Size(107, 25);
            checkBoxWWWEnabled.TabIndex = 51;
            checkBoxWWWEnabled.Text = "WWW On";
            checkBoxWWWEnabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxPicturesEnabled
            // 
            checkBoxPicturesEnabled.AutoSize = true;
            checkBoxPicturesEnabled.Location = new Point(16, 307);
            checkBoxPicturesEnabled.Name = "checkBoxPicturesEnabled";
            checkBoxPicturesEnabled.Size = new Size(121, 25);
            checkBoxPicturesEnabled.TabIndex = 50;
            checkBoxPicturesEnabled.Text = "Pictures On";
            checkBoxPicturesEnabled.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(12, 68);
            label14.Name = "label14";
            label14.Size = new Size(161, 21);
            label14.TabIndex = 49;
            label14.Text = "User space location:";
            // 
            // textBoxUserSpaceLocation
            // 
            textBoxUserSpaceLocation.Location = new Point(16, 104);
            textBoxUserSpaceLocation.Name = "textBoxUserSpaceLocation";
            textBoxUserSpaceLocation.ReadOnly = true;
            textBoxUserSpaceLocation.Size = new Size(449, 27);
            textBoxUserSpaceLocation.TabIndex = 48;
            // 
            // groupBox3
            // 
            groupBox3.BackgroundImageLayout = ImageLayout.None;
            groupBox3.Controls.Add(checkBoxDeivativeBackup1Enabled);
            groupBox3.Controls.Add(checkBoxDeivativeBackup2Enabled);
            groupBox3.Controls.Add(checkBoxMasterBackup1Enabled);
            groupBox3.Controls.Add(checkBoxMasterBackup2Enabled);
            groupBox3.Controls.Add(buttonShowDerivativeBackups);
            groupBox3.Controls.Add(buttonShowMasterBackups);
            groupBox3.Controls.Add(textBoxDerivativePath);
            groupBox3.Controls.Add(label15);
            groupBox3.Controls.Add(textBoxMasterPath);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(groupBox4);
            groupBox3.Location = new Point(18, 149);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(495, 464);
            groupBox3.TabIndex = 42;
            groupBox3.TabStop = false;
            groupBox3.Text = "Vault";
            // 
            // checkBoxDeivativeBackup1Enabled
            // 
            checkBoxDeivativeBackup1Enabled.AutoSize = true;
            checkBoxDeivativeBackup1Enabled.Location = new Point(21, 379);
            checkBoxDeivativeBackup1Enabled.Name = "checkBoxDeivativeBackup1Enabled";
            checkBoxDeivativeBackup1Enabled.Size = new Size(167, 25);
            checkBoxDeivativeBackup1Enabled.TabIndex = 56;
            checkBoxDeivativeBackup1Enabled.Text = "Backup 1 Enabled";
            checkBoxDeivativeBackup1Enabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxDeivativeBackup2Enabled
            // 
            checkBoxDeivativeBackup2Enabled.AutoSize = true;
            checkBoxDeivativeBackup2Enabled.Location = new Point(21, 423);
            checkBoxDeivativeBackup2Enabled.Name = "checkBoxDeivativeBackup2Enabled";
            checkBoxDeivativeBackup2Enabled.Size = new Size(167, 25);
            checkBoxDeivativeBackup2Enabled.TabIndex = 55;
            checkBoxDeivativeBackup2Enabled.Text = "Backup 2 Enabled";
            checkBoxDeivativeBackup2Enabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxMasterBackup1Enabled
            // 
            checkBoxMasterBackup1Enabled.AutoSize = true;
            checkBoxMasterBackup1Enabled.Location = new Point(21, 157);
            checkBoxMasterBackup1Enabled.Name = "checkBoxMasterBackup1Enabled";
            checkBoxMasterBackup1Enabled.Size = new Size(167, 25);
            checkBoxMasterBackup1Enabled.TabIndex = 54;
            checkBoxMasterBackup1Enabled.Text = "Backup 1 Enabled";
            checkBoxMasterBackup1Enabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxMasterBackup2Enabled
            // 
            checkBoxMasterBackup2Enabled.AutoSize = true;
            checkBoxMasterBackup2Enabled.Location = new Point(21, 200);
            checkBoxMasterBackup2Enabled.Name = "checkBoxMasterBackup2Enabled";
            checkBoxMasterBackup2Enabled.Size = new Size(167, 25);
            checkBoxMasterBackup2Enabled.TabIndex = 53;
            checkBoxMasterBackup2Enabled.Text = "Backup 2 Enabled";
            checkBoxMasterBackup2Enabled.UseVisualStyleBackColor = true;
            // 
            // buttonShowDerivativeBackups
            // 
            buttonShowDerivativeBackups.Location = new Point(264, 379);
            buttonShowDerivativeBackups.Name = "buttonShowDerivativeBackups";
            buttonShowDerivativeBackups.Size = new Size(216, 44);
            buttonShowDerivativeBackups.TabIndex = 49;
            buttonShowDerivativeBackups.Text = "Show Backups";
            buttonShowDerivativeBackups.UseVisualStyleBackColor = true;
            buttonShowDerivativeBackups.Click += buttonShowDerivativeBackups_Click;
            // 
            // buttonShowMasterBackups
            // 
            buttonShowMasterBackups.Location = new Point(264, 148);
            buttonShowMasterBackups.Name = "buttonShowMasterBackups";
            buttonShowMasterBackups.Size = new Size(216, 43);
            buttonShowMasterBackups.TabIndex = 48;
            buttonShowMasterBackups.Text = "Show Backups";
            buttonShowMasterBackups.UseVisualStyleBackColor = true;
            buttonShowMasterBackups.Click += buttonShowMasterBackups_Click;
            // 
            // textBoxDerivativePath
            // 
            textBoxDerivativePath.Location = new Point(21, 320);
            textBoxDerivativePath.Name = "textBoxDerivativePath";
            textBoxDerivativePath.ReadOnly = true;
            textBoxDerivativePath.Size = new Size(459, 27);
            textBoxDerivativePath.TabIndex = 47;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(21, 283);
            label15.Name = "label15";
            label15.Size = new Size(167, 21);
            label15.TabIndex = 46;
            label15.Text = "Derivative Vailt path:";
            // 
            // textBoxMasterPath
            // 
            textBoxMasterPath.Location = new Point(20, 100);
            textBoxMasterPath.Name = "textBoxMasterPath";
            textBoxMasterPath.ReadOnly = true;
            textBoxMasterPath.Size = new Size(460, 27);
            textBoxMasterPath.TabIndex = 45;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(21, 59);
            label16.Name = "label16";
            label16.Size = new Size(148, 21);
            label16.TabIndex = 44;
            label16.Text = "Master Vault path:";
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(515, 4);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(466, 463);
            groupBox4.TabIndex = 43;
            groupBox4.TabStop = false;
            groupBox4.Text = "groupBox4";
            // 
            // header7
            // 
            header7.BackColor = SystemColors.Control;
            header7.CausesValidation = false;
            header7.Dock = DockStyle.Top;
            header7.Location = new Point(0, 0);
            header7.Name = "header7";
            header7.Size = new Size(1026, 119);
            header7.TabIndex = 41;
            // 
            // wpUserSpace
            // 
            wpUserSpace.Controls.Add(checkBoxEnableAutoCheckout);
            wpUserSpace.Controls.Add(checkBoxWorkspaceOn);
            wpUserSpace.Controls.Add(checkBoxWWWOn);
            wpUserSpace.Controls.Add(checkBoxPicturesOn);
            wpUserSpace.Controls.Add(label5);
            wpUserSpace.Controls.Add(buttonUserspace);
            wpUserSpace.Controls.Add(textBoxUserSpacePath);
            wpUserSpace.Controls.Add(header6);
            wpUserSpace.Dock = DockStyle.Fill;
            wpUserSpace.Location = new Point(0, 0);
            wpUserSpace.Name = "wpUserSpace";
            wpUserSpace.Size = new Size(1026, 599);
            wpUserSpace.TabIndex = 22;
            wpUserSpace.ShowFromNext += wpUserSpace_ShowFromNext;
            // 
            // checkBoxEnableAutoCheckout
            // 
            checkBoxEnableAutoCheckout.AutoSize = true;
            checkBoxEnableAutoCheckout.Location = new Point(258, 341);
            checkBoxEnableAutoCheckout.Name = "checkBoxEnableAutoCheckout";
            checkBoxEnableAutoCheckout.Size = new Size(197, 25);
            checkBoxEnableAutoCheckout.TabIndex = 47;
            checkBoxEnableAutoCheckout.Text = "Enable Auto checkout";
            checkBoxEnableAutoCheckout.UseVisualStyleBackColor = true;
            checkBoxEnableAutoCheckout.CheckedChanged += checkBoxEnableAutoCheckout_CheckedChanged;
            // 
            // checkBoxWorkspaceOn
            // 
            checkBoxWorkspaceOn.AutoSize = true;
            checkBoxWorkspaceOn.Location = new Point(29, 341);
            checkBoxWorkspaceOn.Name = "checkBoxWorkspaceOn";
            checkBoxWorkspaceOn.Size = new Size(143, 25);
            checkBoxWorkspaceOn.TabIndex = 46;
            checkBoxWorkspaceOn.Text = "Workspace On";
            checkBoxWorkspaceOn.UseVisualStyleBackColor = true;
            checkBoxWorkspaceOn.CheckedChanged += checkBoxWorkspaceOn_CheckedChanged;
            // 
            // checkBoxWWWOn
            // 
            checkBoxWWWOn.AutoSize = true;
            checkBoxWWWOn.Location = new Point(29, 384);
            checkBoxWWWOn.Name = "checkBoxWWWOn";
            checkBoxWWWOn.Size = new Size(107, 25);
            checkBoxWWWOn.TabIndex = 45;
            checkBoxWWWOn.Text = "WWW On";
            checkBoxWWWOn.UseVisualStyleBackColor = true;
            checkBoxWWWOn.CheckedChanged += checkBoxWWWOn_CheckedChanged;
            // 
            // checkBoxPicturesOn
            // 
            checkBoxPicturesOn.AutoSize = true;
            checkBoxPicturesOn.Location = new Point(29, 428);
            checkBoxPicturesOn.Name = "checkBoxPicturesOn";
            checkBoxPicturesOn.Size = new Size(121, 25);
            checkBoxPicturesOn.TabIndex = 44;
            checkBoxPicturesOn.Text = "Pictures On";
            checkBoxPicturesOn.UseVisualStyleBackColor = true;
            checkBoxPicturesOn.CheckedChanged += checkBoxPicturesOn_CheckedChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 192);
            label5.Name = "label5";
            label5.Size = new Size(161, 21);
            label5.TabIndex = 43;
            label5.Text = "User space location:";
            // 
            // buttonUserspace
            // 
            buttonUserspace.Location = new Point(610, 277);
            buttonUserspace.Name = "buttonUserspace";
            buttonUserspace.Size = new Size(135, 43);
            buttonUserspace.TabIndex = 42;
            buttonUserspace.Text = "Browse";
            buttonUserspace.UseVisualStyleBackColor = true;
            buttonUserspace.Click += buttonUserspace_Click;
            // 
            // textBoxUserSpacePath
            // 
            textBoxUserSpacePath.Location = new Point(29, 227);
            textBoxUserSpacePath.Name = "textBoxUserSpacePath";
            textBoxUserSpacePath.Size = new Size(716, 27);
            textBoxUserSpacePath.TabIndex = 41;
            // 
            // header6
            // 
            header6.BackColor = SystemColors.Control;
            header6.CausesValidation = false;
            header6.Dock = DockStyle.Top;
            header6.Location = new Point(0, 0);
            header6.Name = "header6";
            header6.Size = new Size(1026, 119);
            header6.TabIndex = 40;
            // 
            // wpDerivativeBackups
            // 
            wpDerivativeBackups.Controls.Add(buttonDerivativePathBrowse);
            wpDerivativeBackups.Controls.Add(textBoxDerivativeLocation);
            wpDerivativeBackups.Controls.Add(label18);
            wpDerivativeBackups.Controls.Add(checkBoxDerivativeBackup2);
            wpDerivativeBackups.Controls.Add(checkBoxDerivativeBackup1);
            wpDerivativeBackups.Controls.Add(header5);
            wpDerivativeBackups.Controls.Add(buttonDerivativeBackup2);
            wpDerivativeBackups.Controls.Add(buttonDerivativeBackup1);
            wpDerivativeBackups.Controls.Add(textBoxDerivativeBackup2);
            wpDerivativeBackups.Controls.Add(label3);
            wpDerivativeBackups.Controls.Add(textBoxDerivativeBackup1);
            wpDerivativeBackups.Controls.Add(label4);
            wpDerivativeBackups.Dock = DockStyle.Fill;
            wpDerivativeBackups.Location = new Point(0, 0);
            wpDerivativeBackups.Name = "wpDerivativeBackups";
            wpDerivativeBackups.Size = new Size(1026, 599);
            wpDerivativeBackups.TabIndex = 20;
            wpDerivativeBackups.ShowFromNext += wpDerivativeBackups_ShowFromNext;
            // 
            // buttonDerivativePathBrowse
            // 
            buttonDerivativePathBrowse.Location = new Point(902, 240);
            buttonDerivativePathBrowse.Name = "buttonDerivativePathBrowse";
            buttonDerivativePathBrowse.Size = new Size(95, 39);
            buttonDerivativePathBrowse.TabIndex = 46;
            buttonDerivativePathBrowse.Text = "Browse";
            buttonDerivativePathBrowse.UseVisualStyleBackColor = true;
            buttonDerivativePathBrowse.Click += buttonDerivativePathBrowse_Click;
            // 
            // textBoxDerivativeLocation
            // 
            textBoxDerivativeLocation.Location = new Point(25, 187);
            textBoxDerivativeLocation.Name = "textBoxDerivativeLocation";
            textBoxDerivativeLocation.Size = new Size(977, 27);
            textBoxDerivativeLocation.TabIndex = 45;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(25, 145);
            label18.Name = "label18";
            label18.Size = new Size(167, 21);
            label18.TabIndex = 44;
            label18.Text = "Derivative Vailt path:";
            // 
            // checkBoxDerivativeBackup2
            // 
            checkBoxDerivativeBackup2.AutoSize = true;
            checkBoxDerivativeBackup2.Location = new Point(25, 537);
            checkBoxDerivativeBackup2.Name = "checkBoxDerivativeBackup2";
            checkBoxDerivativeBackup2.Size = new Size(158, 25);
            checkBoxDerivativeBackup2.TabIndex = 43;
            checkBoxDerivativeBackup2.Text = "Enable Backup 2";
            checkBoxDerivativeBackup2.UseVisualStyleBackColor = true;
            checkBoxDerivativeBackup2.CheckedChanged += checkBoxDerivativeBackup2_CheckedChanged;
            // 
            // checkBoxDerivativeBackup1
            // 
            checkBoxDerivativeBackup1.AutoSize = true;
            checkBoxDerivativeBackup1.Location = new Point(25, 397);
            checkBoxDerivativeBackup1.Name = "checkBoxDerivativeBackup1";
            checkBoxDerivativeBackup1.Size = new Size(158, 25);
            checkBoxDerivativeBackup1.TabIndex = 42;
            checkBoxDerivativeBackup1.Text = "Enable Backup 1";
            checkBoxDerivativeBackup1.UseVisualStyleBackColor = true;
            checkBoxDerivativeBackup1.CheckedChanged += checkBoxDerivativeBackup1_CheckedChanged;
            // 
            // header5
            // 
            header5.BackColor = SystemColors.Control;
            header5.CausesValidation = false;
            header5.Dock = DockStyle.Top;
            header5.Location = new Point(0, 0);
            header5.Name = "header5";
            header5.Size = new Size(1026, 119);
            header5.TabIndex = 39;
            // 
            // buttonDerivativeBackup2
            // 
            buttonDerivativeBackup2.Location = new Point(902, 537);
            buttonDerivativeBackup2.Name = "buttonDerivativeBackup2";
            buttonDerivativeBackup2.Size = new Size(100, 38);
            buttonDerivativeBackup2.TabIndex = 38;
            buttonDerivativeBackup2.Text = "Browse";
            buttonDerivativeBackup2.UseVisualStyleBackColor = true;
            buttonDerivativeBackup2.Click += buttonDerivativeBackup2_Click;
            // 
            // buttonDerivativeBackup1
            // 
            buttonDerivativeBackup1.Location = new Point(897, 395);
            buttonDerivativeBackup1.Name = "buttonDerivativeBackup1";
            buttonDerivativeBackup1.Size = new Size(105, 38);
            buttonDerivativeBackup1.TabIndex = 37;
            buttonDerivativeBackup1.Text = "Browse";
            buttonDerivativeBackup1.UseVisualStyleBackColor = true;
            buttonDerivativeBackup1.Click += buttonDerivativeBackup1_Click;
            // 
            // textBoxDerivativeBackup2
            // 
            textBoxDerivativeBackup2.Location = new Point(21, 488);
            textBoxDerivativeBackup2.Name = "textBoxDerivativeBackup2";
            textBoxDerivativeBackup2.Size = new Size(981, 27);
            textBoxDerivativeBackup2.TabIndex = 36;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 447);
            label3.Name = "label3";
            label3.Size = new Size(121, 21);
            label3.TabIndex = 35;
            label3.Text = "Backup 2 path:";
            // 
            // textBoxDerivativeBackup1
            // 
            textBoxDerivativeBackup1.Location = new Point(25, 345);
            textBoxDerivativeBackup1.Name = "textBoxDerivativeBackup1";
            textBoxDerivativeBackup1.Size = new Size(977, 27);
            textBoxDerivativeBackup1.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 303);
            label4.Name = "label4";
            label4.Size = new Size(121, 21);
            label4.TabIndex = 33;
            label4.Text = "Backup 1 path:";
            // 
            // wpMasterBackups
            // 
            wpMasterBackups.Controls.Add(buttonMasterLocation);
            wpMasterBackups.Controls.Add(textBoxMasterLocation);
            wpMasterBackups.Controls.Add(label17);
            wpMasterBackups.Controls.Add(checkBoxMasterEnableBackup2);
            wpMasterBackups.Controls.Add(checkBoxMasterEnableBackup1);
            wpMasterBackups.Controls.Add(header3);
            wpMasterBackups.Controls.Add(buttonMasterBackup2);
            wpMasterBackups.Controls.Add(buttonMasterBackup1);
            wpMasterBackups.Controls.Add(textBoxMasterBackup2);
            wpMasterBackups.Controls.Add(label1);
            wpMasterBackups.Controls.Add(textBoxMasterBackup1);
            wpMasterBackups.Controls.Add(label2);
            wpMasterBackups.Dock = DockStyle.Fill;
            wpMasterBackups.Location = new Point(0, 0);
            wpMasterBackups.Name = "wpMasterBackups";
            wpMasterBackups.Size = new Size(1026, 599);
            wpMasterBackups.TabIndex = 19;
            wpMasterBackups.ShowFromBack += wpMasterBackups_ShowFromBack;
            wpMasterBackups.ShowFromNext += wpMasterBackups_ShowFromNext;
            // 
            // buttonMasterLocation
            // 
            buttonMasterLocation.Location = new Point(898, 240);
            buttonMasterLocation.Name = "buttonMasterLocation";
            buttonMasterLocation.Size = new Size(103, 39);
            buttonMasterLocation.TabIndex = 44;
            buttonMasterLocation.Text = "Browse";
            buttonMasterLocation.UseVisualStyleBackColor = true;
            buttonMasterLocation.Click += buttonMasterLocation_Click;
            // 
            // textBoxMasterLocation
            // 
            textBoxMasterLocation.Location = new Point(16, 191);
            textBoxMasterLocation.Name = "textBoxMasterLocation";
            textBoxMasterLocation.Size = new Size(985, 27);
            textBoxMasterLocation.TabIndex = 43;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(15, 145);
            label17.Name = "label17";
            label17.Size = new Size(148, 21);
            label17.TabIndex = 42;
            label17.Text = "Master Vault path:";
            // 
            // checkBoxMasterEnableBackup2
            // 
            checkBoxMasterEnableBackup2.AutoSize = true;
            checkBoxMasterEnableBackup2.Location = new Point(16, 551);
            checkBoxMasterEnableBackup2.Name = "checkBoxMasterEnableBackup2";
            checkBoxMasterEnableBackup2.Size = new Size(158, 25);
            checkBoxMasterEnableBackup2.TabIndex = 41;
            checkBoxMasterEnableBackup2.Text = "Enable Backup 2";
            checkBoxMasterEnableBackup2.UseVisualStyleBackColor = true;
            checkBoxMasterEnableBackup2.CheckedChanged += checkBoxMasterEnableBackup2_CheckedChanged;
            // 
            // checkBoxMasterEnableBackup1
            // 
            checkBoxMasterEnableBackup1.AutoSize = true;
            checkBoxMasterEnableBackup1.Location = new Point(15, 397);
            checkBoxMasterEnableBackup1.Name = "checkBoxMasterEnableBackup1";
            checkBoxMasterEnableBackup1.Size = new Size(158, 25);
            checkBoxMasterEnableBackup1.TabIndex = 40;
            checkBoxMasterEnableBackup1.Text = "Enable Backup 1";
            checkBoxMasterEnableBackup1.UseVisualStyleBackColor = true;
            checkBoxMasterEnableBackup1.CheckedChanged += checkBoxMasterEnableBackup1_CheckedChanged;
            // 
            // header3
            // 
            header3.BackColor = SystemColors.Control;
            header3.CausesValidation = false;
            header3.Dock = DockStyle.Top;
            header3.Location = new Point(0, 0);
            header3.Name = "header3";
            header3.Size = new Size(1026, 119);
            header3.TabIndex = 39;
            // 
            // buttonMasterBackup2
            // 
            buttonMasterBackup2.Location = new Point(893, 551);
            buttonMasterBackup2.Name = "buttonMasterBackup2";
            buttonMasterBackup2.Size = new Size(108, 38);
            buttonMasterBackup2.TabIndex = 38;
            buttonMasterBackup2.Text = "Browse";
            buttonMasterBackup2.UseVisualStyleBackColor = true;
            buttonMasterBackup2.Click += buttonMasterBackup2_Click;
            // 
            // buttonMasterBackup1
            // 
            buttonMasterBackup1.Location = new Point(893, 399);
            buttonMasterBackup1.Name = "buttonMasterBackup1";
            buttonMasterBackup1.Size = new Size(108, 38);
            buttonMasterBackup1.TabIndex = 37;
            buttonMasterBackup1.Text = "Browse";
            buttonMasterBackup1.UseVisualStyleBackColor = true;
            buttonMasterBackup1.Click += buttonMasterBackup1_Click;
            // 
            // textBoxMasterBackup2
            // 
            textBoxMasterBackup2.Location = new Point(15, 503);
            textBoxMasterBackup2.Name = "textBoxMasterBackup2";
            textBoxMasterBackup2.Size = new Size(986, 27);
            textBoxMasterBackup2.TabIndex = 36;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 460);
            label1.Name = "label1";
            label1.Size = new Size(121, 21);
            label1.TabIndex = 35;
            label1.Text = "Backup 2 path:";
            // 
            // textBoxMasterBackup1
            // 
            textBoxMasterBackup1.Location = new Point(15, 345);
            textBoxMasterBackup1.Name = "textBoxMasterBackup1";
            textBoxMasterBackup1.Size = new Size(986, 27);
            textBoxMasterBackup1.TabIndex = 34;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 303);
            label2.Name = "label2";
            label2.Size = new Size(121, 21);
            label2.TabIndex = 33;
            label2.Text = "Backup 1 path:";
            // 
            // wpSummary
            // 
            wpSummary.Controls.Add(groupBox1);
            wpSummary.Controls.Add(checkBox1);
            wpSummary.Controls.Add(checkBox2);
            wpSummary.Controls.Add(checkBox3);
            wpSummary.Controls.Add(checkBox4);
            wpSummary.Controls.Add(label6);
            wpSummary.Controls.Add(textBox1);
            wpSummary.Controls.Add(header1);
            wpSummary.Dock = DockStyle.Fill;
            wpSummary.Location = new Point(0, 0);
            wpSummary.Name = "wpSummary";
            wpSummary.Size = new Size(1033, 703);
            wpSummary.TabIndex = 23;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label10);
            groupBox1.Location = new Point(18, 145);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(465, 470);
            groupBox1.TabIndex = 60;
            groupBox1.TabStop = false;
            groupBox1.Text = "Vault";
            // 
            // button2
            // 
            button2.Location = new Point(249, 365);
            button2.Name = "button2";
            button2.Size = new Size(181, 44);
            button2.TabIndex = 59;
            button2.Text = "Show Backups";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(250, 149);
            button1.Name = "button1";
            button1.Size = new Size(182, 44);
            button1.TabIndex = 58;
            button1.Text = "Show Backups";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(20, 317);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(410, 27);
            textBox2.TabIndex = 57;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(0, 287);
            label8.Name = "label8";
            label8.Size = new Size(167, 21);
            label8.TabIndex = 56;
            label8.Text = "Derivative Vailt path:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(20, 95);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(412, 27);
            textBox3.TabIndex = 55;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 57);
            label10.Name = "label10";
            label10.Size = new Size(148, 21);
            label10.TabIndex = 54;
            label10.Text = "Master Vault path:";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(756, 375);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(197, 25);
            checkBox1.TabIndex = 53;
            checkBox1.Text = "Enable Auto checkout";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(525, 375);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(143, 25);
            checkBox2.TabIndex = 52;
            checkBox2.Text = "Workspace On";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(525, 417);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(107, 25);
            checkBox3.TabIndex = 51;
            checkBox3.Text = "WWW On";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(525, 461);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(121, 25);
            checkBox4.TabIndex = 50;
            checkBox4.Text = "Pictures On";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(522, 197);
            label6.Name = "label6";
            label6.Size = new Size(161, 21);
            label6.TabIndex = 49;
            label6.Text = "User space location:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(525, 229);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(444, 27);
            textBox1.TabIndex = 48;
            // 
            // header1
            // 
            header1.BackColor = SystemColors.Control;
            header1.CausesValidation = false;
            header1.Controls.Add(groupBox2);
            header1.Dock = DockStyle.Top;
            header1.Location = new Point(0, 0);
            header1.Name = "header1";
            header1.Size = new Size(1033, 119);
            header1.TabIndex = 41;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(textBox5);
            groupBox2.Controls.Add(label13);
            groupBox2.Location = new Point(282, 87);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(463, 469);
            groupBox2.TabIndex = 61;
            groupBox2.TabStop = false;
            groupBox2.Text = "Vault";
            // 
            // button3
            // 
            button3.Location = new Point(249, 365);
            button3.Name = "button3";
            button3.Size = new Size(181, 44);
            button3.TabIndex = 59;
            button3.Text = "Show Backups";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(250, 149);
            button4.Name = "button4";
            button4.Size = new Size(182, 44);
            button4.TabIndex = 58;
            button4.Text = "Show Backups";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(20, 317);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(410, 27);
            textBox4.TabIndex = 57;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(0, 287);
            label12.Name = "label12";
            label12.Size = new Size(167, 21);
            label12.TabIndex = 56;
            label12.Text = "Derivative Vailt path:";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(20, 95);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(412, 27);
            textBox5.TabIndex = 55;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(15, 57);
            label13.Name = "label13";
            label13.Size = new Size(148, 21);
            label13.TabIndex = 54;
            label13.Text = "Master Vault path:";
            // 
            // FMMRegistration
            // 
            FMMRegistration.Controls.Add(wizardPage1);
            FMMRegistration.Controls.Add(buttonShareware);
            FMMRegistration.Controls.Add(label26);
            FMMRegistration.Controls.Add(textBox19);
            FMMRegistration.Controls.Add(textBox18);
            FMMRegistration.Controls.Add(textBox17);
            FMMRegistration.Controls.Add(textBox16);
            FMMRegistration.Controls.Add(textBox15);
            FMMRegistration.Controls.Add(label25);
            FMMRegistration.Controls.Add(header9);
            FMMRegistration.Dock = DockStyle.Fill;
            FMMRegistration.Location = new Point(0, 0);
            FMMRegistration.Name = "FMMRegistration";
            FMMRegistration.Size = new Size(1033, 703);
            FMMRegistration.TabIndex = 14;
            // 
            // wizardPage1
            // 
            wizardPage1.Location = new Point(57, 489);
            wizardPage1.Name = "wizardPage1";
            wizardPage1.Size = new Size(228, 127);
            wizardPage1.TabIndex = 32;
            // 
            // buttonShareware
            // 
            buttonShareware.Location = new Point(610, 417);
            buttonShareware.Name = "buttonShareware";
            buttonShareware.Size = new Size(135, 43);
            buttonShareware.TabIndex = 31;
            buttonShareware.Text = "Shareware";
            buttonShareware.UseVisualStyleBackColor = true;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(84, 304);
            label26.Name = "label26";
            label26.Size = new Size(106, 21);
            label26.TabIndex = 30;
            label26.Text = "Registration:";
            // 
            // textBox19
            // 
            textBox19.Location = new Point(441, 335);
            textBox19.Name = "textBox19";
            textBox19.Size = new Size(106, 27);
            textBox19.TabIndex = 29;
            // 
            // textBox18
            // 
            textBox18.Location = new Point(324, 335);
            textBox18.Name = "textBox18";
            textBox18.Size = new Size(106, 27);
            textBox18.TabIndex = 28;
            // 
            // textBox17
            // 
            textBox17.Location = new Point(207, 335);
            textBox17.Name = "textBox17";
            textBox17.Size = new Size(106, 27);
            textBox17.TabIndex = 27;
            // 
            // textBox16
            // 
            textBox16.Location = new Point(90, 335);
            textBox16.Name = "textBox16";
            textBox16.Size = new Size(106, 27);
            textBox16.TabIndex = 26;
            // 
            // textBox15
            // 
            textBox15.Location = new Point(207, 192);
            textBox15.Name = "textBox15";
            textBox15.Size = new Size(213, 27);
            textBox15.TabIndex = 23;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(84, 197);
            label25.Name = "label25";
            label25.Size = new Size(96, 21);
            label25.TabIndex = 22;
            label25.Text = "User name:";
            // 
            // header9
            // 
            header9.BackColor = SystemColors.Control;
            header9.CausesValidation = false;
            header9.Dock = DockStyle.Top;
            header9.Location = new Point(0, 0);
            header9.Name = "header9";
            header9.Size = new Size(1033, 119);
            header9.TabIndex = 4;
            // 
            // WizardForm
            // 
            AutoScaleBaseSize = new Size(9, 24);
            ClientSize = new Size(1033, 703);
            Controls.Add(ImgArchiveWizard);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1055, 759);
            MinimumSize = new Size(1055, 759);
            Name = "WizardForm";
            Text = "ImgArchive 1.0 - Setup Wizard";
            Load += Form1_Load;
            ImgArchiveWizard.ResumeLayout(false);
            WelcomePage.ResumeLayout(false);
            infoContainer1.ResumeLayout(false);
            wpFinish.ResumeLayout(false);
            infoContainerOptionsPage.ResumeLayout(false);
            wpApply.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            wpUserSpace.ResumeLayout(false);
            wpUserSpace.PerformLayout();
            wpDerivativeBackups.ResumeLayout(false);
            wpDerivativeBackups.PerformLayout();
            wpMasterBackups.ResumeLayout(false);
            wpMasterBackups.PerformLayout();
            wpSummary.ResumeLayout(false);
            wpSummary.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            header1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            FMMRegistration.ResumeLayout(false);
            FMMRegistration.PerformLayout();
            ResumeLayout(false);

        }
        #endregion

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.DoEvents();
            Application.Run(new WizardForm());
        }

        public String Location { get { return location; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ExePath { get => m_exePath; set => m_exePath = value; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string WorkingPath { get => m_workingPath; set => m_workingPath = value; }

        XMLArchive m_xmlArchive = null;

        private void wizard1_CloseFromCancel(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (MessageBox.Show(this,
                "Are you sure you want to close this?",
                "Wizard Cancelled", MessageBoxButtons.YesNo
                ) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }


        private void wpLicenceValidate_CloseFromBack(object sender, IDK.Gui.Wizard.PageEventArgs e)
        {
            //e.Page = OptionsPage;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {

            LaunchAdmin launchCommand = LaunchAdmin.Instance;
            launchCommand.ExePath = ExePath;
            launchCommand.Path = m_workingPath;
            launchCommand.Arguments = "show --silent --setting=archive --format-type=xml";
            launchCommand.FilePath = filePath;

            await launchCommand.LaunchCommand();
            string output = launchCommand.Output;
            if (launchCommand.ProcessExitCode == LaunchAdmin.ExitCode.Fatal)
            {
                string box_msg = output;

                string box_title = "ImgArchive Error";

                MessageBox.Show(box_msg, box_title, MessageBoxButtons.OK);
                System.Windows.Forms.Application.Exit();
            }
            m_xmlArchive = new XMLArchive(output);
            m_xmlArchive.Process();
            ArchiveObject archiveObject = m_xmlArchive.Archive;

            ArchiveObject.VaultObject vault = archiveObject.Vault;
            /*
            m_defaultParameters.MasterPath = Vault.MasterArchive.ArchiveLocation.LocationPath;
            m_defaultParameters.MasterBackup1Enable = Vault.MasterArchive.Backup1.Enabled;
            m_defaultParameters.MasterBackup1Path = Vault.MasterArchive.Backup1.BackupLocation.LocationPath;
            m_defaultParameters.MasterBackup2Enable = Vault.MasterArchive.Backup2.Enabled;
            m_defaultParameters.MasterBackup2Path = Vault.MasterArchive.Backup2.BackupLocation.LocationPath;
            
            m_defaultParameters.DerivertivePath = Vault.DerivativeArchive.ArchiveLocation.LocationPath;
            m_defaultParameters.DerivertiveBackup1Enable = Vault.DerivativeArchive.Backup1.Enabled;
            m_defaultParameters.DerivertiveBackup1Path = Vault.DerivativeArchive.Backup1.BackupLocation.LocationPath;
            m_defaultParameters.DerivertiveBackup2Enable = Vault.DerivativeArchive.Backup2.Enabled;
            m_defaultParameters.DerivertiveBackup2Path = Vault.DerivativeArchive.Backup2.BackupLocation.LocationPath;

            Userspace Userspace = ArchiveProperties.Userspace;
            m_defaultParameters.UserspacePath = Userspace.UserspaceLocation.LocationPath;
            m_defaultParameters.WorkspaceOn = Userspace.Workspace.AutoView;
            m_defaultParameters.PicturesOn = Userspace.Picture.AutoView;
            m_defaultParameters.WWWOn = Userspace.WWWImages.AutoView;
            */
        }







        public async Task<int> ProgressData()
        {

            m_exePath = "C:\\Program Files\\IDK-Software\\imgarchive";
            m_workingPath = "C:\\TEMP";
            LaunchAdmin launchCommand = LaunchAdmin.Instance;
            launchCommand.ExePath = m_exePath;
            launchCommand.Path = m_workingPath;

            launchCommand.Arguments = "Help";
            await launchCommand.LaunchCommand();

            LaunchAdmin.ExitCode exitCode = launchCommand.ProcessExitCode;

            switch (exitCode)
            {
                case LaunchAdmin.ExitCode.Success:

                    break;
                case LaunchAdmin.ExitCode.Warnings:

                    break;
                case LaunchAdmin.ExitCode.Errors:

                    break;
                case LaunchAdmin.ExitCode.Fatal:

                    break;
                default:

                    break;
            }

            //ProgressChanged();
            m_output = launchCommand.Output;

            return 42;
        }







        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                textBoxUserSpacePath.Text = folderBrowser.SelectedPath;
                location = folderBrowser.SelectedPath;

            }
        }

        private void textBoxLibraryLocalion_TextChanged(object sender, EventArgs e)
        {
            //location = textBoxLibraryocalion.Text;
        }



        private void wdPageReposities_ShowFromNext(object sender, EventArgs e)
        {
            Trace.WriteLine("wdPageReposities_ShowFromNext");



            //textBoxMasterFolder.Text = m_defaultParameters.MasterPath;
            //textBoxDerivativeFolder.Text = m_defaultParameters.DerivertivePath;
        }

        private void masterBrowseButtton_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("masterBrowseButtton_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                //textBoxMasterFolder.Text = folderBrowser.SelectedPath;
            }
        }



        private void wpMasterBackups_ShowFromBack(object sender, EventArgs e)
        {

        }

        private async void wpMasterBackups_ShowFromNext(object sender, EventArgs e)
        {
            Trace.WriteLine("wpMasterBackups_ShowFromNext"); // here

            ArchiveObject archiveObject = m_xmlArchive.Archive;

            // Master
            textBoxMasterLocation.Text = archiveObject.Vault.Master.Path;

            bool masterBackupOneEnabled = ArchiveObject.isEnabled(archiveObject.Vault.Master.BackupOne.Enabled);
            checkBoxMasterEnableBackup1.Checked = masterBackupOneEnabled;
            textBoxMasterBackup1.Text = archiveObject.Vault.Master.BackupOne.Path; //m_defaultParameters.MasterBackup1Path;
            bool masterBackupTwoEnabled = ArchiveObject.isEnabled(archiveObject.Vault.Master.BackupTwo.Enabled);
            checkBoxMasterEnableBackup2.Checked = masterBackupTwoEnabled;
            textBoxMasterBackup2.Text = archiveObject.Vault.Master.BackupTwo.Path;
        }

        private void buttonMasterLocation_Click(object sender, EventArgs e)
        {
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }

                string temp = textBoxMasterLocation.Text;
                textBoxMasterLocation.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxMasterLocation.Text) != 0)
                {
                    changesList.MasterPathChanged = true;
                }
            }
        }

        private void buttonMasterBackup1_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup1_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                string temp = textBoxMasterBackup1.Text;
                textBoxMasterBackup1.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxMasterBackup1.Text) != 0)
                {
                    changesList.MasterBackup1PathChanged = true;
                }
            }
        }

        private void buttonMasterBackup2_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                string temp = textBoxMasterBackup2.Text;
                textBoxMasterBackup2.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxMasterBackup2.Text) != 0)
                {
                    changesList.MasterBackup2PathChanged = true;
                }
            }
        }

        private void checkBoxMasterEnableBackup1_CheckedChanged(object sender, EventArgs e)
        {
            changesList.MasterBackup1EnabledChanged = true;
        }

        private void checkBoxMasterEnableBackup2_CheckedChanged(object sender, EventArgs e)
        {
            changesList.MasterBackup2EnabledChanged = true;
        }
        private void wpDerivativeBackups_ShowFromNext(object sender, EventArgs e)
        {
            ArchiveObject archiveObject = m_xmlArchive.Archive;

            Trace.WriteLine("wpDerivativeBackups_ShowFromNext");
            textBoxDerivativeLocation.Text = archiveObject.Vault.Derivative.Path;

            bool derivativeBackupOneEnabled = ArchiveObject.isEnabled(archiveObject.Vault.Derivative.BackupOne.Enabled);
            checkBoxDerivativeBackup1.Checked = derivativeBackupOneEnabled;
            textBoxDerivativeBackup1.Text = archiveObject.Vault.Derivative.BackupOne.Path; //m_defaultParameters.MasterBackup1Path;
            bool derivativeBackupTwoEnabled = ArchiveObject.isEnabled(archiveObject.Vault.Derivative.BackupTwo.Enabled);
            checkBoxDerivativeBackup2.Checked = derivativeBackupTwoEnabled;
            textBoxDerivativeBackup2.Text = archiveObject.Vault.Derivative.BackupTwo.Path;
        }

        /*
        private void DerivativeBrowsebutton_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("DerivativeBrowsebutton_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                textBoxDerivativeLocation.Text = folderBrowser.SelectedPath;
            }
        }
        */

        private void buttonDerivativePathBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                string temp = textBoxDerivativeLocation.Text;
                textBoxDerivativeLocation.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxDerivativeLocation.Text) != 0)
                {
                    changesList.DerivativePathChanged = true;
                }

            }
        }

        private void buttonDerivativeBackup1_Click(object sender, EventArgs e)
        {
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                string temp = textBoxDerivativeBackup1.Text;
                textBoxDerivativeBackup1.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxDerivativeBackup1.Text) != 0)
                {
                    changesList.DerivativeBackup1PathChanged = true;
                }
            }
        }

        private void buttonDerivativeBackup2_Click(object sender, EventArgs e)
        {
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }
                string temp = textBoxDerivativeBackup2.Text;
                textBoxDerivativeBackup2.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxDerivativeBackup2.Text) != 0)
                {
                    changesList.DerivativeBackup2PathChanged = true;
                }
            }
        }

        private void checkBoxDerivativeBackup1_CheckedChanged(object sender, EventArgs e)
        {
            changesList.DeivativeBackup1EnabledChanged = true;
        }

        private void checkBoxDerivativeBackup2_CheckedChanged(object sender, EventArgs e)
        {
            changesList.DeivativeBackup2EnabledChanged = true;
        }
        private void wpUserSpace_ShowFromNext(object sender, EventArgs e)
        {
            ArchiveObject archiveObject = m_xmlArchive.Archive;
            textBoxUserSpacePath.Text = archiveObject.UserSpace.Path;
            Trace.WriteLine("wpDerivativeBackups_ShowFromNext");
            //bool WorkspaceOn = true;
            checkBoxWorkspaceOn.Checked = ArchiveObject.isAutoView(archiveObject.UserSpace.Workspace.AutoView);
            //bool EnableAutoCheckout = true;
            checkBoxEnableAutoCheckout.Checked = ArchiveObject.isAutoCheckout(archiveObject.UserSpace.Workspace.AutoCheckout);
            //bool WWWOn = true;
            checkBoxWWWOn.Checked = ArchiveObject.isAutoView(archiveObject.UserSpace.WWWImages.AutoView); ;
            //bool PicturesOn = true;
            checkBoxPicturesOn.Checked = ArchiveObject.isAutoView(archiveObject.UserSpace.Pictures.AutoView); ;
            textBoxUserSpacePath.Text = archiveObject.UserSpace.Path;

        }

        private void buttonUserspace_Click(object sender, EventArgs e)
        {
            Trace.WriteLine("buttonMasterBackup2_Click");
            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                if (location != null)
                {
                    folderBrowser.SelectedPath = location;
                }

                string temp = textBoxUserSpacePath.Text;
                textBoxUserSpacePath.Text = folderBrowser.SelectedPath;
                if (string.Compare(temp, textBoxUserSpacePath.Text) != 0)
                {
                    changesList.UserSpaceLocationChanged = true;
                }
            }
        }

        private void checkBoxWorkspaceOn_CheckedChanged(object sender, EventArgs e)
        {
            changesList.WorkspaceEnabledChanged = true;
        }



        private void checkBoxPicturesOn_CheckedChanged(object sender, EventArgs e)
        {
            changesList.PicturesEnabledChanged = true;
        }

        private void checkBoxEnableAutoCheckout_CheckedChanged(object sender, EventArgs e)
        {
            changesList.WorkspaceCheckoutChanged = true;
        }
        private void checkBoxWWWOn_CheckedChanged(object sender, EventArgs e)
        {
            changesList.WWWEnabledChanged = true;
        }
        private async void timerProcess_Tick(object sender, EventArgs e)
        {
            timerProcess.Stop();
            await ProgressData();
            Trace.WriteLine(m_output);
        }

        private void infoContainerOptionsPage_Load(object sender, EventArgs e)
        {

        }

        private void infoContainer1_Leave(object sender, EventArgs e)
        {
            Trace.WriteLine("infoContainer1_Leave");
        }


        bool ischanged = false;
        bool isApplied = false;
        private void wpApply_ShowFromNext(object sender, EventArgs e)
        {
            //if (isChanges()) {
            //    ischanged = true;
            //}


            textBoxMasterPath.Text = textBoxMasterLocation.Text;
            checkBoxMasterBackup1Enabled.Checked = checkBoxMasterEnableBackup1.Checked;
            //textBoxMasterBackup1.Text;
            checkBoxMasterBackup2Enabled.Checked = checkBoxMasterEnableBackup2.Checked;
            //textBoxMasterBackup2.Text;

            textBoxDerivativePath.Text = textBoxDerivativeLocation.Text;

            checkBoxDeivativeBackup1Enabled.Checked = checkBoxDerivativeBackup1.Checked;
            //textBoxDerivativeBackup1.Text;

            checkBoxDeivativeBackup2Enabled.Checked = checkBoxDerivativeBackup2.Checked;
            //textBoxDerivativeBackup2.Text;
            textBoxUserSpaceLocation.Text = textBoxUserSpacePath.Text;
            checkBoxWorkspaceEnabled.Checked = checkBoxWorkspaceOn.Checked;
            checkBoxWorkspaceEnabled.ReadOnly = true;

            checkBoxWorkspaceCheckout.Checked = checkBoxEnableAutoCheckout.Checked;
            checkBoxWorkspaceCheckout.ReadOnly = true;
            checkBoxWWWEnabled.Checked = checkBoxWWWOn.Checked;
            checkBoxWWWEnabled.ReadOnly = true;
            checkBoxPicturesEnabled.Checked = checkBoxPicturesOn.Checked;
            checkBoxPicturesEnabled.ReadOnly = true;
        }

        private void buttonShowMasterBackups_Click(object sender, EventArgs e)
        {

            (new BackupsForm("Master Backups", textBoxMasterBackup1.Text, textBoxMasterBackup2.Text)).Show();
        }

        private void buttonShowDerivativeBackups_Click(object sender, EventArgs e)
        {
            (new BackupsForm("Derivative Backups", textBoxDerivativeBackup1.Text, textBoxDerivativeBackup2.Text)).Show();
        }

        bool returned = true;
        private async void UpdateArchive(string arg)
        {
            LaunchAdmin launchCommand = LaunchAdmin.Instance;
            launchCommand.ExePath = ExePath;
            launchCommand.Path = m_workingPath;
            launchCommand.Arguments = arg;
            launchCommand.FilePath = filePath;

            await launchCommand.LaunchCommand();
            string output = launchCommand.Output;
            LaunchAdmin.ExitCode exitCode = launchCommand.ProcessExitCode;
            string exitText = "Ok";
            bool fatal = false;
            switch (exitCode)
            {
                case LaunchAdmin.ExitCode.Success:
                    return;
                case LaunchAdmin.ExitCode.Warnings:
                    exitText = "Command returned Warning";
                    break;
                case LaunchAdmin.ExitCode.Errors:
                    exitText = "Command returned Errors";
                    break;
                case LaunchAdmin.ExitCode.Fatal:
                    exitText = "Command returned Fatal";
                    fatal = true;
                    break;
                default:

                    break;
            }
            int pos = 0;

            pos = output.IndexOf('-');
            string returnString = output.Substring(pos + 2, output.Length - (pos + 2));

            if (MessageBox.Show(this,
                    returnString + " Continue (Yes/No)",
                    exitText, MessageBoxButtons.YesNo
                    ) == DialogResult.Yes)
            {
                returned = true;
            }
            returned = false;


        }

        string isChecked(bool b)
        {
            return ((b) ? "True" : "False");
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (changesList.MasterPathChanged)
            {
                UpdateArchive("config --folders MasterPath=" + textBoxMasterPath.Text);
                Trace.WriteLine("MasterPathChanged");
                if (!returned)
                {
                    return;
                }
            }

            if (changesList.MasterBackup1EnabledChanged)
            {
                UpdateArchive("config --master BackupOneEnabled=" + isChecked(checkBoxMasterBackup1Enabled.Checked));
                Trace.WriteLine("MasterBackup1EnabledChanged");
                if (!returned)
                {
                    return;
                }

            }
            if (changesList.MasterBackup2EnabledChanged)
            {
                UpdateArchive("config --master BackupTwoEnabled=" + isChecked(checkBoxMasterBackup2Enabled.Checked));
                Trace.WriteLine("MasterBackup2EnabledChanged");
                if (!returned)
                {
                    return;
                }
            }
            if (changesList.MasterBackup1PathChanged)
            {
                UpdateArchive("config --master BackupOne=" + textBoxMasterBackup1.Text);
                Trace.WriteLine("MasterBackup1PathChanged");
                if (!returned)
                {
                    return;
                }
            }
            if (changesList.MasterBackup2PathChanged)
            {
                UpdateArchive("config --master BackupTwo=" + textBoxMasterBackup2.Text);
                Trace.WriteLine("MasterBackup2PathChanged");
                if (!returned)
                {
                    return;
                }
            }
            //textBoxMasterBackup2.Text;
            // changesList.MasterBackup2Path = true;


            if (changesList.DerivativePathChanged)
            {
                UpdateArchive("config --folders DerivativePath=" + textBoxDerivativePath.Text);
                Trace.WriteLine("DerivativePathChanged");
                if (!returned)
                {
                    return;
                }
            }
            if (changesList.DeivativeBackup1EnabledChanged)
            {
                UpdateArchive("config --derivative BackupOneEnabled=" + isChecked(checkBoxDeivativeBackup1Enabled.Checked));
                Trace.WriteLine("DeivativeBackup1EnabledChanged");
                if (!returned)
                {
                    return;
                }
            }
            //textBoxDerivativeBackup1.Text;
            //changesList.DerivativeBackup1Path = true;
            if (changesList.DerivativeBackup1PathChanged)
            {
                UpdateArchive("config --derivative BackupOne=" + textBoxDerivativeBackup1.Text);
                Trace.WriteLine("DerivativeBackup1PathChanged");
                if (!returned)
                {
                    return;
                }
            }

            if (changesList.DeivativeBackup2EnabledChanged)
            {
                UpdateArchive("config --derivative BackupTwoEnabled=" + isChecked(checkBoxDeivativeBackup2Enabled.Checked));
                Trace.WriteLine("DeivativeBackup2EnabledChanged");
                if (!returned)
                {
                    return;
                }
            }
            //textBoxDerivativeBackup2.Text;
            //changesList.DerivativeBackup2Path = true;
            if (changesList.DerivativeBackup2PathChanged)
            {
                UpdateArchive("config --derivative BackupTwo=" + textBoxDerivativeBackup2.Text);
                Trace.WriteLine("DerivativeBackup2PathChanged");
                if (!returned)
                {
                    return;
                }
            }

            if (changesList.UserSpaceLocationChanged)
            {
                UpdateArchive("config --folders UserspacePath=" + textBoxUserSpaceLocation.Text);
                Trace.WriteLine("UserSpaceLocationChanged");
                if (!returned)
                {
                    return;
                }
            }
            if (changesList.WorkspaceEnabledChanged)
            {

                UpdateArchive("config --general WorkspaceOn=" + isChecked(checkBoxWorkspaceOn.Checked));
                Trace.WriteLine("WorkspaceEnabledChanged");
                if (!returned)
                {
                    return;
                }
            }
            if (changesList.WorkspaceCheckoutChanged)
            {
                UpdateArchive("config --general AutoCheckoutOn=" + isChecked(checkBoxEnableAutoCheckout.Checked));
                Trace.WriteLine("WorkspaceCheckoutChanged");
                if (!returned)
                {
                    return;
                }
            }

            if (changesList.WWWEnabledChanged)
            {
                UpdateArchive("config --general WWWCatalogue=" + isChecked(checkBoxWWWOn.Checked));
                Trace.WriteLine("WWWEnabledChanged");
                if (!returned)
                {
                    return;
                }
            }
            if (changesList.PicturesEnabledChanged)
            {
                UpdateArchive("config --general FileCatalogue=" + isChecked(checkBoxPicturesOn.Checked));
                Trace.WriteLine("PicturesEnabledChanged");
                if (!returned)
                {
                    return;
                }

            }
        }

        private void FinalPage_Load(object sender, EventArgs e)
        {
            Trace.WriteLine("FinalPage_Load");
        }

        private void wpApply_Leave(object sender, EventArgs e)
        {
            /*
            Trace.WriteLine("wpApply_Leave");
            if (MessageBox.Show(this,
                "Unapplied changes? Are you sure you want to close this?",
                "Wizard Cancelled", MessageBoxButtons.YesNo
                ) == DialogResult.Yes)
            {
                ImgArchiveWizard.Next();
                //e.Cancel = true;
            }
            */
        }



        private void wpApply_CloseFromNext(object sender, Wizard.PageEventArgs e)
        {
            Trace.WriteLine("wpApply_CloseFromNext");
            if (isChanges())
            {
                if (MessageBox.Show(this,
                    "Unapplied changes? Are you sure you want to close this?",
                    "Unsaved Changes", MessageBoxButtons.YesNo
                    ) == DialogResult.No)
                {
                    e.Page = wpApply;
                }
            }

        }

        private bool isChanges()
        {
            bool res = false;
            if (string.Compare(textBoxMasterPath.Text, textBoxMasterLocation.Text) != 0)
            {
                changesList.MasterPathChanged = true;
                res = true;
            }
            if (checkBoxMasterBackup1Enabled.Checked != checkBoxMasterEnableBackup1.Checked)
            {
                changesList.MasterBackup1EnabledChanged = true;
                res = true;
            }
            //textBoxMasterBackup1.Text;
            // changesList.MasterBackup1Path = true;
            if (checkBoxMasterBackup2Enabled.Checked != checkBoxMasterEnableBackup2.Checked)
            {
                changesList.MasterBackup2EnabledChanged = true;
                res = true;
            }
            //textBoxMasterBackup2.Text;
            // changesList.MasterBackup2Path = true;

            if (string.Compare(textBoxDerivativePath.Text, textBoxDerivativeLocation.Text) != 0)
            {
                changesList.DerivativePathChanged = true;
                res = true;
            }

            if (checkBoxDeivativeBackup1Enabled.Checked != checkBoxDerivativeBackup1.Checked)
            {
                changesList.DeivativeBackup1EnabledChanged = true;
                res = true;
            }
            //textBoxDerivativeBackup1.Text;
            //changesList.DerivativeBackup1Path = true;


            if (checkBoxDeivativeBackup2Enabled.Checked != checkBoxDerivativeBackup2.Checked)
            {
                changesList.DeivativeBackup2EnabledChanged = true;
                res = true;
            }
            //textBoxDerivativeBackup2.Text;
            //changesList.DerivativeBackup2Path = true;

            if (string.Compare(textBoxUserSpaceLocation.Text, textBoxUserSpacePath.Text) != 0)
            {
                changesList.UserSpaceLocationChanged = true;
                res = true;
            }
            if (checkBoxWorkspaceEnabled.Checked != checkBoxWorkspaceOn.Checked)
            {
                changesList.WorkspaceEnabledChanged = true;
                res = true;
            }


            if (checkBoxWorkspaceCheckout.Checked != checkBoxEnableAutoCheckout.Checked)
            {
                changesList.WorkspaceCheckoutChanged = true;
                res = true;
            }

            if (checkBoxWWWEnabled.Checked != checkBoxWWWOn.Checked)
            {
                changesList.WWWEnabledChanged = true;
                res = true;
            }

            if (checkBoxPicturesEnabled.Checked != checkBoxPicturesOn.Checked)
            {
                changesList.PicturesEnabledChanged = true;
                res = true;
            }
            return res;
        }

        private void ImgArchiveWizard_Load(object sender, EventArgs e)
        {

        }

        private void infoContainer1_Load(object sender, EventArgs e)
        {

        }
    }
}

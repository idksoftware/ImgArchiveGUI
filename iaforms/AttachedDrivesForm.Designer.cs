namespace iaforms
{
    partial class AttachedDrivesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AttachedDrivesForm));
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            groupBoxImport = new GroupBox();
            buttonScanDrfve = new Button();
            progressBarDriveProgress = new ProgressBar();
            labelStatus = new Label();
            label1 = new Label();
            listViewImportFiles = new ListView();
            columnHeaderDrives = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            columnHeaderAvailableFreeSpace = new ColumnHeader();
            contextMenuStripListView = new ContextMenuStrip(components);
            toolStripMenuItemProperties = new ToolStripMenuItem();
            toolStripMenuItemFolder = new ToolStripMenuItem();
            toolStripMenuItemExplorer = new ToolStripMenuItem();
            buttonProperties = new Button();
            buttonDone = new Button();
            buttonCheckIn = new Button();
            folderBrowserDialog = new FolderBrowserDialog();
            backgroundWorkerAddDrives = new System.ComponentModel.BackgroundWorker();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxImport.SuspendLayout();
            contextMenuStripListView.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(92, 25);
            Titlelabel.Margin = new Padding(2, 0, 2, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(195, 29);
            Titlelabel.TabIndex = 23;
            Titlelabel.Text = "Attached Drives";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(20, 25);
            pictureBox1.Margin = new Padding(4, 6, 4, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 58);
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // groupBoxImport
            // 
            groupBoxImport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxImport.Controls.Add(buttonScanDrfve);
            groupBoxImport.Controls.Add(progressBarDriveProgress);
            groupBoxImport.Controls.Add(labelStatus);
            groupBoxImport.Controls.Add(label1);
            groupBoxImport.Controls.Add(listViewImportFiles);
            groupBoxImport.Controls.Add(buttonProperties);
            groupBoxImport.Location = new Point(20, 121);
            groupBoxImport.Margin = new Padding(4, 6, 4, 6);
            groupBoxImport.Name = "groupBoxImport";
            groupBoxImport.Padding = new Padding(4, 6, 4, 6);
            groupBoxImport.RightToLeft = RightToLeft.No;
            groupBoxImport.Size = new Size(922, 971);
            groupBoxImport.TabIndex = 21;
            groupBoxImport.TabStop = false;
            groupBoxImport.Text = "Drives attached to this machine.";
            // 
            // buttonScanDrfve
            // 
            buttonScanDrfve.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonScanDrfve.Location = new Point(710, 888);
            buttonScanDrfve.Margin = new Padding(4, 6, 4, 6);
            buttonScanDrfve.Name = "buttonScanDrfve";
            buttonScanDrfve.Size = new Size(158, 42);
            buttonScanDrfve.TabIndex = 45;
            buttonScanDrfve.Text = "Scan Drive";
            buttonScanDrfve.UseVisualStyleBackColor = true;
            buttonScanDrfve.Click += buttonScanDrfve_Click;
            // 
            // progressBarDriveProgress
            // 
            progressBarDriveProgress.Location = new Point(12, 833);
            progressBarDriveProgress.Margin = new Padding(4);
            progressBarDriveProgress.Name = "progressBarDriveProgress";
            progressBarDriveProgress.Size = new Size(856, 36);
            progressBarDriveProgress.TabIndex = 44;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(80, 879);
            labelStatus.Margin = new Padding(2, 0, 2, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(90, 25);
            labelStatus.TabIndex = 43;
            labelStatus.Text = "initialising";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 879);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(64, 25);
            label1.TabIndex = 42;
            label1.Text = "Status:";
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewImportFiles.Columns.AddRange(new ColumnHeader[] { columnHeaderDrives, columnHeaderType, columnHeaderSize, columnHeaderAvailableFreeSpace });
            listViewImportFiles.ContextMenuStrip = contextMenuStripListView;
            listViewImportFiles.FullRowSelect = true;
            listViewImportFiles.Location = new Point(12, 100);
            listViewImportFiles.Margin = new Padding(50, 39, 50, 58);
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new Size(856, 715);
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = View.Details;
            listViewImportFiles.Click += listViewImportFiles_Click;
            listViewImportFiles.DoubleClick += listViewImportFiles_DoubleClick;
            // 
            // columnHeaderDrives
            // 
            columnHeaderDrives.Text = "Drives";
            columnHeaderDrives.Width = 150;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Type";
            columnHeaderType.Width = 120;
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Size";
            columnHeaderSize.Width = 100;
            // 
            // columnHeaderAvailableFreeSpace
            // 
            columnHeaderAvailableFreeSpace.Text = "Available Free Space";
            columnHeaderAvailableFreeSpace.Width = 183;
            // 
            // contextMenuStripListView
            // 
            contextMenuStripListView.ImageScalingSize = new Size(20, 20);
            contextMenuStripListView.Items.AddRange(new ToolStripItem[] { toolStripMenuItemProperties, toolStripMenuItemFolder, toolStripMenuItemExplorer });
            contextMenuStripListView.Name = "contextMenuStripListView";
            contextMenuStripListView.Size = new Size(165, 100);
            // 
            // toolStripMenuItemProperties
            // 
            toolStripMenuItemProperties.Name = "toolStripMenuItemProperties";
            toolStripMenuItemProperties.Size = new Size(164, 32);
            toolStripMenuItemProperties.Text = "Properties";
            toolStripMenuItemProperties.Click += toolStripMenuItemProperties_Click;
            // 
            // toolStripMenuItemFolder
            // 
            toolStripMenuItemFolder.Name = "toolStripMenuItemFolder";
            toolStripMenuItemFolder.Size = new Size(164, 32);
            toolStripMenuItemFolder.Text = "Folder";
            toolStripMenuItemFolder.Click += toolStripMenuItemFolder_Click;
            // 
            // toolStripMenuItemExplorer
            // 
            toolStripMenuItemExplorer.Name = "toolStripMenuItemExplorer";
            toolStripMenuItemExplorer.Size = new Size(164, 32);
            toolStripMenuItemExplorer.Text = "Explorer";
            toolStripMenuItemExplorer.Click += toolStripMenuItemExplorer_Click;
            // 
            // buttonProperties
            // 
            buttonProperties.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonProperties.Location = new Point(510, 888);
            buttonProperties.Margin = new Padding(4, 6, 4, 6);
            buttonProperties.Name = "buttonProperties";
            buttonProperties.Size = new Size(158, 42);
            buttonProperties.TabIndex = 12;
            buttonProperties.Text = "Properties";
            buttonProperties.UseVisualStyleBackColor = true;
            buttonProperties.Click += buttonProperties_Click;
            // 
            // buttonDone
            // 
            buttonDone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone.Location = new Point(-119, 1126);
            buttonDone.Margin = new Padding(4, 6, 4, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(131, 56);
            buttonDone.TabIndex = 11;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // buttonCheckIn
            // 
            buttonCheckIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCheckIn.Location = new Point(800, 1136);
            buttonCheckIn.Margin = new Padding(4, 6, 4, 6);
            buttonCheckIn.Name = "buttonCheckIn";
            buttonCheckIn.Size = new Size(142, 42);
            buttonCheckIn.TabIndex = 10;
            buttonCheckIn.Text = "Done";
            buttonCheckIn.UseVisualStyleBackColor = true;
            // 
            // backgroundWorkerAddDrives
            // 
            backgroundWorkerAddDrives.DoWork += backgroundWorkerAddDrives_DoWork;
            backgroundWorkerAddDrives.ProgressChanged += backgroundWorkerAddDrives_ProgressChanged;
            backgroundWorkerAddDrives.RunWorkerCompleted += backgroundWorkerAddDrives_RunWorkerCompleted;
            // 
            // label2
            // 
            label2.Location = new Point(312, 28);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(608, 87);
            label2.TabIndex = 24;
            label2.Text = "This shows all the Drives attacked to you system. Use this to scan drivees for images.";
            // 
            // AttachedDrivesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 1219);
            Controls.Add(label2);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Controls.Add(buttonCheckIn);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxImport);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 4, 2, 4);
            Name = "AttachedDrivesForm";
            Text = "Attached Drives";
            Load += AttachedDrivesForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxImport.ResumeLayout(false);
            groupBoxImport.PerformLayout();
            contextMenuStripListView.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBoxImport;
        private System.Windows.Forms.ListView listViewImportFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderDrives;
        private System.Windows.Forms.ColumnHeader columnHeaderType;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonProperties;
        private System.Windows.Forms.Button buttonCheckIn;
        private System.Windows.Forms.ColumnHeader columnHeaderAvailableFreeSpace;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private ContextMenuStrip contextMenuStripListView;
        private ToolStripMenuItem toolStripMenuItemProperties;
        private ToolStripMenuItem toolStripMenuItemFolder;
        private ToolStripMenuItem toolStripMenuItemExplorer;
        private Label labelStatus;
        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorkerAddDrives;
        private ProgressBar progressBarDriveProgress;
        private Label label2;
        private Button buttonScanDrfve;
    }
}
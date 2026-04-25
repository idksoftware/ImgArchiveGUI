namespace iaforms
{
    partial class ImportQueueForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportQueueForm));
            label8 = new Label();
            labelTitle = new Label();
            pictureBox1 = new PictureBox();
            buttonAddfolders = new Button();
            buttonBulkMetadata = new Button();
            buttonDone = new Button();
            folderBrowserDialog = new FolderBrowserDialog();
            groupBox2 = new GroupBox();
            buttonMetadata = new Button();
            buttonJounal = new Button();
            buttonErrors = new Button();
            buttonWarnings = new Button();
            labelFilesAndFolders = new Label();
            labelStage = new Label();
            labelOutput = new Label();
            buttonStop = new Button();
            buttonStart = new Button();
            label2 = new Label();
            listViewImportFiles = new ListView();
            columnHeaderId = new ColumnHeader();
            columnHeaderFolder = new ColumnHeader();
            columnHeaderStatus = new ColumnHeader();
            contextMenuStripImportQueue = new ContextMenuStrip(components);
            toolStripMenuItemDelete = new ToolStripMenuItem();
            toolStripMenuItemProperties = new ToolStripMenuItem();
            imageListImportQueueList = new ImageList(components);
            backgroundWorkerImport = new System.ComponentModel.BackgroundWorker();
            timerImportRun = new System.Windows.Forms.Timer(components);
            buttonAttachedDrives = new Button();
            timerFileUpdate = new System.Windows.Forms.Timer(components);
            columnHeaderProperties = new ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            contextMenuStripImportQueue.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new Point(62, 38);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(388, 47);
            label8.TabIndex = 14;
            label8.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(59, 9);
            labelTitle.Margin = new Padding(2, 0, 2, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(144, 28);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Import Queue";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ImgArchive;
            pictureBox1.Location = new Point(9, 9);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 49);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // buttonAddfolders
            // 
            buttonAddfolders.Location = new Point(21, 764);
            buttonAddfolders.Margin = new Padding(2);
            buttonAddfolders.Name = "buttonAddfolders";
            buttonAddfolders.Size = new Size(154, 34);
            buttonAddfolders.TabIndex = 18;
            buttonAddfolders.Text = "Add image folders";
            buttonAddfolders.UseVisualStyleBackColor = true;
            buttonAddfolders.Click += buttonAddfolders_Click;
            // 
            // buttonBulkMetadata
            // 
            buttonBulkMetadata.Location = new Point(676, 593);
            buttonBulkMetadata.Margin = new Padding(2);
            buttonBulkMetadata.Name = "buttonBulkMetadata";
            buttonBulkMetadata.Size = new Size(150, 34);
            buttonBulkMetadata.TabIndex = 17;
            buttonBulkMetadata.Text = "Metadata Template";
            buttonBulkMetadata.UseVisualStyleBackColor = true;
            buttonBulkMetadata.Click += buttonBulkMetadata_Click;
            // 
            // buttonDone
            // 
            buttonDone.DialogResult = DialogResult.OK;
            buttonDone.Location = new Point(913, 764);
            buttonDone.Margin = new Padding(2);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(99, 34);
            buttonDone.TabIndex = 19;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonMetadata);
            groupBox2.Controls.Add(buttonJounal);
            groupBox2.Controls.Add(buttonErrors);
            groupBox2.Controls.Add(buttonWarnings);
            groupBox2.Controls.Add(labelFilesAndFolders);
            groupBox2.Controls.Add(buttonBulkMetadata);
            groupBox2.Controls.Add(labelStage);
            groupBox2.Controls.Add(labelOutput);
            groupBox2.Controls.Add(buttonStop);
            groupBox2.Controls.Add(buttonStart);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(listViewImportFiles);
            groupBox2.Location = new Point(21, 101);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(991, 642);
            groupBox2.TabIndex = 20;
            groupBox2.TabStop = false;
            groupBox2.Text = "Import Queue";
            // 
            // buttonMetadata
            // 
            buttonMetadata.Location = new Point(493, 593);
            buttonMetadata.Margin = new Padding(2);
            buttonMetadata.Name = "buttonMetadata";
            buttonMetadata.Size = new Size(150, 34);
            buttonMetadata.TabIndex = 26;
            buttonMetadata.Text = "Metadata";
            buttonMetadata.UseVisualStyleBackColor = true;
            buttonMetadata.Click += buttonMetadata_Click;
            // 
            // buttonJounal
            // 
            buttonJounal.Location = new Point(846, 593);
            buttonJounal.Margin = new Padding(2);
            buttonJounal.Name = "buttonJounal";
            buttonJounal.Size = new Size(130, 34);
            buttonJounal.TabIndex = 25;
            buttonJounal.Text = "Import Jounals";
            buttonJounal.UseVisualStyleBackColor = true;
            buttonJounal.Click += buttonJounal_Click;
            // 
            // buttonErrors
            // 
            buttonErrors.Location = new Point(21, 430);
            buttonErrors.Margin = new Padding(2);
            buttonErrors.Name = "buttonErrors";
            buttonErrors.Size = new Size(130, 34);
            buttonErrors.TabIndex = 24;
            buttonErrors.Text = "Errors";
            buttonErrors.UseVisualStyleBackColor = true;
            buttonErrors.Visible = false;
            buttonErrors.Click += buttonErrors_Click;
            // 
            // buttonWarnings
            // 
            buttonWarnings.Location = new Point(163, 430);
            buttonWarnings.Margin = new Padding(2);
            buttonWarnings.Name = "buttonWarnings";
            buttonWarnings.Size = new Size(130, 34);
            buttonWarnings.TabIndex = 23;
            buttonWarnings.Text = "Warnings";
            buttonWarnings.UseVisualStyleBackColor = true;
            buttonWarnings.Visible = false;
            buttonWarnings.Click += buttonWarnings_Click;
            // 
            // labelFilesAndFolders
            // 
            labelFilesAndFolders.AutoSize = true;
            labelFilesAndFolders.Enabled = false;
            labelFilesAndFolders.Location = new Point(21, 508);
            labelFilesAndFolders.Margin = new Padding(2, 0, 2, 0);
            labelFilesAndFolders.Name = "labelFilesAndFolders";
            labelFilesAndFolders.Size = new Size(77, 20);
            labelFilesAndFolders.TabIndex = 22;
            labelFilesAndFolders.Text = "initialising";
            labelFilesAndFolders.Visible = false;
            // 
            // labelStage
            // 
            labelStage.AutoSize = true;
            labelStage.Enabled = false;
            labelStage.Location = new Point(21, 482);
            labelStage.Margin = new Padding(2, 0, 2, 0);
            labelStage.Name = "labelStage";
            labelStage.Size = new Size(77, 20);
            labelStage.TabIndex = 21;
            labelStage.Text = "initialising";
            labelStage.Visible = false;
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.Enabled = false;
            labelOutput.Location = new Point(21, 534);
            labelOutput.Margin = new Padding(2, 0, 2, 0);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(77, 20);
            labelOutput.TabIndex = 20;
            labelOutput.Text = "initialising";
            labelOutput.Visible = false;
            labelOutput.Click += labelOutput_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(764, 437);
            buttonStop.Margin = new Padding(2);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(99, 34);
            buttonStop.TabIndex = 19;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(876, 437);
            buttonStart.Margin = new Padding(2);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(99, 34);
            buttonStart.TabIndex = 18;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label2
            // 
            label2.Location = new Point(84, 35);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(388, 47);
            label2.TabIndex = 15;
            label2.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderFolder, columnHeaderStatus, columnHeaderProperties });
            listViewImportFiles.ContextMenuStrip = contextMenuStripImportQueue;
            listViewImportFiles.FullRowSelect = true;
            listViewImportFiles.Location = new Point(18, 96);
            listViewImportFiles.Margin = new Padding(2);
            listViewImportFiles.MultiSelect = false;
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new Size(958, 322);
            listViewImportFiles.StateImageList = imageListImportQueueList;
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = View.Details;
            listViewImportFiles.Click += listViewImportFiles_Click;
            // 
            // columnHeaderId
            // 
            columnHeaderId.Text = "Id";
            // 
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "Folder";
            columnHeaderFolder.Width = 350;
            // 
            // columnHeaderStatus
            // 
            columnHeaderStatus.Text = "Status";
            columnHeaderStatus.Width = 100;
            // 
            // contextMenuStripImportQueue
            // 
            contextMenuStripImportQueue.ImageScalingSize = new Size(24, 24);
            contextMenuStripImportQueue.Items.AddRange(new ToolStripItem[] { toolStripMenuItemDelete, toolStripMenuItemProperties });
            contextMenuStripImportQueue.Name = "contextMenuStripImportQueue";
            contextMenuStripImportQueue.Size = new Size(146, 52);
            contextMenuStripImportQueue.ItemClicked += contextMenuStripImportQueue_ItemClicked;
            // 
            // toolStripMenuItemDelete
            // 
            toolStripMenuItemDelete.Name = "toolStripMenuItemDelete";
            toolStripMenuItemDelete.Size = new Size(145, 24);
            toolStripMenuItemDelete.Text = "Remove";
            // 
            // toolStripMenuItemProperties
            // 
            toolStripMenuItemProperties.Name = "toolStripMenuItemProperties";
            toolStripMenuItemProperties.Size = new Size(145, 24);
            toolStripMenuItemProperties.Text = "Properties";
            toolStripMenuItemProperties.Click += toolStripMenuItemProperties_Click;
            // 
            // imageListImportQueueList
            // 
            imageListImportQueueList.ColorDepth = ColorDepth.Depth32Bit;
            imageListImportQueueList.ImageStream = (ImageListStreamer)resources.GetObject("imageListImportQueueList.ImageStream");
            imageListImportQueueList.TransparentColor = Color.Transparent;
            imageListImportQueueList.Images.SetKeyName(0, "checkout64.bmp");
            imageListImportQueueList.Images.SetKeyName(1, "notCheckout64.bmp");
            // 
            // backgroundWorkerImport
            // 
            backgroundWorkerImport.DoWork += backgroundWorkerImport_DoWork;
            // 
            // timerImportRun
            // 
            timerImportRun.Tick += timerImportRun_Tick;
            // 
            // buttonAttachedDrives
            // 
            buttonAttachedDrives.Location = new Point(198, 764);
            buttonAttachedDrives.Margin = new Padding(2);
            buttonAttachedDrives.Name = "buttonAttachedDrives";
            buttonAttachedDrives.Size = new Size(154, 34);
            buttonAttachedDrives.TabIndex = 21;
            buttonAttachedDrives.Text = "Attached Drives";
            buttonAttachedDrives.UseVisualStyleBackColor = true;
            buttonAttachedDrives.Click += buttonAttachedDrives_Click;
            // 
            // timerFileUpdate
            // 
            timerFileUpdate.Interval = 1000;
            timerFileUpdate.Tick += timerFileUpdate_Tick;
            // 
            // columnHeaderProperties
            // 
            columnHeaderProperties.Text = "Properties";
            columnHeaderProperties.Width = 260;
            // 
            // ImportQueueForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 818);
            Controls.Add(buttonAttachedDrives);
            Controls.Add(groupBox2);
            Controls.Add(buttonDone);
            Controls.Add(buttonAddfolders);
            Controls.Add(label8);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "ImportQueueForm";
            Text = "ImgArchive - Folder Import";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            contextMenuStripImportQueue.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonBulkMetadata;
        private System.Windows.Forms.Button buttonAddfolders;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView listViewImportFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderId;
        private System.Windows.Forms.ColumnHeader columnHeaderFolder;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.ImageList imageListImportQueueList;
        private System.ComponentModel.BackgroundWorker backgroundWorkerImport;
        private System.Windows.Forms.Timer timerImportRun;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripImportQueue;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDelete;
        private System.Windows.Forms.Label labelOutput;
        private System.Windows.Forms.Label labelStage;
        private System.Windows.Forms.Label labelFilesAndFolders;
        private System.Windows.Forms.Button buttonErrors;
        private System.Windows.Forms.Button buttonWarnings;
        private ColumnHeader columnHeaderStatus;
        private Button buttonJounal;
        private Button buttonAttachedDrives;
        private System.Windows.Forms.Timer timerFileUpdate;
        private Button buttonMetadata;
        private ToolStripMenuItem toolStripMenuItemProperties;
        private ColumnHeader columnHeaderProperties;
    }
}
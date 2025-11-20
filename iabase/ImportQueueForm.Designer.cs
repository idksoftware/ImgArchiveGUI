namespace iabase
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
            imageListImportQueueList = new ImageList(components);
            backgroundWorkerImport = new System.ComponentModel.BackgroundWorker();
            timerImportRun = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            contextMenuStripImportQueue.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new Point(78, 47);
            label8.Name = "label8";
            label8.Size = new Size(485, 59);
            label8.TabIndex = 14;
            label8.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(74, 11);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(175, 32);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Import Queue";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ImgArchive;
            pictureBox1.Location = new Point(11, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 61);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // buttonAddfolders
            // 
            buttonAddfolders.Location = new Point(544, 872);
            buttonAddfolders.Name = "buttonAddfolders";
            buttonAddfolders.Size = new Size(124, 43);
            buttonAddfolders.TabIndex = 18;
            buttonAddfolders.Text = "Add folders";
            buttonAddfolders.UseVisualStyleBackColor = true;
            buttonAddfolders.Click += buttonAddfolders_Click;
            // 
            // buttonBulkMetadata
            // 
            buttonBulkMetadata.Location = new Point(26, 874);
            buttonBulkMetadata.Name = "buttonBulkMetadata";
            buttonBulkMetadata.Size = new Size(187, 42);
            buttonBulkMetadata.TabIndex = 17;
            buttonBulkMetadata.Text = "Bulk Metadata";
            buttonBulkMetadata.UseVisualStyleBackColor = true;
            buttonBulkMetadata.Click += buttonBulkMetadata_Click;
            // 
            // buttonDone
            // 
            buttonDone.DialogResult = DialogResult.OK;
            buttonDone.Location = new Point(695, 872);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(124, 43);
            buttonDone.TabIndex = 19;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(buttonErrors);
            groupBox2.Controls.Add(buttonWarnings);
            groupBox2.Controls.Add(labelFilesAndFolders);
            groupBox2.Controls.Add(labelStage);
            groupBox2.Controls.Add(labelOutput);
            groupBox2.Controls.Add(buttonStop);
            groupBox2.Controls.Add(buttonStart);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(listViewImportFiles);
            groupBox2.Location = new Point(26, 126);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(793, 727);
            groupBox2.TabIndex = 20;
            groupBox2.TabStop = false;
            groupBox2.Text = "Import Queue";
            // 
            // buttonErrors
            // 
            buttonErrors.Location = new Point(416, 658);
            buttonErrors.Name = "buttonErrors";
            buttonErrors.Size = new Size(163, 43);
            buttonErrors.TabIndex = 24;
            buttonErrors.Text = "Errors";
            buttonErrors.UseVisualStyleBackColor = true;
            buttonErrors.Visible = false;
            buttonErrors.Click += buttonErrors_Click;
            // 
            // buttonWarnings
            // 
            buttonWarnings.Location = new Point(610, 658);
            buttonWarnings.Name = "buttonWarnings";
            buttonWarnings.Size = new Size(163, 43);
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
            labelFilesAndFolders.Location = new Point(22, 610);
            labelFilesAndFolders.Name = "labelFilesAndFolders";
            labelFilesAndFolders.Size = new Size(90, 25);
            labelFilesAndFolders.TabIndex = 22;
            labelFilesAndFolders.Text = "initialising";
            labelFilesAndFolders.Visible = false;
            // 
            // labelStage
            // 
            labelStage.AutoSize = true;
            labelStage.Enabled = false;
            labelStage.Location = new Point(22, 581);
            labelStage.Name = "labelStage";
            labelStage.Size = new Size(90, 25);
            labelStage.TabIndex = 21;
            labelStage.Text = "initialising";
            labelStage.Visible = false;
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.Enabled = false;
            labelOutput.Location = new Point(22, 635);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(90, 25);
            labelOutput.TabIndex = 20;
            labelOutput.Text = "initialising";
            labelOutput.Visible = false;
            labelOutput.Click += labelOutput_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(492, 562);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(124, 43);
            buttonStop.TabIndex = 19;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(649, 562);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(124, 43);
            buttonStart.TabIndex = 18;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label2
            // 
            label2.Location = new Point(105, 44);
            label2.Name = "label2";
            label2.Size = new Size(485, 59);
            label2.TabIndex = 15;
            label2.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderFolder, columnHeaderStatus });
            listViewImportFiles.ContextMenuStrip = contextMenuStripImportQueue;
            listViewImportFiles.FullRowSelect = true;
            listViewImportFiles.Location = new Point(22, 120);
            listViewImportFiles.Margin = new Padding(2);
            listViewImportFiles.MultiSelect = false;
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new Size(752, 402);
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
            contextMenuStripImportQueue.Items.AddRange(new ToolStripItem[] { toolStripMenuItemDelete });
            contextMenuStripImportQueue.Name = "contextMenuStripImportQueue";
            contextMenuStripImportQueue.Size = new Size(149, 36);
            contextMenuStripImportQueue.ItemClicked += contextMenuStripImportQueue_ItemClicked;
            // 
            // toolStripMenuItemDelete
            // 
            toolStripMenuItemDelete.Name = "toolStripMenuItemDelete";
            toolStripMenuItemDelete.Size = new Size(148, 32);
            toolStripMenuItemDelete.Text = "Remove";
            // 
            // imageListImportQueueList
            // 
            imageListImportQueueList.ColorDepth = ColorDepth.Depth32Bit;
            imageListImportQueueList.ImageSize = new Size(16, 16);
            imageListImportQueueList.TransparentColor = Color.Transparent;
            // 
            // backgroundWorkerImport
            // 
            backgroundWorkerImport.DoWork += backgroundWorkerImport_DoWork;
            // 
            // timerImportRun
            // 
            timerImportRun.Tick += timerImportRun_Tick;
            // 
            // ImportQueueForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(846, 928);
            Controls.Add(groupBox2);
            Controls.Add(buttonDone);
            Controls.Add(buttonAddfolders);
            Controls.Add(buttonBulkMetadata);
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
    }
}
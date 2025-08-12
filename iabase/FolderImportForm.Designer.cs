namespace iabase
{
    partial class FolderImportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FolderImportForm));
            label8 = new Label();
            labelTitle = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            label1 = new Label();
            importFolder = new TextBox();
            buttonBrowse = new Button();
            buttonQueue = new Button();
            buttonBulkMetadata = new Button();
            button2 = new Button();
            folderBrowserDialog = new FolderBrowserDialog();
            groupBox2 = new GroupBox();
            button3 = new Button();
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
            contextMenuStripImportQueue = new ContextMenuStrip(components);
            toolStripMenuItemDelete = new ToolStripMenuItem();
            imageListImportQueueList = new ImageList(components);
            backgroundWorkerImport = new System.ComponentModel.BackgroundWorker();
            timerImportRun = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            contextMenuStripImportQueue.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new Point(94, 56);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(582, 71);
            label8.TabIndex = 14;
            label8.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(89, 13);
            labelTitle.Margin = new Padding(4, 0, 4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(200, 38);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Folder Import";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 13);
            pictureBox1.Margin = new Padding(4, 4, 4, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(68, 73);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(importFolder);
            groupBox1.Controls.Add(buttonBrowse);
            groupBox1.Controls.Add(buttonQueue);
            groupBox1.Location = new Point(43, 155);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(940, 212);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Folder Import";
            // 
            // label1
            // 
            label1.Location = new Point(13, 132);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(524, 71);
            label1.TabIndex = 20;
            label1.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // importFolder
            // 
            importFolder.Location = new Point(14, 71);
            importFolder.Margin = new Padding(2);
            importFolder.Name = "importFolder";
            importFolder.Size = new Size(897, 35);
            importFolder.TabIndex = 18;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(778, 126);
            buttonBrowse.Margin = new Padding(4, 4, 4, 4);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(149, 52);
            buttonBrowse.TabIndex = 17;
            buttonBrowse.Text = "Browse";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // buttonQueue
            // 
            buttonQueue.Location = new Point(545, 126);
            buttonQueue.Margin = new Padding(4, 4, 4, 4);
            buttonQueue.Name = "buttonQueue";
            buttonQueue.Size = new Size(149, 52);
            buttonQueue.TabIndex = 18;
            buttonQueue.Text = "Queue";
            buttonQueue.UseVisualStyleBackColor = true;
            buttonQueue.Click += buttonQueue_Click;
            // 
            // buttonBulkMetadata
            // 
            buttonBulkMetadata.Location = new Point(58, 1086);
            buttonBulkMetadata.Margin = new Padding(4, 4, 4, 4);
            buttonBulkMetadata.Name = "buttonBulkMetadata";
            buttonBulkMetadata.Size = new Size(224, 50);
            buttonBulkMetadata.TabIndex = 17;
            buttonBulkMetadata.Text = "Bulk Metadata";
            buttonBulkMetadata.UseVisualStyleBackColor = true;
            buttonBulkMetadata.Click += buttonBulkMetadata_Click;
            // 
            // button2
            // 
            button2.DialogResult = DialogResult.Cancel;
            button2.Location = new Point(834, 1064);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(149, 52);
            button2.TabIndex = 19;
            button2.Text = "Cancal";
            button2.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(buttonWarnings);
            groupBox2.Controls.Add(labelFilesAndFolders);
            groupBox2.Controls.Add(labelStage);
            groupBox2.Controls.Add(labelOutput);
            groupBox2.Controls.Add(buttonStop);
            groupBox2.Controls.Add(buttonStart);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(listViewImportFiles);
            groupBox2.Location = new Point(43, 407);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(940, 628);
            groupBox2.TabIndex = 20;
            groupBox2.TabStop = false;
            groupBox2.Text = "Import Queue";
            // 
            // button3
            // 
            button3.Location = new Point(498, 554);
            button3.Margin = new Padding(4, 4, 4, 4);
            button3.Name = "button3";
            button3.Size = new Size(196, 52);
            button3.TabIndex = 24;
            button3.Text = "Errors";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            // 
            // buttonWarnings
            // 
            buttonWarnings.Location = new Point(731, 554);
            buttonWarnings.Margin = new Padding(4, 4, 4, 4);
            buttonWarnings.Name = "buttonWarnings";
            buttonWarnings.Size = new Size(196, 52);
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
            labelFilesAndFolders.Location = new Point(26, 497);
            labelFilesAndFolders.Margin = new Padding(4, 0, 4, 0);
            labelFilesAndFolders.Name = "labelFilesAndFolders";
            labelFilesAndFolders.Size = new Size(106, 30);
            labelFilesAndFolders.TabIndex = 22;
            labelFilesAndFolders.Text = "initialising";
            labelFilesAndFolders.Visible = false;
            // 
            // labelStage
            // 
            labelStage.AutoSize = true;
            labelStage.Enabled = false;
            labelStage.Location = new Point(26, 462);
            labelStage.Margin = new Padding(4, 0, 4, 0);
            labelStage.Name = "labelStage";
            labelStage.Size = new Size(106, 30);
            labelStage.TabIndex = 21;
            labelStage.Text = "initialising";
            labelStage.Visible = false;
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.Enabled = false;
            labelOutput.Location = new Point(26, 527);
            labelOutput.Margin = new Padding(4, 0, 4, 0);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(106, 30);
            labelOutput.TabIndex = 20;
            labelOutput.Text = "initialising";
            labelOutput.Visible = false;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(589, 440);
            buttonStop.Margin = new Padding(4, 4, 4, 4);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(149, 52);
            buttonStop.TabIndex = 19;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(778, 440);
            buttonStart.Margin = new Padding(4, 4, 4, 4);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(149, 52);
            buttonStart.TabIndex = 18;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // label2
            // 
            label2.Location = new Point(126, 53);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(582, 71);
            label2.TabIndex = 15;
            label2.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Columns.AddRange(new ColumnHeader[] { columnHeaderId, columnHeaderFolder });
            listViewImportFiles.ContextMenuStrip = contextMenuStripImportQueue;
            listViewImportFiles.FullRowSelect = true;
            listViewImportFiles.Location = new Point(26, 144);
            listViewImportFiles.Margin = new Padding(2);
            listViewImportFiles.MultiSelect = false;
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new Size(885, 272);
            listViewImportFiles.StateImageList = imageListImportQueueList;
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = View.Details;
            // 
            // columnHeaderId
            // 
            columnHeaderId.Text = "Id";
            // 
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "Folder";
            columnHeaderFolder.Width = 256;
            // 
            // contextMenuStripImportQueue
            // 
            contextMenuStripImportQueue.ImageScalingSize = new Size(24, 24);
            contextMenuStripImportQueue.Items.AddRange(new ToolStripItem[] { toolStripMenuItemDelete });
            contextMenuStripImportQueue.Name = "contextMenuStripImportQueue";
            contextMenuStripImportQueue.Size = new Size(161, 40);
            // 
            // toolStripMenuItemDelete
            // 
            toolStripMenuItemDelete.Name = "toolStripMenuItemDelete";
            toolStripMenuItemDelete.Size = new Size(160, 36);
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
            // FolderImportForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1015, 1162);
            Controls.Add(groupBox2);
            Controls.Add(button2);
            Controls.Add(buttonBulkMetadata);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "FolderImportForm";
            Text = "ImgArchive - Folder Import";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox importFolder;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.Button buttonBulkMetadata;
        private System.Windows.Forms.Button buttonQueue;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.Label label1;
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
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button buttonWarnings;
    }
}
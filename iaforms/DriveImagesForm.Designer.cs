namespace iaforms
{
    partial class DriveImagesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DriveImagesForm));
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            labelTitle = new Label();
            groupBox1 = new GroupBox();
            buttonQueueFolder = new Button();
            listViewImportFiles = new ListView();
            columnHeaderFolder = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            columnHeaderDateModified = new ColumnHeader();
            contextMenuStripListView = new ContextMenuStrip(components);
            toolStripMenuItemExplorer = new ToolStripMenuItem();
            buttonRefresh = new Button();
            labelLastRefreshed = new Label();
            labelSixeOnDisk = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            contextMenuStripListView.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(88, 39);
            Titlelabel.Margin = new Padding(2, 0, 2, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(166, 29);
            Titlelabel.TabIndex = 29;
            Titlelabel.Text = "Drive Images";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(14, 18);
            pictureBox1.Margin = new Padding(4, 6, 4, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 58);
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(168, -113);
            labelTitle.Margin = new Padding(4, 0, 4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(109, 25);
            labelTitle.TabIndex = 97;
            labelTitle.Text = "Imagesdrive";
            labelTitle.TextAlign = ContentAlignment.MiddleRight;
            labelTitle.Click += label2_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(buttonQueueFolder);
            groupBox1.Controls.Add(listViewImportFiles);
            groupBox1.Location = new Point(32, 157);
            groupBox1.Margin = new Padding(2, 4, 2, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 4, 2, 4);
            groupBox1.Size = new Size(1124, 1000);
            groupBox1.TabIndex = 98;
            groupBox1.TabStop = false;
            groupBox1.Text = "Images found on this drive";
            // 
            // buttonQueueFolder
            // 
            buttonQueueFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonQueueFolder.Location = new Point(931, 928);
            buttonQueueFolder.Margin = new Padding(4, 6, 4, 6);
            buttonQueueFolder.Name = "buttonQueueFolder";
            buttonQueueFolder.Size = new Size(170, 42);
            buttonQueueFolder.TabIndex = 116;
            buttonQueueFolder.Text = "Queue Folder";
            buttonQueueFolder.UseVisualStyleBackColor = true;
            buttonQueueFolder.Click += buttonQueueFolder_Click;
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewImportFiles.Columns.AddRange(new ColumnHeader[] { columnHeaderFolder, columnHeaderSize, columnHeaderDateModified });
            listViewImportFiles.ContextMenuStrip = contextMenuStripListView;
            listViewImportFiles.Location = new Point(31, 66);
            listViewImportFiles.Margin = new Padding(50, 39, 50, 58);
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new Size(1070, 824);
            listViewImportFiles.TabIndex = 1;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = View.Details;
            // 
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "Folder";
            columnHeaderFolder.Width = 382;
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.DisplayIndex = 2;
            columnHeaderSize.Text = "Size";
            columnHeaderSize.Width = 100;
            // 
            // columnHeaderDateModified
            // 
            columnHeaderDateModified.DisplayIndex = 1;
            columnHeaderDateModified.Text = "Date modified";
            columnHeaderDateModified.Width = 150;
            // 
            // contextMenuStripListView
            // 
            contextMenuStripListView.ImageScalingSize = new Size(24, 24);
            contextMenuStripListView.Items.AddRange(new ToolStripItem[] { toolStripMenuItemExplorer });
            contextMenuStripListView.Name = "contextMenuStripListView";
            contextMenuStripListView.Size = new Size(149, 36);
            // 
            // toolStripMenuItemExplorer
            // 
            toolStripMenuItemExplorer.Name = "toolStripMenuItemExplorer";
            toolStripMenuItemExplorer.Size = new Size(148, 32);
            toolStripMenuItemExplorer.Text = "Explorer";
            toolStripMenuItemExplorer.Click += toolStripMenuItemExplorer_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRefresh.Location = new Point(1025, 1181);
            buttonRefresh.Margin = new Padding(4, 6, 4, 6);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(131, 42);
            buttonRefresh.TabIndex = 113;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            // 
            // labelLastRefreshed
            // 
            labelLastRefreshed.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelLastRefreshed.AutoSize = true;
            labelLastRefreshed.Location = new Point(50, 1198);
            labelLastRefreshed.Margin = new Padding(4, 0, 4, 0);
            labelLastRefreshed.Name = "labelLastRefreshed";
            labelLastRefreshed.Size = new Size(296, 25);
            labelLastRefreshed.TabIndex = 114;
            labelLastRefreshed.Text = "Last refreshed on 24/11/2024 16:45";
            labelLastRefreshed.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelSixeOnDisk
            // 
            labelSixeOnDisk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelSixeOnDisk.AutoSize = true;
            labelSixeOnDisk.Location = new Point(988, 111);
            labelSixeOnDisk.Margin = new Padding(4, 0, 4, 0);
            labelSixeOnDisk.Name = "labelSixeOnDisk";
            labelSixeOnDisk.Size = new Size(168, 25);
            labelSixeOnDisk.TabIndex = 115;
            labelSixeOnDisk.Text = "Size on disk 256 GB";
            labelSixeOnDisk.TextAlign = ContentAlignment.MiddleRight;
            labelSixeOnDisk.Click += labelSixeOnDisk_Click;
            // 
            // DriveImagesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 1256);
            Controls.Add(labelSixeOnDisk);
            Controls.Add(labelLastRefreshed);
            Controls.Add(labelTitle);
            Controls.Add(buttonRefresh);
            Controls.Add(groupBox1);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 4, 2, 4);
            Name = "DriveImagesForm";
            Text = "Images on New Volume (D:)";
            Load += DriveImagesForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            contextMenuStripListView.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListView listViewImportFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderDateModified;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderFolder;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label labelLastRefreshed;
        private System.Windows.Forms.Label labelSixeOnDisk;
        private ContextMenuStrip contextMenuStripListView;
        private ToolStripMenuItem toolStripMenuItemExplorer;
        private Button buttonQueueFolder;
    }
}
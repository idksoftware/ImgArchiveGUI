
namespace iaprop
{
    partial class MainPropertiesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainPropertiesForm));
            listViewImportFiles = new ListView();
            columnHeaderImage = new ColumnHeader();
            columnStatus = new ColumnHeader();
            columnHeaderDateModified = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            columnHeaderFolder = new ColumnHeader();
            contextMenuStripPropListBox = new ContextMenuStrip(components);
            toolStripMenuItemProp = new ToolStripMenuItem();
            toolStripMenuItemCheckin = new ToolStripMenuItem();
            toolStripMenuItemCheckout = new ToolStripMenuItem();
            imageListStatus = new ImageList(components);
            groupBoxImport = new GroupBox();
            buttonPictureImages = new Button();
            buttonWorkspace = new Button();
            buttonLog = new Button();
            buttonProperties = new Button();
            buttonImport = new Button();
            pictureBox1 = new PictureBox();
            Titlelabel = new Label();
            openPropertiesFileDialog = new OpenFileDialog();
            contextMenuStripPropListBox.SuspendLayout();
            groupBoxImport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewImportFiles.Columns.AddRange(new ColumnHeader[] { columnHeaderImage, columnStatus, columnHeaderDateModified, columnHeaderType, columnHeaderSize, columnHeaderFolder });
            listViewImportFiles.ContextMenuStrip = contextMenuStripPropListBox;
            listViewImportFiles.Location = new Point(14, 42);
            listViewImportFiles.Margin = new Padding(50, 39, 50, 58);
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new Size(1156, 612);
            listViewImportFiles.SmallImageList = imageListStatus;
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = View.Details;
            listViewImportFiles.DoubleClick += buttonProperties_Click;
            // 
            // columnHeaderImage
            // 
            columnHeaderImage.Text = "Image";
            columnHeaderImage.Width = 150;
            // 
            // columnStatus
            // 
            columnStatus.Text = "Status";
            // 
            // columnHeaderDateModified
            // 
            columnHeaderDateModified.Text = "Date modified";
            columnHeaderDateModified.Width = 150;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Type";
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Size";
            columnHeaderSize.Width = 80;
            // 
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "Folder";
            columnHeaderFolder.Width = 250;
            // 
            // contextMenuStripPropListBox
            // 
            contextMenuStripPropListBox.ImageScalingSize = new Size(24, 24);
            contextMenuStripPropListBox.Items.AddRange(new ToolStripItem[] { toolStripMenuItemProp, toolStripMenuItemCheckin, toolStripMenuItemCheckout });
            contextMenuStripPropListBox.Name = "contextMenuStripPropListBox";
            contextMenuStripPropListBox.Size = new Size(241, 133);
            contextMenuStripPropListBox.Text = "Properties";
            // 
            // toolStripMenuItemProp
            // 
            toolStripMenuItemProp.Name = "toolStripMenuItemProp";
            toolStripMenuItemProp.Size = new Size(240, 32);
            toolStripMenuItemProp.Text = "Properties";
            toolStripMenuItemProp.Click += toolStripMenuItemProp_Click;
            // 
            // toolStripMenuItemCheckin
            // 
            toolStripMenuItemCheckin.Name = "toolStripMenuItemCheckin";
            toolStripMenuItemCheckin.Size = new Size(240, 32);
            toolStripMenuItemCheckin.Text = "Check-in";
            toolStripMenuItemCheckin.Click += toolStripMenuItemCheckin_Click;
            // 
            // toolStripMenuItemCheckout
            // 
            toolStripMenuItemCheckout.Name = "toolStripMenuItemCheckout";
            toolStripMenuItemCheckout.Size = new Size(240, 32);
            toolStripMenuItemCheckout.Text = "Check-out";
            toolStripMenuItemCheckout.Click += toolStripMenuItemCheckout_Click;
            // 
            // imageListStatus
            // 
            imageListStatus.ColorDepth = ColorDepth.Depth8Bit;
            imageListStatus.ImageStream = (ImageListStreamer)resources.GetObject("imageListStatus.ImageStream");
            imageListStatus.TransparentColor = Color.Transparent;
            imageListStatus.Images.SetKeyName(0, "chkedin.bmp");
            imageListStatus.Images.SetKeyName(1, "chkedout.bmp");
            imageListStatus.Images.SetKeyName(2, "changed.bmp");
            // 
            // groupBoxImport
            // 
            groupBoxImport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxImport.Controls.Add(buttonPictureImages);
            groupBoxImport.Controls.Add(buttonWorkspace);
            groupBoxImport.Controls.Add(buttonLog);
            groupBoxImport.Controls.Add(buttonProperties);
            groupBoxImport.Controls.Add(listViewImportFiles);
            groupBoxImport.Controls.Add(buttonImport);
            groupBoxImport.Location = new Point(14, 101);
            groupBoxImport.Margin = new Padding(4, 6, 4, 6);
            groupBoxImport.Name = "groupBoxImport";
            groupBoxImport.Padding = new Padding(4, 6, 4, 6);
            groupBoxImport.RightToLeft = RightToLeft.No;
            groupBoxImport.Size = new Size(1188, 749);
            groupBoxImport.TabIndex = 9;
            groupBoxImport.TabStop = false;
            groupBoxImport.Text = "Selected items for Import";
            // 
            // buttonPictureImages
            // 
            buttonPictureImages.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonPictureImages.Location = new Point(564, 671);
            buttonPictureImages.Margin = new Padding(4, 6, 4, 6);
            buttonPictureImages.Name = "buttonPictureImages";
            buttonPictureImages.Size = new Size(208, 51);
            buttonPictureImages.TabIndex = 11;
            buttonPictureImages.Text = "picture Images";
            buttonPictureImages.UseVisualStyleBackColor = true;
            buttonPictureImages.Click += buttonPictureImages_Click;
            // 
            // buttonWorkspace
            // 
            buttonWorkspace.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonWorkspace.Location = new Point(798, 671);
            buttonWorkspace.Margin = new Padding(4, 6, 4, 6);
            buttonWorkspace.Name = "buttonWorkspace";
            buttonWorkspace.Size = new Size(208, 51);
            buttonWorkspace.TabIndex = 10;
            buttonWorkspace.Text = "workspace Images";
            buttonWorkspace.UseVisualStyleBackColor = true;
            buttonWorkspace.Visible = false;
            buttonWorkspace.Click += buttonWorkspaceImages_Click;
            // 
            // buttonLog
            // 
            buttonLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonLog.Location = new Point(212, 671);
            buttonLog.Margin = new Padding(4, 6, 4, 6);
            buttonLog.Name = "buttonLog";
            buttonLog.Size = new Size(158, 51);
            buttonLog.TabIndex = 9;
            buttonLog.Text = "Log";
            buttonLog.UseVisualStyleBackColor = true;
            buttonLog.Click += buttonLog_Click;
            // 
            // buttonProperties
            // 
            buttonProperties.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonProperties.Location = new Point(9, 671);
            buttonProperties.Margin = new Padding(4, 6, 4, 6);
            buttonProperties.Name = "buttonProperties";
            buttonProperties.Size = new Size(158, 51);
            buttonProperties.TabIndex = 8;
            buttonProperties.Text = "Properties";
            buttonProperties.UseVisualStyleBackColor = true;
            buttonProperties.Click += buttonProperties_Click;
            // 
            // buttonImport
            // 
            buttonImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonImport.Location = new Point(1028, 671);
            buttonImport.Margin = new Padding(4, 6, 4, 6);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(142, 51);
            buttonImport.TabIndex = 6;
            buttonImport.Text = "Done";
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += buttonImport_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(14, 18);
            pictureBox1.Margin = new Padding(4, 6, 4, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 58);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(76, 18);
            Titlelabel.Margin = new Padding(2, 0, 2, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(214, 29);
            Titlelabel.TabIndex = 22;
            Titlelabel.Text = "Image Properties";
            // 
            // openPropertiesFileDialog
            // 
            openPropertiesFileDialog.Multiselect = true;
            // 
            // MainPropertiesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1216, 868);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Controls.Add(groupBoxImport);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 6, 4, 6);
            Name = "MainPropertiesForm";
            Text = "Properties - ImgArchive 1.0.0.1";
            DoubleClick += buttonProperties_Click;
            contextMenuStripPropListBox.ResumeLayout(false);
            groupBoxImport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListView listViewImportFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderImage;
        private System.Windows.Forms.ColumnHeader columnHeaderDateModified;
        private System.Windows.Forms.ColumnHeader columnHeaderType;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderFolder;
        private System.Windows.Forms.GroupBox groupBoxImport;
        private System.Windows.Forms.Button buttonProperties;
        private System.Windows.Forms.Button buttonImport;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonLog;
        private System.Windows.Forms.ImageList imageListStatus;
        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.Button buttonWorkspace;
        private System.Windows.Forms.OpenFileDialog openPropertiesFileDialog;
        private Button buttonPictureImages;
        private ColumnHeader columnStatus;
        private ContextMenuStrip contextMenuStripPropListBox;
        private ToolStripMenuItem toolStripMenuItemProp;
        private ToolStripMenuItem toolStripMenuItemCheckin;
        private ToolStripMenuItem toolStripMenuItemCheckout;
    }
}


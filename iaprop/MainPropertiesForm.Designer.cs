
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
            listViewImportFiles = new System.Windows.Forms.ListView();
            columnHeaderImage = new System.Windows.Forms.ColumnHeader();
            columnHeaderDateModified = new System.Windows.Forms.ColumnHeader();
            columnHeaderType = new System.Windows.Forms.ColumnHeader();
            columnHeaderSize = new System.Windows.Forms.ColumnHeader();
            columnHeaderFolder = new System.Windows.Forms.ColumnHeader();
            imageListStatus = new System.Windows.Forms.ImageList(components);
            groupBoxImport = new System.Windows.Forms.GroupBox();
            buttonSelectImages = new System.Windows.Forms.Button();
            buttonLog = new System.Windows.Forms.Button();
            buttonProperties = new System.Windows.Forms.Button();
            buttonImport = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            Titlelabel = new System.Windows.Forms.Label();
            openPropertiesFileDialog = new System.Windows.Forms.OpenFileDialog();
            groupBoxImport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            listViewImportFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderImage, columnHeaderDateModified, columnHeaderType, columnHeaderSize, columnHeaderFolder });
            listViewImportFiles.Location = new System.Drawing.Point(17, 50);
            listViewImportFiles.Margin = new System.Windows.Forms.Padding(60, 47, 60, 70);
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new System.Drawing.Size(1386, 734);
            listViewImportFiles.SmallImageList = imageListStatus;
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = System.Windows.Forms.View.Details;
            listViewImportFiles.DoubleClick += buttonProperties_Click;
            // 
            // columnHeaderImage
            // 
            columnHeaderImage.Text = "Image";
            columnHeaderImage.Width = 150;
            // 
            // columnHeaderDateModified
            // 
            columnHeaderDateModified.Text = "Date modified";
            columnHeaderDateModified.Width = 150;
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
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "Folder";
            columnHeaderFolder.Width = 250;
            // 
            // imageListStatus
            // 
            imageListStatus.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            imageListStatus.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageListStatus.ImageStream");
            imageListStatus.TransparentColor = System.Drawing.Color.Transparent;
            imageListStatus.Images.SetKeyName(0, "chkedin.bmp");
            imageListStatus.Images.SetKeyName(1, "chkedout.bmp");
            imageListStatus.Images.SetKeyName(2, "changed.bmp");
            // 
            // groupBoxImport
            // 
            groupBoxImport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBoxImport.Controls.Add(buttonSelectImages);
            groupBoxImport.Controls.Add(buttonLog);
            groupBoxImport.Controls.Add(buttonProperties);
            groupBoxImport.Controls.Add(listViewImportFiles);
            groupBoxImport.Controls.Add(buttonImport);
            groupBoxImport.Location = new System.Drawing.Point(17, 121);
            groupBoxImport.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            groupBoxImport.Name = "groupBoxImport";
            groupBoxImport.Padding = new System.Windows.Forms.Padding(5, 7, 5, 7);
            groupBoxImport.RightToLeft = System.Windows.Forms.RightToLeft.No;
            groupBoxImport.Size = new System.Drawing.Size(1424, 899);
            groupBoxImport.TabIndex = 9;
            groupBoxImport.TabStop = false;
            groupBoxImport.Text = "Selected items for Import";
            // 
            // buttonSelectImages
            // 
            buttonSelectImages.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonSelectImages.Location = new System.Drawing.Point(1016, 805);
            buttonSelectImages.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            buttonSelectImages.Name = "buttonSelectImages";
            buttonSelectImages.Size = new System.Drawing.Size(190, 61);
            buttonSelectImages.TabIndex = 10;
            buttonSelectImages.Text = "Select Images";
            buttonSelectImages.UseVisualStyleBackColor = true;
            buttonSelectImages.Visible = false;
            buttonSelectImages.Click += buttonSelectImages_Click;
            // 
            // buttonLog
            // 
            buttonLog.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonLog.Location = new System.Drawing.Point(254, 805);
            buttonLog.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            buttonLog.Name = "buttonLog";
            buttonLog.Size = new System.Drawing.Size(190, 61);
            buttonLog.TabIndex = 9;
            buttonLog.Text = "Log";
            buttonLog.UseVisualStyleBackColor = true;
            buttonLog.Click += buttonLog_Click;
            // 
            // buttonProperties
            // 
            buttonProperties.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonProperties.Location = new System.Drawing.Point(11, 805);
            buttonProperties.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            buttonProperties.Name = "buttonProperties";
            buttonProperties.Size = new System.Drawing.Size(190, 61);
            buttonProperties.TabIndex = 8;
            buttonProperties.Text = "Properties";
            buttonProperties.UseVisualStyleBackColor = true;
            buttonProperties.Click += buttonProperties_Click;
            // 
            // buttonImport
            // 
            buttonImport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonImport.Location = new System.Drawing.Point(1234, 805);
            buttonImport.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new System.Drawing.Size(172, 61);
            buttonImport.TabIndex = 6;
            buttonImport.Text = "Done";
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += buttonImport_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new System.Drawing.Point(17, 22);
            pictureBox1.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(64, 70);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = System.Drawing.SystemColors.Highlight;
            Titlelabel.Location = new System.Drawing.Point(91, 22);
            Titlelabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new System.Drawing.Size(245, 32);
            Titlelabel.TabIndex = 22;
            Titlelabel.Text = "Image Properties";
            // 
            // openPropertiesFileDialog
            // 
            openPropertiesFileDialog.Multiselect = true;
            // 
            // MainPropertiesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(12F, 30F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1459, 1042);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Controls.Add(groupBoxImport);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            Name = "MainPropertiesForm";
            Text = "Properties - ImgArchive";
            DoubleClick += buttonProperties_Click;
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
        private System.Windows.Forms.Button buttonSelectImages;
        private System.Windows.Forms.OpenFileDialog openPropertiesFileDialog;
    }
}


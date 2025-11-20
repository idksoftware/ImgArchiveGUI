
namespace iachkout
{
    partial class CheckOutMultiForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckOutMultiForm));
            groupBoxImport = new System.Windows.Forms.GroupBox();
            listViewImportFiles = new System.Windows.Forms.ListView();
            columnHeaderImage = new System.Windows.Forms.ColumnHeader();
            columnHeaderDateModified = new System.Windows.Forms.ColumnHeader();
            columnHeaderType = new System.Windows.Forms.ColumnHeader();
            columnHeaderSize = new System.Windows.Forms.ColumnHeader();
            columnHeaderFolder = new System.Windows.Forms.ColumnHeader();
            imageListStatus = new System.Windows.Forms.ImageList(components);
            buttonImport = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            buttonProperties = new System.Windows.Forms.Button();
            groupBoxImport.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxImport
            // 
            groupBoxImport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBoxImport.Controls.Add(listViewImportFiles);
            groupBoxImport.Location = new System.Drawing.Point(20, 23);
            groupBoxImport.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            groupBoxImport.Name = "groupBoxImport";
            groupBoxImport.Padding = new System.Windows.Forms.Padding(5, 6, 5, 6);
            groupBoxImport.RightToLeft = System.Windows.Forms.RightToLeft.No;
            groupBoxImport.Size = new System.Drawing.Size(1085, 979);
            groupBoxImport.TabIndex = 9;
            groupBoxImport.TabStop = false;
            groupBoxImport.Text = "Selected items for Check-out";
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            listViewImportFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderImage, columnHeaderDateModified, columnHeaderType, columnHeaderSize, columnHeaderFolder });
            listViewImportFiles.Location = new System.Drawing.Point(25, 52);
            listViewImportFiles.Margin = new System.Windows.Forms.Padding(50, 38, 50, 58);
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new System.Drawing.Size(1034, 877);
            listViewImportFiles.SmallImageList = imageListStatus;
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = System.Windows.Forms.View.Details;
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
            // buttonImport
            // 
            buttonImport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonImport.Location = new System.Drawing.Point(962, 1037);
            buttonImport.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new System.Drawing.Size(143, 56);
            buttonImport.TabIndex = 6;
            buttonImport.Text = "Check-out";
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += buttonCheckout_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonCancel.Location = new System.Drawing.Point(795, 1037);
            buttonCancel.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(132, 56);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Done";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonProperties
            // 
            buttonProperties.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            buttonProperties.Location = new System.Drawing.Point(20, 1037);
            buttonProperties.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            buttonProperties.Name = "buttonProperties";
            buttonProperties.Size = new System.Drawing.Size(158, 56);
            buttonProperties.TabIndex = 8;
            buttonProperties.Text = "Properties";
            buttonProperties.UseVisualStyleBackColor = true;
            buttonProperties.Click += buttonProperties_Click;
            // 
            // CheckOutMultiForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1125, 1115);
            Controls.Add(groupBoxImport);
            Controls.Add(buttonProperties);
            Controls.Add(buttonImport);
            Controls.Add(buttonCancel);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            Name = "CheckOutMultiForm";
            Text = "Check-out - ImgArchive";
            groupBoxImport.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxImport;
        private System.Windows.Forms.ListView listViewImportFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderImage;
        private System.Windows.Forms.ColumnHeader columnHeaderDateModified;
        private System.Windows.Forms.ColumnHeader columnHeaderType;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderFolder;
        private System.Windows.Forms.Button buttonProperties;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonImport;
        private System.Windows.Forms.ImageList imageListStatus;
    }
}


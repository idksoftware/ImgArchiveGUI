namespace iaforms
{
    partial class FolderImportForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FolderImportForm));
            label8 = new Label();
            groupBox1 = new GroupBox();
            label1 = new Label();
            importFolder = new TextBox();
            buttonBrowse = new Button();
            buttonQueue = new Button();
            labelTitle = new Label();
            pictureBox1 = new PictureBox();
            buttonCancel = new Button();
            folderBrowserDialog = new FolderBrowserDialog();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new Point(86, 67);
            label8.Name = "label8";
            label8.Size = new Size(725, 59);
            label8.TabIndex = 15;
            label8.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(importFolder);
            groupBox1.Controls.Add(buttonBrowse);
            groupBox1.Location = new Point(39, 140);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(783, 177);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Folder Import";
            // 
            // label1
            // 
            label1.Location = new Point(11, 110);
            label1.Name = "label1";
            label1.Size = new Size(437, 59);
            label1.TabIndex = 20;
            label1.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // importFolder
            // 
            importFolder.Location = new Point(12, 59);
            importFolder.Margin = new Padding(2);
            importFolder.Name = "importFolder";
            importFolder.Size = new Size(748, 31);
            importFolder.TabIndex = 18;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(648, 105);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(124, 43);
            buttonBrowse.TabIndex = 17;
            buttonBrowse.Text = "Browse";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // buttonQueue
            // 
            buttonQueue.DialogResult = DialogResult.OK;
            buttonQueue.Location = new Point(541, 332);
            buttonQueue.Name = "buttonQueue";
            buttonQueue.Size = new Size(124, 43);
            buttonQueue.TabIndex = 18;
            buttonQueue.Text = "Queue";
            buttonQueue.UseVisualStyleBackColor = true;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(77, 22);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(173, 32);
            labelTitle.TabIndex = 17;
            labelTitle.Text = "Folder Import";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(14, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 61);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(687, 332);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(124, 43);
            buttonCancel.TabIndex = 19;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FolderImportForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 398);
            Controls.Add(buttonCancel);
            Controls.Add(groupBox1);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Controls.Add(buttonQueue);
            Controls.Add(label8);
            Margin = new Padding(2);
            Name = "FolderImportForm";
            Text = "ImportFolderListForm";
            FormClosing += FolderImportForm_FormClosing;
            Load += FolderImportForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox importFolder;
        private Button buttonBrowse;
        private Button buttonQueue;
        private Label labelTitle;
        private PictureBox pictureBox1;
        private Button buttonCancel;
        private FolderBrowserDialog folderBrowserDialog;
    }
}

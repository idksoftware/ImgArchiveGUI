namespace iaadmingui
{
    partial class CloudBackupUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloudBackupUC));
            Titlelabel = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            groupBox1 = new System.Windows.Forms.GroupBox();
            label2 = new System.Windows.Forms.Label();
            textBoxMasterBackup1 = new System.Windows.Forms.TextBox();
            buttonMasterPBackup1Browse = new System.Windows.Forms.Button();
            checkBoxCloudBackupEnabled = new System.Windows.Forms.CheckBox();
            folderBrowser = new System.Windows.Forms.FolderBrowserDialog();
            groupBox2 = new System.Windows.Forms.GroupBox();
            label1 = new System.Windows.Forms.Label();
            comboBox1 = new System.Windows.Forms.ComboBox();
            checkBox1 = new System.Windows.Forms.CheckBox();
            groupBox3 = new System.Windows.Forms.GroupBox();
            label3 = new System.Windows.Forms.Label();
            comboBox2 = new System.Windows.Forms.ComboBox();
            checkBox2 = new System.Windows.Forms.CheckBox();
            groupBox4 = new System.Windows.Forms.GroupBox();
            label4 = new System.Windows.Forms.Label();
            comboBox3 = new System.Windows.Forms.ComboBox();
            checkBox3 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = System.Drawing.SystemColors.Highlight;
            Titlelabel.Location = new System.Drawing.Point(89, 48);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new System.Drawing.Size(147, 25);
            Titlelabel.TabIndex = 26;
            Titlelabel.Text = "Cloud Backup";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new System.Drawing.Point(26, 33);
            pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(43, 46);
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxMasterBackup1);
            groupBox1.Controls.Add(buttonMasterPBackup1Browse);
            groupBox1.Controls.Add(checkBoxCloudBackupEnabled);
            groupBox1.Location = new System.Drawing.Point(27, 138);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(988, 207);
            groupBox1.TabIndex = 27;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cloud Backup Global Options";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(26, 53);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(137, 20);
            label2.TabIndex = 74;
            label2.Text = "Cloud Backup path:";
            // 
            // textBoxMasterBackup1
            // 
            textBoxMasterBackup1.Location = new System.Drawing.Point(31, 90);
            textBoxMasterBackup1.Name = "textBoxMasterBackup1";
            textBoxMasterBackup1.ReadOnly = true;
            textBoxMasterBackup1.Size = new System.Drawing.Size(912, 27);
            textBoxMasterBackup1.TabIndex = 72;
            // 
            // buttonMasterPBackup1Browse
            // 
            buttonMasterPBackup1Browse.Location = new System.Drawing.Point(864, 127);
            buttonMasterPBackup1Browse.Name = "buttonMasterPBackup1Browse";
            buttonMasterPBackup1Browse.Size = new System.Drawing.Size(80, 32);
            buttonMasterPBackup1Browse.TabIndex = 73;
            buttonMasterPBackup1Browse.Text = "Browse";
            buttonMasterPBackup1Browse.UseVisualStyleBackColor = true;
            // 
            // checkBoxCloudBackupEnabled
            // 
            checkBoxCloudBackupEnabled.AutoSize = true;
            checkBoxCloudBackupEnabled.Location = new System.Drawing.Point(31, 127);
            checkBoxCloudBackupEnabled.Name = "checkBoxCloudBackupEnabled";
            checkBoxCloudBackupEnabled.Size = new System.Drawing.Size(180, 24);
            checkBoxCloudBackupEnabled.TabIndex = 65;
            checkBoxCloudBackupEnabled.Text = "Cloud Backup Enabled";
            checkBoxCloudBackupEnabled.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(comboBox1);
            groupBox2.Controls.Add(checkBox1);
            groupBox2.Location = new System.Drawing.Point(26, 358);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(988, 109);
            groupBox2.TabIndex = 28;
            groupBox2.TabStop = false;
            groupBox2.Text = "Cloud Backup Device 0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(694, 48);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(92, 20);
            label1.TabIndex = 29;
            label1.Text = "Device Type:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "None", "FTP", "RClone", "External Drive" });
            comboBox1.Location = new System.Drawing.Point(806, 44);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new System.Drawing.Size(151, 28);
            comboBox1.TabIndex = 66;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new System.Drawing.Point(27, 44);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new System.Drawing.Size(134, 24);
            checkBox1.TabIndex = 65;
            checkBox1.Text = "Device Enabled";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(comboBox2);
            groupBox3.Controls.Add(checkBox2);
            groupBox3.Location = new System.Drawing.Point(26, 484);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new System.Drawing.Size(988, 109);
            groupBox3.TabIndex = 29;
            groupBox3.TabStop = false;
            groupBox3.Text = "Cloud Backup Device 1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(694, 48);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(92, 20);
            label3.TabIndex = 29;
            label3.Text = "Device Type:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "None", "FTP", "RClone", "External Drive" });
            comboBox2.Location = new System.Drawing.Point(806, 44);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new System.Drawing.Size(151, 28);
            comboBox2.TabIndex = 66;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new System.Drawing.Point(27, 44);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new System.Drawing.Size(134, 24);
            checkBox2.TabIndex = 65;
            checkBox2.Text = "Device Enabled";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(comboBox3);
            groupBox4.Controls.Add(checkBox3);
            groupBox4.Location = new System.Drawing.Point(27, 611);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new System.Drawing.Size(988, 109);
            groupBox4.TabIndex = 30;
            groupBox4.TabStop = false;
            groupBox4.Text = "Cloud Backup Device 2";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(694, 48);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(92, 20);
            label4.TabIndex = 29;
            label4.Text = "Device Type:";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "None", "FTP", "RClone", "External Drive" });
            comboBox3.Location = new System.Drawing.Point(806, 44);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new System.Drawing.Size(151, 28);
            comboBox3.TabIndex = 66;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new System.Drawing.Point(27, 44);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new System.Drawing.Size(134, 24);
            checkBox3.TabIndex = 65;
            checkBox3.Text = "Device Enabled";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // CloudBackupUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Name = "CloudBackupUC";
            Size = new System.Drawing.Size(1040, 923);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBoxCloudBackupEnabled;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxMasterBackup1;
        private System.Windows.Forms.Button buttonMasterPBackup1Browse;
        private System.Windows.Forms.FolderBrowserDialog folderBrowser;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.CheckBox checkBox3;
    }
}

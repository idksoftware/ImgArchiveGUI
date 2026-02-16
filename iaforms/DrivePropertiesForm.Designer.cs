namespace iaforms
{
    partial class DrivePropertiesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DrivePropertiesForm));
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            labelFileSystem = new Label();
            LabelType = new Label();
            label4 = new Label();
            label5 = new Label();
            labelUserSpaceSize = new Label();
            labelUserSpaceHumanReadable = new Label();
            labelFreeSpaceHumanReadable = new Label();
            labelFreeSpaceSize = new Label();
            label10 = new Label();
            labelCapacityHumanReadable = new Label();
            labelCapacitySize = new Label();
            label13 = new Label();
            labelDriveName = new Label();
            groupBox1 = new GroupBox();
            buttonDone = new Button();
            label1 = new Label();
            backgroundWorkerScanDrive = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(87, 18);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(146, 29);
            Titlelabel.TabIndex = 27;
            Titlelabel.Text = "Drive Label";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(14, 18);
            pictureBox1.Margin = new Padding(4, 6, 4, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(53, 58);
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 84);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(53, 25);
            label2.TabIndex = 96;
            label2.Text = "Type:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelFileSystem
            // 
            labelFileSystem.AutoSize = true;
            labelFileSystem.Location = new Point(266, 123);
            labelFileSystem.Margin = new Padding(4, 0, 4, 0);
            labelFileSystem.Name = "labelFileSystem";
            labelFileSystem.Size = new Size(53, 25);
            labelFileSystem.TabIndex = 97;
            labelFileSystem.Text = "NTFS";
            labelFileSystem.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LabelType
            // 
            LabelType.AutoSize = true;
            LabelType.Location = new Point(266, 84);
            LabelType.Margin = new Padding(4, 0, 4, 0);
            LabelType.Name = "LabelType";
            LabelType.Size = new Size(125, 25);
            LabelType.TabIndex = 98;
            LabelType.Text = "Network Drive";
            LabelType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 123);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(104, 25);
            label4.TabIndex = 99;
            label4.Text = "File System:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(48, 162);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(106, 25);
            label5.TabIndex = 100;
            label5.Text = "Used space:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelUserSpaceSize
            // 
            labelUserSpaceSize.AutoSize = true;
            labelUserSpaceSize.Location = new Point(266, 162);
            labelUserSpaceSize.Margin = new Padding(4, 0, 4, 0);
            labelUserSpaceSize.Name = "labelUserSpaceSize";
            labelUserSpaceSize.Size = new Size(148, 25);
            labelUserSpaceSize.TabIndex = 101;
            labelUserSpaceSize.Text = "67.988,966 bytes";
            labelUserSpaceSize.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelUserSpaceHumanReadable
            // 
            labelUserSpaceHumanReadable.AutoSize = true;
            labelUserSpaceHumanReadable.Location = new Point(534, 162);
            labelUserSpaceHumanReadable.Margin = new Padding(4, 0, 4, 0);
            labelUserSpaceHumanReadable.Name = "labelUserSpaceHumanReadable";
            labelUserSpaceHumanReadable.Size = new Size(83, 25);
            labelUserSpaceHumanReadable.TabIndex = 102;
            labelUserSpaceHumanReadable.Text = "48.67 GB";
            labelUserSpaceHumanReadable.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelFreeSpaceHumanReadable
            // 
            labelFreeSpaceHumanReadable.AutoSize = true;
            labelFreeSpaceHumanReadable.Location = new Point(534, 203);
            labelFreeSpaceHumanReadable.Margin = new Padding(4, 0, 4, 0);
            labelFreeSpaceHumanReadable.Name = "labelFreeSpaceHumanReadable";
            labelFreeSpaceHumanReadable.Size = new Size(83, 25);
            labelFreeSpaceHumanReadable.TabIndex = 105;
            labelFreeSpaceHumanReadable.Text = "48.67 GB";
            labelFreeSpaceHumanReadable.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelFreeSpaceSize
            // 
            labelFreeSpaceSize.AutoSize = true;
            labelFreeSpaceSize.Location = new Point(266, 201);
            labelFreeSpaceSize.Margin = new Padding(4, 0, 4, 0);
            labelFreeSpaceSize.Name = "labelFreeSpaceSize";
            labelFreeSpaceSize.Size = new Size(148, 25);
            labelFreeSpaceSize.TabIndex = 104;
            labelFreeSpaceSize.Text = "67.988,966 bytes";
            labelFreeSpaceSize.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(53, 201);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(99, 25);
            label10.TabIndex = 103;
            label10.Text = "Free space:";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelCapacityHumanReadable
            // 
            labelCapacityHumanReadable.AutoSize = true;
            labelCapacityHumanReadable.Location = new Point(534, 240);
            labelCapacityHumanReadable.Margin = new Padding(4, 0, 4, 0);
            labelCapacityHumanReadable.Name = "labelCapacityHumanReadable";
            labelCapacityHumanReadable.Size = new Size(83, 25);
            labelCapacityHumanReadable.TabIndex = 108;
            labelCapacityHumanReadable.Text = "48.67 GB";
            labelCapacityHumanReadable.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelCapacitySize
            // 
            labelCapacitySize.AutoSize = true;
            labelCapacitySize.Location = new Point(266, 240);
            labelCapacitySize.Margin = new Padding(4, 0, 4, 0);
            labelCapacitySize.Name = "labelCapacitySize";
            labelCapacitySize.Size = new Size(148, 25);
            labelCapacitySize.TabIndex = 107;
            labelCapacitySize.Text = "67.988,966 bytes";
            labelCapacitySize.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(69, 240);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(83, 25);
            label13.TabIndex = 106;
            label13.Text = "Capacity:";
            label13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelDriveName
            // 
            labelDriveName.AutoSize = true;
            labelDriveName.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDriveName.ForeColor = Color.ForestGreen;
            labelDriveName.Location = new Point(40, 37);
            labelDriveName.Margin = new Padding(4, 0, 4, 0);
            labelDriveName.Name = "labelDriveName";
            labelDriveName.Size = new Size(114, 32);
            labelDriveName.TabIndex = 109;
            labelDriveName.Text = "Drive P:";
            labelDriveName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(LabelType);
            groupBox1.Controls.Add(labelDriveName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(labelCapacityHumanReadable);
            groupBox1.Controls.Add(labelCapacitySize);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(labelFileSystem);
            groupBox1.Controls.Add(labelUserSpaceSize);
            groupBox1.Controls.Add(labelFreeSpaceHumanReadable);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(labelFreeSpaceSize);
            groupBox1.Controls.Add(labelUserSpaceHumanReadable);
            groupBox1.Controls.Add(label10);
            groupBox1.Location = new Point(16, 181);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(687, 300);
            groupBox1.TabIndex = 110;
            groupBox1.TabStop = false;
            groupBox1.Text = "Drive Properties";
            // 
            // buttonDone
            // 
            buttonDone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone.Location = new Point(571, 502);
            buttonDone.Margin = new Padding(4, 6, 4, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(131, 42);
            buttonDone.TabIndex = 111;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.Location = new Point(182, 72);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(522, 72);
            label1.TabIndex = 113;
            label1.Text = "This shows all the Drives attacked to you system. Use this to scan drivees for images.";
            // 
            // backgroundWorkerScanDrive
            // 
            backgroundWorkerScanDrive.DoWork += backgroundWorkerScanDrive_DoWork;
            backgroundWorkerScanDrive.ProgressChanged += backgroundWorkerScanDrive_ProgressChanged;
            backgroundWorkerScanDrive.RunWorkerCompleted += backgroundWorkerScanDrive_RunWorkerCompleted;
            // 
            // DrivePropertiesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(715, 559);
            Controls.Add(label1);
            Controls.Add(buttonDone);
            Controls.Add(groupBox1);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "DrivePropertiesForm";
            Text = "Scan Drive";
            Load += ScanDriveForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelFileSystem;
        private System.Windows.Forms.Label LabelType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelUserSpaceSize;
        private System.Windows.Forms.Label labelUserSpaceHumanReadable;
        private System.Windows.Forms.Label labelFreeSpaceHumanReadable;
        private System.Windows.Forms.Label labelFreeSpaceSize;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label labelCapacityHumanReadable;
        private System.Windows.Forms.Label labelCapacitySize;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label labelDriveName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonDone;
        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorkerScanDrive;
    }
}
namespace iabrowserlib
{
    partial class CheckInOutSingleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckInOutSingleForm));
            labelTitle = new Label();
            pictureBox1 = new PictureBox();
            buttonCancel = new Button();
            buttonOk = new Button();
            groupBox1 = new GroupBox();
            buttonAction = new Button();
            labelStatus = new Label();
            pictureBoxCheckInOut = new PictureBox();
            textBoxVersion = new TextBox();
            label6 = new Label();
            textBoxSize = new TextBox();
            textBoxType = new TextBox();
            textBoxDateModified = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            textBoxFolder = new TextBox();
            textBoxImage = new TextBox();
            label2 = new Label();
            buttonProperties = new Button();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCheckInOut).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(89, 28);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(244, 32);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "Check-In/Out Image";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(26, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 61);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(327, 572);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(112, 34);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(466, 572);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(112, 34);
            buttonOk.TabIndex = 4;
            buttonOk.Text = "Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonAction);
            groupBox1.Controls.Add(labelStatus);
            groupBox1.Controls.Add(pictureBoxCheckInOut);
            groupBox1.Controls.Add(textBoxVersion);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(textBoxSize);
            groupBox1.Controls.Add(textBoxType);
            groupBox1.Controls.Add(textBoxDateModified);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBoxFolder);
            groupBox1.Controls.Add(textBoxImage);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(26, 148);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(552, 393);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Selected Image";
            // 
            // buttonAction
            // 
            buttonAction.DialogResult = DialogResult.OK;
            buttonAction.Location = new Point(325, 334);
            buttonAction.Name = "buttonAction";
            buttonAction.Size = new Size(201, 34);
            buttonAction.TabIndex = 9;
            buttonAction.Text = "Check-in";
            buttonAction.UseVisualStyleBackColor = true;
            buttonAction.Click += buttonAction_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labelStatus.ForeColor = SystemColors.Highlight;
            labelStatus.Location = new Point(95, 82);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(158, 32);
            labelStatus.TabIndex = 13;
            labelStatus.Text = "Checked Out";
            // 
            // pictureBoxCheckInOut
            // 
            pictureBoxCheckInOut.Image = (Image)resources.GetObject("pictureBoxCheckInOut.Image");
            pictureBoxCheckInOut.Location = new Point(12, 48);
            pictureBoxCheckInOut.Name = "pictureBoxCheckInOut";
            pictureBoxCheckInOut.Size = new Size(64, 64);
            pictureBoxCheckInOut.TabIndex = 12;
            pictureBoxCheckInOut.TabStop = false;
            // 
            // textBoxVersion
            // 
            textBoxVersion.Location = new Point(159, 339);
            textBoxVersion.Name = "textBoxVersion";
            textBoxVersion.Size = new Size(137, 31);
            textBoxVersion.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(68, 339);
            label6.Name = "label6";
            label6.Size = new Size(74, 25);
            label6.TabIndex = 10;
            label6.Text = "Version:";
            label6.Click += label6_Click;
            // 
            // textBoxSize
            // 
            textBoxSize.Location = new Point(159, 297);
            textBoxSize.Name = "textBoxSize";
            textBoxSize.Size = new Size(137, 31);
            textBoxSize.TabIndex = 9;
            // 
            // textBoxType
            // 
            textBoxType.Location = new Point(159, 256);
            textBoxType.Name = "textBoxType";
            textBoxType.Size = new Size(198, 31);
            textBoxType.TabIndex = 8;
            // 
            // textBoxDateModified
            // 
            textBoxDateModified.Location = new Point(159, 210);
            textBoxDateModified.Name = "textBoxDateModified";
            textBoxDateModified.Size = new Size(198, 31);
            textBoxDateModified.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(89, 259);
            label5.Name = "label5";
            label5.Size = new Size(53, 25);
            label5.TabIndex = 6;
            label5.Text = "Type:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 300);
            label4.Name = "label4";
            label4.Size = new Size(47, 25);
            label4.TabIndex = 5;
            label4.Text = "Size:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 218);
            label3.Name = "label3";
            label3.Size = new Size(130, 25);
            label3.TabIndex = 4;
            label3.Text = "Date modified:";
            // 
            // textBoxFolder
            // 
            textBoxFolder.Location = new Point(159, 173);
            textBoxFolder.Name = "textBoxFolder";
            textBoxFolder.Size = new Size(198, 31);
            textBoxFolder.TabIndex = 3;
            textBoxFolder.TextChanged += textBoxFolder_TextChanged;
            // 
            // textBoxImage
            // 
            textBoxImage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            textBoxImage.Location = new Point(95, 48);
            textBoxImage.Name = "textBoxImage";
            textBoxImage.Size = new Size(431, 31);
            textBoxImage.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 177);
            label2.Name = "label2";
            label2.Size = new Size(66, 25);
            label2.TabIndex = 1;
            label2.Text = "Folder:";
            // 
            // buttonProperties
            // 
            buttonProperties.DialogResult = DialogResult.Cancel;
            buttonProperties.Location = new Point(26, 572);
            buttonProperties.Name = "buttonProperties";
            buttonProperties.Size = new Size(112, 34);
            buttonProperties.TabIndex = 7;
            buttonProperties.Text = "Properties";
            buttonProperties.UseVisualStyleBackColor = true;
            buttonProperties.Click += buttonProperties_Click;
            // 
            // label8
            // 
            label8.Location = new Point(93, 64);
            label8.Name = "label8";
            label8.Size = new Size(485, 59);
            label8.TabIndex = 8;
            label8.Text = "Check an image out for editing or check in an image thet has beed edited";
            // 
            // CheckInOutSingleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(611, 635);
            Controls.Add(label8);
            Controls.Add(buttonProperties);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(groupBox1);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Name = "CheckInOutSingleForm";
            Text = "CheckInOutSingleForm";
            Load += CheckInOutSingleForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCheckInOut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private PictureBox pictureBox1;
        private Button buttonCancel;
        private Button buttonOk;
        private GroupBox groupBox1;
        private TextBox textBoxFolder;
        private TextBox textBoxImage;
        private Label label2;
        private Label label3;
        private TextBox textBoxType;
        private TextBox textBoxDateModified;
        private Label label5;
        private Label label4;
        private TextBox textBoxSize;
        private Button buttonProperties;
        private TextBox textBoxVersion;
        private Label label6;
        private PictureBox pictureBoxCheckInOut;
        private Label labelStatus;
        private Label label8;
        private Button buttonAction;
    }
}
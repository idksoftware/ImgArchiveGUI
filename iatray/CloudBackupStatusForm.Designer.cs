namespace iatray
{
    partial class CloudBackupStatusForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CloudBackupStatusForm));
            label8 = new Label();
            labelTitle = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            labelSummary = new Label();
            label7 = new Label();
            labelStatus = new Label();
            label5 = new Label();
            pictureBoxMode = new PictureBox();
            labelMode = new Label();
            label10 = new Label();
            buttonOk = new Button();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMode).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new Point(86, 44);
            label8.Name = "label8";
            label8.Size = new Size(485, 59);
            label8.TabIndex = 14;
            label8.Text = "This shows the current status of the cloud backup process operating in the background.";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(82, 8);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(247, 32);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "Cloud Backup Status";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(18, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 61);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelSummary);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(labelStatus);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(pictureBoxMode);
            groupBox1.Controls.Add(labelMode);
            groupBox1.Controls.Add(label10);
            groupBox1.Location = new Point(10, 120);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(647, 233);
            groupBox1.TabIndex = 22;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // labelSummary
            // 
            labelSummary.AutoSize = true;
            labelSummary.Location = new Point(114, 125);
            labelSummary.Name = "labelSummary";
            labelSummary.Size = new Size(92, 25);
            labelSummary.TabIndex = 26;
            labelSummary.Text = "Summary:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 125);
            label7.Name = "label7";
            label7.Size = new Size(92, 25);
            label7.TabIndex = 25;
            label7.Text = "Summary:";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(114, 170);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(92, 25);
            labelStatus.TabIndex = 28;
            labelStatus.Text = "Summary:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(46, 170);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 27;
            label5.Text = "Status:";
            // 
            // pictureBoxMode
            // 
            pictureBoxMode.ErrorImage = (Image)resources.GetObject("pictureBoxMode.ErrorImage");
            pictureBoxMode.Location = new Point(20, 42);
            pictureBoxMode.Name = "pictureBoxMode";
            pictureBoxMode.Size = new Size(57, 61);
            pictureBoxMode.TabIndex = 24;
            pictureBoxMode.TabStop = false;
            // 
            // labelMode
            // 
            labelMode.AutoSize = true;
            labelMode.Location = new Point(152, 53);
            labelMode.Name = "labelMode";
            labelMode.Size = new Size(80, 25);
            labelMode.TabIndex = 23;
            labelMode.Text = "Stopped";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(83, 53);
            label10.Name = "label10";
            label10.Size = new Size(63, 25);
            label10.TabIndex = 22;
            label10.Text = "Mode:";
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(544, 374);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(112, 34);
            buttonOk.TabIndex = 23;
            buttonOk.Text = "Done";
            buttonOk.UseVisualStyleBackColor = true;
            // 
            // timer
            // 
            timer.Interval = 750;
            timer.Tick += timer_Tick;
            // 
            // CloudBackupStatusForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(667, 432);
            Controls.Add(buttonOk);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "CloudBackupStatusForm";
            Text = "Cloud Backup Status";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxMode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private Label labelTitle;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private Label labelStatus;
        private Label label5;
        private Label labelSummary;
        private Label label7;
        private PictureBox pictureBoxMode;
        private Label labelMode;
        private Label label10;
        private Button buttonOk;
        private System.Windows.Forms.Timer timer;
    }
}
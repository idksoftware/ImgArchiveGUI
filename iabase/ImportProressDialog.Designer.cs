namespace iabase
{
    partial class ImportProressDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportProressDialog));
            ProcessingLabel = new System.Windows.Forms.Label();
            labelStageText = new System.Windows.Forms.Label();
            progressBar = new System.Windows.Forms.ProgressBar();
            label5 = new System.Windows.Forms.Label();
            labelErrors = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            labelWarnings = new System.Windows.Forms.Label();
            labelImageIncluded = new System.Windows.Forms.Label();
            timeRemainingLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            outputList = new System.Windows.Forms.ListBox();
            buttonDone = new System.Windows.Forms.Button();
            CurrentLineText = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            inputTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ProcessingLabel
            // 
            ProcessingLabel.AutoSize = true;
            ProcessingLabel.Location = new System.Drawing.Point(244, 222);
            ProcessingLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            ProcessingLabel.Name = "ProcessingLabel";
            ProcessingLabel.Size = new System.Drawing.Size(141, 25);
            ProcessingLabel.TabIndex = 1;
            ProcessingLabel.Text = "Processing item:";
            // 
            // labelStageText
            // 
            labelStageText.AutoSize = true;
            labelStageText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelStageText.Location = new System.Drawing.Point(93, 38);
            labelStageText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelStageText.Name = "labelStageText";
            labelStageText.Size = new System.Drawing.Size(116, 29);
            labelStageText.TabIndex = 25;
            labelStageText.Text = " ------      ";
            // 
            // progressBar
            // 
            progressBar.Location = new System.Drawing.Point(16, 131);
            progressBar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(1602, 44);
            progressBar.TabIndex = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(1407, 265);
            label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(67, 25);
            label5.TabIndex = 35;
            label5.Text = "Errors: ";
            // 
            // labelErrors
            // 
            labelErrors.AutoSize = true;
            labelErrors.Location = new System.Drawing.Point(1557, 265);
            labelErrors.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelErrors.Name = "labelErrors";
            labelErrors.Size = new System.Drawing.Size(62, 25);
            labelErrors.TabIndex = 34;
            labelErrors.Text = "About";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(1407, 222);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(95, 25);
            label2.TabIndex = 33;
            label2.Text = "Warnings: ";
            // 
            // labelWarnings
            // 
            labelWarnings.AutoSize = true;
            labelWarnings.Location = new System.Drawing.Point(1557, 222);
            labelWarnings.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelWarnings.Name = "labelWarnings";
            labelWarnings.Size = new System.Drawing.Size(62, 25);
            labelWarnings.TabIndex = 32;
            labelWarnings.Text = "About";
            // 
            // labelImageIncluded
            // 
            labelImageIncluded.AutoSize = true;
            labelImageIncluded.Location = new System.Drawing.Point(644, 265);
            labelImageIncluded.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            labelImageIncluded.Name = "labelImageIncluded";
            labelImageIncluded.Size = new System.Drawing.Size(78, 25);
            labelImageIncluded.TabIndex = 30;
            labelImageIncluded.Text = "XXXXXX";
            // 
            // timeRemainingLabel
            // 
            timeRemainingLabel.AutoSize = true;
            timeRemainingLabel.Location = new System.Drawing.Point(26, 222);
            timeRemainingLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            timeRemainingLabel.Name = "timeRemainingLabel";
            timeRemainingLabel.Size = new System.Drawing.Size(199, 25);
            timeRemainingLabel.TabIndex = 27;
            timeRemainingLabel.Text = "Paused - 68% complete";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(644, 332);
            nameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(63, 25);
            nameLabel.TabIndex = 26;
            nameLabel.Text = "Name:";
            // 
            // outputList
            // 
            outputList.BackColor = System.Drawing.Color.White;
            outputList.FormattingEnabled = true;
            outputList.ItemHeight = 25;
            outputList.Location = new System.Drawing.Point(20, 378);
            outputList.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            outputList.Name = "outputList";
            outputList.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            outputList.Size = new System.Drawing.Size(1602, 479);
            outputList.TabIndex = 36;
            // 
            // buttonDone
            // 
            buttonDone.Location = new System.Drawing.Point(1489, 890);
            buttonDone.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new System.Drawing.Size(143, 56);
            buttonDone.TabIndex = 37;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // CurrentLineText
            // 
            CurrentLineText.AutoSize = true;
            CurrentLineText.Location = new System.Drawing.Point(74, 905);
            CurrentLineText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            CurrentLineText.Name = "CurrentLineText";
            CurrentLineText.Size = new System.Drawing.Size(78, 25);
            CurrentLineText.TabIndex = 38;
            CurrentLineText.Text = "XXXXXX";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(16, 905);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(52, 25);
            label1.TabIndex = 41;
            label1.Text = "Item:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new System.Drawing.Point(20, 38);
            pictureBox1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(53, 58);
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            // 
            // inputTimer
            // 
            inputTimer.Interval = 50;
            inputTimer.Tick += inputTimer_Tick;
            // 
            // ImportProressDialog
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1644, 975);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(CurrentLineText);
            Controls.Add(buttonDone);
            Controls.Add(outputList);
            Controls.Add(label5);
            Controls.Add(labelErrors);
            Controls.Add(label2);
            Controls.Add(labelWarnings);
            Controls.Add(labelImageIncluded);
            Controls.Add(timeRemainingLabel);
            Controls.Add(nameLabel);
            Controls.Add(labelStageText);
            Controls.Add(progressBar);
            Controls.Add(ProcessingLabel);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "ImportProressDialog";
            Text = "Form1";
            FormClosing += ImportProressDialog_FormClosing;
            Load += ImportProressDialog_Load;
            Shown += ImportProressDialog_Shown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ProcessingLabel;
        private System.Windows.Forms.Label labelStageText;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelErrors;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelWarnings;
        private System.Windows.Forms.Label labelImageIncluded;
        private System.Windows.Forms.Label timeRemainingLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.ListBox outputList;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Label CurrentLineText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer inputTimer;
    }
}
namespace iaforms
{
    partial class ScanDriveForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ScanDriveForm));
            label1 = new Label();
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            radioButton1 = new RadioButton();
            radioButtonFolder = new RadioButton();
            buttonCustomOptions = new Button();
            buttonFindImages = new Button();
            buttonBrowse = new Button();
            textBoxFolderPath = new TextBox();
            groupBox2 = new GroupBox();
            labelError = new Label();
            progressBarScanImages = new ProgressBar();
            buttonDone = new Button();
            folderBrowserDialog = new FolderBrowserDialog();
            labelVolume = new Label();
            label2 = new Label();
            backgroundWorkerScanDrive = new System.ComponentModel.BackgroundWorker();
            labelFolder = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(159, 97);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(504, 58);
            label1.TabIndex = 117;
            label1.Text = "This shows all the Drives attacked to you system. Use this to scan drivees for images.";
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(69, 26);
            Titlelabel.Margin = new Padding(2, 0, 2, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(118, 25);
            Titlelabel.TabIndex = 115;
            Titlelabel.Text = "Scan Drive";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(10, 26);
            pictureBox1.Margin = new Padding(3, 5, 3, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 46);
            pictureBox1.TabIndex = 114;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.Location = new Point(179, 38);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(439, 79);
            label3.TabIndex = 114;
            label3.Text = "Select the scan type required. Full will scan the complete drive, Folder will scan from the selected folder and custom will scan the drive using the options selected in the custion options dialog.";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(70, 103);
            radioButton1.Margin = new Padding(2);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(53, 24);
            radioButton1.TabIndex = 115;
            radioButton1.TabStop = true;
            radioButton1.Text = "Full";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButtonFolder
            // 
            radioButtonFolder.AutoSize = true;
            radioButtonFolder.Location = new Point(70, 164);
            radioButtonFolder.Margin = new Padding(2);
            radioButtonFolder.Name = "radioButtonFolder";
            radioButtonFolder.Size = new Size(72, 24);
            radioButtonFolder.TabIndex = 116;
            radioButtonFolder.TabStop = true;
            radioButtonFolder.Text = "Folder";
            radioButtonFolder.UseVisualStyleBackColor = true;
            // 
            // buttonCustomOptions
            // 
            buttonCustomOptions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCustomOptions.Location = new Point(662, 225);
            buttonCustomOptions.Margin = new Padding(3, 5, 3, 5);
            buttonCustomOptions.Name = "buttonCustomOptions";
            buttonCustomOptions.Size = new Size(150, 34);
            buttonCustomOptions.TabIndex = 118;
            buttonCustomOptions.Text = "Custom Options";
            buttonCustomOptions.UseVisualStyleBackColor = true;
            // 
            // buttonFindImages
            // 
            buttonFindImages.Location = new Point(17, 269);
            buttonFindImages.Margin = new Padding(3, 5, 3, 5);
            buttonFindImages.Name = "buttonFindImages";
            buttonFindImages.Size = new Size(105, 34);
            buttonFindImages.TabIndex = 112;
            buttonFindImages.Text = "Find Images";
            buttonFindImages.UseVisualStyleBackColor = true;
            buttonFindImages.Click += buttonFindImages_Click;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(520, 193);
            buttonBrowse.Margin = new Padding(2);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(98, 34);
            buttonBrowse.TabIndex = 125;
            buttonBrowse.Text = "Browse";
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // textBoxFolderPath
            // 
            textBoxFolderPath.Location = new Point(145, 163);
            textBoxFolderPath.Margin = new Padding(2);
            textBoxFolderPath.Name = "textBoxFolderPath";
            textBoxFolderPath.Size = new Size(474, 27);
            textBoxFolderPath.TabIndex = 121;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(labelFolder);
            groupBox2.Controls.Add(labelError);
            groupBox2.Controls.Add(progressBarScanImages);
            groupBox2.Controls.Add(textBoxFolderPath);
            groupBox2.Controls.Add(buttonBrowse);
            groupBox2.Controls.Add(buttonCustomOptions);
            groupBox2.Controls.Add(buttonFindImages);
            groupBox2.Controls.Add(radioButtonFolder);
            groupBox2.Controls.Add(radioButton1);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(21, 166);
            groupBox2.Margin = new Padding(2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2);
            groupBox2.Size = new Size(650, 507);
            groupBox2.TabIndex = 118;
            groupBox2.TabStop = false;
            groupBox2.Text = "Scan Drive";
            // 
            // labelError
            // 
            labelError.Location = new Point(17, 409);
            labelError.Margin = new Padding(2, 0, 2, 0);
            labelError.Name = "labelError";
            labelError.Size = new Size(615, 79);
            labelError.TabIndex = 127;
            labelError.Text = "Errors";
            // 
            // progressBarScanImages
            // 
            progressBarScanImages.Location = new Point(17, 321);
            progressBarScanImages.Margin = new Padding(2);
            progressBarScanImages.Name = "progressBarScanImages";
            progressBarScanImages.Size = new Size(615, 27);
            progressBarScanImages.TabIndex = 126;
            // 
            // buttonDone
            // 
            buttonDone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone.Location = new Point(558, 718);
            buttonDone.Margin = new Padding(3, 5, 3, 5);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(105, 34);
            buttonDone.TabIndex = 123;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // labelVolume
            // 
            labelVolume.AutoSize = true;
            labelVolume.Location = new Point(130, 62);
            labelVolume.Name = "labelVolume";
            labelVolume.Size = new Size(59, 20);
            labelVolume.TabIndex = 125;
            labelVolume.Text = "Volume";
            labelVolume.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 62);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 124;
            label2.Text = "Volume:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // backgroundWorkerScanDrive
            // 
            backgroundWorkerScanDrive.WorkerReportsProgress = true;
            backgroundWorkerScanDrive.WorkerSupportsCancellation = true;
            backgroundWorkerScanDrive.DoWork += backgroundWorkerScanDrive_DoWork;
            backgroundWorkerScanDrive.ProgressChanged += backgroundWorkerScanDrive_ProgressChanged;
            backgroundWorkerScanDrive.RunWorkerCompleted += backgroundWorkerScanDrive_RunWorkerCompleted;
            // 
            // labelFolder
            // 
            labelFolder.AutoSize = true;
            labelFolder.Location = new Point(17, 373);
            labelFolder.Name = "labelFolder";
            labelFolder.Size = new Size(51, 20);
            labelFolder.TabIndex = 128;
            labelFolder.Text = "Folder";
            labelFolder.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ScanDriveForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(692, 775);
            Controls.Add(labelVolume);
            Controls.Add(label2);
            Controls.Add(buttonDone);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Margin = new Padding(2);
            Name = "ScanDriveForm";
            Text = "Drive Properties";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Titlelabel;
        private PictureBox pictureBox1;
        private Label label3;
        private RadioButton radioButton1;
        private RadioButton radioButtonFolder;
        private Button buttonCustomOptions;
        private Button buttonFindImages;
        private Button buttonBrowse;
        private TextBox textBoxFolderPath;
        private GroupBox groupBox2;
        private Button buttonDone;
        private FolderBrowserDialog folderBrowserDialog;
        private Label labelVolume;
        private Label label2;
        private ProgressBar progressBarScanImages;
        private Label labelError;
        private System.ComponentModel.BackgroundWorker backgroundWorkerScanDrive;
        private Label labelFolder;
    }
}
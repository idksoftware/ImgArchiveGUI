namespace iaforms
{
    partial class AlbumInfoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlbumInfoForm));
            pictureBox1 = new PictureBox();
            labelFormTitle = new Label();
            label21 = new Label();
            groupBox6 = new GroupBox();
            buttonKeywords = new Button();
            buttonTags = new Button();
            textBoxKeywords = new TextBox();
            label2 = new Label();
            textTags = new TextBox();
            label1 = new Label();
            textBoxDiscription = new TextBox();
            textBoxAuthor = new TextBox();
            textLabel = new TextBox();
            textBoxCopyright = new TextBox();
            textBoxComment = new TextBox();
            textBoxDescription = new TextBox();
            textBoxSubject = new TextBox();
            textBoxTitle = new TextBox();
            labeCopyright = new Label();
            label25 = new Label();
            label26 = new Label();
            label27 = new Label();
            label28 = new Label();
            labelSubject = new Label();
            label34 = new Label();
            groupBox1 = new GroupBox();
            buttonBrowse = new Button();
            textBoxTitleImageFilename = new TextBox();
            textBoxImageTitle = new TextBox();
            label8 = new Label();
            label9 = new Label();
            buttonSave = new Button();
            buttonDone = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox6.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(12, 24);
            pictureBox1.Margin = new Padding(3, 5, 3, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(46, 50);
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // labelFormTitle
            // 
            labelFormTitle.AutoSize = true;
            labelFormTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFormTitle.ForeColor = SystemColors.Highlight;
            labelFormTitle.Location = new Point(76, 24);
            labelFormTitle.Name = "labelFormTitle";
            labelFormTitle.Size = new Size(179, 25);
            labelFormTitle.TabIndex = 84;
            labelFormTitle.Text = "Album Infomation";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(76, 54);
            label21.Name = "label21";
            label21.Size = new Size(227, 20);
            label21.TabIndex = 85;
            label21.Text = "This gives the details of a Album.";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(buttonKeywords);
            groupBox6.Controls.Add(buttonTags);
            groupBox6.Controls.Add(textBoxKeywords);
            groupBox6.Controls.Add(label2);
            groupBox6.Controls.Add(textTags);
            groupBox6.Controls.Add(label1);
            groupBox6.Controls.Add(textBoxDiscription);
            groupBox6.Controls.Add(textBoxAuthor);
            groupBox6.Controls.Add(textLabel);
            groupBox6.Controls.Add(textBoxCopyright);
            groupBox6.Controls.Add(textBoxComment);
            groupBox6.Controls.Add(textBoxDescription);
            groupBox6.Controls.Add(textBoxSubject);
            groupBox6.Controls.Add(textBoxTitle);
            groupBox6.Controls.Add(labeCopyright);
            groupBox6.Controls.Add(label25);
            groupBox6.Controls.Add(label26);
            groupBox6.Controls.Add(label27);
            groupBox6.Controls.Add(label28);
            groupBox6.Controls.Add(labelSubject);
            groupBox6.Controls.Add(label34);
            groupBox6.Location = new Point(12, 96);
            groupBox6.Margin = new Padding(3, 5, 3, 5);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new Padding(3, 5, 3, 5);
            groupBox6.Size = new Size(523, 451);
            groupBox6.TabIndex = 86;
            groupBox6.TabStop = false;
            groupBox6.Text = "Description";
            // 
            // buttonKeywords
            // 
            buttonKeywords.Location = new Point(458, 228);
            buttonKeywords.Margin = new Padding(3, 5, 3, 5);
            buttonKeywords.Name = "buttonKeywords";
            buttonKeywords.Size = new Size(49, 35);
            buttonKeywords.TabIndex = 91;
            buttonKeywords.Text = "...";
            buttonKeywords.UseVisualStyleBackColor = true;
            buttonKeywords.Click += buttonKeywords_Click;
            // 
            // buttonTags
            // 
            buttonTags.Location = new Point(458, 184);
            buttonTags.Margin = new Padding(3, 5, 3, 5);
            buttonTags.Name = "buttonTags";
            buttonTags.Size = new Size(49, 35);
            buttonTags.TabIndex = 90;
            buttonTags.Text = "...";
            buttonTags.UseVisualStyleBackColor = true;
            buttonTags.Click += buttonTags_Click;
            // 
            // textBoxKeywords
            // 
            textBoxKeywords.Location = new Point(155, 236);
            textBoxKeywords.Name = "textBoxKeywords";
            textBoxKeywords.Size = new Size(297, 27);
            textBoxKeywords.TabIndex = 67;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 236);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 66;
            label2.Text = "Keywords:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textTags
            // 
            textTags.Location = new Point(155, 192);
            textTags.Name = "textTags";
            textTags.Size = new Size(297, 27);
            textTags.TabIndex = 65;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 195);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 64;
            label1.Text = "Tags:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBoxDiscription
            // 
            textBoxDiscription.Location = new Point(155, 148);
            textBoxDiscription.Name = "textBoxDiscription";
            textBoxDiscription.Size = new Size(297, 27);
            textBoxDiscription.TabIndex = 63;
            // 
            // textBoxAuthor
            // 
            textBoxAuthor.Location = new Point(155, 300);
            textBoxAuthor.Name = "textBoxAuthor";
            textBoxAuthor.Size = new Size(297, 27);
            textBoxAuthor.TabIndex = 62;
            // 
            // textLabel
            // 
            textLabel.Location = new Point(155, 109);
            textLabel.Name = "textLabel";
            textLabel.Size = new Size(297, 27);
            textLabel.TabIndex = 61;
            // 
            // textBoxCopyright
            // 
            textBoxCopyright.BorderStyle = BorderStyle.None;
            textBoxCopyright.Location = new Point(155, 396);
            textBoxCopyright.Name = "textBoxCopyright";
            textBoxCopyright.Size = new Size(296, 20);
            textBoxCopyright.TabIndex = 59;
            // 
            // textBoxComment
            // 
            textBoxComment.BorderStyle = BorderStyle.None;
            textBoxComment.Location = new Point(155, 346);
            textBoxComment.Name = "textBoxComment";
            textBoxComment.Size = new Size(296, 20);
            textBoxComment.TabIndex = 58;
            // 
            // textBoxDescription
            // 
            textBoxDescription.BorderStyle = BorderStyle.None;
            textBoxDescription.Location = new Point(155, 145);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(296, 20);
            textBoxDescription.TabIndex = 53;
            // 
            // textBoxSubject
            // 
            textBoxSubject.Location = new Point(155, 70);
            textBoxSubject.Name = "textBoxSubject";
            textBoxSubject.Size = new Size(297, 27);
            textBoxSubject.TabIndex = 51;
            // 
            // textBoxTitle
            // 
            textBoxTitle.BackColor = SystemColors.Window;
            textBoxTitle.BorderStyle = BorderStyle.FixedSingle;
            textBoxTitle.Location = new Point(155, 31);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(296, 27);
            textBoxTitle.TabIndex = 50;
            // 
            // labeCopyright
            // 
            labeCopyright.AutoSize = true;
            labeCopyright.Location = new Point(53, 387);
            labeCopyright.Name = "labeCopyright";
            labeCopyright.Size = new Size(77, 20);
            labeCopyright.TabIndex = 49;
            labeCopyright.Text = "Copyright:";
            labeCopyright.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(51, 348);
            label25.Name = "label25";
            label25.Size = new Size(77, 20);
            label25.TabIndex = 48;
            label25.Text = "Comment:";
            label25.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(42, 153);
            label26.Name = "label26";
            label26.Size = new Size(88, 20);
            label26.TabIndex = 46;
            label26.Text = "Description:";
            label26.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(70, 305);
            label27.Name = "label27";
            label27.Size = new Size(57, 20);
            label27.TabIndex = 43;
            label27.Text = "Author:";
            label27.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(78, 114);
            label28.Name = "label28";
            label28.Size = new Size(48, 20);
            label28.TabIndex = 45;
            label28.Text = "Label:";
            label28.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelSubject
            // 
            labelSubject.AutoSize = true;
            labelSubject.Location = new Point(65, 75);
            labelSubject.Name = "labelSubject";
            labelSubject.Size = new Size(61, 20);
            labelSubject.TabIndex = 5;
            labelSubject.Text = "Subject:";
            labelSubject.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(87, 36);
            label34.Name = "label34";
            label34.Size = new Size(41, 20);
            label34.TabIndex = 2;
            label34.Text = "Title:";
            label34.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonBrowse);
            groupBox1.Controls.Add(textBoxTitleImageFilename);
            groupBox1.Controls.Add(textBoxImageTitle);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label9);
            groupBox1.Location = new Point(12, 557);
            groupBox1.Margin = new Padding(3, 5, 3, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 5, 3, 5);
            groupBox1.Size = new Size(507, 211);
            groupBox1.TabIndex = 87;
            groupBox1.TabStop = false;
            groupBox1.Text = "Title Image";
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(352, 105);
            buttonBrowse.Margin = new Padding(3, 5, 3, 5);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(99, 35);
            buttonBrowse.TabIndex = 90;
            buttonBrowse.Text = "Browse";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // textBoxTitleImageFilename
            // 
            textBoxTitleImageFilename.Location = new Point(155, 70);
            textBoxTitleImageFilename.Name = "textBoxTitleImageFilename";
            textBoxTitleImageFilename.Size = new Size(297, 27);
            textBoxTitleImageFilename.TabIndex = 51;
            // 
            // textBoxImageTitle
            // 
            textBoxImageTitle.BackColor = SystemColors.Window;
            textBoxImageTitle.BorderStyle = BorderStyle.FixedSingle;
            textBoxImageTitle.Location = new Point(155, 31);
            textBoxImageTitle.Name = "textBoxImageTitle";
            textBoxImageTitle.Size = new Size(296, 27);
            textBoxImageTitle.TabIndex = 50;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(24, 70);
            label8.Name = "label8";
            label8.Size = new Size(106, 20);
            label8.TabIndex = 5;
            label8.Text = "Filename/Path:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(87, 36);
            label9.Name = "label9";
            label9.Size = new Size(41, 20);
            label9.TabIndex = 2;
            label9.Text = "Title:";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(364, 778);
            buttonSave.Margin = new Padding(3, 5, 3, 5);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(99, 35);
            buttonSave.TabIndex = 89;
            buttonSave.Text = "&Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(481, 778);
            buttonDone.Margin = new Padding(3, 5, 3, 5);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(99, 35);
            buttonDone.TabIndex = 88;
            buttonDone.Text = "&Done";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // AlbumInfoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(606, 827);
            Controls.Add(buttonSave);
            Controls.Add(buttonDone);
            Controls.Add(groupBox1);
            Controls.Add(groupBox6);
            Controls.Add(label21);
            Controls.Add(labelFormTitle);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AlbumInfoForm";
            Text = "AlbumInfoForm";
            Load += AlbumInfoForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label labelFormTitle;
        private Label label21;
        private GroupBox groupBox6;
        private TextBox textBoxKeywords;
        private Label label2;
        private TextBox textTags;
        private Label label1;
        private TextBox textBoxDiscription;
        private TextBox textBoxAuthor;
        private TextBox textLabel;
        private TextBox textBoxCopyright;
        private TextBox textBoxComment;
        private TextBox textBoxDescription;
        private TextBox textBoxLabel;
        private TextBox textBoxSubject;
        private TextBox textBoxTitle;
        private Label labeCopyright;
        private Label label25;
        private Label label26;
        private Label label27;
        private Label label28;
        private Label labelSubject;
        private Label label34;
        private GroupBox groupBox1;
        private TextBox textBoxTitleImageFilename;
        private TextBox textBoxImageTitle;
        private Label label8;
        private Label label9;
        private Button buttonSave;
        private Button buttonDone;
        private Button buttonKeywords;
        private Button buttonTags;
        private Button buttonBrowse;
        private OpenFileDialog openFileDialog1;
    }
}
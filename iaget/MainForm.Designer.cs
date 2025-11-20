namespace iaget
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            buttonGet = new Button();
            buttonCancel = new Button();
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            label2 = new Label();
            checkBoxSelectAll = new CheckBox();
            label3 = new Label();
            buttonDateFilenameCriteria = new Button();
            groupBox2 = new GroupBox();
            label1 = new Label();
            checkBoxWorkspace = new CheckBox();
            checkBoxPicturesspace = new CheckBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // buttonGet
            // 
            buttonGet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonGet.Location = new Point(419, 543);
            buttonGet.Margin = new Padding(5, 6, 5, 6);
            buttonGet.Name = "buttonGet";
            buttonGet.Size = new Size(142, 44);
            buttonGet.TabIndex = 26;
            buttonGet.Text = "Get";
            buttonGet.UseVisualStyleBackColor = true;
            buttonGet.Click += buttonGet_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(581, 543);
            buttonCancel.Margin = new Padding(5, 6, 5, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(132, 44);
            buttonCancel.TabIndex = 27;
            buttonCancel.Text = "Done";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(77, 15);
            Titlelabel.Margin = new Padding(2, 0, 2, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(146, 29);
            Titlelabel.TabIndex = 25;
            Titlelabel.Text = "Get Images";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(13, 15);
            pictureBox1.Margin = new Padding(4, 6, 4, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 58);
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(checkBoxSelectAll);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(buttonDateFilenameCriteria);
            groupBox1.Location = new Point(22, 121);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(696, 240);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            groupBox1.Text = "selection criteria";
            // 
            // label2
            // 
            label2.Location = new Point(15, 136);
            label2.Name = "label2";
            label2.Size = new Size(665, 57);
            label2.TabIndex = 41;
            label2.Text = "2025-09-08/*.jpg";
            // 
            // checkBoxSelectAll
            // 
            checkBoxSelectAll.AutoSize = true;
            checkBoxSelectAll.Location = new Point(582, 105);
            checkBoxSelectAll.Margin = new Padding(2);
            checkBoxSelectAll.Name = "checkBoxSelectAll";
            checkBoxSelectAll.Size = new Size(109, 29);
            checkBoxSelectAll.TabIndex = 40;
            checkBoxSelectAll.Text = "Select All";
            checkBoxSelectAll.UseVisualStyleBackColor = true;
            checkBoxSelectAll.CheckedChanged += checkBoxSelectAll_CheckedChanged;
            // 
            // label3
            // 
            label3.Location = new Point(15, 53);
            label3.Name = "label3";
            label3.Size = new Size(274, 81);
            label3.TabIndex = 39;
            label3.Text = "This allows you to select the date ranges and filename criteria ";
            // 
            // buttonDateFilenameCriteria
            // 
            buttonDateFilenameCriteria.DialogResult = DialogResult.Cancel;
            buttonDateFilenameCriteria.Location = new Point(312, 53);
            buttonDateFilenameCriteria.Margin = new Padding(4, 6, 4, 6);
            buttonDateFilenameCriteria.Name = "buttonDateFilenameCriteria";
            buttonDateFilenameCriteria.Size = new Size(368, 44);
            buttonDateFilenameCriteria.TabIndex = 35;
            buttonDateFilenameCriteria.Text = "Date / Filename criteria";
            buttonDateFilenameCriteria.UseVisualStyleBackColor = true;
            buttonDateFilenameCriteria.Click += buttonDateCriteria_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(checkBoxWorkspace);
            groupBox2.Controls.Add(checkBoxPicturesspace);
            groupBox2.Location = new Point(22, 367);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(692, 165);
            groupBox2.TabIndex = 38;
            groupBox2.TabStop = false;
            groupBox2.Text = "destination";
            // 
            // label1
            // 
            label1.Location = new Point(15, 45);
            label1.Name = "label1";
            label1.Size = new Size(327, 100);
            label1.TabIndex = 38;
            label1.Text = "This allows to to select the destination of the images gettin. This may be the workspace, the picture space or both.";
            // 
            // checkBoxWorkspace
            // 
            checkBoxWorkspace.AutoSize = true;
            checkBoxWorkspace.Location = new Point(390, 79);
            checkBoxWorkspace.Name = "checkBoxWorkspace";
            checkBoxWorkspace.Size = new Size(125, 29);
            checkBoxWorkspace.TabIndex = 37;
            checkBoxWorkspace.Text = "Workspace";
            checkBoxWorkspace.UseVisualStyleBackColor = true;
            // 
            // checkBoxPicturesspace
            // 
            checkBoxPicturesspace.AutoSize = true;
            checkBoxPicturesspace.Location = new Point(390, 44);
            checkBoxPicturesspace.Name = "checkBoxPicturesspace";
            checkBoxPicturesspace.Size = new Size(149, 29);
            checkBoxPicturesspace.TabIndex = 36;
            checkBoxPicturesspace.Text = "Pictures space";
            checkBoxPicturesspace.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.Location = new Point(228, 18);
            label4.Name = "label4";
            label4.Size = new Size(474, 100);
            label4.TabIndex = 40;
            label4.Text = "Retrieve images from the archive into the workspace or picture space. ";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(731, 602);
            Controls.Add(label4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(buttonGet);
            Controls.Add(buttonCancel);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonGet;
        private Button buttonCancel;
        private Label Titlelabel;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private Button buttonDateFilenameCriteria;
        private GroupBox groupBox2;
        private Label label1;
        private CheckBox checkBoxWorkspace;
        private CheckBox checkBoxPicturesspace;
        private Label label3;
        private CheckBox checkBoxSelectAll;
        private Label label2;
        private Label label4;
    }
}
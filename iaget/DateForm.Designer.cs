namespace iaget
{
    partial class DateForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DateForm));
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            groupBox = new GroupBox();
            label2 = new Label();
            label5 = new Label();
            textBoxFilename = new TextBox();
            label4 = new Label();
            buttonDelete = new Button();
            buttonAdd = new Button();
            label3 = new Label();
            DateStringListBox = new ListBox();
            label7 = new Label();
            label6 = new Label();
            label1 = new Label();
            buttonImport = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = SystemColors.Highlight;
            Titlelabel.Location = new Point(61, 12);
            Titlelabel.Margin = new Padding(2, 0, 2, 0);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new Size(122, 25);
            Titlelabel.TabIndex = 20;
            Titlelabel.Text = "Get Images";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(10, 12);
            pictureBox1.Margin = new Padding(3, 5, 3, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(42, 46);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // groupBox
            // 
            groupBox.Controls.Add(label2);
            groupBox.Controls.Add(label5);
            groupBox.Controls.Add(textBoxFilename);
            groupBox.Controls.Add(label4);
            groupBox.Controls.Add(buttonDelete);
            groupBox.Controls.Add(buttonAdd);
            groupBox.Controls.Add(label3);
            groupBox.Controls.Add(DateStringListBox);
            groupBox.Controls.Add(label7);
            groupBox.Controls.Add(label6);
            groupBox.Controls.Add(label1);
            groupBox.Location = new Point(22, 85);
            groupBox.Margin = new Padding(2);
            groupBox.Name = "groupBox";
            groupBox.Padding = new Padding(2);
            groupBox.Size = new Size(655, 382);
            groupBox.TabIndex = 21;
            groupBox.TabStop = false;
            groupBox.Text = "Get Images";
            // 
            // label2
            // 
            label2.Location = new Point(411, 138);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(221, 146);
            label2.TabIndex = 85;
            label2.Text = resources.GetString("label2.Text");
            // 
            // label5
            // 
            label5.Location = new Point(29, 60);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(603, 54);
            label5.TabIndex = 84;
            label5.Text = "This allows the you to select the date criteria in which you wish to get images out of the archive.  These maybe a combination of dates and ranges of dates.";
            // 
            // textBoxFilename
            // 
            textBoxFilename.Location = new Point(113, 323);
            textBoxFilename.Margin = new Padding(3, 4, 3, 4);
            textBoxFilename.Name = "textBoxFilename";
            textBoxFilename.Size = new Size(114, 27);
            textBoxFilename.TabIndex = 83;
            textBoxFilename.TextChanged += textBoxFilename_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(29, 278);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(191, 20);
            label4.TabIndex = 40;
            label4.Text = "Filename/extention Scope";
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(296, 183);
            buttonDelete.Margin = new Padding(3, 5, 3, 5);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(99, 35);
            buttonDelete.TabIndex = 39;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(296, 138);
            buttonAdd.Margin = new Padding(3, 5, 3, 5);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(99, 35);
            buttonAdd.TabIndex = 37;
            buttonAdd.Text = "Add/Edit";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 114);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 35;
            label3.Text = "Date set:";
            // 
            // DateStringListBox
            // 
            DateStringListBox.FormattingEnabled = true;
            DateStringListBox.Location = new Point(15, 138);
            DateStringListBox.Margin = new Padding(4, 5, 4, 5);
            DateStringListBox.Name = "DateStringListBox";
            DateStringListBox.Size = new Size(274, 104);
            DateStringListBox.TabIndex = 34;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(184, 34);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(39, 323);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 5;
            label6.Text = "Filename:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 34);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 0;
            label1.Text = "Address Scope";
            // 
            // buttonImport
            // 
            buttonImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonImport.Location = new Point(583, 504);
            buttonImport.Margin = new Padding(4, 5, 4, 5);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(114, 45);
            buttonImport.TabIndex = 22;
            buttonImport.Text = "Check-out";
            buttonImport.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(452, 504);
            buttonCancel.Margin = new Padding(4, 5, 4, 5);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(106, 45);
            buttonCancel.TabIndex = 23;
            buttonCancel.Text = "Done";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // DateForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(709, 560);
            Controls.Add(buttonImport);
            Controls.Add(buttonCancel);
            Controls.Add(groupBox);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "DateForm";
            Text = "Get Images";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox.ResumeLayout(false);
            groupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Titlelabel;
        private PictureBox pictureBox1;
        private GroupBox groupBox;
        private Button buttonImport;
        private Button buttonCancel;
        private Label label1;
        private Label label7;
        private Label label6;
        private Label label3;
        private ListBox DateStringListBox;
        private Button buttonDelete;
        private Button buttonAdd;
        private Label label4;
        private TextBox textBoxFilename;
        private Label label5;
        private Label label2;
    }
}

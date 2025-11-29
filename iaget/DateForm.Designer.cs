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
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            button1 = new Button();
            radioButton1 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            label8 = new Label();
            label4 = new Label();
            label6 = new Label();
            textBoxFilename = new TextBox();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label5 = new Label();
            label1 = new Label();
            DateStringListBox = new ListBox();
            buttonDelete = new Button();
            label3 = new Label();
            buttonAdd = new Button();
            label7 = new Label();
            buttonImport = new Button();
            buttonCancel = new Button();
            textBox1 = new TextBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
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
            groupBox.Controls.Add(groupBox2);
            groupBox.Controls.Add(groupBox1);
            groupBox.Controls.Add(label7);
            groupBox.Location = new Point(22, 85);
            groupBox.Margin = new Padding(2);
            groupBox.Name = "groupBox";
            groupBox.Padding = new Padding(2);
            groupBox.Size = new Size(755, 727);
            groupBox.TabIndex = 21;
            groupBox.TabStop = false;
            groupBox.Text = "Get Images";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(groupBox3);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(textBoxFilename);
            groupBox2.Location = new Point(20, 380);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(715, 324);
            groupBox2.TabIndex = 25;
            groupBox2.TabStop = false;
            groupBox2.Text = "Filename scope";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button1);
            groupBox3.Controls.Add(radioButton1);
            groupBox3.Controls.Add(radioButton3);
            groupBox3.Controls.Add(radioButton2);
            groupBox3.Location = new Point(384, 141);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(261, 160);
            groupBox3.TabIndex = 90;
            groupBox3.TabStop = false;
            groupBox3.Text = "Extentions";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Location = new Point(132, 106);
            button1.Margin = new Padding(4, 5, 4, 5);
            button1.Name = "button1";
            button1.Size = new Size(99, 35);
            button1.TabIndex = 24;
            button1.Text = "Custom";
            button1.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(29, 46);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(75, 24);
            radioButton1.TabIndex = 87;
            radioButton1.TabStop = true;
            radioButton1.Text = "Picture";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(29, 106);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(80, 24);
            radioButton3.TabIndex = 89;
            radioButton3.TabStop = true;
            radioButton3.Text = "Custom";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(29, 76);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(62, 24);
            radioButton2.TabIndex = 88;
            radioButton2.TabStop = true;
            radioButton2.Text = "RAW";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.Location = new Point(31, 69);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(603, 54);
            label8.TabIndex = 86;
            label8.Text = "This allows the you to select the date criteria in which you wish to get images out of the archive.  These maybe a combination of dates and ranges of dates.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(31, 38);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(191, 20);
            label4.TabIndex = 40;
            label4.Text = "Filename/extention Scope";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(31, 141);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 5;
            label6.Text = "Filename:";
            // 
            // textBoxFilename
            // 
            textBoxFilename.Location = new Point(126, 141);
            textBoxFilename.Margin = new Padding(3, 4, 3, 4);
            textBoxFilename.Name = "textBoxFilename";
            textBoxFilename.Size = new Size(147, 27);
            textBoxFilename.TabIndex = 83;
            textBoxFilename.TextChanged += textBoxFilename_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(DateStringListBox);
            groupBox1.Controls.Add(buttonDelete);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(buttonAdd);
            groupBox1.Location = new Point(20, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(715, 323);
            groupBox1.TabIndex = 24;
            groupBox1.TabStop = false;
            groupBox1.Text = "Date scope";
            // 
            // label2
            // 
            label2.Location = new Point(413, 142);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(221, 146);
            label2.TabIndex = 85;
            label2.Text = resources.GetString("label2.Text");
            // 
            // label5
            // 
            label5.Location = new Point(31, 64);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(603, 54);
            label5.TabIndex = 84;
            label5.Text = "This allows the you to select the date criteria in which you wish to get images out of the archive.  These maybe a combination of dates and ranges of dates.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 38);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 0;
            label1.Text = "Address Scope";
            // 
            // DateStringListBox
            // 
            DateStringListBox.FormattingEnabled = true;
            DateStringListBox.Location = new Point(17, 142);
            DateStringListBox.Margin = new Padding(4, 5, 4, 5);
            DateStringListBox.Name = "DateStringListBox";
            DateStringListBox.Size = new Size(274, 104);
            DateStringListBox.TabIndex = 34;
            DateStringListBox.Click += DateStringListBox_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(298, 187);
            buttonDelete.Margin = new Padding(3, 5, 3, 5);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(99, 35);
            buttonDelete.TabIndex = 39;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 118);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 35;
            label3.Text = "Date set:";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(298, 142);
            buttonAdd.Margin = new Padding(3, 5, 3, 5);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(99, 35);
            buttonAdd.TabIndex = 37;
            buttonAdd.Text = "Add/Edit";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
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
            // buttonImport
            // 
            buttonImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonImport.Location = new Point(678, 840);
            buttonImport.Margin = new Padding(4, 5, 4, 5);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(99, 35);
            buttonImport.TabIndex = 22;
            buttonImport.Text = "Check-out";
            buttonImport.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(558, 840);
            buttonCancel.Margin = new Padding(4, 5, 4, 5);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(99, 35);
            buttonCancel.TabIndex = 23;
            buttonCancel.Text = "Done";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(298, 141);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(68, 27);
            textBox1.TabIndex = 91;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(269, 117);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(34, 54);
            label9.TabIndex = 92;
            label9.Text = ".";
            // 
            // DateForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(809, 909);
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
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label8;
        private GroupBox groupBox3;
        private Button button1;
        private Label label9;
        private TextBox textBox1;
    }
}

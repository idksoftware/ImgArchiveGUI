namespace iaforms
{
    partial class ChangeTagStringForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeTagStringForm));
            buttonCancel = new Button();
            buttonOk = new Button();
            buttonDelete = new Button();
            buttonEdit = new Button();
            buttonAdd = new Button();
            tagListBox = new ListBox();
            pictureBox4 = new PictureBox();
            label23 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(94, 448);
            buttonCancel.Margin = new Padding(3, 5, 3, 5);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(99, 35);
            buttonCancel.TabIndex = 38;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(212, 448);
            buttonOk.Margin = new Padding(3, 5, 3, 5);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(99, 35);
            buttonOk.TabIndex = 37;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(212, 207);
            buttonDelete.Margin = new Padding(3, 5, 3, 5);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(99, 35);
            buttonDelete.TabIndex = 36;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(212, 163);
            buttonEdit.Margin = new Padding(3, 5, 3, 5);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(99, 35);
            buttonEdit.TabIndex = 35;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(212, 119);
            buttonAdd.Margin = new Padding(3, 5, 3, 5);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(99, 35);
            buttonAdd.TabIndex = 34;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // tagListBox
            // 
            tagListBox.FormattingEnabled = true;
            tagListBox.Location = new Point(17, 119);
            tagListBox.Margin = new Padding(3, 5, 3, 5);
            tagListBox.Name = "tagListBox";
            tagListBox.Size = new Size(151, 304);
            tagListBox.TabIndex = 33;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(17, -1);
            pictureBox4.Margin = new Padding(2, 2, 2, 2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(46, 49);
            pictureBox4.TabIndex = 89;
            pictureBox4.TabStop = false;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.ForeColor = SystemColors.Highlight;
            label23.Location = new Point(75, 7);
            label23.Margin = new Padding(2, 0, 2, 0);
            label23.Name = "label23";
            label23.Size = new Size(202, 25);
            label23.TabIndex = 87;
            label23.Text = "Change Tags string";
            // 
            // label2
            // 
            label2.Location = new Point(17, 60);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(294, 47);
            label2.TabIndex = 90;
            label2.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // ChangeTagStringForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 499);
            Controls.Add(label2);
            Controls.Add(pictureBox4);
            Controls.Add(label23);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(tagListBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 2, 2, 2);
            Name = "ChangeTagStringForm";
            Text = "Change Tag String Form";
            Load += ChangeTagStringForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonOk;
        private Button buttonDelete;
        private Button buttonEdit;
        private Button buttonAdd;
        private ListBox tagListBox;
        private PictureBox pictureBox4;
        private Label label23;
        private Label label2;
    }
}
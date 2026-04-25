namespace iaforms
{
    partial class ChangeKeywordStringForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeKeywordStringForm));
            label2 = new Label();
            pictureBox4 = new PictureBox();
            label23 = new Label();
            buttonCancel = new Button();
            buttonOk = new Button();
            buttonDelete = new Button();
            buttonEdit = new Button();
            buttonAdd = new Button();
            tagListBox = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Location = new Point(12, 88);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(368, 59);
            label2.TabIndex = 99;
            label2.Text = "This is use to select folders that contain images that are to be impored into the archive.";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(12, 12);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(57, 61);
            pictureBox4.TabIndex = 98;
            pictureBox4.TabStop = false;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.ForeColor = SystemColors.Highlight;
            label23.Location = new Point(85, 22);
            label23.Name = "label23";
            label23.Size = new Size(178, 29);
            label23.TabIndex = 97;
            label23.Text = "Bulk Metadata";
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(108, 573);
            buttonCancel.Margin = new Padding(4, 6, 4, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(124, 44);
            buttonCancel.TabIndex = 96;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(256, 573);
            buttonOk.Margin = new Padding(4, 6, 4, 6);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(124, 44);
            buttonOk.TabIndex = 95;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(256, 272);
            buttonDelete.Margin = new Padding(4, 6, 4, 6);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(124, 44);
            buttonDelete.TabIndex = 94;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(256, 217);
            buttonEdit.Margin = new Padding(4, 6, 4, 6);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(124, 44);
            buttonEdit.TabIndex = 93;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(256, 162);
            buttonAdd.Margin = new Padding(4, 6, 4, 6);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(124, 44);
            buttonAdd.TabIndex = 92;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // tagListBox
            // 
            tagListBox.FormattingEnabled = true;
            tagListBox.Location = new Point(12, 162);
            tagListBox.Margin = new Padding(4, 6, 4, 6);
            tagListBox.Name = "tagListBox";
            tagListBox.Size = new Size(188, 379);
            tagListBox.TabIndex = 91;
            // 
            // ChangeKeywordStringForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 642);
            Controls.Add(label2);
            Controls.Add(pictureBox4);
            Controls.Add(label23);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(tagListBox);
            Name = "ChangeKeywordStringForm";
            Text = "ChangeKeywordStringForm";
            Load += ChangeKeywordStringForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private PictureBox pictureBox4;
        private Label label23;
        private Button buttonCancel;
        private Button buttonOk;
        private Button buttonDelete;
        private Button buttonEdit;
        private Button buttonAdd;
        private ListBox tagListBox;
    }
}
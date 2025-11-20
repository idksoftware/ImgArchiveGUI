namespace iaforms
{
    partial class ChangeTagForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeTagForm));
            tagListBox = new ListBox();
            buttonAdd = new Button();
            buttonEdit = new Button();
            buttonDelete = new Button();
            buttonOk = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // tagListBox
            // 
            tagListBox.FormattingEnabled = true;
            tagListBox.Location = new Point(20, 46);
            tagListBox.Margin = new Padding(4, 6, 4, 6);
            tagListBox.Name = "tagListBox";
            tagListBox.Size = new Size(188, 379);
            tagListBox.TabIndex = 27;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(249, 46);
            buttonAdd.Margin = new Padding(4, 6, 4, 6);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(124, 44);
            buttonAdd.TabIndex = 28;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.Location = new Point(249, 101);
            buttonEdit.Margin = new Padding(4, 6, 4, 6);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(124, 44);
            buttonEdit.TabIndex = 29;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(249, 156);
            buttonDelete.Margin = new Padding(4, 6, 4, 6);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(124, 44);
            buttonDelete.TabIndex = 30;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(249, 456);
            buttonOk.Margin = new Padding(4, 6, 4, 6);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(124, 44);
            buttonOk.TabIndex = 31;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(114, 456);
            buttonCancel.Margin = new Padding(4, 6, 4, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(124, 44);
            buttonCancel.TabIndex = 32;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // ChangeTagForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 525);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(tagListBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 6, 4, 6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChangeTagForm";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Change Tag Form";
            Load += Form_Load;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox tagListBox;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonOk;
        private System.Windows.Forms.Button buttonCancel;
    }
}
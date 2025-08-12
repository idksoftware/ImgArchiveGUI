namespace iabase
{
    partial class ImportQueueForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportQueueForm));
            label8 = new System.Windows.Forms.Label();
            labelTitle = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            buttonUp = new System.Windows.Forms.Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            listViewImportFiles = new System.Windows.Forms.ListView();
            columnHeaderId = new System.Windows.Forms.ColumnHeader();
            columnHeaderFolder = new System.Windows.Forms.ColumnHeader();
            buttonDelete = new System.Windows.Forms.Button();
            buttonDown = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new System.Drawing.Point(88, 47);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(485, 59);
            label8.TabIndex = 11;
            label8.Text = "This contains the queue of folders with images to be imported into the archive. ";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            labelTitle.ForeColor = System.Drawing.SystemColors.Highlight;
            labelTitle.Location = new System.Drawing.Point(84, 11);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new System.Drawing.Size(175, 32);
            labelTitle.TabIndex = 10;
            labelTitle.Text = "Import Queue";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new System.Drawing.Point(21, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(57, 61);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // buttonUp
            // 
            buttonUp.Location = new System.Drawing.Point(428, 28);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new System.Drawing.Size(112, 34);
            buttonUp.TabIndex = 12;
            buttonUp.Text = "Up";
            buttonUp.UseVisualStyleBackColor = true;
            buttonUp.Click += buttonUp_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(listViewImportFiles);
            groupBox1.Controls.Add(buttonDelete);
            groupBox1.Controls.Add(buttonUp);
            groupBox1.Controls.Add(buttonDown);
            groupBox1.Location = new System.Drawing.Point(33, 108);
            groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            groupBox1.Size = new System.Drawing.Size(556, 278);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // listViewImportFiles
            // 
            listViewImportFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderId, columnHeaderFolder });
            listViewImportFiles.Location = new System.Drawing.Point(22, 28);
            listViewImportFiles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            listViewImportFiles.Name = "listViewImportFiles";
            listViewImportFiles.Size = new System.Drawing.Size(388, 227);
            listViewImportFiles.TabIndex = 0;
            listViewImportFiles.UseCompatibleStateImageBehavior = false;
            listViewImportFiles.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderId
            // 
            columnHeaderId.Text = "Id";
            columnHeaderId.Width = 30;
            // 
            // columnHeaderFolder
            // 
            columnHeaderFolder.Text = "Folder";
            columnHeaderFolder.Width = 256;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new System.Drawing.Point(428, 198);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new System.Drawing.Size(112, 34);
            buttonDelete.TabIndex = 15;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonDown
            // 
            buttonDown.Location = new System.Drawing.Point(428, 78);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new System.Drawing.Size(112, 34);
            buttonDown.TabIndex = 14;
            buttonDown.Text = "Down";
            buttonDown.UseVisualStyleBackColor = true;
            buttonDown.Click += buttonDown_Click;
            // 
            // button3
            // 
            button3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            button3.DialogResult = System.Windows.Forms.DialogResult.OK;
            button3.Location = new System.Drawing.Point(478, 410);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(112, 34);
            button3.TabIndex = 16;
            button3.Text = "Done";
            button3.UseVisualStyleBackColor = true;
            // 
            // ImportQueueForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(619, 465);
            Controls.Add(button3);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            Name = "ImportQueueForm";
            Text = "Import Queue";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonUp;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonDown;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ListView listViewImportFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderId;
        private System.Windows.Forms.ColumnHeader columnHeaderFolder;
    }
}
namespace iatray
{
    partial class RCloneForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RCloneForm));
            label8 = new Label();
            labelTitle = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            textBoxRemotePath = new TextBox();
            label2 = new Label();
            textBoxRCloneName = new TextBox();
            label1 = new Label();
            buttonOk = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label8
            // 
            label8.Location = new Point(80, 61);
            label8.Name = "label8";
            label8.Size = new Size(485, 59);
            label8.TabIndex = 14;
            label8.Text = "These are the current cloud back properties that are being uesd to upload your images to the cloud";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(76, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(221, 32);
            labelTitle.TabIndex = 13;
            labelTitle.Text = "RClone Properties";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 61);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxRemotePath);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxRCloneName);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(29, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(523, 165);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            // 
            // textBoxRemotePath
            // 
            textBoxRemotePath.Location = new Point(227, 105);
            textBoxRemotePath.Name = "textBoxRemotePath";
            textBoxRemotePath.Size = new Size(222, 31);
            textBoxRemotePath.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 105);
            label2.Name = "label2";
            label2.Size = new Size(119, 25);
            label2.TabIndex = 6;
            label2.Text = "Remode path";
            // 
            // textBoxRCloneName
            // 
            textBoxRCloneName.Location = new Point(227, 50);
            textBoxRCloneName.Name = "textBoxRCloneName";
            textBoxRCloneName.Size = new Size(222, 31);
            textBoxRCloneName.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 50);
            label1.Name = "label1";
            label1.Size = new Size(120, 25);
            label1.TabIndex = 4;
            label1.Text = "RClone Name";
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(440, 318);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(112, 34);
            buttonOk.TabIndex = 16;
            buttonOk.Text = "Ok";
            buttonOk.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(298, 318);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(112, 34);
            buttonCancel.TabIndex = 17;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // RCloneForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 375);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(labelTitle);
            Controls.Add(pictureBox1);
            Margin = new Padding(2);
            Name = "RCloneForm";
            Text = "RClone Device Properties";
            Load += RCloneForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private Label labelTitle;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private TextBox textBoxRemotePath;
        private Label label2;
        private TextBox textBoxRCloneName;
        private Label label1;
        private Button buttonOk;
        private Button buttonCancel;
    }
}
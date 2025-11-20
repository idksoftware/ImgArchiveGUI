namespace iaget
{
    partial class FilenameForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FilenameForm));
            Titlelabel = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            buttonCancel = new Button();
            buttonOk = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            Titlelabel.TabIndex = 22;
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
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(13, 114);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(446, 150);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(199, 292);
            buttonCancel.Margin = new Padding(5, 6, 5, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(125, 44);
            buttonCancel.TabIndex = 40;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(334, 292);
            buttonOk.Margin = new Padding(5, 6, 5, 6);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(125, 44);
            buttonOk.TabIndex = 39;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            // 
            // FilenameForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(481, 365);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(groupBox1);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Name = "FilenameForm";
            Text = "FilenameForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Titlelabel;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private Button buttonCancel;
        private Button buttonOk;
    }
}
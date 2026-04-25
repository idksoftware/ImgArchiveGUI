namespace iatray
{
    partial class ImportStatusForm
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
            components = new System.ComponentModel.Container();
            labelOutput = new Label();
            backgroundWorker = new System.ComponentModel.BackgroundWorker();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // labelOutput
            // 
            labelOutput.AutoSize = true;
            labelOutput.Location = new Point(240, 213);
            labelOutput.Name = "labelOutput";
            labelOutput.Size = new Size(69, 25);
            labelOutput.TabIndex = 1;
            labelOutput.Text = "Output";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // ImportStatusForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelOutput);
            Name = "ImportStatusForm";
            Text = "ImportFolderListForm";
            Load += ImportStatusForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelOutput;
        private System.ComponentModel.BackgroundWorker backgroundWorker;
        private System.Windows.Forms.Timer timer1;
    }
}
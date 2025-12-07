namespace iaforms
{
    partial class JournalViewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JournalViewForm));
            TitleLabel = new Label();
            pictureBox1 = new PictureBox();
            buttonClose = new Button();
            listViewLogView = new ListView();
            columnHeaderItem = new ColumnHeader();
            columnHeaderFilename = new ColumnHeader();
            columnHeaderResult = new ColumnHeader();
            columnHeaderLocation = new ColumnHeader();
            columnHeaderValidation = new ColumnHeader();
            label6 = new Label();
            label1 = new Label();
            label2 = new Label();
            labelDate = new Label();
            labelIdent = new Label();
            labelSize = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.ForeColor = SystemColors.Highlight;
            TitleLabel.Location = new Point(77, 25);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(137, 25);
            TitleLabel.TabIndex = 23;
            TitleLabel.Text = "Journal View";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(27, 25);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 46);
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // buttonClose
            // 
            buttonClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose.Location = new Point(937, 944);
            buttonClose.Margin = new Padding(4, 5, 4, 5);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(115, 45);
            buttonClose.TabIndex = 24;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // listViewLogView
            // 
            listViewLogView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listViewLogView.Columns.AddRange(new ColumnHeader[] { columnHeaderItem, columnHeaderFilename, columnHeaderResult, columnHeaderLocation, columnHeaderValidation });
            listViewLogView.FullRowSelect = true;
            listViewLogView.Location = new Point(27, 110);
            listViewLogView.Name = "listViewLogView";
            listViewLogView.Size = new Size(1015, 759);
            listViewLogView.TabIndex = 25;
            listViewLogView.UseCompatibleStateImageBehavior = false;
            listViewLogView.View = View.Details;
            // 
            // columnHeaderItem
            // 
            columnHeaderItem.Text = "Item";
            // 
            // columnHeaderFilename
            // 
            columnHeaderFilename.Text = "Filename";
            columnHeaderFilename.Width = 350;
            // 
            // columnHeaderResult
            // 
            columnHeaderResult.Text = "Result";
            columnHeaderResult.Width = 80;
            // 
            // columnHeaderLocation
            // 
            columnHeaderLocation.Text = "Location";
            columnHeaderLocation.Width = 250;
            // 
            // columnHeaderValidation
            // 
            columnHeaderValidation.Text = "Validation";
            columnHeaderValidation.Width = 100;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Location = new Point(41, 926);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 93;
            label6.Text = "Ident:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(41, 954);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 94;
            label1.Text = "Size:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(41, 895);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 95;
            label2.Text = "Date:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelDate
            // 
            labelDate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelDate.AutoSize = true;
            labelDate.Location = new Point(108, 895);
            labelDate.Margin = new Padding(4, 0, 4, 0);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(85, 20);
            labelDate.TabIndex = 96;
            labelDate.Text = "2023/02/20";
            labelDate.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelIdent
            // 
            labelIdent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelIdent.AutoSize = true;
            labelIdent.Location = new Point(108, 926);
            labelIdent.Margin = new Padding(4, 0, 4, 0);
            labelIdent.Name = "labelIdent";
            labelIdent.Size = new Size(41, 20);
            labelIdent.TabIndex = 97;
            labelIdent.Text = "0002";
            labelIdent.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelSize
            // 
            labelSize.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelSize.AutoSize = true;
            labelSize.Location = new Point(108, 954);
            labelSize.Margin = new Padding(4, 0, 4, 0);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(41, 20);
            labelSize.TabIndex = 98;
            labelSize.Text = "2090";
            labelSize.TextAlign = ContentAlignment.MiddleRight;
            // 
            // JournalViewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1063, 1003);
            Controls.Add(labelSize);
            Controls.Add(labelIdent);
            Controls.Add(labelDate);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label6);
            Controls.Add(listViewLogView);
            Controls.Add(buttonClose);
            Controls.Add(TitleLabel);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "JournalViewForm";
            Text = "ImgArchive - Log View";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.ListView listViewLogView;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ColumnHeader columnHeaderItem;
        private System.Windows.Forms.ColumnHeader columnHeaderIdent;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelIdent;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.ColumnHeader columnHeaderDate;
        private System.Windows.Forms.ColumnHeader columnHeaderTime;
        private System.Windows.Forms.ColumnHeader columnHeaderLevel;
        private System.Windows.Forms.ColumnHeader columnHeaderDiscription;
        private ColumnHeader columnHeaderFilename;
        private ColumnHeader columnHeaderResult;
        private ColumnHeader columnHeaderLocation;
        private ColumnHeader columnHeaderValidation;
    }
}
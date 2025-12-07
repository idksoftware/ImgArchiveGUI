namespace iaforms
{
    partial class JournalListForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JournalListForm));
            buttonDone = new Button();
            pictureBox1 = new PictureBox();
            ListItems = new ListView();
            ItemColumn = new ColumnHeader();
            dateColumn = new ColumnHeader();
            identColumn = new ColumnHeader();
            sizeColumn = new ColumnHeader();
            filenameColumn = new ColumnHeader();
            TitleLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone.Location = new Point(464, 522);
            buttonDone.Margin = new Padding(4, 5, 4, 5);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(115, 42);
            buttonDone.TabIndex = 44;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(13, 14);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 46);
            pictureBox1.TabIndex = 43;
            pictureBox1.TabStop = false;
            // 
            // ListItems
            // 
            ListItems.Columns.AddRange(new ColumnHeader[] { ItemColumn, dateColumn, identColumn, sizeColumn, filenameColumn });
            ListItems.Location = new Point(13, 94);
            ListItems.Name = "ListItems";
            ListItems.Size = new Size(568, 413);
            ListItems.TabIndex = 42;
            ListItems.UseCompatibleStateImageBehavior = false;
            ListItems.View = View.Details;
            ListItems.Click += ListItems_Click;
            // 
            // ItemColumn
            // 
            ItemColumn.Text = "Item";
            ItemColumn.Width = 50;
            // 
            // dateColumn
            // 
            dateColumn.Text = "Date";
            dateColumn.Width = 100;
            // 
            // identColumn
            // 
            identColumn.Text = "Ident";
            identColumn.Width = 80;
            // 
            // sizeColumn
            // 
            sizeColumn.Text = "Size";
            sizeColumn.Width = 100;
            // 
            // filenameColumn
            // 
            filenameColumn.Text = "Filename";
            filenameColumn.Width = 250;
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.ForeColor = SystemColors.Highlight;
            TitleLabel.Location = new Point(73, 14);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(124, 25);
            TitleLabel.TabIndex = 45;
            TitleLabel.Text = "Journal List";
            // 
            // JournalListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(592, 578);
            Controls.Add(TitleLabel);
            Controls.Add(buttonDone);
            Controls.Add(pictureBox1);
            Controls.Add(ListItems);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "JournalListForm";
            Text = "Journal List";
            Load += JournalListForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonDone;
        private PictureBox pictureBox1;
        private ListView ListItems;
        private ColumnHeader ItemColumn;
        private ColumnHeader dateColumn;
        private ColumnHeader identColumn;
        private ColumnHeader sizeColumn;
        private ColumnHeader filenameColumn;
        private Label TitleLabel;
    }
}
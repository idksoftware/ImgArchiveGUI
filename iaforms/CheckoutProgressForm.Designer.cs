
namespace iaforms
{
    partial class CheckoutProgressForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckoutProgressForm));
            label1 = new Label();
            buttonPause = new Button();
            buttonCancel = new Button();
            label2 = new Label();
            timeRemainingLabel = new Label();
            name3 = new Label();
            progressBar = new ProgressBar();
            ActionLabel = new Label();
            selectedItems = new ListView();
            ItemColumn = new ColumnHeader();
            nameColumn = new ColumnHeader();
            statusColumn = new ColumnHeader();
            resultColumn = new ColumnHeader();
            imageList = new ImageList(components);
            buttonDone = new Button();
            timerStartProcess = new System.Windows.Forms.Timer(components);
            labelProcess = new Label();
            nameLabel = new Label();
            labelResult = new Label();
            label4 = new Label();
            label5 = new Label();
            labelComment = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 199);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(143, 25);
            label1.TabIndex = 32;
            label1.Text = "Time remaining: ";
            // 
            // buttonPause
            // 
            buttonPause.Image = (Image)resources.GetObject("buttonPause.Image");
            buttonPause.Location = new Point(829, 34);
            buttonPause.Margin = new Padding(5, 6, 5, 6);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new Size(35, 40);
            buttonPause.TabIndex = 31;
            buttonPause.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Image = (Image)resources.GetObject("buttonCancel.Image");
            buttonCancel.Location = new Point(882, 34);
            buttonCancel.Margin = new Padding(5, 6, 5, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(35, 40);
            buttonCancel.TabIndex = 30;
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 232);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(76, 25);
            label2.TabIndex = 28;
            label2.Text = "Process:";
            // 
            // timeRemainingLabel
            // 
            timeRemainingLabel.AutoSize = true;
            timeRemainingLabel.Location = new Point(158, 199);
            timeRemainingLabel.Margin = new Padding(5, 0, 5, 0);
            timeRemainingLabel.Name = "timeRemainingLabel";
            timeRemainingLabel.Size = new Size(62, 25);
            timeRemainingLabel.TabIndex = 27;
            timeRemainingLabel.Text = "About";
            // 
            // name3
            // 
            name3.AutoSize = true;
            name3.Location = new Point(22, 165);
            name3.Margin = new Padding(5, 0, 5, 0);
            name3.Name = "name3";
            name3.Size = new Size(63, 25);
            name3.TabIndex = 26;
            name3.Text = "Name:";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(26, 94);
            progressBar.Margin = new Padding(5, 6, 5, 6);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(891, 44);
            progressBar.TabIndex = 25;
            // 
            // ActionLabel
            // 
            ActionLabel.AutoSize = true;
            ActionLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ActionLabel.Location = new Point(21, 36);
            ActionLabel.Margin = new Padding(5, 0, 5, 0);
            ActionLabel.Name = "ActionLabel";
            ActionLabel.Size = new Size(220, 25);
            ActionLabel.TabIndex = 24;
            ActionLabel.Text = "Paused - 68% complete";
            // 
            // selectedItems
            // 
            selectedItems.Columns.AddRange(new ColumnHeader[] { ItemColumn, nameColumn, statusColumn, resultColumn });
            selectedItems.Location = new Point(26, 279);
            selectedItems.Margin = new Padding(4, 4, 4, 4);
            selectedItems.Name = "selectedItems";
            selectedItems.Size = new Size(1174, 465);
            selectedItems.SmallImageList = imageList;
            selectedItems.TabIndex = 33;
            selectedItems.UseCompatibleStateImageBehavior = false;
            selectedItems.View = View.Details;
            // 
            // ItemColumn
            // 
            ItemColumn.Text = "Item";
            // 
            // nameColumn
            // 
            nameColumn.Text = "Image";
            nameColumn.Width = 350;
            // 
            // statusColumn
            // 
            statusColumn.Text = "Status";
            // 
            // resultColumn
            // 
            resultColumn.Text = "Result";
            resultColumn.Width = 350;
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth8Bit;
            imageList.ImageStream = (ImageListStreamer)resources.GetObject("imageList.ImageStream");
            imageList.TransparentColor = Color.Transparent;
            imageList.Images.SetKeyName(0, "pending.bmp");
            imageList.Images.SetKeyName(1, "success.bmp");
            imageList.Images.SetKeyName(2, "warnings.bmp");
            imageList.Images.SetKeyName(3, "errors.bmp");
            imageList.Images.SetKeyName(4, "fatal.bmp");
            // 
            // buttonDone
            // 
            buttonDone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDone.Location = new Point(1070, 809);
            buttonDone.Margin = new Padding(5, 6, 5, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(131, 56);
            buttonDone.TabIndex = 34;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // timerStartProcess
            // 
            timerStartProcess.Interval = 500;
            timerStartProcess.Tick += timer1_Tick;
            // 
            // labelProcess
            // 
            labelProcess.AutoSize = true;
            labelProcess.Location = new Point(121, 234);
            labelProcess.Margin = new Padding(5, 0, 5, 0);
            labelProcess.Name = "labelProcess";
            labelProcess.Size = new Size(62, 25);
            labelProcess.TabIndex = 35;
            labelProcess.Text = "About";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(99, 165);
            nameLabel.Margin = new Padding(5, 0, 5, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(0, 25);
            nameLabel.TabIndex = 36;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(121, 810);
            labelResult.Margin = new Padding(5, 0, 5, 0);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(62, 25);
            labelResult.TabIndex = 40;
            labelResult.Text = "About";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 775);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 25);
            label4.TabIndex = 39;
            label4.Text = "Comment: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 809);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(68, 25);
            label5.TabIndex = 38;
            label5.Text = "Result: ";
            // 
            // labelComment
            // 
            labelComment.AutoSize = true;
            labelComment.Location = new Point(121, 775);
            labelComment.Margin = new Padding(5, 0, 5, 0);
            labelComment.Name = "labelComment";
            labelComment.Size = new Size(62, 25);
            labelComment.TabIndex = 37;
            labelComment.Text = "About";
            // 
            // CheckoutProgressForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1232, 882);
            Controls.Add(labelResult);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(labelComment);
            Controls.Add(nameLabel);
            Controls.Add(labelProcess);
            Controls.Add(buttonDone);
            Controls.Add(selectedItems);
            Controls.Add(label1);
            Controls.Add(buttonPause);
            Controls.Add(buttonCancel);
            Controls.Add(label2);
            Controls.Add(timeRemainingLabel);
            Controls.Add(name3);
            Controls.Add(progressBar);
            Controls.Add(ActionLabel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 4, 4, 4);
            Name = "CheckoutProgressForm";
            Text = "Check-Out";
            Load += OnLoad;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonPause;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label timeRemainingLabel;
        private System.Windows.Forms.Label name3;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label ActionLabel;
        private System.Windows.Forms.ListView selectedItems;
        private System.Windows.Forms.ColumnHeader ItemColumn;
        private System.Windows.Forms.ColumnHeader nameColumn;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.ImageList imageList;
        private System.Windows.Forms.Timer timerStartProcess;
        private System.Windows.Forms.Label labelProcess;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labelComment;
        private System.Windows.Forms.ColumnHeader statusColumn;
        private System.Windows.Forms.ColumnHeader resultColumn;
    }
}
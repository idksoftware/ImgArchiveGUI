
namespace iaforms
{
    partial class CheckinProgressForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckinProgressForm));
            label1 = new System.Windows.Forms.Label();
            buttonPause = new System.Windows.Forms.Button();
            buttonCancel = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            timeRemainingLabel = new System.Windows.Forms.Label();
            name3 = new System.Windows.Forms.Label();
            progressBar = new System.Windows.Forms.ProgressBar();
            ActionLabel = new System.Windows.Forms.Label();
            selectedItems = new System.Windows.Forms.ListView();
            ItemColumn = new System.Windows.Forms.ColumnHeader();
            nameColumn = new System.Windows.Forms.ColumnHeader();
            ststusColumn = new System.Windows.Forms.ColumnHeader();
            resultColumn = new System.Windows.Forms.ColumnHeader();
            imageList = new System.Windows.Forms.ImageList(components);
            buttonDone = new System.Windows.Forms.Button();
            timerStartProcess = new System.Windows.Forms.Timer(components);
            labelProcess = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(18, 170);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(120, 20);
            label1.TabIndex = 32;
            label1.Text = "Time remaining: ";
            // 
            // buttonPause
            // 
            buttonPause.Image = (System.Drawing.Image)resources.GetObject("buttonPause.Image");
            buttonPause.Location = new System.Drawing.Point(322, 22);
            buttonPause.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new System.Drawing.Size(29, 32);
            buttonPause.TabIndex = 31;
            buttonPause.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Image = (System.Drawing.Image)resources.GetObject("buttonCancel.Image");
            buttonCancel.Location = new System.Drawing.Point(365, 22);
            buttonCancel.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new System.Drawing.Size(29, 32);
            buttonCancel.TabIndex = 30;
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(18, 210);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(61, 20);
            label2.TabIndex = 28;
            label2.Text = "Process:";
            // 
            // timeRemainingLabel
            // 
            timeRemainingLabel.AutoSize = true;
            timeRemainingLabel.Location = new System.Drawing.Point(135, 170);
            timeRemainingLabel.Name = "timeRemainingLabel";
            timeRemainingLabel.Size = new System.Drawing.Size(50, 20);
            timeRemainingLabel.TabIndex = 27;
            timeRemainingLabel.Text = "About";
            // 
            // name3
            // 
            name3.AutoSize = true;
            name3.Location = new System.Drawing.Point(18, 132);
            name3.Name = "name3";
            name3.Size = new System.Drawing.Size(52, 20);
            name3.TabIndex = 26;
            name3.Text = "Name:";
            // 
            // progressBar
            // 
            progressBar.Location = new System.Drawing.Point(22, 75);
            progressBar.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(375, 35);
            progressBar.TabIndex = 25;
            // 
            // ActionLabel
            // 
            ActionLabel.AutoSize = true;
            ActionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            ActionLabel.Location = new System.Drawing.Point(17, 29);
            ActionLabel.Name = "ActionLabel";
            ActionLabel.Size = new System.Drawing.Size(187, 20);
            ActionLabel.TabIndex = 24;
            ActionLabel.Text = "Paused - 68% complete";
            // 
            // selectedItems
            // 
            selectedItems.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { ItemColumn, nameColumn, ststusColumn, resultColumn });
            selectedItems.Location = new System.Drawing.Point(19, 261);
            selectedItems.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            selectedItems.Name = "selectedItems";
            selectedItems.Size = new System.Drawing.Size(773, 373);
            selectedItems.SmallImageList = imageList;
            selectedItems.TabIndex = 33;
            selectedItems.UseCompatibleStateImageBehavior = false;
            selectedItems.View = System.Windows.Forms.View.Details;
            // 
            // ItemColumn
            // 
            ItemColumn.Text = "Item";
            // 
            // nameColumn
            // 
            nameColumn.Text = "Image";
            nameColumn.Width = 280;
            // 
            // ststusColumn
            // 
            ststusColumn.Text = "Status";
            ststusColumn.Width = 80;
            // 
            // resultColumn
            // 
            resultColumn.Text = "Result";
            resultColumn.Width = 500;
            // 
            // imageList
            // 
            imageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            imageList.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imageList.ImageStream");
            imageList.TransparentColor = System.Drawing.Color.Transparent;
            imageList.Images.SetKeyName(0, "pending.bmp");
            imageList.Images.SetKeyName(1, "success.bmp");
            imageList.Images.SetKeyName(2, "warnings.bmp");
            imageList.Images.SetKeyName(3, "errors.bmp");
            imageList.Images.SetKeyName(4, "fatal.bmp");
            // 
            // buttonDone
            // 
            buttonDone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            buttonDone.Location = new System.Drawing.Point(687, 653);
            buttonDone.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new System.Drawing.Size(105, 45);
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
            labelProcess.Location = new System.Drawing.Point(96, 210);
            labelProcess.Name = "labelProcess";
            labelProcess.Size = new System.Drawing.Size(50, 20);
            labelProcess.TabIndex = 35;
            labelProcess.Text = "About";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(79, 132);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(0, 20);
            nameLabel.TabIndex = 36;
            // 
            // CheckinProgressForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(819, 713);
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
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            Name = "CheckinProgressForm";
            Text = "Check-In";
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
        private System.Windows.Forms.ColumnHeader ststusColumn;
        private System.Windows.Forms.ColumnHeader resultColumn;
    }
}
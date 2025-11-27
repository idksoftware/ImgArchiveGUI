using System;

namespace iaadmingui
{
    partial class UserSpaceUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserSpaceUC));
            Titlelabel = new System.Windows.Forms.Label();
            groupBox5 = new System.Windows.Forms.GroupBox();
            buttonWebPicturesLocation = new System.Windows.Forms.Button();
            label4 = new System.Windows.Forms.Label();
            textBoxWebPicturesLocation = new System.Windows.Forms.TextBox();
            buttonPicturesLocation = new System.Windows.Forms.Button();
            label3 = new System.Windows.Forms.Label();
            textBoxPicturesLocation = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            buttonWorkspaceLocation = new System.Windows.Forms.Button();
            textBoxWorkspaceLocation = new System.Windows.Forms.TextBox();
            buttonUserSpaceLocation = new System.Windows.Forms.Button();
            checkBoxWorkspaceCheckout = new System.Windows.Forms.CheckBox();
            checkBoxWorkspaceEnabled = new System.Windows.Forms.CheckBox();
            checkBoxWWWEnabled = new System.Windows.Forms.CheckBox();
            checkBoxPicturesEnabled = new System.Windows.Forms.CheckBox();
            label14 = new System.Windows.Forms.Label();
            textBoxUserSpaceLocation = new System.Windows.Forms.TextBox();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            folderBrowser = new System.Windows.Forms.FolderBrowserDialog();
            label17 = new System.Windows.Forms.Label();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = System.Drawing.SystemColors.Highlight;
            Titlelabel.Location = new System.Drawing.Point(78, 45);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new System.Drawing.Size(235, 25);
            Titlelabel.TabIndex = 22;
            Titlelabel.Text = "User Space  Properties";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(buttonWebPicturesLocation);
            groupBox5.Controls.Add(label4);
            groupBox5.Controls.Add(textBoxWebPicturesLocation);
            groupBox5.Controls.Add(buttonPicturesLocation);
            groupBox5.Controls.Add(label3);
            groupBox5.Controls.Add(textBoxPicturesLocation);
            groupBox5.Controls.Add(label2);
            groupBox5.Controls.Add(buttonWorkspaceLocation);
            groupBox5.Controls.Add(textBoxWorkspaceLocation);
            groupBox5.Controls.Add(buttonUserSpaceLocation);
            groupBox5.Controls.Add(checkBoxWorkspaceCheckout);
            groupBox5.Controls.Add(checkBoxWorkspaceEnabled);
            groupBox5.Controls.Add(checkBoxWWWEnabled);
            groupBox5.Controls.Add(checkBoxPicturesEnabled);
            groupBox5.Controls.Add(label14);
            groupBox5.Controls.Add(textBoxUserSpaceLocation);
            groupBox5.Location = new System.Drawing.Point(16, 129);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new System.Drawing.Size(987, 646);
            groupBox5.TabIndex = 45;
            groupBox5.TabStop = false;
            groupBox5.Text = "User Space";
            // 
            // buttonWebPicturesLocation
            // 
            buttonWebPicturesLocation.Location = new System.Drawing.Point(882, 571);
            buttonWebPicturesLocation.Name = "buttonWebPicturesLocation";
            buttonWebPicturesLocation.Size = new System.Drawing.Size(80, 32);
            buttonWebPicturesLocation.TabIndex = 77;
            buttonWebPicturesLocation.Text = "Browse";
            buttonWebPicturesLocation.UseVisualStyleBackColor = true;
            buttonWebPicturesLocation.Click += buttonWebPicturesLocation_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(7, 534);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(155, 20);
            label4.TabIndex = 76;
            label4.Text = "Web Pictures location:";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxWebPicturesLocation
            // 
            textBoxWebPicturesLocation.Location = new System.Drawing.Point(184, 534);
            textBoxWebPicturesLocation.Name = "textBoxWebPicturesLocation";
            textBoxWebPicturesLocation.ReadOnly = true;
            textBoxWebPicturesLocation.Size = new System.Drawing.Size(776, 27);
            textBoxWebPicturesLocation.TabIndex = 75;
            // 
            // buttonPicturesLocation
            // 
            buttonPicturesLocation.Location = new System.Drawing.Point(882, 383);
            buttonPicturesLocation.Name = "buttonPicturesLocation";
            buttonPicturesLocation.Size = new System.Drawing.Size(80, 32);
            buttonPicturesLocation.TabIndex = 74;
            buttonPicturesLocation.Text = "Browse";
            buttonPicturesLocation.UseVisualStyleBackColor = true;
            buttonPicturesLocation.Click += buttonPicturesLocation_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(41, 351);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(121, 20);
            label3.TabIndex = 73;
            label3.Text = "Pictures location:";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxPicturesLocation
            // 
            textBoxPicturesLocation.Location = new System.Drawing.Point(184, 346);
            textBoxPicturesLocation.Name = "textBoxPicturesLocation";
            textBoxPicturesLocation.ReadOnly = true;
            textBoxPicturesLocation.Size = new System.Drawing.Size(776, 27);
            textBoxPicturesLocation.TabIndex = 72;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(14, 220);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(146, 20);
            label2.TabIndex = 71;
            label2.Text = "Work space location:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonWorkspaceLocation
            // 
            buttonWorkspaceLocation.Location = new System.Drawing.Point(882, 252);
            buttonWorkspaceLocation.Name = "buttonWorkspaceLocation";
            buttonWorkspaceLocation.Size = new System.Drawing.Size(80, 32);
            buttonWorkspaceLocation.TabIndex = 70;
            buttonWorkspaceLocation.Text = "Browse";
            buttonWorkspaceLocation.UseVisualStyleBackColor = true;
            buttonWorkspaceLocation.Click += buttonWorkspaceLocation_Click;
            // 
            // textBoxWorkspaceLocation
            // 
            textBoxWorkspaceLocation.Location = new System.Drawing.Point(184, 215);
            textBoxWorkspaceLocation.Name = "textBoxWorkspaceLocation";
            textBoxWorkspaceLocation.ReadOnly = true;
            textBoxWorkspaceLocation.Size = new System.Drawing.Size(776, 27);
            textBoxWorkspaceLocation.TabIndex = 69;
            // 
            // buttonUserSpaceLocation
            // 
            buttonUserSpaceLocation.Location = new System.Drawing.Point(882, 118);
            buttonUserSpaceLocation.Name = "buttonUserSpaceLocation";
            buttonUserSpaceLocation.Size = new System.Drawing.Size(80, 32);
            buttonUserSpaceLocation.TabIndex = 68;
            buttonUserSpaceLocation.Text = "Browse";
            buttonUserSpaceLocation.UseVisualStyleBackColor = true;
            buttonUserSpaceLocation.Click += buttonUserSpaceLocation_Click;
            // 
            // checkBoxWorkspaceCheckout
            // 
            checkBoxWorkspaceCheckout.AutoSize = true;
            checkBoxWorkspaceCheckout.Location = new System.Drawing.Point(436, 268);
            checkBoxWorkspaceCheckout.Name = "checkBoxWorkspaceCheckout";
            checkBoxWorkspaceCheckout.Size = new System.Drawing.Size(175, 24);
            checkBoxWorkspaceCheckout.TabIndex = 53;
            checkBoxWorkspaceCheckout.Text = "Enable Auto checkout";
            checkBoxWorkspaceCheckout.UseVisualStyleBackColor = true;
            // 
            // checkBoxWorkspaceEnabled
            // 
            checkBoxWorkspaceEnabled.AutoSize = true;
            checkBoxWorkspaceEnabled.Location = new System.Drawing.Point(184, 268);
            checkBoxWorkspaceEnabled.Name = "checkBoxWorkspaceEnabled";
            checkBoxWorkspaceEnabled.Size = new System.Drawing.Size(161, 24);
            checkBoxWorkspaceEnabled.TabIndex = 52;
            checkBoxWorkspaceEnabled.Text = "Workspace Enabled";
            checkBoxWorkspaceEnabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxWWWEnabled
            // 
            checkBoxWWWEnabled.AutoSize = true;
            checkBoxWWWEnabled.Location = new System.Drawing.Point(188, 577);
            checkBoxWWWEnabled.Name = "checkBoxWWWEnabled";
            checkBoxWWWEnabled.Size = new System.Drawing.Size(131, 24);
            checkBoxWWWEnabled.TabIndex = 51;
            checkBoxWWWEnabled.Text = "WWW Enabled";
            checkBoxWWWEnabled.UseVisualStyleBackColor = true;
            // 
            // checkBoxPicturesEnabled
            // 
            checkBoxPicturesEnabled.AutoSize = true;
            checkBoxPicturesEnabled.Location = new System.Drawing.Point(184, 389);
            checkBoxPicturesEnabled.Name = "checkBoxPicturesEnabled";
            checkBoxPicturesEnabled.Size = new System.Drawing.Size(140, 24);
            checkBoxPicturesEnabled.TabIndex = 50;
            checkBoxPicturesEnabled.Text = "Pictures Enabled";
            checkBoxPicturesEnabled.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new System.Drawing.Point(20, 86);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(141, 20);
            label14.TabIndex = 49;
            label14.Text = "User space location:";
            label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxUserSpaceLocation
            // 
            textBoxUserSpaceLocation.Location = new System.Drawing.Point(184, 82);
            textBoxUserSpaceLocation.Name = "textBoxUserSpaceLocation";
            textBoxUserSpaceLocation.ReadOnly = true;
            textBoxUserSpaceLocation.Size = new System.Drawing.Size(776, 27);
            textBoxUserSpaceLocation.TabIndex = 48;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new System.Drawing.Point(16, 29);
            pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(43, 46);
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            // 
            // label17
            // 
            label17.Location = new System.Drawing.Point(344, 45);
            label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new System.Drawing.Size(621, 65);
            label17.TabIndex = 74;
            label17.Text = "This Sets the User Space locations and options";
            // 
            // UserSpaceUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(label17);
            Controls.Add(groupBox5);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "UserSpaceUC";
            Size = new System.Drawing.Size(1040, 923);
            Load += UserSpaceUC_Load;
            Leave += UserSpaceUC_Leave;
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button buttonWebPicturesLocation;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxWebPicturesLocation;
        private System.Windows.Forms.Button buttonPicturesLocation;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxPicturesLocation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonWorkspaceLocation;
        private System.Windows.Forms.TextBox textBoxWorkspaceLocation;
        private System.Windows.Forms.Button buttonUserSpaceLocation;
        private System.Windows.Forms.CheckBox checkBoxWorkspaceCheckout;
        private System.Windows.Forms.CheckBox checkBoxWorkspaceEnabled;
        private System.Windows.Forms.CheckBox checkBoxWWWEnabled;
        private System.Windows.Forms.CheckBox checkBoxPicturesEnabled;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBoxUserSpaceLocation;
        private System.Windows.Forms.FolderBrowserDialog folderBrowser;
        private String pathLocation = null;
        private System.Windows.Forms.Label label17;
    }
}

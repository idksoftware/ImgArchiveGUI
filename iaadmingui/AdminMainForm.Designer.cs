namespace iaadmingui
{
    partial class AdminMainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMainForm));
            menuStrip = new System.Windows.Forms.MenuStrip();
            fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            configurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            generalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            vaultToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            userSpaceToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            allowedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            eXIFToolToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            metadataTemplatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            fileNameFormatToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            cloudBackupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            actionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            syncToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            purgeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            validateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            archiveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            veiwToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            logsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            wizardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            Titlelabel = new System.Windows.Forms.Label();
            groupBoxMain = new System.Windows.Forms.GroupBox();
            panelButtons = new System.Windows.Forms.Panel();
            buttonDone = new System.Windows.Forms.Button();
            CancalButton = new System.Windows.Forms.Button();
            ApplyButton = new System.Windows.Forms.Button();
            menuStrip.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { fileToolStripMenuItem, configurationToolStripMenuItem, actionsToolStripMenuItem, veiwToolStripMenuItem, helpToolStripMenuItem });
            menuStrip.Location = new System.Drawing.Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            menuStrip.Size = new System.Drawing.Size(1037, 28);
            menuStrip.TabIndex = 3;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new System.Drawing.Size(116, 26);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // configurationToolStripMenuItem
            // 
            configurationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { generalToolStripMenuItem, toolStripSeparator1, vaultToolStripMenuItem1, userSpaceToolStripMenuItem1, toolStripSeparator2, allowedToolStripMenuItem, eXIFToolToolStripMenuItem, metadataTemplatesToolStripMenuItem, fileNameFormatToolStripMenuItem, cloudBackupToolStripMenuItem });
            configurationToolStripMenuItem.Name = "configurationToolStripMenuItem";
            configurationToolStripMenuItem.Size = new System.Drawing.Size(114, 24);
            configurationToolStripMenuItem.Text = "Configuration";
            // 
            // generalToolStripMenuItem
            // 
            generalToolStripMenuItem.Name = "generalToolStripMenuItem";
            generalToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            generalToolStripMenuItem.Text = "General";
            generalToolStripMenuItem.Click += generalToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(225, 6);
            // 
            // vaultToolStripMenuItem1
            // 
            vaultToolStripMenuItem1.Name = "vaultToolStripMenuItem1";
            vaultToolStripMenuItem1.Size = new System.Drawing.Size(228, 26);
            vaultToolStripMenuItem1.Text = "Vault";
            vaultToolStripMenuItem1.Click += vaultToolStripMenuItem1_Click;
            // 
            // userSpaceToolStripMenuItem1
            // 
            userSpaceToolStripMenuItem1.Name = "userSpaceToolStripMenuItem1";
            userSpaceToolStripMenuItem1.Size = new System.Drawing.Size(228, 26);
            userSpaceToolStripMenuItem1.Text = "User Space";
            userSpaceToolStripMenuItem1.Click += userSpaceToolStripMenuItem1_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(225, 6);
            // 
            // allowedToolStripMenuItem
            // 
            allowedToolStripMenuItem.Name = "allowedToolStripMenuItem";
            allowedToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            allowedToolStripMenuItem.Text = "Allowed";
            allowedToolStripMenuItem.Click += allowedToolStripMenuItem_Click;
            // 
            // eXIFToolToolStripMenuItem
            // 
            eXIFToolToolStripMenuItem.Name = "eXIFToolToolStripMenuItem";
            eXIFToolToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            eXIFToolToolStripMenuItem.Text = "EXIF Tool";
            eXIFToolToolStripMenuItem.Click += eXIFToolToolStripMenuItem_Click;
            // 
            // metadataTemplatesToolStripMenuItem
            // 
            metadataTemplatesToolStripMenuItem.Name = "metadataTemplatesToolStripMenuItem";
            metadataTemplatesToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            metadataTemplatesToolStripMenuItem.Text = "Metadata Templates";
            metadataTemplatesToolStripMenuItem.Click += metadataTemplatesToolStripMenuItem_Click;
            // 
            // fileNameFormatToolStripMenuItem
            // 
            fileNameFormatToolStripMenuItem.Name = "fileNameFormatToolStripMenuItem";
            fileNameFormatToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            fileNameFormatToolStripMenuItem.Text = "File naming";
            fileNameFormatToolStripMenuItem.Click += fileNameFormatToolStripMenuItem_Click;
            // 
            // cloudBackupToolStripMenuItem
            // 
            cloudBackupToolStripMenuItem.Name = "cloudBackupToolStripMenuItem";
            cloudBackupToolStripMenuItem.Size = new System.Drawing.Size(228, 26);
            cloudBackupToolStripMenuItem.Text = "Cloud Backup";
            cloudBackupToolStripMenuItem.Click += cloudBackupToolStripMenuItem_Click;
            // 
            // actionsToolStripMenuItem
            // 
            actionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { syncToolStripMenuItem, purgeToolStripMenuItem, validateToolStripMenuItem, archiveToolStripMenuItem });
            actionsToolStripMenuItem.Name = "actionsToolStripMenuItem";
            actionsToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            actionsToolStripMenuItem.Text = "Actions";
            // 
            // syncToolStripMenuItem
            // 
            syncToolStripMenuItem.Name = "syncToolStripMenuItem";
            syncToolStripMenuItem.Size = new System.Drawing.Size(146, 26);
            syncToolStripMenuItem.Text = "Sync";
            syncToolStripMenuItem.Click += syncToolStripMenuItem_Click;
            // 
            // purgeToolStripMenuItem
            // 
            purgeToolStripMenuItem.Name = "purgeToolStripMenuItem";
            purgeToolStripMenuItem.Size = new System.Drawing.Size(146, 26);
            purgeToolStripMenuItem.Text = "Purge";
            purgeToolStripMenuItem.Click += purgeToolStripMenuItem_Click;
            // 
            // validateToolStripMenuItem
            // 
            validateToolStripMenuItem.Name = "validateToolStripMenuItem";
            validateToolStripMenuItem.Size = new System.Drawing.Size(146, 26);
            validateToolStripMenuItem.Text = "Validate";
            validateToolStripMenuItem.Click += validateToolStripMenuItem_Click;
            // 
            // archiveToolStripMenuItem
            // 
            archiveToolStripMenuItem.Name = "archiveToolStripMenuItem";
            archiveToolStripMenuItem.Size = new System.Drawing.Size(146, 26);
            archiveToolStripMenuItem.Text = "Archive";
            archiveToolStripMenuItem.Click += archiveToolStripMenuItem_Click;
            // 
            // veiwToolStripMenuItem
            // 
            veiwToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { logsToolStripMenuItem });
            veiwToolStripMenuItem.Name = "veiwToolStripMenuItem";
            veiwToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            veiwToolStripMenuItem.Text = "View";
            // 
            // logsToolStripMenuItem
            // 
            logsToolStripMenuItem.Name = "logsToolStripMenuItem";
            logsToolStripMenuItem.Size = new System.Drawing.Size(123, 26);
            logsToolStripMenuItem.Text = "Logs";
            logsToolStripMenuItem.Click += logsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { wizardToolStripMenuItem, aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // wizardToolStripMenuItem
            // 
            wizardToolStripMenuItem.Name = "wizardToolStripMenuItem";
            wizardToolStripMenuItem.Size = new System.Drawing.Size(139, 26);
            wizardToolStripMenuItem.Text = "Wizard";
            wizardToolStripMenuItem.Click += wizardToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new System.Drawing.Size(139, 26);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = System.Drawing.SystemColors.Highlight;
            Titlelabel.Location = new System.Drawing.Point(64, 42);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new System.Drawing.Size(0, 25);
            Titlelabel.TabIndex = 20;
            // 
            // groupBoxMain
            // 
            groupBoxMain.Dock = System.Windows.Forms.DockStyle.Top;
            groupBoxMain.Location = new System.Drawing.Point(0, 28);
            groupBoxMain.Name = "groupBoxMain";
            groupBoxMain.Size = new System.Drawing.Size(1037, 807);
            groupBoxMain.TabIndex = 21;
            groupBoxMain.TabStop = false;
            // 
            // panelButtons
            // 
            panelButtons.BackColor = System.Drawing.SystemColors.Control;
            panelButtons.Controls.Add(buttonDone);
            panelButtons.Controls.Add(CancalButton);
            panelButtons.Controls.Add(ApplyButton);
            panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            panelButtons.Location = new System.Drawing.Point(0, 846);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new System.Drawing.Size(1037, 68);
            panelButtons.TabIndex = 22;
            // 
            // buttonDone
            // 
            buttonDone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            buttonDone.Location = new System.Drawing.Point(12, 19);
            buttonDone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new System.Drawing.Size(100, 35);
            buttonDone.TabIndex = 26;
            buttonDone.Text = "Done";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // CancalButton
            // 
            CancalButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            CancalButton.Location = new System.Drawing.Point(796, 19);
            CancalButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            CancalButton.Name = "CancalButton";
            CancalButton.Size = new System.Drawing.Size(100, 35);
            CancalButton.TabIndex = 25;
            CancalButton.Text = "Cancal";
            CancalButton.UseVisualStyleBackColor = true;
            CancalButton.Click += CancalButton_Click;
            // 
            // ApplyButton
            // 
            ApplyButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            ApplyButton.Location = new System.Drawing.Point(915, 19);
            ApplyButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            ApplyButton.Name = "ApplyButton";
            ApplyButton.Size = new System.Drawing.Size(100, 35);
            ApplyButton.TabIndex = 24;
            ApplyButton.Text = "Apply";
            ApplyButton.UseVisualStyleBackColor = true;
            ApplyButton.Click += ApplyButton_Click;
            // 
            // AdminMainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new System.Drawing.Size(1037, 914);
            Controls.Add(panelButtons);
            Controls.Add(groupBoxMain);
            Controls.Add(Titlelabel);
            Controls.Add(menuStrip);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            MaximumSize = new System.Drawing.Size(1059, 970);
            Name = "AdminMainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            Text = "Image Archive -Adminatrator";
            Load += AdminMainForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem syncToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem purgeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem validateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem archiveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem veiwToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wizardToolStripMenuItem;
        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.GroupBox groupBoxMain;
        private System.Windows.Forms.ToolStripMenuItem configurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generalToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem vaultToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem userSpaceToolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem allowedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eXIFToolToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem metadataTemplatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileNameFormatToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logsToolStripMenuItem;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button CancalButton;
        private System.Windows.Forms.Button ApplyButton;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.ToolStripMenuItem cloudBackupToolStripMenuItem;
    }
}


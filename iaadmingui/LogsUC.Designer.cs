namespace iaadmingui
{
    partial class LogsUC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogsUC));
            Titlelabel = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            tabControlLogs = new System.Windows.Forms.TabControl();
            tabPageAdmin = new System.Windows.Forms.TabPage();
            listViewAdmin = new System.Windows.Forms.ListView();
            columnHeaderAdminItem = new System.Windows.Forms.ColumnHeader();
            columnHeaderAdminDate = new System.Windows.Forms.ColumnHeader();
            columnHeaderAdminIdent = new System.Windows.Forms.ColumnHeader();
            columnHeaderAdminSize = new System.Windows.Forms.ColumnHeader();
            tabPageVault = new System.Windows.Forms.TabPage();
            listViewVault = new System.Windows.Forms.ListView();
            columnHeaderVaultItem = new System.Windows.Forms.ColumnHeader();
            columnHeaderVaultDate = new System.Windows.Forms.ColumnHeader();
            columnHeaderVaultIdent = new System.Windows.Forms.ColumnHeader();
            columnHeaderVaultSize = new System.Windows.Forms.ColumnHeader();
            tabPageRbk = new System.Windows.Forms.TabPage();
            listViewRbk = new System.Windows.Forms.ListView();
            columnHeaderItem = new System.Windows.Forms.ColumnHeader();
            columnHeaderDate = new System.Windows.Forms.ColumnHeader();
            columnHeaderIdent = new System.Windows.Forms.ColumnHeader();
            columnHeaderSize = new System.Windows.Forms.ColumnHeader();
            columnHeaderFilename = new System.Windows.Forms.ColumnHeader();
            tabPageFinder = new System.Windows.Forms.TabPage();
            listViewFinder = new System.Windows.Forms.ListView();
            columnHeaderFinderItem = new System.Windows.Forms.ColumnHeader();
            columnHeaderFinderDate = new System.Windows.Forms.ColumnHeader();
            columnHeaderFinderIdent = new System.Windows.Forms.ColumnHeader();
            columnHeaderFinderFilename = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabControlLogs.SuspendLayout();
            tabPageAdmin.SuspendLayout();
            tabPageVault.SuspendLayout();
            tabPageRbk.SuspendLayout();
            tabPageFinder.SuspendLayout();
            SuspendLayout();
            // 
            // Titlelabel
            // 
            Titlelabel.AutoSize = true;
            Titlelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Titlelabel.ForeColor = System.Drawing.SystemColors.Highlight;
            Titlelabel.Location = new System.Drawing.Point(85, 34);
            Titlelabel.Name = "Titlelabel";
            Titlelabel.Size = new System.Drawing.Size(152, 25);
            Titlelabel.TabIndex = 26;
            Titlelabel.Text = "View Log Data";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new System.Drawing.Point(23, 27);
            pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(43, 46);
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // tabControlLogs
            // 
            tabControlLogs.Controls.Add(tabPageAdmin);
            tabControlLogs.Controls.Add(tabPageVault);
            tabControlLogs.Controls.Add(tabPageRbk);
            tabControlLogs.Controls.Add(tabPageFinder);
            tabControlLogs.Location = new System.Drawing.Point(16, 129);
            tabControlLogs.Name = "tabControlLogs";
            tabControlLogs.SelectedIndex = 0;
            tabControlLogs.Size = new System.Drawing.Size(1005, 661);
            tabControlLogs.TabIndex = 27;
            // 
            // tabPageAdmin
            // 
            tabPageAdmin.Controls.Add(listViewAdmin);
            tabPageAdmin.Location = new System.Drawing.Point(4, 29);
            tabPageAdmin.Name = "tabPageAdmin";
            tabPageAdmin.Padding = new System.Windows.Forms.Padding(3);
            tabPageAdmin.Size = new System.Drawing.Size(890, 628);
            tabPageAdmin.TabIndex = 0;
            tabPageAdmin.Text = "Admin Logs";
            tabPageAdmin.UseVisualStyleBackColor = true;
            // 
            // listViewAdmin
            // 
            listViewAdmin.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderAdminItem, columnHeaderAdminDate, columnHeaderAdminIdent, columnHeaderAdminSize });
            listViewAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewAdmin.FullRowSelect = true;
            listViewAdmin.Location = new System.Drawing.Point(3, 3);
            listViewAdmin.Name = "listViewAdmin";
            listViewAdmin.Size = new System.Drawing.Size(884, 622);
            listViewAdmin.TabIndex = 0;
            listViewAdmin.UseCompatibleStateImageBehavior = false;
            listViewAdmin.View = System.Windows.Forms.View.Details;
            listViewAdmin.Click += listViewAdmin_Click;
            // 
            // columnHeaderAdminItem
            // 
            columnHeaderAdminItem.Text = "Item";
            // 
            // columnHeaderAdminDate
            // 
            columnHeaderAdminDate.Text = "Date";
            // 
            // columnHeaderAdminIdent
            // 
            columnHeaderAdminIdent.Text = "Ident";
            // 
            // columnHeaderAdminSize
            // 
            columnHeaderAdminSize.Text = "Size";
            // 
            // tabPageVault
            // 
            tabPageVault.Controls.Add(listViewVault);
            tabPageVault.Location = new System.Drawing.Point(4, 29);
            tabPageVault.Name = "tabPageVault";
            tabPageVault.Padding = new System.Windows.Forms.Padding(3);
            tabPageVault.Size = new System.Drawing.Size(890, 628);
            tabPageVault.TabIndex = 1;
            tabPageVault.Text = "Vault Logs";
            tabPageVault.UseVisualStyleBackColor = true;
            // 
            // listViewVault
            // 
            listViewVault.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderVaultItem, columnHeaderVaultDate, columnHeaderVaultIdent, columnHeaderVaultSize });
            listViewVault.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewVault.FullRowSelect = true;
            listViewVault.Location = new System.Drawing.Point(3, 3);
            listViewVault.Name = "listViewVault";
            listViewVault.Size = new System.Drawing.Size(884, 622);
            listViewVault.TabIndex = 0;
            listViewVault.UseCompatibleStateImageBehavior = false;
            listViewVault.View = System.Windows.Forms.View.Details;
            listViewVault.SelectedIndexChanged += listView1_SelectedIndexChanged;
            listViewVault.Click += listViewVault_Click;
            // 
            // columnHeaderVaultItem
            // 
            columnHeaderVaultItem.Text = "Item";
            columnHeaderVaultItem.Width = 50;
            // 
            // columnHeaderVaultDate
            // 
            columnHeaderVaultDate.Text = "Date";
            columnHeaderVaultDate.Width = 100;
            // 
            // columnHeaderVaultIdent
            // 
            columnHeaderVaultIdent.Text = "Ident";
            columnHeaderVaultIdent.Width = 100;
            // 
            // columnHeaderVaultSize
            // 
            columnHeaderVaultSize.Text = "Size";
            columnHeaderVaultSize.Width = 100;
            // 
            // tabPageRbk
            // 
            tabPageRbk.Controls.Add(listViewRbk);
            tabPageRbk.Location = new System.Drawing.Point(4, 29);
            tabPageRbk.Name = "tabPageRbk";
            tabPageRbk.Size = new System.Drawing.Size(890, 628);
            tabPageRbk.TabIndex = 2;
            tabPageRbk.Text = "Cloud Logs";
            tabPageRbk.UseVisualStyleBackColor = true;
            // 
            // listViewRbk
            // 
            listViewRbk.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderItem, columnHeaderDate, columnHeaderIdent, columnHeaderSize, columnHeaderFilename });
            listViewRbk.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewRbk.FullRowSelect = true;
            listViewRbk.Location = new System.Drawing.Point(0, 0);
            listViewRbk.Name = "listViewRbk";
            listViewRbk.Size = new System.Drawing.Size(890, 628);
            listViewRbk.TabIndex = 0;
            listViewRbk.UseCompatibleStateImageBehavior = false;
            listViewRbk.View = System.Windows.Forms.View.Details;
            listViewRbk.Click += listViewRbk_Click;
            // 
            // columnHeaderItem
            // 
            columnHeaderItem.Text = "Item";
            // 
            // columnHeaderDate
            // 
            columnHeaderDate.Text = "Date";
            // 
            // columnHeaderIdent
            // 
            columnHeaderIdent.Text = "Ident";
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Size";
            // 
            // columnHeaderFilename
            // 
            columnHeaderFilename.Text = "Filename";
            // 
            // tabPageFinder
            // 
            tabPageFinder.Controls.Add(listViewFinder);
            tabPageFinder.Location = new System.Drawing.Point(4, 29);
            tabPageFinder.Name = "tabPageFinder";
            tabPageFinder.Size = new System.Drawing.Size(997, 628);
            tabPageFinder.TabIndex = 3;
            tabPageFinder.Text = "Finder Logs";
            tabPageFinder.UseVisualStyleBackColor = true;
            // 
            // listViewFinder
            // 
            listViewFinder.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeaderFinderItem, columnHeaderFinderDate, columnHeaderFinderIdent, columnHeaderFinderFilename });
            listViewFinder.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewFinder.FullRowSelect = true;
            listViewFinder.Location = new System.Drawing.Point(0, 0);
            listViewFinder.Name = "listViewFinder";
            listViewFinder.Size = new System.Drawing.Size(997, 628);
            listViewFinder.TabIndex = 0;
            listViewFinder.UseCompatibleStateImageBehavior = false;
            listViewFinder.View = System.Windows.Forms.View.Details;
            listViewFinder.Click += listViewFinder_Click;
            // 
            // columnHeaderFinderItem
            // 
            columnHeaderFinderItem.Text = "Item";
            // 
            // columnHeaderFinderDate
            // 
            columnHeaderFinderDate.Text = "Date";
            // 
            // columnHeaderFinderIdent
            // 
            columnHeaderFinderIdent.Text = "Ident";
            // 
            // columnHeaderFinderFilename
            // 
            columnHeaderFinderFilename.Text = "Filename";
            // 
            // LogsUC
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(tabControlLogs);
            Controls.Add(Titlelabel);
            Controls.Add(pictureBox1);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "LogsUC";
            Size = new System.Drawing.Size(1040, 923);
            Load += LogsUC_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabControlLogs.ResumeLayout(false);
            tabPageAdmin.ResumeLayout(false);
            tabPageVault.ResumeLayout(false);
            tabPageRbk.ResumeLayout(false);
            tabPageFinder.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Titlelabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tabControlLogs;
        private System.Windows.Forms.TabPage tabPageAdmin;
        private System.Windows.Forms.TabPage tabPageVault;
        private System.Windows.Forms.ListView listViewAdmin;
        private System.Windows.Forms.ListView listViewVault;
        private System.Windows.Forms.ColumnHeader columnHeaderVaultItem;
        private System.Windows.Forms.ColumnHeader columnHeaderVaultDate;
        private System.Windows.Forms.ColumnHeader columnHeaderVaultIdent;
        private System.Windows.Forms.ColumnHeader columnHeaderVaultSize;
        private System.Windows.Forms.ColumnHeader columnHeaderAdminItem;
        private System.Windows.Forms.ColumnHeader columnHeaderAdminDate;
        private System.Windows.Forms.ColumnHeader columnHeaderAdminIdent;
        private System.Windows.Forms.ColumnHeader columnHeaderAdminSize;
        private System.Windows.Forms.TabPage tabPageRbk;
        private System.Windows.Forms.TabPage tabPageFinder;
        private System.Windows.Forms.ListView listViewRbk;
        private System.Windows.Forms.ListView listViewFinder;
        private System.Windows.Forms.ColumnHeader columnHeaderItem;
        private System.Windows.Forms.ColumnHeader columnHeaderDate;
        private System.Windows.Forms.ColumnHeader columnHeaderIdent;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderFilename;
        private System.Windows.Forms.ColumnHeader columnHeaderFinderItem;
        private System.Windows.Forms.ColumnHeader columnHeaderFinderDate;
        private System.Windows.Forms.ColumnHeader columnHeaderFinderIdent;
        private System.Windows.Forms.ColumnHeader columnHeaderFinderFilename;
    }
}

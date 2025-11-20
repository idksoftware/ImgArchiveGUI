namespace iaforms
{
    partial class ChangeIPTCForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeIPTCForm));
            label70 = new Label();
            label62 = new Label();
            label60 = new Label();
            label58 = new Label();
            label56 = new Label();
            groupBox8 = new GroupBox();
            textBoxJobTitle = new TextBox();
            textBoxCreator = new TextBox();
            textBoxInstructions = new TextBox();
            textBoxSource = new TextBox();
            textBoxCategory = new TextBox();
            textBoxHeadline = new TextBox();
            textBoxCopyrightUrl = new TextBox();
            textBoxUsageRights = new TextBox();
            textBoxSourceUrl = new TextBox();
            label77 = new Label();
            label64 = new Label();
            label66 = new Label();
            label68 = new Label();
            buttonCancel = new Button();
            buttonOk = new Button();
            groupBox8.SuspendLayout();
            SuspendLayout();
            // 
            // label70
            // 
            label70.AutoSize = true;
            label70.Location = new Point(123, 247);
            label70.Margin = new Padding(4, 0, 4, 0);
            label70.Name = "label70";
            label70.Size = new Size(88, 25);
            label70.TabIndex = 50;
            label70.Text = "Category:";
            label70.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label62
            // 
            label62.AutoSize = true;
            label62.Location = new Point(121, 198);
            label62.Margin = new Padding(4, 0, 4, 0);
            label62.Name = "label62";
            label62.Size = new Size(85, 25);
            label62.TabIndex = 48;
            label62.Text = "Headline:";
            label62.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label60
            // 
            label60.AutoSize = true;
            label60.Location = new Point(94, 150);
            label60.Margin = new Padding(4, 0, 4, 0);
            label60.Name = "label60";
            label60.Size = new Size(117, 25);
            label60.TabIndex = 46;
            label60.Text = "CopyrightUrl:";
            label60.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label58
            // 
            label58.AutoSize = true;
            label58.Location = new Point(94, 98);
            label58.Margin = new Padding(4, 0, 4, 0);
            label58.Name = "label58";
            label58.Size = new Size(115, 25);
            label58.TabIndex = 44;
            label58.Text = "UsageRights:";
            label58.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label56
            // 
            label56.AutoSize = true;
            label56.Location = new Point(114, 50);
            label56.Margin = new Padding(4, 0, 4, 0);
            label56.Name = "label56";
            label56.Size = new Size(92, 25);
            label56.TabIndex = 42;
            label56.Text = "SourceUrl:";
            label56.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(textBoxJobTitle);
            groupBox8.Controls.Add(textBoxCreator);
            groupBox8.Controls.Add(textBoxInstructions);
            groupBox8.Controls.Add(textBoxSource);
            groupBox8.Controls.Add(textBoxCategory);
            groupBox8.Controls.Add(textBoxHeadline);
            groupBox8.Controls.Add(textBoxCopyrightUrl);
            groupBox8.Controls.Add(textBoxUsageRights);
            groupBox8.Controls.Add(textBoxSourceUrl);
            groupBox8.Controls.Add(label77);
            groupBox8.Controls.Add(label64);
            groupBox8.Controls.Add(label66);
            groupBox8.Controls.Add(label68);
            groupBox8.Controls.Add(label70);
            groupBox8.Controls.Add(label62);
            groupBox8.Controls.Add(label60);
            groupBox8.Controls.Add(label58);
            groupBox8.Controls.Add(label56);
            groupBox8.Location = new Point(39, 38);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(496, 523);
            groupBox8.TabIndex = 47;
            groupBox8.TabStop = false;
            groupBox8.Text = "IPTC";
            // 
            // textBoxJobTitle
            // 
            textBoxJobTitle.Location = new Point(237, 438);
            textBoxJobTitle.Margin = new Padding(4, 5, 4, 5);
            textBoxJobTitle.Name = "textBoxJobTitle";
            textBoxJobTitle.Size = new Size(141, 31);
            textBoxJobTitle.TabIndex = 86;
            textBoxJobTitle.TextChanged += textBoxJobTitle_TextChanged;
            // 
            // textBoxCreator
            // 
            textBoxCreator.Location = new Point(237, 390);
            textBoxCreator.Margin = new Padding(4, 5, 4, 5);
            textBoxCreator.Name = "textBoxCreator";
            textBoxCreator.Size = new Size(141, 31);
            textBoxCreator.TabIndex = 85;
            textBoxCreator.TextChanged += textBoxCreator_TextChanged;
            // 
            // textBoxInstructions
            // 
            textBoxInstructions.Location = new Point(237, 342);
            textBoxInstructions.Margin = new Padding(4, 5, 4, 5);
            textBoxInstructions.Name = "textBoxInstructions";
            textBoxInstructions.Size = new Size(141, 31);
            textBoxInstructions.TabIndex = 84;
            textBoxInstructions.TextChanged += textBoxInstructions_TextChanged;
            // 
            // textBoxSource
            // 
            textBoxSource.Location = new Point(237, 290);
            textBoxSource.Margin = new Padding(4, 5, 4, 5);
            textBoxSource.Name = "textBoxSource";
            textBoxSource.Size = new Size(141, 31);
            textBoxSource.TabIndex = 83;
            textBoxSource.TextChanged += textBoxSource_TextChanged;
            // 
            // textBoxCategory
            // 
            textBoxCategory.Location = new Point(237, 242);
            textBoxCategory.Margin = new Padding(4, 5, 4, 5);
            textBoxCategory.Name = "textBoxCategory";
            textBoxCategory.Size = new Size(141, 31);
            textBoxCategory.TabIndex = 82;
            textBoxCategory.TextChanged += textBoxCategory_TextChanged;
            // 
            // textBoxHeadline
            // 
            textBoxHeadline.Location = new Point(237, 193);
            textBoxHeadline.Margin = new Padding(4, 5, 4, 5);
            textBoxHeadline.Name = "textBoxHeadline";
            textBoxHeadline.Size = new Size(141, 31);
            textBoxHeadline.TabIndex = 81;
            textBoxHeadline.TextChanged += textBoxHeadline_TextChanged;
            // 
            // textBoxCopyrightUrl
            // 
            textBoxCopyrightUrl.Location = new Point(237, 145);
            textBoxCopyrightUrl.Margin = new Padding(4, 5, 4, 5);
            textBoxCopyrightUrl.Name = "textBoxCopyrightUrl";
            textBoxCopyrightUrl.Size = new Size(141, 31);
            textBoxCopyrightUrl.TabIndex = 80;
            textBoxCopyrightUrl.TextChanged += textBoxCopyrightUrl_TextChanged;
            // 
            // textBoxUsageRights
            // 
            textBoxUsageRights.Location = new Point(237, 93);
            textBoxUsageRights.Margin = new Padding(4, 5, 4, 5);
            textBoxUsageRights.Name = "textBoxUsageRights";
            textBoxUsageRights.Size = new Size(141, 31);
            textBoxUsageRights.TabIndex = 79;
            textBoxUsageRights.TextChanged += textBoxUsageRights_TextChanged;
            // 
            // textBoxSourceUrl
            // 
            textBoxSourceUrl.Location = new Point(237, 45);
            textBoxSourceUrl.Margin = new Padding(4, 5, 4, 5);
            textBoxSourceUrl.Name = "textBoxSourceUrl";
            textBoxSourceUrl.Size = new Size(141, 31);
            textBoxSourceUrl.TabIndex = 78;
            textBoxSourceUrl.TextChanged += textBoxSourceUrl_TextChanged;
            // 
            // label77
            // 
            label77.AutoSize = true;
            label77.Location = new Point(130, 443);
            label77.Margin = new Padding(4, 0, 4, 0);
            label77.Name = "label77";
            label77.Size = new Size(76, 25);
            label77.TabIndex = 58;
            label77.Text = "JobTitle:";
            label77.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label64
            // 
            label64.AutoSize = true;
            label64.Location = new Point(133, 395);
            label64.Margin = new Padding(4, 0, 4, 0);
            label64.Name = "label64";
            label64.Size = new Size(74, 25);
            label64.TabIndex = 56;
            label64.Text = "Creator:";
            label64.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label66
            // 
            label66.AutoSize = true;
            label66.Location = new Point(103, 347);
            label66.Margin = new Padding(4, 0, 4, 0);
            label66.Name = "label66";
            label66.Size = new Size(108, 25);
            label66.TabIndex = 54;
            label66.Text = "Instructions:";
            label66.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label68
            // 
            label68.AutoSize = true;
            label68.Location = new Point(137, 295);
            label68.Margin = new Padding(4, 0, 4, 0);
            label68.Name = "label68";
            label68.Size = new Size(70, 25);
            label68.TabIndex = 52;
            label68.Text = "Source:";
            label68.TextAlign = ContentAlignment.MiddleRight;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(276, 598);
            buttonCancel.Margin = new Padding(4, 7, 4, 7);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(124, 43);
            buttonCancel.TabIndex = 49;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(410, 598);
            buttonOk.Margin = new Padding(4, 7, 4, 7);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(124, 43);
            buttonOk.TabIndex = 48;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // ChangeIPTCForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(577, 673);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Controls.Add(groupBox8);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "ChangeIPTCForm";
            Text = "Change IPTC";
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label70;
        private Label label62;
        private Label label60;
        private Label label58;
        private Label label56;
        private GroupBox groupBox8;
        private Label labelJobTitle;
        private Label label77;
        private Label labelCreator;
        private Label label64;
        private Label labelInstructions;
        private Label label66;
        private Label labelSource;
        private Label label68;
        private Label labelCategory;
        private Label labelHeadline;
        private Label labelCopyrightUrl;
        private Label labelUsageRights;
        private Label labelSourceUrl;
        private TextBox textBoxSourceUrl;
        private TextBox textBoxJobTitle;
        private TextBox textBoxCreator;
        private TextBox textBoxInstructions;
        private TextBox textBoxSource;
        private TextBox textBoxCategory;
        private TextBox textBoxHeadline;
        private TextBox textBoxCopyrightUrl;
        private TextBox textBoxUsageRights;
        private Button buttonCancel;
        private Button buttonOk;
    }
}
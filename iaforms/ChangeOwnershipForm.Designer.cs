namespace iaforms
{
    partial class ChangeOwnershipForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeOwnershipForm));
            buttonCancel = new Button();
            buttonOk = new Button();
            groupBox7 = new GroupBox();
            textBoxWebsite = new TextBox();
            textBoxEmail = new TextBox();
            textBoxPhone = new TextBox();
            textBoxCountry = new TextBox();
            textBoxPostalCode = new TextBox();
            textBoxState = new TextBox();
            textBoxCity = new TextBox();
            textBoxLocationAddress = new TextBox();
            label82 = new Label();
            label71 = new Label();
            label80 = new Label();
            label74 = new Label();
            label96 = new Label();
            label94 = new Label();
            label76 = new Label();
            label95 = new Label();
            groupBox7.SuspendLayout();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(126, 344);
            buttonCancel.Margin = new Padding(3, 4, 3, 4);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(87, 26);
            buttonCancel.TabIndex = 40;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(220, 344);
            buttonOk.Margin = new Padding(3, 4, 3, 4);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(87, 26);
            buttonOk.TabIndex = 39;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(textBoxWebsite);
            groupBox7.Controls.Add(textBoxEmail);
            groupBox7.Controls.Add(textBoxPhone);
            groupBox7.Controls.Add(textBoxCountry);
            groupBox7.Controls.Add(textBoxPostalCode);
            groupBox7.Controls.Add(textBoxState);
            groupBox7.Controls.Add(textBoxCity);
            groupBox7.Controls.Add(textBoxLocationAddress);
            groupBox7.Controls.Add(label82);
            groupBox7.Controls.Add(label71);
            groupBox7.Controls.Add(label80);
            groupBox7.Controls.Add(label74);
            groupBox7.Controls.Add(label96);
            groupBox7.Controls.Add(label94);
            groupBox7.Controls.Add(label76);
            groupBox7.Controls.Add(label95);
            groupBox7.Location = new Point(11, 51);
            groupBox7.Margin = new Padding(2);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new Padding(2);
            groupBox7.Size = new Size(288, 271);
            groupBox7.TabIndex = 77;
            groupBox7.TabStop = false;
            groupBox7.Text = "Ownership Details";
            // 
            // textBoxWebsite
            // 
            textBoxWebsite.Location = new Point(152, 228);
            textBoxWebsite.Name = "textBoxWebsite";
            textBoxWebsite.Size = new Size(100, 23);
            textBoxWebsite.TabIndex = 84;
            textBoxWebsite.TextChanged += textBoxWebsite_TextChanged;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(152, 200);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(100, 23);
            textBoxEmail.TabIndex = 83;
            textBoxEmail.TextChanged += textBoxEmail_TextChanged;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(152, 171);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(100, 23);
            textBoxPhone.TabIndex = 82;
            textBoxPhone.TextChanged += textBoxPhone_TextChanged;
            // 
            // textBoxCountry
            // 
            textBoxCountry.Location = new Point(152, 143);
            textBoxCountry.Name = "textBoxCountry";
            textBoxCountry.Size = new Size(100, 23);
            textBoxCountry.TabIndex = 81;
            textBoxCountry.TextChanged += textBoxCountry_TextChanged;
            // 
            // textBoxPostalCode
            // 
            textBoxPostalCode.Location = new Point(152, 112);
            textBoxPostalCode.Name = "textBoxPostalCode";
            textBoxPostalCode.Size = new Size(100, 23);
            textBoxPostalCode.TabIndex = 80;
            textBoxPostalCode.TextChanged += textBoxPostalCode_TextChanged;
            // 
            // textBoxState
            // 
            textBoxState.Location = new Point(152, 83);
            textBoxState.Name = "textBoxState";
            textBoxState.Size = new Size(100, 23);
            textBoxState.TabIndex = 79;
            textBoxState.TextChanged += textBoxState_TextChanged;
            // 
            // textBoxCity
            // 
            textBoxCity.Location = new Point(152, 55);
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Size = new Size(100, 23);
            textBoxCity.TabIndex = 78;
            textBoxCity.TextChanged += textBoxCity_TextChanged;
            // 
            // textBoxLocationAddress
            // 
            textBoxLocationAddress.Location = new Point(152, 24);
            textBoxLocationAddress.Name = "textBoxLocationAddress";
            textBoxLocationAddress.Size = new Size(100, 23);
            textBoxLocationAddress.TabIndex = 77;
            textBoxLocationAddress.TextChanged += textBoxLocationAddress_TextChanged;
            // 
            // label82
            // 
            label82.AutoSize = true;
            label82.Location = new Point(69, 115);
            label82.Name = "label82";
            label82.Size = new Size(70, 15);
            label82.TabIndex = 66;
            label82.Text = "PostalCode:";
            label82.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label71
            // 
            label71.AutoSize = true;
            label71.Location = new Point(97, 91);
            label71.Name = "label71";
            label71.Size = new Size(36, 15);
            label71.TabIndex = 64;
            label71.Text = "State:";
            label71.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label80
            // 
            label80.AutoSize = true;
            label80.Location = new Point(86, 143);
            label80.Name = "label80";
            label80.Size = new Size(53, 15);
            label80.TabIndex = 68;
            label80.Text = "Country:";
            label80.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label74
            // 
            label74.AutoSize = true;
            label74.Location = new Point(100, 58);
            label74.Name = "label74";
            label74.Size = new Size(31, 15);
            label74.TabIndex = 62;
            label74.Text = "City:";
            label74.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label96
            // 
            label96.AutoSize = true;
            label96.Location = new Point(89, 231);
            label96.Name = "label96";
            label96.Size = new Size(52, 15);
            label96.TabIndex = 72;
            label96.Text = "Website:";
            label96.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label94
            // 
            label94.AutoSize = true;
            label94.Location = new Point(89, 174);
            label94.Name = "label94";
            label94.Size = new Size(44, 15);
            label94.TabIndex = 70;
            label94.Text = "Phone:";
            label94.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label76
            // 
            label76.AutoSize = true;
            label76.Location = new Point(89, 27);
            label76.Name = "label76";
            label76.Size = new Size(52, 15);
            label76.TabIndex = 60;
            label76.Text = "Address:";
            label76.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label95
            // 
            label95.AutoSize = true;
            label95.Location = new Point(100, 200);
            label95.Name = "label95";
            label95.Size = new Size(39, 15);
            label95.TabIndex = 71;
            label95.Text = "Email:";
            label95.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ChangeOwnershipForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(322, 388);
            Controls.Add(groupBox7);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ChangeOwnershipForm";
            Text = "Change ownership details";
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonCancel;
        private Button buttonOk;
        private GroupBox groupBox7;
        private Label label82;
        private Label label71;
        private Label label80;
        private Label label74;
        private Label label96;
        private Label label94;
        private Label label76;
        private Label label95;
        private TextBox textBoxWebsite;
        private TextBox textBoxEmail;
        private TextBox textBoxPhone;
        private TextBox textBoxCountry;
        private TextBox textBoxPostalCode;
        private TextBox textBoxState;
        private TextBox textBoxCity;
        private TextBox textBoxLocationAddress;
    }
}

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace IDK.Gui.Wizard
{
    /// <summary>
    /// Summary description for WizardHeader.
    /// </summary>
    [Designer(typeof(HeaderDesigner))]
    public class Header : UserControl
    {
        private System.Windows.Forms.Panel pnlDockPadding;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picIcon;
        private Panel panel1;

        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;

        /// <summary>
        /// Constructor for Header
        /// </summary>
        public Header()
        {
            // This call is required by the Windows.Forms Form Designer.
            InitializeComponent();
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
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
            pnlDockPadding = new Panel();
            panel1 = new Panel();
            lblTitle = new Label();
            lblDescription = new Label();
            picIcon = new PictureBox();
            pnlDockPadding.SuspendLayout();
            panel1.SuspendLayout();
            ((ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            // 
            // pnlDockPadding
            // 
            pnlDockPadding.BackColor = SystemColors.Window;
            pnlDockPadding.Controls.Add(panel1);
            pnlDockPadding.Controls.Add(picIcon);
            pnlDockPadding.Dock = DockStyle.Fill;
            pnlDockPadding.Font = new Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlDockPadding.Location = new Point(0, 0);
            pnlDockPadding.Name = "pnlDockPadding";
            pnlDockPadding.Padding = new Padding(8);
            pnlDockPadding.Size = new Size(845, 162);
            pnlDockPadding.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTitle);
            panel1.Controls.Add(lblDescription);
            panel1.Location = new Point(107, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 10, 10, 0);
            panel1.Size = new Size(706, 146);
            panel1.TabIndex = 6;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.FlatStyle = FlatStyle.System;
            lblTitle.Font = new Font("Tahoma", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(10, 10);
            lblTitle.Margin = new Padding(10, 0, 3, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(10, 0, 0, 0);
            lblTitle.Size = new Size(686, 32);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Title";
            // 
            // lblDescription
            // 
            lblDescription.Dock = DockStyle.Bottom;
            lblDescription.FlatStyle = FlatStyle.System;
            lblDescription.Location = new Point(10, 42);
            lblDescription.Name = "lblDescription";
            lblDescription.Padding = new Padding(20, 0, 10, 10);
            lblDescription.Size = new Size(686, 104);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Description";
            lblDescription.Click += lblDescription_Click;
            // 
            // picIcon
            // 
            picIcon.Dock = DockStyle.Left;
            picIcon.Image = wizard.Properties.Resources.smallbanner1;
            picIcon.Location = new Point(8, 8);
            picIcon.Name = "picIcon";
            picIcon.Size = new Size(99, 146);
            picIcon.TabIndex = 3;
            picIcon.TabStop = false;
            // 
            // Header
            // 
            BackColor = SystemColors.Control;
            CausesValidation = false;
            Controls.Add(pnlDockPadding);
            Name = "Header";
            Size = new Size(845, 162);
            SizeChanged += Header_SizeChanged;
            pnlDockPadding.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);

        }
        #endregion

        private void ResizeImageAndText()
        {
            //Resize image 
            picIcon.Size = picIcon.Image.Size;
            //Relocate image according to its size
            picIcon.Top = (this.Height - picIcon.Height) / 2;
            picIcon.Left = this.Width - picIcon.Width - 8;
            //Fit text around picture
            lblTitle.Width = picIcon.Left - lblTitle.Left + 20;
            lblDescription.Width = picIcon.Left - (lblDescription.Left + 20);
        }

        private void Header_SizeChanged(object sender, System.EventArgs e)
        {
            ResizeImageAndText();
        }

        private void lblDescription_Click(object sender, EventArgs e)
        {

        }



        /// <summary>
        /// Get/Set the title for the wizard page
        /// </summary>
        [Category("Appearance")]
        public string Title
        {
            get
            {
                return lblTitle.Text;
            }
            set
            {
                lblTitle.Text = value;
            }
        }

        /// <summary>
        /// Gets/Sets the
        /// </summary>
        [Category("Appearance")]
        public string Description
        {
            get
            {
                return lblDescription.Text;
            }
            set
            {
                lblDescription.Text = value;
            }
        }

        /// <summary>
        /// Gets/Sets the Icon
        /// </summary>
        [Category("Appearance")]
        public Image Image
        {
            get
            {
                return picIcon.Image;
            }
            set
            {
                picIcon.Image = value;
                ResizeImageAndText();
            }
        }
    }
}

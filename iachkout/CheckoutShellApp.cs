using iabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace iachkout
{
    public class CheckoutShellApp : ShellApp
    {
        public CheckoutShellApp(string[] args) : base(args) {}

        // No file so open with option to add files
        protected override void NoArg()
        {
            var form = new NoFileForm();
            form.FormClosed += new FormClosedEventHandler(FormClosed);
            Application.Run(form);
        }

        // Single file 
        protected override void OneArg()
        {
            var form = new CheckOutSingleForm(file);
            form.FormClosed += new FormClosedEventHandler(FormClosed);
            Application.Run(form);
        }

        // file option contains file with list of files so open.
        protected override void TwoArg()
        {
            var form = new CheckOutMultiForm(file, exePath, installPath);
            form.FormClosed += new FormClosedEventHandler(FormClosed);
            Application.Run(form);
        }
        protected override void PathError()
        {
            MessageBox.Show("Path is not valid please check if this path exists", "Path Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnError()
        {
            MessageBox.Show("Invalid arguments? please check arguments passed", "Invalid arguments", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        static void FormClosed(object sender, FormClosedEventArgs e)
        {
            ((Form)sender).FormClosed -= FormClosed;
            if (Application.OpenForms.Count == 0)
            {
                Application.ExitThread();
            }
            else
            {
                Application.OpenForms[0].FormClosed += FormClosed;
            }
        }
    }

    
}

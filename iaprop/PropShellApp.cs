using iabase;
using iaforms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace iaprop
{
    public class PropShellApp : ShellApp
    {
        public PropShellApp(string[] args) : base(args) {}

        // No file so open with option to add files
        protected override void NoArg()
        {
            Application.Run(new MainPropertiesForm(file, exePath, installPath, userPath, workspacePath, picturePath));
        }

        // Single file 
        protected override void OneArg()
        {
            Application.Run(new PropertiesForm(exePath, installPath, file, workspacePath, userPath));
            
        }

        // file option contains file with list of files so open.
        protected override void TwoArg()
        {
            Application.Run(new MainPropertiesForm(file, exePath, installPath, userPath, workspacePath, picturePath));
        }
        protected override void PathError()
        {
            MessageBox.Show("Path is not valid please check if this path exists", "Path Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnError()
        {
            MessageBox.Show("Invalid arguments? please check arguments passed", "Invalid arguments", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

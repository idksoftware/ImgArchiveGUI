using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using iaforms;
using System.IO;
using iabase;

namespace iaadmingui
{
    internal static class Program
    {

        
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        
        //#if DEBUG
        //System.Diagnostics.Debugger.Break();
        //#endif
        
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            String workPath = regSetting.InstallPath;
            String exePath = regSetting.IaexePath;
            string test = exePath + "\\iaadmin.exe";
            if (File.Exists(test) == false)
            {
                MessageBox.Show(
                        "Fatal - Cannot find ImgArchive tools: " + test,
                        "ImgArchive", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            Application.Run(new AdminMainForm(workPath, exePath));
        }
    }
}

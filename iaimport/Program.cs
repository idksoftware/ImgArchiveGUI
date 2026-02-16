using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using iabase;
using iaforms;

namespace iaimport
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            string file = "";
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            String installPath = regSetting.InstallPath;
            String exePath = regSetting.IaexePath;
            String userPath = regSetting.UserPath;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string test = exePath + "\\iavault.exe";
            if (File.Exists(test) == false)
            {
                MessageBox.Show(
                        "Fatal - Cannot find ImgArchive command line tool: \"iavault.exe\" Please install the command line tools",
                        "ImgArchive", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            bool single = FileArg(args, ref file);
            if (file.Length == 0)
            {
                //string box_msg = "No arguments";
                //string box_title = "Image Archive";
                //MessageBox.Show(box_msg, box_title);
                //Application.Run(new FolderImportForm(exePath, workPath));
                Application.Run(new ImportQueueForm(installPath, exePath));
            }
            /*
            if (!System.IO.File.Exists(file))
            {
                MessageBox.Show("Path is not valid please check if this path exists", "Path Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            */
            if (FileArg(args, ref file))
            {
                //Application.Run(new PropertiesForm(file));
            }
            else
            {
                //Application.Run(new MainPropertiesForm(file, exePath, workPath, userPath));
            }

        }

        static bool FileArg(string[] args, ref string file)
        {
            bool single = true;
            file = "";
            if (args.Length == 1)
            {
                file = args[0];
            }
            else if (args.Length == 2)
            {
                if (args[0] == "-f")
                {
                    file = args[1];
                    single = false;
                }
            }
            return single;
        }
    }
}

using iachkout;
using iaforms;
using System;
using System.IO;
using System.Windows.Forms;

namespace iaexport
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            DrvScanShellApp drvScanShellApp = new DrvScanShellApp(args);
            drvScanShellApp.Process();
            return;
        }
        /*
        static string tempPath;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            System.Diagnostics.Debugger.Launch();
            string file = "";
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            String workPath = regSetting.InstallPath;
            String exePath = regSetting.ExePath;
            String userPath = regSetting.UserPath;
            tempPath = regSetting.TempPath;
            String workspacePath = regSetting.WorkspacePath;
            String picturePath = regSetting.PicturePath;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            int single = FileArg(args, ref file);
            if (file.Length == 0)
            {
                //string box_msg = "No arguments";
                //string box_title = "Image Archive";
                //MessageBox.Show(box_msg, box_title);


                // No file so open with option to add files
                Application.Run(new ExportForm(file, exePath, workPath));
                return;
            }
            if (!File.Exists(file))
            {
                MessageBox.Show("Path is not valid please check if this path exists", "Path Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (single == 1)
            {
                // Single file 
                Application.Run(new PropertiesForm(exePath, workPath, file, workspacePath));
            }
            else
            {
                // file option contains file with list of files so open.
                Application.Run(new ExportForm(file, exePath, workPath ));
            }
        }

        static int FileArg(string[] args, ref string file)
        {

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
                    if (File.Exists(file) == false)
                    {
                        string tmp = tempPath + "\\" + file;
                        if (File.Exists(tmp) == false)
                        {
                            return -1;
                        }
                        file = tmp;
                    }

                }
            }
            return args.Length;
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
        */
    }
}


// -f c:\temp\1625612075dst.dat
/*
namespace iaexport
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            string file = "";
            //#if DEBUG
            //System.Diagnostics.Debugger.Break();
            //#endif
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            String workPath = regSetting.TempPath;
            String exePath = regSetting.IaexePath;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (FileArg(args, ref file))
            {
                var form = new ExportSingleForm(file);
                form.FormClosed += new FormClosedEventHandler(FormClosed);
                Application.Run(form);
            }
            else
            {
                var form = new ExportForm(file, exePath, workPath);
                form.FormClosed += new FormClosedEventHandler(FormClosed);
                Application.Run(form);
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
*/

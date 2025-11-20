using iaforms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iabase
{
    public class ShellApp
    {
        protected string tempPath;
        protected string file = "";
        protected string workPath;
        protected string exePath;
        protected string userPath;
        protected string workspacePath;
        protected string picturePath;
        int noArgs = -1;
        public ShellApp(string[] args)
        {
            //System.Diagnostics.Debugger.Launch();
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            file = "";
            workPath = regSetting.InstallPath;
            exePath = regSetting.ExePath;
            tempPath = regSetting.TempPath;
            userPath = regSetting.UserPath;
            workspacePath = regSetting.WorkspacePath;
            picturePath = regSetting.PicturePath;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            noArgs = FileArg(args);
        }

        public void Process()
        { 
            if (noArgs == 0)
            {
                NoArg();
                return;
            }
            if (noArgs == -1)
            {
                PathError();
                return;
            }

            if (noArgs == 1)
            {
                // Single file 
                OneArg();
                return;
            }
            else if (noArgs == 2)
            {
                // file option contains file with list of files so open.
                TwoArg();
                return;
            }
            else
            {
                // file option contains file with list of files so open.
                OnError();
                return;
            }
        }

        private int FileArg(string[] args)
        {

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

        protected virtual void NoArg() { }
        protected virtual void OneArg() { }
        protected virtual void TwoArg() { }

        protected virtual void PathError() { }
        protected virtual void OnError() { }
    }
}

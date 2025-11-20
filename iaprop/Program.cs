using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using iaforms;

/*
  iaarc checkout [--target-path=<path>]
        [--comment=<comment text>]
        [--scope=<scope-address]
        [--force=<yes|No>]
        [--version=<vesion-num>
 */



namespace iaprop
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            string test = "-";
            foreach (string i in args)
            {
                test += (i + "+");
            }
            //MessageBox.Show(
            //    "args: " + test,
            //    "ImgArchive", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            PropShellApp propShellApp = new PropShellApp(args);
            propShellApp.Process();
            return;
        }
        
    }
}

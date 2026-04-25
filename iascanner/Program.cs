using iabase;
using iaforms;

namespace ImportApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            //String workPath = regSetting.InstallPath;
            //String exePath = regSetting.ExePath;
            string installPath = regSetting.InstallPath;
            //String cloudBackupPath = regSetting.CloudBackupPath;
            //String cloudBackupDevices = regSetting.CloudBackupDevices;
            //String workspacePath = regSetting.WorkspacePath;
            //String picturePath = regSetting.PicturePath;
            Application.Run(new AttachedDrivesForm(installPath));
        }
    }
}
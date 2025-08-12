using iaforms;

namespace iatray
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
            String workPath = regSetting.TempPath;
            String exePath = regSetting.ExePath;
            String installPath = regSetting.InstallPath;
            String cloudBackupPath = regSetting.CloudBackupPath;
            String cloudBackupDevices = regSetting.CloudBackupDevices;
            

            Application.Run(new MainForm(cloudBackupPath, cloudBackupDevices, exePath, workPath, installPath));
        }
    }
}
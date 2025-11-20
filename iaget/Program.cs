using iaforms;

namespace iaget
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
            string workPath = regSetting.InstallPath;
            string exePath = regSetting.ExePath;
            string installPath = regSetting.InstallPath;
            string cloudBackupPath = regSetting.CloudBackupPath;
            string cloudBackupDevices = regSetting.CloudBackupDevices;
            string workspacePath = regSetting.WorkspacePath;
            string picturePath = regSetting.PicturePath;
            Application.Run(new MainForm(exePath, workPath));
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Win32;

namespace iaforms
{
    public class RegInitalise : IDisposable
    {
        static protected RegistryKey regKey;
        static protected RegistryKey regSubKey;
        static protected RegistryKey regLocalEnvSubKey;
        static protected RegistryKey regCurrentEnvSubKey;
        static protected String errorString = null;
        static protected bool isError = false;
        static protected bool isInstalled = false;
        static protected bool isSetup = false;

        protected bool InitReg()
        {
            try
            {
                regKey = Registry.LocalMachine;
                
                String baseRegisterStr = RegistryPath.LocalPath;
                regSubKey = regKey.CreateSubKey(baseRegisterStr.ToString(), false);
                if (regSubKey.ValueCount == 0)
                {

                    regKey = Registry.CurrentUser;
                    baseRegisterStr = RegistryPath.CurPath;
                    regSubKey = regKey.CreateSubKey(baseRegisterStr.ToString());
                    if (regSubKey.ValueCount == 0)
                    {
                        return false;
                    }
                }
                String baseEnvRegisterStr = RegistryPath.LocalEnvironmentPath;
                regLocalEnvSubKey = regKey.CreateSubKey(baseEnvRegisterStr.ToString(), false);

                return true;
            }
            catch (Exception e)
            {
                errorString = e.Message;
                return false;
            }
            
            
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing && (regSubKey != null))
            {
                regSubKey.Close();
            }
            //base.Dispose(disposing);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        static String ErrSring { get { return errorString; }}
        static bool IsError { get { return IsError; } }

        static public bool IsInstalled { get { return isInstalled; } }
        static public bool IsSetup { get { return isSetup; } }
    }
}

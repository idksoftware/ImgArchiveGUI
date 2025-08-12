using System;
using System.Collections.Generic;
using System.Text;

namespace iaforms
{
    public class RegistryPath
    {
        static String registryCurrentPath = "Software\\IDK Software\\ImgArchive 1.0";
        public static String CurPath { get { return registryCurrentPath; } }
        static String registryLocalPath = "SOFTWARE\\IDK Software\\ImgArchive 1.0";
        public static String LocalPath { get { return registryLocalPath; } }
        static String localEnvironmentPath = "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Environment";
        public static String LocalEnvironmentPath { get { return localEnvironmentPath; } }
        
    }
}

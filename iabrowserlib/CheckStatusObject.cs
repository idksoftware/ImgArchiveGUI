using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iabrowserlib
{
    public enum CheckedType
    {
        checkedIn,
        checkedOut,
        EditedChkOut,
        EditedChkIn
    }
    internal class CheckStatusObject
    {
        static string m_yearDayPath;
        static string m_workspacePath;

        class CheckStatusItem
        {
            public string filename;
            public bool changed;
            public CheckStatusItem(string filename, bool changed)
            {
                this.filename = filename;
                this.changed = changed;
            }
        }
        static List<CheckStatusItem> chkoutFileIist = new List<CheckStatusItem>();
        static public CheckedType findIsCheckout(string name)
        {
            foreach (CheckStatusItem item in chkoutFileIist)
            {
                if (string.Equals(item.filename, name))
                {
                    if (item.changed)
                    {
                        return CheckedType.EditedChkOut;
                    }
                    return CheckedType.checkedOut;
                }
            }
            return CheckedType.checkedIn;
        }
        static public void clear()
        {
            chkoutFileIist.Clear();
        }

        static public bool read(string yearDayPath, string workspacePath)
        {
            m_yearDayPath = yearDayPath;
            m_workspacePath = workspacePath;
            clear();
            string chkinFilePath = workspacePath;
            string year = yearDayPath.Substring(0, 4);
            chkinFilePath += "\\"; chkinFilePath += year;
            chkinFilePath += "\\"; chkinFilePath += yearDayPath;
            
            chkinFilePath += "\\.imga\\chkout.dat";
            return ReadChkinFile(chkinFilePath);
        }

        static private bool ReadChkinFile(string path)
        {
            string imageFolderPath = m_workspacePath;
            string year = m_yearDayPath.Substring(0, 4);
            imageFolderPath += "\\"; imageFolderPath += year;
            imageFolderPath += "\\"; imageFolderPath += m_yearDayPath;
           

            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string ln in lines)
                {
                    int pos = ln.IndexOf(':');
                    if (pos == -1)
                    {
                        continue;
                    }
                    String filename = ln.Substring(0, pos);
                    String timeStr = ln.Substring(pos + 1, ln.Length - (pos + 1));
                    int t = Int32.Parse(timeStr);
                    System.DateTime dt = new System.DateTime(1970, 1, 1).AddSeconds(t);
                    string imagePath = imageFolderPath;
                    imagePath += "/"; imagePath += filename;
                    FileInfo image = new FileInfo(imagePath);
                    DateTime idt = image.LastWriteTime;
                    bool isMod = false;
                    if (idt > dt)
                    {
                        isMod = true;
                    }
                    CheckStatusItem checkStatusItem = new CheckStatusItem(filename, isMod);
                    chkoutFileIist.Add(checkStatusItem);
                }
            }
            return true;
        }
    }
}

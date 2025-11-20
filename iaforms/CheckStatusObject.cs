using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static iaforms.CheckStatusObject;

namespace iaforms
{
    public enum CheckedType
    {
        checkedIn,
        checkedOut,
        EditedChkOut,
        EditedChkIn
    }
    public class CheckStatusObject
    {
        static string m_yearDayPath;
        static string m_workspacePath;
        static List<CheckStatusList> chkoutFileIists = new List<CheckStatusList> ();
        public class CheckStatusItem
        {
            public string filename;
            public bool changed;
            public CheckStatusItem(string filename, bool changed)
            {
                this.filename = filename;
                this.changed = changed;
            }
        }
        public class CheckStatusList
        {
            public string address;
            List<CheckStatusItem> chkoutFileIist;
            public CheckStatusList(string addr)
            {
                address = addr;
                chkoutFileIist = new List<CheckStatusItem>();
            }

            public CheckedType findIsCheckout(string fname)
            {
                foreach (CheckStatusItem item in chkoutFileIist)
                {
                    if (string.Equals(item.filename, fname))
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

            public void clear()
            {
                chkoutFileIist.Clear();
            }

            public void add(CheckStatusItem item)
            {
                chkoutFileIist.Add(item);
            }
            public string Address { get => address; set => address = value; }
        }

        
        static public CheckedType findIsCheckout(string addtr, string fname)
        {
            foreach (CheckStatusList list in chkoutFileIists)
            {
                if (string.Equals(list.Address, addtr))
                {
                    return list.findIsCheckout(fname);
                }
            }
            return CheckedType.checkedIn;
        }

        static public bool findIsCheckout(string addtr)
        {
            foreach (CheckStatusList list in chkoutFileIists)
            {
                if (string.Equals(list.Address, addtr))
                {
                    return true;
                }
            }
            return false;
        }

        static public void clear()
        {
            foreach (CheckStatusList list in chkoutFileIists)
            {
                list.clear();
            }
        }
        static public bool read(string yearDayPath, string workspacePath)
        {
            m_yearDayPath = yearDayPath;
            m_workspacePath = workspacePath;
            
            string chkinFilePath = workspacePath;
            string year = yearDayPath.Substring(0, 4);
            chkinFilePath += "\\"; chkinFilePath += year;
            chkinFilePath += "\\"; chkinFilePath += yearDayPath;
            
            chkinFilePath += "\\.imga\\chkout.dat";
            return ReadChkinFile(chkinFilePath, yearDayPath);
        }



        static private bool ReadChkinFile(string path, string address)
        {
            string imageFolderPath = m_workspacePath;
            string year = m_yearDayPath.Substring(0, 4);
            imageFolderPath += "\\"; imageFolderPath += year;
            imageFolderPath += "\\"; imageFolderPath += m_yearDayPath;
            
            if (findIsCheckout(address) == true) { 
                return true;
            }
            CheckStatusList checkStatusList = new CheckStatusList(address);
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
                    checkStatusList.add(checkStatusItem);
                }
            }
            chkoutFileIists.Add(checkStatusList);
            return true;
        }


    }
}

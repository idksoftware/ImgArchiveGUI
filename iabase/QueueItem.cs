using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iabase
{
    public enum QueueStatus
    {
        None,
        Running,
        Pending,
        Complete,
        Current
    }

    public class ImputProperty
    {
        private string m_property;
        private string m_value;

        public ImputProperty(string property, string value)
        {
            m_property = property;
            m_value = value;
        }

        public string Property { get => m_property;  set => m_property = value; }
        public string Value { get => m_value; set => m_value = value; }
    }

    public class ImportProperties : List<ImputProperty>
    {
        private char[] separators = new char[] { ' ', ',', '.' };
        public ImportProperties() { }
        public ImportProperties(string properties)
        {
            AddProperties(properties);
        }

        public void AddProperties(string properties)
        {

            if ((properties[0] == '{') && (properties[properties.Length-1] == '}'))
            {
                properties = properties.TrimStart('{');
                properties = properties.TrimEnd('}');
                string[] args = properties.Split(separators);
                foreach (var arg in args)
                {
                    string[] pair = properties.Split('=');
                    ImputProperty imputProperty = new ImputProperty(pair[0], pair[1]);
                    Add(imputProperty);
                }
            }
        }

        public string ToString()
        {
            if (Count == 0)
            {
                return "";
            }
            string output = "{";
            foreach (ImputProperty arg in this)
            {
                output += arg.Property;
                output += "=";
                output += arg.Value;
            }

            output += "}";
            return output;
        }
    }

    public class QueueJob
    {
        private string path;
        private QueueStatus status = QueueStatus.Pending;
        private ImportProperties properties = new ImportProperties();

        public string Path { get { return path; } set { path = value; } }
        public QueueStatus Status { get { return status; } set { status = value; } }
        public ImportProperties Importproperties { get { return properties; } set { properties = value; } }

        public static string toStatusString(QueueStatus status)
        {
            return status.ToString();
        }
        public string toString()
        {
            string s = path + "," + status.ToString() + "," + properties.ToString();
            return s;
        }

        public bool isEqual(QueueJob a)
        {
            return path.Equals(a.path, StringComparison.OrdinalIgnoreCase);
        }

        public bool isEqual(string s)
        {
            return path.Equals(s, StringComparison.OrdinalIgnoreCase);
        }

        // D:/pics
        // D:/pics,{title="Cornwall 2016":rating=5}
        // D:/pics,Pending
        // D:/pics,Pending,{title="Cornwall 2016":rating=5}
        public QueueJob(string line)
        {
            string[] arg = line.Split(',');
            path = arg[0];
            
            if (arg.Length == 1)
            {
                status = QueueStatus.Pending;
            }
            else if (arg.Length == 2)
            {
                string arg1 = arg[1];
                if (arg1[0] == '{')
                {
                    properties.AddProperties(arg1);
                } 
                else if (!Enum.TryParse<QueueStatus>(arg[1], out status))
                {
                    return;
                } 
            }
            else if (arg.Length == 3)
            {
                if (arg[2].Length != 0)
                {
                    string arg1 = arg[2];

                    if (arg1[0] == '{')
                    {
                        properties.AddProperties(arg1);
                    }
                }
            }

        }


    }
}

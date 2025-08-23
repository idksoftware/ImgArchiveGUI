using System;
using System.Collections.Generic;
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
    public class QueueItem
    {
        private string path;
        private QueueStatus status = QueueStatus.Pending;
        public string Path { get { return path; } set { path = value; } }
        public QueueStatus Status { get { return status; } set { status = value; } }
        public static string toStatusString(QueueStatus status)
        {
            return status.ToString();
        }
        public string toString()
        {
            string s = path + "," + status.ToString();
            return s;
        }

        public bool isEqual(QueueItem a)
        {
            return path.Equals(a.path, StringComparison.OrdinalIgnoreCase);
        }

        public bool isEqual(string s)
        {
            return path.Equals(s, StringComparison.OrdinalIgnoreCase);
        }

        public QueueItem(string line)
        {
            string[] arr = line.Split(',');
            path = arr[0];
            if (arr.Length == 1)
            {
                status = QueueStatus.Pending;
            }
            else
            {
                if (!Enum.TryParse<QueueStatus>(arr[1], out status))
                {
                    return;
                }
            }

        }
    }
}

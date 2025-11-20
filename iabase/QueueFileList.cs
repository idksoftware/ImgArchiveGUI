using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iabase
{

    public class QueueFileList : List<QueueItem>
    {
        int currentItemIndex = -1;
        string filePath;


        public int CurrentItemIndex { get { return currentItemIndex; } set { currentItemIndex = value; } }

        public QueueFileList(string filePath)
        {
            this.filePath = filePath;
        }

        public bool setCurrentItemIndexStatus(QueueStatus status)
        {
            if (CurrentItemIndex == -1 || CurrentItemIndex >= this.Count)
            {
                return false;
            }
            this[CurrentItemIndex].Status = status;
            return true;
        }

        

        public QueueStatus getStatus(int idx)
        {
            if (idx == -1 || idx >= this.Count)
            {
                return QueueStatus.None;
            }
            QueueItem item = this[idx];
            return item.Status;
        }

        public bool setStatus(int idx, QueueStatus status)
        {
            if (idx == -1 || idx >= this.Count)
            {
                return false;
            }
            this[idx].Status = status;
            return true;
        }

        public bool ReadImportListFile()
        {

            if (File.Exists(filePath))
            {
                // Read all the content in one string 
                // and display the string 
                bool first = true;
                string[] lines = File.ReadAllLines(filePath);
                foreach (string ln in lines)
                {
                    if (ln.Length == 0)
                    {
                        continue;
                    }
                    if (first)
                    {
                        QueueItem item = new QueueItem(ln);
                        Add(item);
                        first = false;

                    }
                    else
                    {
                        addNoDups(ln);
                    }
                }

            }
            else
            {
                using (File.Create(filePath)) { }
            }

            return true;
        }



        public void addNoDups(string s)
        {
            // bit ineffient but small number of items
            if (s.Length == 0)
            {
                return;
            }
            foreach (QueueItem fln in this)
            {
                if (fln.Equals(s) == true)
                {
                    return;
                }
            }
            QueueItem item = new QueueItem(s);
            Add(item);
        }

        public void sortFile()
        {
            List<QueueItem> fileIistDone = new List<QueueItem>();
            List<QueueItem> fileIistPending = new List<QueueItem>();
            QueueItem queueItemCurrent = null;
			if (!File.Exists(filePath))
			{
				using (FileStream fs = File.Create(filePath))
				{
					Console.WriteLine("File created successfully.");
				}
				return;
			}
            string[] lines = File.ReadAllLines(filePath);
            foreach (string ln in lines)
            {
                QueueItem item = new QueueItem(ln);
                if (item.Status == QueueStatus.Pending)
                {
                    fileIistPending.Add(item);
                }
                else if (item.Status == QueueStatus.Complete)
                {
                    fileIistDone.Add(item);
                }
                else if (item.Status == QueueStatus.Current)
                {
                    queueItemCurrent = item;
                }
            }
            int count = 0;
            using (StreamWriter outputFile = new StreamWriter(filePath))
            {
                foreach (QueueItem line in fileIistDone)
                {
                    outputFile.WriteLine(line.toString());
                    count++;
                }
                if (queueItemCurrent != null)
                {
                    outputFile.WriteLine(queueItemCurrent.toString());
                    currentItemIndex = count;
                    Debug.WriteLine("currentItemIndex: " + currentItemIndex);

                }
                foreach (QueueItem line in fileIistPending)
                {
                    if (queueItemCurrent == null)
                    {
                        queueItemCurrent = line;
                        queueItemCurrent.Status = QueueStatus.Current;
                    }
                    outputFile.WriteLine(line.toString());
                }

            }

        }

        public void save()
        {
            using (StreamWriter outputFile = new StreamWriter(filePath))
            {
                foreach (QueueItem line in this)
                {
                    outputFile.WriteLine(line.toString());
                }
            }
        }

        public int findFirstPending()
        {
            int count = 0;
            foreach (QueueItem item in this)
            {
                if (item.Status == QueueStatus.Pending)
                {
                    return count;
                }
                count++;
            }
            return -1;
        }

        public bool setCurrent()
        {
            int count = 0;
            foreach (QueueItem item in this)
            {
                if (item.Status == QueueStatus.Current)
                {
                    CurrentItemIndex = count;
                    return true;
                }
                count++;
            }
            return false;
        }

        public bool setNextCurrent()
        {
            int pos = findFirstPending();
            if (pos == -1)
            {
                CurrentItemIndex = -1;
                Debug.WriteLine("currentItemIndex: " + CurrentItemIndex);
                return false;
            }
            CurrentItemIndex = pos;

            setCurrentItemIndexStatus(QueueStatus.Current);
            save();
            
            return true;
        }
    }
}

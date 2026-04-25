using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace iabase
{
    
    public class QueueFileList : List<QueueJob>
    {
        int currentItemIndex = -1;
        string filePath;
        private static int m_accessCount = 0;

        public int CurrentItemIndex { get { return currentItemIndex; } set { currentItemIndex = value; } }

        public event EventHandler<string> UpdateEvent;

        public QueueFileList(string filePath)
        {
            m_accessCount++;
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

        /*
        protected void OnUpdateEventd(string file)
        {
            EventHandler<string> handler = UpdateEvent(file);
            if (handler != null)
            {
                handler(this, file);
            }
        }
        */
        

        public QueueStatus getStatus(int idx)
        {
            if (idx == -1 || idx >= this.Count)
            {
                return QueueStatus.None;
            }
            QueueJob item = this[idx];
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

        public bool read()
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
                        QueueJob item = new QueueJob(ln);
                        Add(item);
                        first = false;

                    }
                    else
                    {
                        addNoDups(ln);
                    }
                    Debug.WriteLine(ln);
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
            foreach (QueueJob fln in this)
            {
                if (fln.Equals(s) == true)
                {
                    return;
                }
            }

            QueueJob item = new QueueJob(s);
            Add(item);
            UpdateEvent?.Invoke(this, s);
            //UpdateEvent(this, s);
        }

        public void updateProperties(string path, string properties)
        {
            // bit ineffient but small number of items
            if (path.Length == 0)
            {
                return;
            }
            foreach (QueueJob fln in this)
            {
                if (fln.Path.Equals(path) == true)
                {
                    fln.Importproperties = new ImportProperties(properties);
                    UpdateEvent?.Invoke(this, path);
                    return;
                }
            }

           
            
            //UpdateEvent(this, s);
        }

        /**
         This sorts the file into:
            Done imports (many)
            Current importes (one)
            Pending imports (many)
         */
        public void sortList()
        {
            
            List<QueueJob> fileIistDone = new List<QueueJob>();
            List<QueueJob> fileIistPending = new List<QueueJob>();
            QueueJob queueItemCurrent = null;
			
            foreach (QueueJob item in this)
            {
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
            this.Clear();
            // Write out the Done Imports
            foreach (QueueJob item in fileIistDone)
            {
                Add(item);

                count++;
            }
            
            // if queueItemCurrent in null then no current items selected so pick first in list
            // and change status to Current
            // Write out the Pending Imports list including Current
                
            foreach (QueueJob item in fileIistPending)
            {
                if (queueItemCurrent == null)
                {
                    queueItemCurrent = item;
                    currentItemIndex = count;
                    queueItemCurrent.Status = QueueStatus.Current;
                }
                Add(item);
            }
        }

        public void save()
        {
            using (StreamWriter outputFile = new StreamWriter(filePath))
            {
                Debug.WriteLine("==== Saving QueueFile ====");
                foreach (QueueJob line in this)
                {
                    outputFile.WriteLine(line.toString());
                    Debug.WriteLine(line.toString());
                }
            }
        }

        public int findFirstPending()
        {
            int count = 0;
            foreach (QueueJob item in this)
            {
                if (item.Status == QueueStatus.Pending)
                {
                    return count;
                }
                count++;
            }
            return -1;
        }

        public bool setCurrentIndex()
        {
            int count = 0;
            foreach (QueueJob item in this)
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
            return true;
        }

        public QueueJob Find(string path)
        {
            foreach (QueueJob item in this)
            {
                if (string.Equals(item.Path, path)) 
                {
                    return item;
                }
            }

            return null;
        }
    }
}

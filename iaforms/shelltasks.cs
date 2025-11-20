using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iaforms
{
    public class ShellTask
    {
        public virtual bool task() { return true; }
        public bool process()
        {
            return task();
        }
    }
    public class ShellTasks
    {
        bool stop = false;
        Queue<ShellTask> shellTasksQueue = new Queue<ShellTask>();
        public void Stop()
        {
            stop = true;
        }
        public void run()
        {
            while (!stop)
            {
                process();
                Thread.Sleep(500);
            }
        }
        public void process()
        {
            while (shellTasksQueue.Count() > 0)
            {
                ShellTask task = shellTasksQueue.Dequeue();
                bool ret = task.process();
            }
        }

        public void addTask(ShellTask task)
        {
            shellTasksQueue.Enqueue(task);
        }
    }
}

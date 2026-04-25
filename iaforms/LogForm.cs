using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using iabase;

namespace iaforms
{
    public partial class LogForm : Form
    {
        ImageLog m_imageLog;

        public delegate void ProgressEventHandler();
        public static ProgressEventHandler ProgressChanged;

        string m_exePath;
        string m_workingPath;
        string m_output;

        String m_path;
        string m_file;
        private string m_userPath;

        enum Event
        {
            ERROR = 1,
            ADDED,
            CHECKOUT,
            CHECKIN,
            UNCHECKOUT,
            DELETED,
            UNDELETED,
            EXPORT
        };

        static string EventString(Event evt)
        {
            switch(evt)
            {
                case Event.ERROR: return "Error";
                case Event.ADDED: return "Added";
                case Event.CHECKOUT: return "Checked-out";
                case Event.CHECKIN: return "Checked-in";
                case Event.UNCHECKOUT: return "Unchecked-out";
                case Event.DELETED: return "Deleted";
                case Event.UNDELETED: return "Undeleted";
                case Event.EXPORT: return "Exportsd";
            }
            return "Error";
        }

        static Event EventEnum(string evt)
        {
            if (evt.Equals("error", StringComparison.OrdinalIgnoreCase)) {
                return Event.ERROR;
            }
            else if (evt.Equals("added", StringComparison.OrdinalIgnoreCase)) {
                return Event.ADDED;
            }
            else if (evt.Equals("checked-out", StringComparison.OrdinalIgnoreCase)) {
                return Event.CHECKOUT;
            }
            else if (evt.Equals("checked-in", StringComparison.OrdinalIgnoreCase)) {
                return Event.CHECKIN;
            }
            else if (evt.Equals("unchecked-out", StringComparison.OrdinalIgnoreCase)) {
                return Event.UNCHECKOUT;
            }
            else if (evt.Equals("Deleted", StringComparison.OrdinalIgnoreCase))
            {
                return Event.DELETED;
            }
            else if (evt.Equals("Undeleted", StringComparison.OrdinalIgnoreCase))
            {
                return Event.UNDELETED;
            }
            else if (evt.Equals("exportsd", StringComparison.OrdinalIgnoreCase)) {
                return Event.EXPORT;
            }
            
            return Event.ERROR;
        }


        public LogForm(String p, string f, string e, string w, string u)
        {
            m_exePath = e;
            m_workingPath = w;
            m_path = p;
            m_file = f;
            m_userPath = u;

            InitializeComponent();
            this.labelDate.Text = m_path;
            this.labelImageName.Text = m_file;
            //m_imageLogs = new ImageLogs();
            // Usering iavault   ProgressData();
            string logPath = m_userPath;
            logPath += "/.imga/hst/";
            string year = m_path.Substring(0, 4);
            logPath += year + "\\" + m_path + "\\" + m_file + ".hst";
            LoadItems(logPath);
            AddItems();
        }

        void LoadItems(string path)
        {
            //char[] delims = new[] { '\r', '\n' };
            //string[] strings = m_output.Split(delims, StringSplitOptions.RemoveEmptyEntries);
            /*
            XMLLogReader xmlLogReader = new XMLLogReader(m_output);
            xmlLogReader.Process();
            m_imageLogs = xmlLogReader.ImageLogs;
            */
            CSVLogFileReader reader = new CSVLogFileReader();
            reader.read(path);
            m_imageLog = reader.getImageLog();
        }

        // These are the BMP Numbers 
        private int Event2BMP(Event evt)
        {
            switch (evt)
            {
                case Event.ERROR: return 5;
                case Event.ADDED: return 0;
                case Event.CHECKOUT: return 1;
                case Event.CHECKIN: return 2;
                case Event.UNCHECKOUT: return 3;
                case Event.EXPORT: return 4;
            }
            return 5;
        }
        public void AddItems()
        {
            int itemNumber = 1;
            //int count = m_imageLog.Count;
            //ImageLog imageLog = m_imageLogs[0];
            foreach (ImageEvent item in m_imageLog.events)
            {
                ListViewItem lvi = new ListViewItem(itemNumber.ToString());

                lvi.ImageIndex = Event2BMP((Event)int.Parse(item.evt));
                lvi.SubItems.Add(item.dateAdded);
                string verStr = (item.version == 0) ? "Initial" : item.version.ToString();
                lvi.SubItems.Add(verStr);
                string eventString = EventString((Event)int.Parse(item.evt));
                lvi.SubItems.Add(eventString);
                lvi.SubItems.Add(item.comment);
                eventItems.Items.Add(lvi);
                itemNumber++;
            }
        }
        private void buttonDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public async Task<int> ProgressData()
        {

            
            LaunchCommandLine launchCommandLine = LaunchCommandLine.Instance;
            launchCommandLine.ExePath = m_exePath;
            launchCommandLine.Path = m_workingPath;

            LaunchCommandLine.StatusChanged += OnStatusChanged;
            ProgressChanged += OnProgressChanged;

            
            TimeSpan elapsed;
            //await Task.Delay(2000);
            
            
               
            string address;
            string name;
            //GetAddress(file, out address);
            //GetFile(file, out name);
            //m_currentFile = name;

            // log --scope=2017-07-15/_8005619_00000N_000001.JPG --format-type=xml

            string fileAddress = m_path + '/' + m_file;
            //launchCommandLine.FilePath = fileAddress;
            launchCommandLine.Arguments = "log --scope=\"" + fileAddress + "\" --format-type=xml";
            Debug.WriteLine("Arguments:" + launchCommandLine.Arguments);
            await launchCommandLine.LaunchCommand();

            LaunchCommandLine.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            m_output = launchCommandLine.Output;
            Debug.WriteLine("Output:" + m_output);

            
            /*
            selectedItems.BeginUpdate();
            switch (exitCode)
            {
                case LaunchCommandLine.ExitCode.Success:
                    selectedItems.Items[idx].ImageIndex = 1;
                    break;
                case LaunchCommandLine.ExitCode.Warnings:
                    selectedItems.Items[idx].ImageIndex = 2;
                    break;
                case LaunchCommandLine.ExitCode.Errors:
                    selectedItems.Items[idx].ImageIndex = 3;
                    break;
                case LaunchCommandLine.ExitCode.Fatal:
                    selectedItems.Items[idx].ImageIndex = 4;
                    break;
                default:
                    selectedItems.Items[idx].ImageIndex = 4;
                    break;
            }
            selectedItems.EndUpdate();
            */



            ProgressChanged();

           
            return 42;
        }

        // Called on process state only.
        void OnStatusChanged(LaunchCommandLine.Status param)
        {
            switch (param)
            {
                case LaunchCommandLine.Status.Running:
                    break;
                case LaunchCommandLine.Status.Completed:
                    //if (StatusChanged != null)
                    //{
                    //    StatusChanged(Action.Complete);
                    //}

                    break;
                case LaunchCommandLine.Status.Error:
                    break;
            }
        }

        void OnProgressChanged()
        {
            //ActionLabel.Text = progressBar.Value + "% complete";
            //timeRemainingLabel.Text = m_timeRemaining;
            //this.nameLabel.Text = m_currentFile;
            Refresh();
            System.Diagnostics.Debug.WriteLine("My text");
        }
    }
}

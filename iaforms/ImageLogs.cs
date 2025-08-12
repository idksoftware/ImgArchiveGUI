using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iaforms
{
    public class ImageEvent
    {
        public string dateAdded = string.Empty;
        public int version;
        public string evt = string.Empty;
        public string comment = string.Empty;
    }
    public class ImageLog
    {
        public string filename = string.Empty;
        public string imageaddress = string.Empty;
        public List<ImageEvent> events;

        public ImageLog()
        {
            events = new List<ImageEvent>();
        }
    }

    public class ImageLogs : List<ImageLog> { }
    
}

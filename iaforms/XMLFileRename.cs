using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace iaforms
{
    public class XMLFileRenameObject
    {
        private string enabled;
        private string preName;
        private string renameType;
        private string renameBase;
        private string version;
      

        public string Enabled { get => enabled; set => enabled = value; }
        public bool isEnabled()
        { 
            bool res = enabled.Equals("true", StringComparison.OrdinalIgnoreCase);
            return res;
        }
        public string PreName { get => preName; set => preName = value; }
        public string RenameType { get => renameType; set => renameType = value; }
        public string RenameBase { get => renameBase; set => renameBase = value; }
        public string Version { get => version; set => version = value; }

    }
    public class XMLFileRename { 
        XmlTextReader reader = null;
        XmlDocument document = new XmlDocument();

        XMLFileRenameObject fileRenameObject = null;
        public XMLFileRename(string xmlString)
        {
            //reader = new XmlTextReader(fileName);
            byte[] byteArray = Encoding.UTF8.GetBytes(xmlString);

            MemoryStream stream = new MemoryStream(byteArray);
            document.Load(stream);
            fileRenameObject = new XMLFileRenameObject();
        }

        public XMLFileRenameObject FileRenameObject { get => fileRenameObject; }
        public void Process()
        {
            XmlNodeList rootList = document.GetElementsByTagName("FileRename");
            for (int i = 0; i < rootList.Count; ++i)
            {
                XmlNode node = rootList.Item(i); // Image node
                if (node.HasChildNodes)
                {

                    XmlNodeList childNodeList = node.ChildNodes;
                    for (int j = 0; j < childNodeList.Count; j++)
                    {
                        XmlNode childNode = childNodeList.Item(j);
                        if (childNode.Name == "Enabled")
                        {
                            fileRenameObject.Enabled = childNode.InnerText;
                        }
                        if (childNode.Name == "Prename")
                        {
                            fileRenameObject.PreName = childNode.InnerText;
                        }
                        if (childNode.Name == "Type")
                        {
                            fileRenameObject.RenameType = childNode.InnerText;
                        }
                        if (childNode.Name == "Base")
                        {
                            fileRenameObject.RenameBase = childNode.InnerText;
                        }
                        if (childNode.Name == "Version")
                        {
                            fileRenameObject.Version = childNode.InnerText;
                        }
                        
                    }
                }
            }
        }
    }
}
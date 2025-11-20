using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace iaforms
{
    public class ValidateObject
    {
        public int unknown;
        public int contentChanged;
        public int nameChanged;
        public int missing;
        public int added;
        public int checkedOutNoChange;
        public int checkedOutChanged;
        public int unchanged;
    }

    
    public class XMLValidate
    {
        XmlTextReader reader = null;
        XmlDocument document = new XmlDocument();

        ValidateObject validateObject = null;
        public XMLValidate(string xmlString)
        {
            //reader = new XmlTextReader(fileName);
            byte[] byteArray = Encoding.UTF8.GetBytes(xmlString);

            MemoryStream stream = new MemoryStream(byteArray);
            document.Load(stream);
            validateObject = new ValidateObject();
        }

        public ValidateObject ValidateObject { get => validateObject; }
        public void Process()
        {

            

            XmlNodeList rootList = document.GetElementsByTagName("CheckJournal");
            for (int i = 0; i < rootList.Count; ++i)
            {
                /*
                 </List>
<Summary>
<Unknown>0</Unknown>
<ContentChanged>0</ContentChanged>
<NameChanged>0</NameChanged>
<Missing>0</Missing>
<Added>0</Added>
<CheckedOutNoChange>0</CheckedOutNoChange>
<CheckedOutChanged>0</CheckedOutChanged>
<Unchanged>161</Unchanged>
</Summary>
</CheckJournal>
                 */
                /*
                XmlNode node = rootList.Item(i); // Image node
                if (node.HasChildNodes)
                {

                    XmlNodeList childNodeList = node.ChildNodes;
                    for (int j = 0; j < childNodeList.Count; j++)
                    {
                       
                        XmlNode childNode = childNodeList.Item(j);
                        //if (childNode.Name == "List")
                        //{
                        //    e
                        //}
                        if (childNode.Name == "Summary")
                        {
                            //XmlNode summaryNode = rootList.Item(i); // Image node
                            //if (node.HasChildNodes)
                            //{
                            //    exifToolObject.ExifTool = childNode.InnerText;
                        }
                        
                    }
                }
                */
                XmlNodeList nodeList = document.GetElementsByTagName("Summary");
                for (int image = 0; image < nodeList.Count; ++image)
                {
                    XmlNode node = nodeList.Item(i); // Image node
                    if (node.HasChildNodes)
                    {
                        string value;
                        int ret;
                        XmlNodeList childNodeList = node.ChildNodes;
                        for (int j = 0; j < childNodeList.Count; j++)
                        {
                            XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "Unknown")
                            {
                                Console.WriteLine(childNode.Name);
                                value = childNode.InnerText;
                                validateObject.unknown = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.unknown = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "ContentChanged")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.contentChanged = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.contentChanged = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "NameChanged")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.nameChanged = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.nameChanged = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "Missing")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.missing = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.missing = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "Added")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.added = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.added = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "CheckedOutNoChange")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.checkedOutNoChange = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.checkedOutNoChange = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "CheckedOutChanged")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.checkedOutChanged = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.checkedOutChanged = ret;
                                }
                            }
                            //XmlNode childNode = childNodeList.Item(j);
                            if (childNode.Name == "Unchanged")
                            {
                                Console.WriteLine(childNode.Name);
                                //archiveObject.HomePath = childNode.InnerText;
                                value = childNode.InnerText;
                                validateObject.unchanged = 0;
                                if (int.TryParse(value, out ret))
                                {
                                    validateObject.unchanged = ret;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

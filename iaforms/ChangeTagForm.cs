using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace iaforms
{
    public partial class ChangeTagForm : Form
    {
        private XmlDocument document = null;
        private string hashTagString = "";
        bool IsChanged = false;
        public ChangeTagForm(XmlDocument doc)
        {
            InitializeComponent();
            document = doc;
        }

        private void Form_Load(object sender, EventArgs e)
        {
            XmlNodeList nodeList = document.GetElementsByTagName("Description");
            for (int i = 0; i < nodeList.Count; ++i)
            {
                //Debug.Write(nodeList.Item(i).Name);
                XmlNode node = nodeList.Item(i);
                if (node.HasChildNodes)
                {
                    XmlNodeList childNodeList = node.ChildNodes;
                    for (int j = 0; j < childNodeList.Count; j++)
                    {
                        XmlNode childNode = childNodeList.Item(j);
                        if (childNode.Name == "Tags")
                        {
                            //hashTagString = childNode.InnerText;
                            hashTagString = "#np_angefuchs #universe #longexposure #milkyway #reels #nikon #stars #nights_dreamworld #milkywayshooters #visualambassadors #aurora #unknownperspectives #nightshooters #moon_of_the_day #nightsky #space #astrophoto #astrophotography #galaxy #canon #cosmos #cinematagraphy #moon #love #moonlight #night";
                      
                            var hashs = hashTagString.Split(
                                ' ',
                                StringSplitOptions.TrimEntries
                            );
                            foreach (var hash in hashs)
                            {
                                tagListBox.Items.Add(hash);
                                Debug.WriteLine(hash);
                            }
                        }
                    }
                }
            }
        }

        /*
         #np_angefuchs
#universe #longexposure #milkyway #reels #nikon #stars
#nights_dreamworld #milkywayshooters #visualambassadors #aurora #unknownperspectives #nightshooters #moon_of_the_day
#nightsky #space #astrophoto
#astrophotography #galaxy #canon
#cosmos #cinematagraphy
#moon #love #moonlight #night
         */
        /*
        XmlNodeList nodeList = document.GetElementsByTagName("Description");
        for (int i = 0; i < nodeList.Count; ++i)
        {
            //Debug.Write(nodeList.Item(i).Name);
            XmlNode node = nodeList.Item(i);
            if (node.HasChildNodes)
            {
                XmlNodeList childNodeList = node.ChildNodes;
                for (int j = 0; j < childNodeList.Count; j++)
                {                     
                    XmlNode childNode = childNodeList.Item(j);
                    char[] separators = new char[] { ' ', '.' };
                    string[] subs = childNode.InnerText.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var sub in subs)
                    {
                        tagListBox.Items.Add(sub);
                    }

                }
            }

        }
        if (nodeList.Count != 0)
        {
            tagListBox.SetSelected(0,true);
        }
        */


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            TagForm form = new TagForm(null);
            DialogResult result = form.ShowDialog();

            if (result == DialogResult.Cancel)
            {
                return;
            }
            
            /*
            XmlNodeList nodeList = document.GetElementsByTagName("Tags");
            
            for (int i = 0; i < nodeList.Count; ++i)
            {

                XmlNode node = nodeList.Item(i);
                XmlElement element = document.CreateElement("Tag");
                element.InnerText = form.tag;
                node.AppendChild(element);
            }
            */
            tagListBox.Items.Add(form.tag);
            IsChanged = true;
 //           document.Save("c:\\test1.xml");
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            
            //String itemStr = tagListBox.Items.
            //tagListBox.SelectedIndex
            if (tagListBox.SelectedItems.Count == 0)
            {
                return;
            }
            String itemStr = tagListBox.SelectedItem.ToString();
            TagForm form = new TagForm(itemStr);
            DialogResult result = form.ShowDialog();

            if (result == DialogResult.Cancel)
            {
                return;
            }
            
            String newStr = form.tag;
            /*
            if (newStr == null)
            {
                return;
            }
            XmlNodeList nodeList = document.GetElementsByTagName("Tags");
            XmlNode childNode = null;
            XmlNode node = null;
            for (int i = 0; i < nodeList.Count; ++i)
            {
                node = nodeList.Item(i);
                XmlNodeList childNodeList = node.ChildNodes;
                for (int j = 0; j < childNodeList.Count; j++)
                {
                    childNode = childNodeList.Item(j);
                    if (childNode.InnerText.Equals(itemStr))
                    {
                        childNode.InnerText = form.tag;
                        break;
                    }
                }
               
                XmlElement element = document.CreateElement("Tag");
                element.InnerText = newStr;
                node.ReplaceChild(element, childNode);
            }
            */
            tagListBox.Items.RemoveAt(tagListBox.SelectedIndex);
            tagListBox.Items.Add(newStr);
            IsChanged = true;
            //document.Save("c:\\test1.xml");
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (tagListBox.SelectedItems.Count == 0)
            {
                return;
            }
            String itemStr = tagListBox.SelectedItem.ToString();
            
            tagListBox.Items.RemoveAt(tagListBox.SelectedIndex);
            IsChanged = true;
            //document.Save("c:\\test1.xml");
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (IsChanged != true)
            {
                return;
            }
            XmlNodeList nodeList = document.GetElementsByTagName("Tags");
            for (int i = 0; i < nodeList.Count; ++i)
            {
                //Debug.Write(nodeList.Item(i).Name);
                XmlNode node = nodeList.Item(i);
                if (node.HasChildNodes)
                {
                    XmlNodeList childNodeList = node.ChildNodes;
                    for (int j = 0; j < childNodeList.Count; j++)
                    {
                        XmlNode childNode = childNodeList.Item(j);
                        childNode.InnerText = hashTagString;
                        char[] separators = new char[] { ' ', '.' };
                        string[] subs = hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var sub in subs)
                        {
                            tagListBox.Items.Add(sub);
                        }
                    }
                }

            }
            /*
            bool first = true;
            for (int i = 0; i < tagListBox.Items.Count; i++)
            {
                string item = tagListBox.Items[i].ToString();
                string charStr = item.Substring(0, 1);
                
                if (!charStr.Equals("#"))
                {
                    item = '#' + item;
                }
                if (!first)
                {
                    hashTagString += " ";
                    
                }
                first = false;
                hashTagString += item;
            }
            */
        }

        public string HashTagString() { return hashTagString; }
    }
}
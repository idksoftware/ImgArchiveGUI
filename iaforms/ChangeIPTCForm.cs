using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml;

namespace iaforms
{
    public partial class ChangeIPTCForm : Form
    {
        public bool isSourceUrlChanged = false;
        public bool isUsageRightsChanged = false;
        public bool isCopyrightUrlChanged = false;
        public bool isHeadlineChanged = false;
        public bool isCategoryChanged = false;
        public bool isSourceChanged = false;
        public bool isInstructionsChanged = false;
        public bool isCreatorChanged = false;
        public bool isJobTitleChanged = false;

        private XmlDocument document = null;
        private bool IsChanged = false;
        public ChangeIPTCForm(XmlDocument doc)
        {
            InitializeComponent();
            document = doc;
            LoadChangeIPTC();
            IsChanged = false;  // Note loading the text into the control will trigger
                                // textBoxXXX_TextChanged function
        }
       

        void LoadChangeIPTC()
        {
            XmlNodeList nodeList = document.GetElementsByTagName("IPTC");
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
                        if (childNode.Name == "SourceUrl")
                        {
                            textBoxSourceUrl.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "UsageRights")
                        {
                            textBoxUsageRights.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "CopyrightUrl")
                        {
                            textBoxCopyrightUrl.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Headline")
                        {
                            textBoxHeadline.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Category")
                        {
                            textBoxCategory.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Source")
                        {
                            textBoxSource.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Instructions")
                        {
                            textBoxInstructions.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Creator")
                        {
                            textBoxCreator.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "JobTitle")
                        {
                            textBoxJobTitle.Text = childNode.InnerText;
                            continue;
                        }
                    }
                }

            }
            isSourceUrlChanged = false;
            isUsageRightsChanged = false;
            isCopyrightUrlChanged = false;
            isHeadlineChanged = false;
            isCategoryChanged = false;
            isSourceChanged = false;
            isInstructionsChanged = false;
            isCreatorChanged = false;
            isJobTitleChanged = false;
        }

        private void textBoxSourceUrl_TextChanged(object sender, EventArgs e)
        {
            isSourceUrlChanged = true;
            IsChanged = true;

        }

        private void textBoxUsageRights_TextChanged(object sender, EventArgs e)
        {
            isUsageRightsChanged = true;
            IsChanged = true;
        }

        private void textBoxCopyrightUrl_TextChanged(object sender, EventArgs e)
        {
            isCopyrightUrlChanged = true;
            IsChanged = true;
        }

        private void textBoxHeadline_TextChanged(object sender, EventArgs e)
        {
            isHeadlineChanged = true;
            IsChanged = true;
        }

        private void textBoxCategory_TextChanged(object sender, EventArgs e)
        {
            isCategoryChanged = true;
            IsChanged = true;
        }

        private void textBoxSource_TextChanged(object sender, EventArgs e)
        {
            isSourceChanged = true;
            IsChanged = true;
        }

        private void textBoxInstructions_TextChanged(object sender, EventArgs e)
        {
            isInstructionsChanged = true;
            IsChanged = true;
        }

        private void textBoxCreator_TextChanged(object sender, EventArgs e)
        {
            isCreatorChanged = true;
            IsChanged = true;
        }

        private void textBoxJobTitle_TextChanged(object sender, EventArgs e)
        {
            isJobTitleChanged = true;
            IsChanged = true;
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (IsChanged != true)
            {
                return;
            }
          
            XmlNodeList nodeList = document.GetElementsByTagName("IPTC");
            for (int i = 0; i < nodeList.Count; ++i)
            {
                XmlNode node = nodeList.Item(i);
                if (node.HasChildNodes)
                {
                    XmlNodeList childNodeList = node.ChildNodes;
                    for (int j = 0; j < childNodeList.Count; j++)
                    {
                        XmlNode childNode = childNodeList.Item(j);
                        if (childNode.Name == "SourceUrl")
                        {
                            XmlElement element = document.CreateElement("SourceUrl");
                            element.InnerText = textBoxSourceUrl.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "UsageRights")
                        {
                            XmlElement element = document.CreateElement("UsageRights");
                            element.InnerText = textBoxUsageRights.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "CopyrightUrl")
                        {
                            XmlElement element = document.CreateElement("CopyrightUrl");
                            element.InnerText = textBoxCopyrightUrl.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Headline")
                        {
                            XmlElement element = document.CreateElement("Headline");
                            element.InnerText = textBoxHeadline.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Category")
                        {
                            XmlElement element = document.CreateElement("Category");
                            element.InnerText = textBoxCategory.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Source")
                        {
                            XmlElement element = document.CreateElement("Source");
                            element.InnerText = textBoxSource.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Instructions")
                        {
                            XmlElement element = document.CreateElement("Instructions");
                            element.InnerText = textBoxInstructions.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Creator")
                        {
                            XmlElement element = document.CreateElement("Creator");
                            element.InnerText = textBoxCreator.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "JobTitle")
                        {
                            XmlElement element = document.CreateElement("JobTitle");
                            element.InnerText = textBoxJobTitle.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                    }
                }
            }
            
            IsChanged = true;
        }

        public string SourceUrl { get { return textBoxSourceUrl.Text; } }
        public string UsageRights { get { return textBoxUsageRights.Text; } }
        public string CopyrightUrl { get { return textBoxCopyrightUrl.Text; } }
        public string Headline { get { return textBoxHeadline.Text; } }
        public string Category { get { return textBoxCategory.Text; } }
        public string Source { get { return textBoxSource.Text; } }
        public string Instructions { get { return textBoxInstructions.Text; } }
        public string Creator { get { return textBoxCreator.Text; } }
        public string JobTitle { get { return textBoxJobTitle.Text; } }

    }
}

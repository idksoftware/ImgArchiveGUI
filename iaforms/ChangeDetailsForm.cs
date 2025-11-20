using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace iaforms
{
    public partial class ChangeDetailsForm : Form
    {
        private XmlDocument document = null;
        bool IsChanged = true;

        public ChangeDetailsForm(XmlDocument doc)
        {
            InitializeComponent();
            document = doc;
            LoadDetails();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (IsChanged != true)
            {
                return;
            }

            XmlNodeList nodeList = document.GetElementsByTagName("Details");
            for (int i = 0; i < nodeList.Count; ++i)
            {
                XmlNode node = nodeList.Item(i);
                if (node.HasChildNodes)
                {
                    XmlNodeList childNodeList = node.ChildNodes;
                    for (int j = 0; j < childNodeList.Count; j++)
                    {
                        XmlNode childNode = childNodeList.Item(j);
                        if (childNode.Name == "ImageDate")
                        {
                            XmlElement element = document.CreateElement("ImageDate");
                            element.InnerText = textBoxLable.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }

                        if (childNode.Name == "LatestRevision")
                        {
                            XmlElement element = document.CreateElement("LatestRevision");
                            element.InnerText = this.textBoxDescription.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }

                        if (childNode.Name == "Comments")
                        {
                            XmlElement element = document.CreateElement("Comments");
                            element.InnerText = this.textBoxRatingPercent.Text;
                            node.ReplaceChild(element, childNode);
                            continue;

                        }


                    }
                }
            }
            //document.Save("c:\\test1.xml");
        }

        private void LoadDetails()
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
                        if (childNode.Name == "Label")
                        {
                            this.textBoxLable.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Description")
                        {
                            this.textBoxDescription.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Rating")
                        {
                            this.numericUpDownRating.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "RatingPercent")
                        {
                            this.numericUpDownRatingPercent.Text = childNode.InnerText;
                            continue;
                        }


                    }
                }
            }

            nodeList = document.GetElementsByTagName("Origin");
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
                        if (childNode.Name == "Comment")
                        {
                            this.textBoxComment.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Author")
                        {
                            this.textBoxAuthor.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Copyright")
                        {
                            this.textBoxCopyright.Text = childNode.InnerText;
                            continue;
                        }
                    }
                }
            }

            nodeList = document.GetElementsByTagName("Location");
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
                        if (childNode.Name == "Latitude")
                        {
                            this.textBoxLatitude.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Longitude")
                        {
                            this.textBoxLongitude.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Location")
                        {
                            this.textBoxLocation.Text = childNode.InnerText;
                            continue;
                        }

                        if (childNode.Name == "Scene")
                        {
                            this.textBoxScene.Text = childNode.InnerText;
                            continue;
                        }
                    }
                }
            }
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
                        if (childNode.Name == "Comment")
                        {
                            this.textBoxComment.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Author")
                        {
                            this.textBoxAuthor.Text = childNode.InnerText;
                            continue;
                        }
                    }
                }

            }
            */
        }



        // New

        private void textBoxLable_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxDescription_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void numericUpDownRating_ValueChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void numericUpDownRatingPercent_ValueChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxAuthor_TextChanged_1(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxCopyright_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxComment_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxLatitude_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxLongitude_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxScene_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }

        private void textBoxLocation_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
        }
        
        public string Lable { get { return textBoxLable.Text; } }
        public string Description { get { return textBoxDescription.Text; } }
        public string Rating { get { return numericUpDownRating.Text; } }
        public string RatingPercent { get { return numericUpDownRatingPercent.Text; } }
        public string Author { get { return textBoxAuthor.Text; } }
        public string Copyright { get { return textBoxCopyright.Text; } }
        public string Comment { get { return textBoxComment.Text; } }
        public string Latitude { get { return textBoxLatitude.Text; } }
        public string Longitude { get { return textBoxLongitude.Text; } }
        public string Scene { get { return  textBoxScene.Text; } }
        public string Location { get { return textBoxLocation.Text; } }
    }
}
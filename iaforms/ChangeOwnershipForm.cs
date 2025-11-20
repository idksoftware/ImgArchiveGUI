using System.Windows.Forms.VisualStyles;
using System.Xml;

namespace iaforms
{
    public partial class ChangeOwnershipForm : Form
    {
        private XmlDocument document = null;
        private bool IsChanged = false;

        
        public bool isAddressChanged = false;
        public bool isCityChanged = false;
        public bool isStateChanged = false;
        public bool isPostalCodeChanged = false;
        public bool isCountryChanged = false;
        public bool isPhoneChanged = false;
        public bool isEmailChanged = false;
        public bool isWebsiteChanged = false;


        public ChangeOwnershipForm(XmlDocument doc)
        {
            InitializeComponent();
            document = doc;
            LoadOwnershipDetails();
            IsChanged = false;  // Note loading the text into the control will trigger
                                // textBoxXXX_TextChanged function
        }

        private void LoadOwnershipDetails()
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
                        if (childNode.Name == "Address")
                        {
                            textBoxLocationAddress.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "City")
                        {
                            textBoxCity.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "State")
                        {
                            textBoxState.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "PostalCode")
                        {
                            textBoxPostalCode.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Country")
                        {
                            textBoxCountry.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Phone")
                        {
                            textBoxPhone.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Email")
                        {
                            textBoxEmail.Text = childNode.InnerText;
                            continue;
                        }
                        if (childNode.Name == "Website")
                        {
                            textBoxWebsite.Text = childNode.InnerText;
                            continue;
                        }
                    }
                }

            }
            isAddressChanged = false;
            isCityChanged = false;
            isStateChanged = false;
            isPostalCodeChanged = false;
            isCountryChanged = false;
            isPhoneChanged = false;
            isEmailChanged = false;
            isWebsiteChanged = false;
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
                        if (childNode.Name == "Address")
                        {
                            XmlElement element = document.CreateElement("Address");
                            element.InnerText = textBoxLocationAddress.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "City")
                        {
                            XmlElement element = document.CreateElement("City");
                            element.InnerText = textBoxCity.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "State")
                        {
                            XmlElement element = document.CreateElement("State");
                            element.InnerText = textBoxState.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "PostalCode")
                        {
                            XmlElement element = document.CreateElement("PostalCode");
                            element.InnerText = textBoxPostalCode.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Country")
                        {
                            XmlElement element = document.CreateElement("Country");
                            element.InnerText = textBoxCountry.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Phone")
                        {
                            XmlElement element = document.CreateElement("Phone");
                            element.InnerText = textBoxPhone.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Email")
                        {
                            XmlElement element = document.CreateElement("Email");
                            element.InnerText = textBoxEmail.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                        if (childNode.Name == "Website")
                        {
                            XmlElement element = document.CreateElement("Website");
                            element.InnerText = textBoxWebsite.Text;
                            node.ReplaceChild(element, childNode);
                            continue;
                        }
                    }
                }
            }
            //document.Save("c:\\test1.xml");
            IsChanged = true;
        }

        private void textBoxLocationAddress_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isAddressChanged = true;
       
        }

        private void textBoxCity_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isCityChanged = true;
       
    }

        private void textBoxState_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isStateChanged = true;

        }

        private void textBoxPostalCode_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isPostalCodeChanged = true;
        }

        private void textBoxCountry_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isCountryChanged = true;
        

    }

        private void textBoxPhone_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isPhoneChanged = true;

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isEmailChanged = true;
        }

        private void textBoxWebsite_TextChanged(object sender, EventArgs e)
        {
            IsChanged = true;
            isWebsiteChanged = true;
        }

        public string Website { get { return textBoxWebsite.Text; } }
        public string Email { get { return  textBoxEmail.Text; } }
        public string Phone  { get { return textBoxPhone.Text; } }
        public string Country  { get { return textBoxCountry.Text; } }
        public string PostalCode  { get { return textBoxPostalCode.Text; } }
        public string State  { get { return textBoxState.Text; } }
        public string City  { get { return textBoxCity.Text; } }
        public string LocationAddress  { get { return textBoxLocationAddress.Text; } }
    }
}

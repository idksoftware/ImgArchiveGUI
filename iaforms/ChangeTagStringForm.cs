using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace iaforms
{

    public partial class ChangeTagStringForm : Form
    {
        private string m_hashTagString;
        private bool IsChanged;
        private char[] separators = new char[] { ' ', ',', '.' };
        public ChangeTagStringForm(string tagSring)
        {
            //tagSring = "#milkyway #reels #nikon #stars #nights_dreamworld #milkywayshooters #visualambassadors #aurora #unknownperspectives #nightshooters #moon_of_the_day #nightsky #space #astrophoto #astrophotography #galaxy #canon #cosmos #cinematagraphy #moon #love #moonlight #night";
            InitializeComponent();
            m_hashTagString = tagSring;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            TagForm form = new TagForm(null);
            DialogResult result = form.ShowDialog();

            if (result == DialogResult.Cancel)
            {
                return;
            }

            string tag = form.tag;
            if (tag.Length == 0)
            {
                return;
            }
            if (tag[0] != '#')
            {
                tag = '#' + tag;
            }
            tagListBox.Items.Add(tag);
            IsChanged = true;
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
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
            if (newStr[0] != '#')
            {
                newStr = '#' + newStr;
            }
            tagListBox.Items.RemoveAt(tagListBox.SelectedIndex);
            tagListBox.Items.Add(newStr);
            IsChanged = true;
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
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (IsChanged == true)
            {
                m_hashTagString = "";
                
                bool first = true;
                for (int i = 0; i < tagListBox.Items.Count; i++)
                {
                    string item = tagListBox.Items[i].ToString();
                    

                    if (item[0] != '#')
                    {
                        item = '#' + item;
                    }

                    if (first)
                    {
                        
                        first = false;
                    }
                    else
                    {
                        m_hashTagString += " ";
                    }
                    
                    m_hashTagString += item;
                }
            }
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ChangeTagStringForm_Load(object sender, EventArgs e)
        {

            if (m_hashTagString.Length == 0)
            {
                return;
            }
            // #milkyway #reels #nikon #stars #nights_dreamworld #milkywayshooters #visualambassadors #aurora #unknownperspectives #nightshooters #moon_of_the_day #nightsky #space #astrophoto #astrophotography #galaxy #canon #cosmos #cinematagraphy #moon #love #moonlight #night";
            //IsChanged = true; // DEBUG ONLY
            var hashs = m_hashTagString.Split(separators, StringSplitOptions.TrimEntries);
                    
            foreach (string hash in hashs)
            {
                string charStr = hash;
                if (!charStr.Equals("#"))
                {
                    charStr = '#' + charStr;
                }
                tagListBox.Items.Add(charStr);
                Debug.WriteLine(charStr);
            }
                
            
        }

        public string HashTagString { get => m_hashTagString; } 
    }
}

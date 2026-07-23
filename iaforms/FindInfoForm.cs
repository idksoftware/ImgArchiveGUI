using iabase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iaforms
{
    public partial class FindInfoForm : Form
    {
        private FindInfo findInfo;
        private string m_LibraryPath;

        public FindInfoForm()
        {
            InitializeComponent();
            labelFormTitle.Text = "New Find Information";
            findInfo = new FindInfo();
        }
        public FindInfoForm(FindInfo findInfo)
        {
            InitializeComponent();
            this.findInfo = findInfo;
            // Initialize form fields with findInfo data
            textBoxTitle.Text = findInfo.Title;
            textBoxDescription.Text = findInfo.Discription;
            //textBoxSize.Text = findInfo.Size.ToString();
            //textBoxLastUpdated.Text = findInfo.LastUpdated;
            //textBoxFilename.Text = findInfo.Filename;
            //textBoxTags.Text = findInfo.Tags;
            textBoxKeywords.Text = findInfo.Keywords;
            textLabel.Text = findInfo.Label;
            textBoxSubject.Text = findInfo.Subject;
            textTags.Text = findInfo.Tags;
            textBoxComment.Text = findInfo.Comment;
            textBoxAuthor.Text = findInfo.Author;
            textBoxCopyright.Text = findInfo.Copyright;

            FindTitleImage titleImage = findInfo.TitleImage;
            textBoxImageTitle.Text = titleImage?.Title;
            textBoxTitleImageFilename.Text = titleImage?.Path;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LibraryPath { get => m_LibraryPath; set => m_LibraryPath = value; }
        private void buttonTags_Click(object sender, EventArgs e)
        {
            if ((new ChangeTagStringForm(textTags.Text)).ShowDialog() == DialogResult.OK)
            {
                textTags.Text = (new ChangeTagStringForm(textTags.Text)).HashTagString;
            }
        }

        private void buttonKeywords_Click(object sender, EventArgs e)
        {
            if ((new ChangeKeywordStringForm(textTags.Text)).ShowDialog() == DialogResult.OK)
            {
                textTags.Text = (new ChangeKeywordStringForm(textTags.Text)).KeywordString;
            }
        }





        private void ToFindInfo()
        {
            findInfo.Title = textBoxTitle.Text;
            findInfo.Discription = textBoxDescription.Text;
            findInfo.Keywords = textBoxKeywords.Text;
            findInfo.Label = textLabel.Text;
            findInfo.Subject = textBoxSubject.Text;
            findInfo.Tags = textTags.Text;
            findInfo.Comment = textBoxComment.Text;
            findInfo.Author = textBoxAuthor.Text;
            findInfo.Copyright = textBoxCopyright.Text;

            if (findInfo.TitleImage != null)
            {
                findInfo.TitleImage.Title = textBoxImageTitle.Text;
                findInfo.TitleImage.Path = textBoxTitleImageFilename.Text;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            ToFindInfo();
            if (findInfo.Title == null || (findInfo.Title.Length == 0))
            {
                MessageBox.Show("Sorry? Needs a title before saving", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string libraryPath = LibraryPath;
            if (findInfo.Filename == null || findInfo.Filename.Length == 0)
            {
                findInfo.Filename = FindInfo.MakeValidFileName(findInfo.Title) + ".xml";
            }
            libraryPath += "\\" + findInfo.Filename;

            if (findInfo.saveToXml(libraryPath) == false)
            {
                MessageBox.Show("Failed to save find information to XML file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Close();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {

            openFileDialog1.InitialDirectory = "C:\\Users\\iferg\\ImgArchive\\Pictures";
            openFileDialog1.Filter = "Text files (*.jpg)|*.jpg";
            //openFileDialog1.Title = "Open text file";


            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if (findInfo.TitleImage == null)
                    {
                        findInfo.TitleImage = new FindTitleImage();
                    }
                    FindTitleImage titleImage = findInfo.TitleImage;

                    //titleImage.Path = openFileDialog1.FileName;
                    textBoxTitleImageFilename.Text = openFileDialog1.FileName;
                    using (Stream str = openFileDialog1.OpenFile())
                    {
                        //Process.Start("notepad.exe", filePath);
                    }
                }
                catch (SecurityException ex)
                {
                    MessageBox.Show($"Security error.\n\nError message: {ex.Message}\n\n" +
                    $"Details:\n\n{ex.StackTrace}");
                }
            }
        }

        public FindInfo FindInfo => findInfo;
    }
}


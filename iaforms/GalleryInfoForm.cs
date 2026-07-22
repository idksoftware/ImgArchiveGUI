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
    public partial class GalleryInfoForm : Form
    {
        private GalleryInfo galleryInfo;
        private string m_LibraryPath;

        public GalleryInfoForm()
        {
            InitializeComponent();
            labelFormTitle.Text = "NewGallery Information";
            galleryInfo = new GalleryInfo();
        }
        public GalleryInfoForm(GalleryInfo galleryInfo)
        {
            InitializeComponent();
            this.galleryInfo = galleryInfo;
            // Initialize form fields with galleryInfo data
            textBoxTitle.Text = galleryInfo.Title;
            textBoxDescription.Text = galleryInfo.Discription;
            //textBoxSize.Text = galleryInfo.Size.ToString();
            //textBoxLastUpdated.Text = galleryInfo.LastUpdated;
            //textBoxFilename.Text = galleryInfo.Filename;
            //textBoxTags.Text = galleryInfo.Tags;
            textBoxKeywords.Text = galleryInfo.Keywords;
            textLabel.Text = galleryInfo.Label;
            textBoxSubject.Text = galleryInfo.Subject;
            textTags.Text = galleryInfo.Tags;
            textBoxComment.Text = galleryInfo.Comment;
            textBoxAuthor.Text = galleryInfo.Author;
            textBoxCopyright.Text = galleryInfo.Copyright;

            GalleryTitleImage titleImage = galleryInfo.TitleImage;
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





        private void ToGalleryInfo()
        {
            galleryInfo.Title = textBoxTitle.Text;
            galleryInfo.Discription = textBoxDescription.Text;
            galleryInfo.Keywords = textBoxKeywords.Text;
            galleryInfo.Label = textLabel.Text;
            galleryInfo.Subject = textBoxSubject.Text;
            galleryInfo.Tags = textTags.Text;
            galleryInfo.Comment = textBoxComment.Text;
            galleryInfo.Author = textBoxAuthor.Text;
            galleryInfo.Copyright = textBoxCopyright.Text;

            if (galleryInfo.TitleImage != null)
            {
                galleryInfo.TitleImage.Title = textBoxImageTitle.Text;
                galleryInfo.TitleImage.Path = textBoxTitleImageFilename.Text;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            ToGalleryInfo();
            if (galleryInfo.Title == null || (galleryInfo.Title.Length == 0))
            {
                MessageBox.Show("Sorry? Needs a title before saving", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string libraryPath = LibraryPath;
            if (galleryInfo.Filename == null || galleryInfo.Filename.Length == 0)
            {
                galleryInfo.Filename = GalleryInfo.MakeValidFileName(galleryInfo.Title) + ".xml";
            }
            libraryPath += "\\" + galleryInfo.Filename;

            if (galleryInfo.saveToXml(libraryPath) == false)
            {
                MessageBox.Show("Failed to save gallery information to XML file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    if (galleryInfo.TitleImage == null)
                    {
                        galleryInfo.TitleImage = new GalleryTitleImage();
                    }
                    GalleryTitleImage titleImage = galleryInfo.TitleImage;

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

        public GalleryInfo GalleryInfo => galleryInfo;
    }
}

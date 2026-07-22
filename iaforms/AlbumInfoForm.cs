using iabase;
using iaforms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iaforms
{
    public partial class AlbumInfoForm : Form
    {
        private AlbumInfo albumInfo;
        private string m_LibraryPath;

        public AlbumInfoForm()
        {
            InitializeComponent();
            labelFormTitle.Text = "NewAlbum Information";
            albumInfo = new AlbumInfo();
        }
        public AlbumInfoForm(AlbumInfo albumInfo)
        {
            InitializeComponent();
            this.albumInfo = albumInfo;
            // Initialize form fields with albumInfo data
            textBoxTitle.Text = albumInfo.Title;
            textBoxDescription.Text = albumInfo.Discription;
            //textBoxSize.Text = albumInfo.Size.ToString();
            //textBoxLastUpdated.Text = albumInfo.LastUpdated;
            //textBoxFilename.Text = albumInfo.Filename;
            //textBoxTags.Text = albumInfo.Tags;
            textBoxKeywords.Text = albumInfo.Keywords;
            textLabel.Text = albumInfo.Label;
            textBoxSubject.Text = albumInfo.Subject;
            textTags.Text = albumInfo.Tags;
            textBoxComment.Text = albumInfo.Comment;
            textBoxAuthor.Text = albumInfo.Author;
            textBoxCopyright.Text = albumInfo.Copyright;

            TitleImage titleImage = albumInfo.TitleImage;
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


        private void AlbumInfoForm_Load(object sender, EventArgs e)
        {

        }


        private void ToAlbumInfo()
        {
            albumInfo.Title = textBoxTitle.Text;
            albumInfo.Discription = textBoxDescription.Text;
            albumInfo.Keywords = textBoxKeywords.Text;
            albumInfo.Label = textLabel.Text;
            albumInfo.Subject = textBoxSubject.Text;
            albumInfo.Tags = textTags.Text;
            albumInfo.Comment = textBoxComment.Text;
            albumInfo.Author = textBoxAuthor.Text;
            albumInfo.Copyright = textBoxCopyright.Text;

            if (albumInfo.TitleImage != null)
            {
                albumInfo.TitleImage.Title = textBoxImageTitle.Text;
                albumInfo.TitleImage.Path = textBoxTitleImageFilename.Text;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            ToAlbumInfo();
            if (albumInfo.Title == null || (albumInfo.Title.Length == 0))
            {
                MessageBox.Show("Sorry? Needs a title before saving", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string libraryPath = LibraryPath;
            if (albumInfo.Filename == null || albumInfo.Filename.Length == 0)
            {
                albumInfo.Filename = AlbumInfo.MakeValidFileName(albumInfo.Title) + ".xml";
            }
            libraryPath += "\\" + albumInfo.Filename;

            if (albumInfo.saveToXml(libraryPath) == false)
            {
                MessageBox.Show("Failed to save album information to XML file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    if (albumInfo.TitleImage == null)
                    {
                        albumInfo.TitleImage = new TitleImage();
                    }
                    TitleImage titleImage = albumInfo.TitleImage;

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

        public AlbumInfo AlbumInfo => albumInfo;
    }
}
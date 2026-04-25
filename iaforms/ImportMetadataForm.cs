
using iabase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Xml;

namespace iaforms
{

    public partial class ImportMetadataForm : Form
    {
        int level = 0; // 0 = all 1 = current 2 = base
        XMLTemplate m_xmlTemplate = null;
        TemplateObject m_templateObject = null;
        string m_exePath;
        string m_workingPath;
        private string m_folderPath;
        private string m_optionString;
        private string m_hashTagString;
        private string m_keywordString;
        bool isOk = false;
        private bool isUpdated = false;
        private char[] separators = new char[] { ' ', ',', '.' };

        private bool m_TitleTextChanged = false;
        private bool m_SubjectTextChanged = false;
        private bool m_LableTextChanged = false;
        private bool m_DescriptionTextChanged = false;
        private bool m_RatingPercentTextChanged = false;
        private bool m_RatingTextChanged = false;
        private bool m_AutherTextChanged = false;
        private bool m_CommentTextChanged = false;
        private bool m_CopyrightTextChanged = false;

        private bool m_MakerTextChanged = false;
        private bool m_ModelTextChanged = false;
        private bool m_LatitudeTextChanged = false;
        private bool m_LongitudeTextChanged = false;
        private bool m_LocationTextChanged = false;
        private bool m_SceneTextChanged = false;

        private bool m_SourceUrlChanged = false;
        private bool m_UsageRightsChanged = false;
        private bool m_CopyrightUrlChanged = false;
        private bool m_HeadlineChanged = false;
        private bool m_CategoryChanged = false;
        private bool m_SourceChanged = false;
        private bool m_InstructionsChanged = false;
        private bool m_CreatorChanged = false;
        private bool m_JobTitleChanged = false;

        private bool m_AddressChanged = false;
        private bool m_CityChanged = false;
        private bool m_StateChanged = false;
        private bool m_PostalCodeChanged = false;
        private bool m_CountryChanged = false;
        private bool m_PhoneChanged = false;
        private bool m_EmailChanged = false;
        private bool m_WebsiteChanged = false;

        private bool m_TagChanged = false;
        private bool m_KeywordChanged = false;
        public ImportMetadataForm(string folderPath, string exePath, string workingPath, string optionString)
        {
            m_exePath = exePath;
            m_workingPath = workingPath;
            m_folderPath = folderPath;
            m_optionString = optionString;

            InitializeComponent();
            GetProperties();
            SetTemplateProperties();
            TextReset();
            SetOptionString();
            labelAppTitle.Text = "Import Metadata - " + folderPath;
        }

        private async void GetProperties()
        {
            LaunchCommandLine launchCommand = LaunchCommandLine.Instance;
            launchCommand.ExePath = m_exePath;
            launchCommand.Path = m_workingPath;

            launchCommand.Arguments = "template --level=all --format-type=xml --silent"; //--quiet";


            //launchCommand.FilePath = UpdateChanges.FilePath;

            await launchCommand.LaunchCommandXML();
            string output = launchCommand.Output;
            if (launchCommand.ProcessExitCode == LaunchCommandLine.ExitCode.Fatal)
            {
                string box_msg = output;

                string box_title = "ImgArchive Error";


                System.Windows.Forms.Application.Exit();
                return;
            }
            isOk = true;
            m_xmlTemplate = new XMLTemplate(output);
            m_xmlTemplate.Process();
            m_templateObject = m_xmlTemplate.TemplateObject;


            Trace.WriteLine(output);

        }

        void SetTemplateProperties()
        {
            
            if (isOk == false)
            {
                return;
            }
            textBoxTitle.Text = m_templateObject.Title;
            textBoxSubject.Text = m_templateObject.Subject;
            textBoxLable.Text = m_templateObject.Label;
            textBoxDescription.Text = m_templateObject.Description;
            numericUpDownRatingPercent.Value = Int32.Parse(m_templateObject.RatingPercent);
            numericUpDownRating.Value = Int32.Parse(m_templateObject.Rating);
            textBoxAuther_.Text = m_templateObject.Author;
            textBoxAuthor.Text = m_templateObject.Author;
            textBoxComment.Text = m_templateObject.Comment;
            textBoxCopyright.Text = m_templateObject.Copyright;
            textBoxMake.Text = m_templateObject.Maker;
            textBoxModel.Text = m_templateObject.Model;
            textBoxLongitude.Text = m_templateObject.Longitude;
            textBoxLatitude.Text = m_templateObject.Latitude;
            textBoxLocation.Text = m_templateObject.Location;
            textBoxScene.Text = m_templateObject.Scene;
            textBoxSourceUrl.Text = m_templateObject.SourceURL;
            textBoxUsageRights.Text = m_templateObject.UsageRights;
            textBoxCopyrightUrl.Text = m_templateObject.CopyrightURL;
            textBoxHeadline.Text = m_templateObject.Headline;
            textBoxCategory.Text = m_templateObject.Category;
            textBoxSource.Text = m_templateObject.Source;
            textBoxInstructions.Text = m_templateObject.Instructions;
            textBoxCreator.Text = m_templateObject.Creator;
            textBoxJobTitle.Text = m_templateObject.JobTitle;
            textBoxAddress.Text = m_templateObject.Address;
            textBoxCity.Text = m_templateObject.City;
            textBoxState.Text = m_templateObject.State;
            textBoxPostalCode.Text = m_templateObject.PostalCode;
            textBoxCountry.Text = m_templateObject.Country;
            textBoxPhone.Text = m_templateObject.Phone;
            textBoxEmail.Text = m_templateObject.Email;
            textBoxWebsite.Text = m_templateObject.Website;
            m_hashTagString = m_templateObject.Tags;
            string[] subsTags = m_hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            foreach (string sub in subsTags)
            {
                string it = sub;
                if (!it.Equals("#"))
                {
                    it = '#' + it;
                }
                tagListBox.Items.Add(it);
            }
            m_keywordString = m_templateObject.Keywords;
            string[] subsWords = m_keywordString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            foreach (var sub in subsWords)
            {
                keywordListBox.Items.Add(sub);
            }
        }

        private void TextReset()
        {
            m_TitleTextChanged = false;
            m_SubjectTextChanged = false;
            m_LableTextChanged = false;
            m_DescriptionTextChanged = false;
            m_RatingPercentTextChanged = false;
            m_RatingTextChanged = false;
            m_AutherTextChanged = false;
            m_CommentTextChanged = false;
            m_CopyrightTextChanged = false; 
            m_MakerTextChanged = false;
            m_ModelTextChanged = false;
            m_LatitudeTextChanged = false;
            m_LongitudeTextChanged = false;
            m_LocationTextChanged = false;
            m_SceneTextChanged = false;

            m_SourceUrlChanged = false;
            m_UsageRightsChanged = false;
            m_CopyrightUrlChanged = false;
            m_HeadlineChanged = false;
            m_CategoryChanged = false;
            m_SourceChanged = false;
            m_InstructionsChanged = false;
            m_CreatorChanged = false;
            m_JobTitleChanged = false;

            m_AddressChanged = false;
            m_CityChanged = false;
            m_StateChanged = false;
            m_PostalCodeChanged = false;
            m_CountryChanged = false;
            m_PhoneChanged = false;
            m_EmailChanged = false;
            m_WebsiteChanged = false;

            m_TagChanged = false;
            m_KeywordChanged = false;
        }

        private void SetOptionString()
        {
            // { Title = "Title 56",Label = "kkkk"}
            string optionString = m_optionString.TrimStart('{');
            optionString = optionString.TrimEnd('}');

            string[] args = optionString.Split(',');
            foreach (var arg in args)
            {
                string[] pair = arg.Split('=');
                //ImputProperty imputProperty = new ImputProperty(pair[0], pair[1]);
                if (pair[0].Equals("Title"))
                {
                    textBoxTitle.Text = pair[1].Trim('"');
                    textBoxTitle.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                    m_TitleTextChanged = true;
                    isUpdated = true;
                }
                else if (pair[0].Equals("Subject"))
                {
                    textBoxSubject.Text = pair[1].Trim('"');
                    textBoxSubject.Font = new Font(textBoxSubject.Font, textBoxSubject.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Label"))
                {
                    textBoxLable.Text = pair[1].Trim('"');
                    textBoxLable.Font = new Font(textBoxLable.Font, textBoxLable.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Description"))
                {
                    textBoxDescription.Text = pair[1];
                    textBoxDescription.Font = new Font(textBoxDescription.Font, textBoxDescription.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("RatingPercent"))
                {
                    int value = int.Parse(pair[1].Trim('"'));
                    numericUpDownRatingPercent.Value = value;
                    numericUpDownRatingPercent.Font = new Font(numericUpDownRatingPercent.Font, numericUpDownRatingPercent.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Rating"))
                {
                    int value = int.Parse(pair[1].Trim('"'));
                    numericUpDownRating.Value = value;
                    numericUpDownRating.Font = new Font(numericUpDownRating.Font, numericUpDownRating.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Comment"))
                {
                    textBoxComment.Text = pair[1].Trim('"');
                    textBoxComment.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Author"))
                {
                    textBoxAuthor.Text = pair[1].Trim('"');
                    textBoxAuthor.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Copyright"))
                {
                    textBoxCopyright.Text = pair[1].Trim('"');
                    textBoxCopyright.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }


                else if (pair[0].Equals("Maker"))
                {
                    textBoxMake.Text = pair[1].Trim('"');
                    textBoxMake.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Model"))
                {
                    textBoxModel.Text = pair[1].Trim('"');
                    textBoxModel.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Latitude"))
                {
                    textBoxLatitude.Text = pair[1].Trim('"');
                    textBoxLatitude.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Longitude"))
                {
                    textBoxLongitude.Text = pair[1].Trim('"');
                    textBoxLongitude.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Location"))
                {
                    textBoxLocation.Text = pair[1].Trim('"');
                    textBoxLocation.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Scene"))
                {
                    textBoxScene.Text = pair[1].Trim('"');
                    textBoxScene.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }

                else if (pair[0].Equals("SourceUrl"))
                {
                    textBoxSourceUrl.Text = pair[1].Trim('"');
                    textBoxSourceUrl.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("UsageRights"))
                {
                    textBoxUsageRights.Text = pair[1].Trim('"');
                    textBoxUsageRights.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("CopyrightUrl"))
                {
                    textBoxCopyrightUrl.Text = pair[1].Trim('"');
                    textBoxCopyrightUrl.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Headline"))
                {
                    textBoxHeadline.Text = pair[1].Trim('"');
                    textBoxHeadline.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Category"))
                {
                    textBoxCategory.Text = pair[1].Trim('"');
                    textBoxCategory.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Source"))
                {
                    textBoxSource.Text = pair[1].Trim('"');
                    textBoxSource.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Instructions"))
                {
                    textBoxInstructions.Text = pair[1].Trim('"');
                    textBoxInstructions.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Creator"))
                {
                    textBoxCreator.Text = pair[1].Trim('"');
                    textBoxCreator.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("JobTitle"))
                {
                    textBoxJobTitle.Text = pair[1].Trim('"');
                    textBoxJobTitle.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }


                else if (pair[0].Equals("Address"))
                {
                    textBoxAddress.Text = pair[1].Trim('"');
                    textBoxAddress.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("City"))
                {
                    textBoxCity.Text = pair[1].Trim('"');
                    textBoxCity.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("State"))
                {
                    textBoxState.Text = pair[1].Trim('"');
                    textBoxState.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("PostalCode"))
                {
                    textBoxPostalCode.Text = pair[1].Trim('"');
                    textBoxPostalCode.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Country"))
                {
                    textBoxCountry.Text = pair[1].Trim('"');
                    textBoxCountry.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Phone"))
                {
                    textBoxPhone.Text = pair[1].Trim('"');
                    textBoxPhone.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Email"))
                {
                    textBoxEmail.Text = pair[1].Trim('"');
                    textBoxEmail.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
                else if (pair[0].Equals("Website"))
                {
                    textBoxWebsite.Text = pair[1].Trim('"');
                    textBoxWebsite.Font = new Font(textBoxTitle.Font, textBoxTitle.Font.Style | FontStyle.Bold);
                }
            }

        }

        /*
        private void LoadTagList()
        {
            
            hashTagString = childNode.InnerText;
                        string[] subs = hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var sub in subs)
                        {
                            tagListBox.Items.Add(sub);
                        }
            
        }
        */
        private void Save2File()
        {
            List<string> list = new List<string>();
            list.Add("Label = \"" + textBoxLabel.Text + '\"');
            list.Add("Title = \"" + textBoxTitle.Text + '\"');
            list.Add("Subject = \"" + textBoxSubject.Text + '\"');
            list.Add("Description = \"" + textBoxDescription.Text + '\"');
            list.Add("RatingPercent = \"" + numericUpDownRatingPercent.Value + '\"');
            list.Add("Rating = \"" + numericUpDownRating.Value + '\"');
            list.Add("Comment = \"" + textBoxComment.Text + '\"');
            list.Add("Author = \"" + textBoxAuthor.Text + '\"');
            list.Add("Copyright = \"" + textBoxCopyright.Text + '\"');
            list.Add("Maker = \"" + textBoxMake.Text + '\"');
            list.Add("Model = \"" + textBoxModel.Text + '\"');
            list.Add("Latitude = \"" + textBoxLatitude.Text + '\"');
            list.Add("Longitude = \"" + textBoxLongitude.Text + '\"');
            list.Add("Location = \"" + textBoxLocation.Text + '\"');
            list.Add("Scene = \"" + textBoxScene.Text + '\"');
            list.Add("SourceUrl = \"" + textBoxSourceUrl.Text + '\"');
            list.Add("UsageRights = \"" + textBoxUsageRights.Text + '\"');
            list.Add("CopyrightUrl = \"" + textBoxCopyrightUrl.Text + '\"');
            list.Add("Headline = \"" + textBoxHeadline.Text + '\"');
            list.Add("Category = \"" + textBoxCategory.Text + '\"');
            list.Add("Source = \"" + textBoxSource.Text + '\"');
            list.Add("Instructions = \"" + textBoxInstructions.Text + '\"');
            list.Add("Creator = \"" + textBoxCreator.Text + '\"');
            list.Add("JobTitle = \"" + textBoxJobTitle.Text + '\"');
            list.Add("Address = \"" + textBoxAddress.Text + '\"');
            list.Add("City = \"" + textBoxCity.Text + '\"');
            list.Add("State = \"" + textBoxState.Text + '\"');
            list.Add("PostalCode = \"" + textBoxPostalCode.Text + '\"');
            list.Add("Country = \"" + textBoxCountry.Text + '\"');
            list.Add("Phone = \"" + textBoxPhone.Text + '\"');
            list.Add("Email = \"" + textBoxEmail.Text + '\"');
            list.Add("Website = \"" + textBoxWebsite.Text + '\"');
            string[] lines = list.ToArray();
            System.IO.File.WriteAllLines(@"C:\\Users\\iferg\\ImgArchive\\.imga\\templates\\master_current.tpl", lines);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Save2File();
        }

        private void textBoxTitle_TextChanged(object sender, EventArgs e)
        {
            m_TitleTextChanged = true;
            isUpdated = true;
        }

        private void textBoxSubject_TextChanged(object sender, EventArgs e)
        {
            m_SubjectTextChanged = true;
            isUpdated = true;
        }

        private void textBoxLable_TextChanged(object sender, EventArgs e)
        {
            m_LableTextChanged = true;
            isUpdated = true;

        }

        private void textBoxDescription_TextChanged(object sender, EventArgs e)
        {
            m_DescriptionTextChanged = true;
            isUpdated = true;

        }

        private void numericUpDownRatingPercent_ValueChanged(object sender, EventArgs e)
        {
            m_RatingPercentTextChanged = true;
            isUpdated = true;
        }

        private void numericUpDownRating_ValueChanged(object sender, EventArgs e)
        {
            m_RatingTextChanged = true;
            isUpdated = true;
        }

        private void textBoxAuther__TextChanged(object sender, EventArgs e)
        {
            m_AutherTextChanged = true;
            isUpdated = true;
        }

        private void textBoxComment_TextChanged(object sender, EventArgs e)
        {
            m_CommentTextChanged = true;
            isUpdated = true;
        }

        private void textBoxCopyright_TextChanged(object sender, EventArgs e)
        {
            m_CopyrightTextChanged = true;
            isUpdated = true;
        }


        private void textBoxMake_TextChanged(object sender, EventArgs e)
        {
            m_MakerTextChanged = true;
            isUpdated = true;
        }

        private void textBoxModel_TextChanged(object sender, EventArgs e)
        {
            m_ModelTextChanged = true;
            isUpdated = true;
        }

        private void textBoxLatitude_TextChanged(object sender, EventArgs e)
        {
            m_LatitudeTextChanged = true;
            isUpdated = true;
        }

        private void textBoxLongitude_TextChanged(object sender, EventArgs e)
        {
            m_LongitudeTextChanged = true;
            isUpdated = true;
        }

        private void textBoxScene_TextChanged(object sender, EventArgs e)
        {
            m_SceneTextChanged = true;
            isUpdated = true;
        }

        private void textBoxLocation_TextChanged(object sender, EventArgs e)
        {
            m_LocationTextChanged = true;
            isUpdated = true;
        }


        private void textBoxSourceUrl_TextChanged(object sender, EventArgs e)
        {
            m_SourceUrlChanged = true;
            isUpdated = true;
        }

        private void textBoxUsageRights_TextChanged(object sender, EventArgs e)
        {
            m_UsageRightsChanged = true;
            isUpdated = true;
        }

        private void textBoxCopyrightUrl_TextChanged(object sender, EventArgs e)
        {
            m_CopyrightUrlChanged = true;
            isUpdated = true;
        }

        private void textBoxHeadline_TextChanged(object sender, EventArgs e)
        {
            m_HeadlineChanged = true;
            isUpdated = true;
        }

        private void textBoxCategory_TextChanged(object sender, EventArgs e)
        {
            m_CategoryChanged = true;
            isUpdated = true;
        }

        private void textBoxSource_TextChanged(object sender, EventArgs e)
        {
            m_SourceChanged = true;
            isUpdated = true;
        }

        private void textBoxInstructions_TextChanged(object sender, EventArgs e)
        {
            m_InstructionsChanged = true;
            isUpdated = true;
        }

        private void textBoxCreator_TextChanged(object sender, EventArgs e)
        {
            m_CreatorChanged = true;
            isUpdated = true;
        }

        private void textBoxJobTitle_TextChanged(object sender, EventArgs e)
        {
            m_JobTitleChanged = true;
            isUpdated = true;
        }
        private void textBoxAddress_TextChanged(object sender, EventArgs e)
        {
            m_AddressChanged = true;
            isUpdated = true;
        }

        private void textBoxCity_TextChanged(object sender, EventArgs e)
        {
            m_CityChanged = true;
            isUpdated = true;
        }

        private void textBoxState_TextChanged(object sender, EventArgs e)
        {
            m_StateChanged = true;
            isUpdated = true;
        }

        private void textBoxPostalCode_TextChanged(object sender, EventArgs e)
        {
            m_PostalCodeChanged = true;
            isUpdated = true;
        }

        private void textBoxCountry_TextChanged(object sender, EventArgs e)
        {
            m_CountryChanged = true;
            isUpdated = true;
        }

        private void textBoxPhone_TextChanged(object sender, EventArgs e)
        {
            m_PhoneChanged = true;
            isUpdated = true;
        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {
            m_EmailChanged = true;
            isUpdated = true;
        }

        private void textBoxWebsite_TextChanged(object sender, EventArgs e)
        {
            m_WebsiteChanged = true;
            isUpdated = true;
        }
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string optionString = "{";
            bool first = true;
            if (m_TitleTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Title=\"" + textBoxTitle.Text + "\"";
            }
            if (m_SubjectTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Subject=\"" + textBoxSubject.Text + "\"";
            }
            if (m_LableTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Label=\"" + textBoxLable.Text + "\"";
            }
            if (m_DescriptionTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Description=\"" + textBoxDescription.Text + "\"";
            }
            if (m_RatingPercentTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "RatingPercent=\"" + numericUpDownRatingPercent.Text + "\"";
            }
            if (m_RatingTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Rating=\"" + numericUpDownRating.Text + "\"";
            }
            if (m_AutherTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Author=\"" + textBoxAuthor.Text + "\"";
            }
            if (m_CommentTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Comment=\"" + textBoxComment.Text + "\"";
            }
            if (m_CopyrightTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Copyright=\"" + textBoxCopyright.Text + "\"";
            }

            if (m_MakerTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Maker=\"" + textBoxMake.Text + "\"";
            }
            if (m_ModelTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Model=\"" + textBoxModel.Text + "\"";
            }
            if (m_LatitudeTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Latitude=\"" + textBoxLatitude.Text + "\"";
            }
            if (m_LongitudeTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Longitude=\"" + textBoxLongitude.Text + "\"";
            }
            if (m_LocationTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Location=\"" + textBoxLocation.Text + "\"";
            }
            if (m_SceneTextChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Scene=\"" + textBoxScene.Text + "\"";
            }


            if (m_SourceUrlChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "SourceUrl=\"" + textBoxSourceUrl.Text + "\"";
            }
            if (m_UsageRightsChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "UsageRights=\"" + textBoxUsageRights.Text + "\"";
            }
            if (m_CopyrightUrlChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "CopyrightUrl=\"" + textBoxCopyrightUrl.Text + "\"";
            }
            if (m_HeadlineChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Headline=\"" + textBoxHeadline.Text + "\"";
            }
            if (m_CategoryChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Category=\"" + textBoxCategory.Text + "\"";
            }
            if (m_SourceChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Source=\"" + textBoxSource.Text + "\"";
            }
            if (m_InstructionsChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Instructions=\"" + textBoxInstructions.Text + "\"";
            }
            if (m_CreatorChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Creator=\"" + textBoxCreator.Text + "\"";
            }
            if (m_JobTitleChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "JobTitle=\"" + textBoxJobTitle.Text + "\"";
            }


            if (m_AddressChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Address=\"" + textBoxAddress.Text + "\"";
            }
            if (m_CityChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "City=\"" + textBoxCity.Text + "\"";
            }
            if (m_StateChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "State=\"" + textBoxState.Text + "\"";
            }
            if (m_PostalCodeChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "PostalCode=\"" + textBoxPostalCode.Text + "\"";
            }
            if (m_CountryChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Country=\"" + textBoxCountry.Text + "\"";
            }
            if (m_PhoneChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Phone=\"" + textBoxPhone.Text + "\"";
            }
            if (m_EmailChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Email=\"" + textBoxEmail.Text + "\"";
            }
            if (m_WebsiteChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Website=\"" + textBoxWebsite.Text + "\"";
            }

            if (m_TagChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Tags=\"" + m_hashTagString + "\"";
            }
            if (m_KeywordChanged)
            {
                if (first) { first = false; } else { optionString += ","; }
                optionString += "Keywords=\"" + m_hashTagString + "\"";
            }
            optionString += "}";
            Debug.Print(optionString);
            m_optionString = optionString;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (isUpdated)
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                DialogResult = DialogResult.Cancel;
            }
            Close();
        }

        private void buttonTagChange_Click(object sender, EventArgs e)
        {
            ChangeTagStringForm form = new ChangeTagStringForm(m_hashTagString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                m_hashTagString = form.HashTagString;
                tagListBox.Items.Clear();
                string[] subsTags = m_hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subsTags)
                {
                    string it = sub;
                    if (!it.Equals("#"))
                    {
                        it = '#' + it;
                    }
                    tagListBox.Items.Add(it);
                    m_TagChanged = true;
                }
            }
        }

        private void buttonKeywordsChange_Click(object sender, EventArgs e)
        {
            ChangeKeywordStringForm form = new ChangeKeywordStringForm(m_hashTagString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                m_keywordString = form.KeywordString;
                keywordListBox.Items.Clear();
                string[] subsTags = m_keywordString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subsTags)
                {
                    keywordListBox.Items.Add(sub);
                    m_KeywordChanged = true;
                }
            }
        }

        public string OptionString { get => m_optionString; }

    }

    /*
    Address
    textBoxAddress.Text
    City
    textBoxCity.Text
    State
    textBoxState.Text
    PostalCode
    textBoxPostalCode.Text
    Country
    textBoxCountry.Text
    Phone
    textBoxPhone.Text
    Email
    textBoxEmail.Text
    Website
    textBoxWebsite.Text
    */
}


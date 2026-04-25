
using System.Diagnostics;
using iabase;

namespace iaforms
{
    
    public partial class BulkMetadataForm : Form
    {
        int level = 0; // 0 = all 1 = current 2 = base
        XMLTemplate m_xmlTemplate = null;
        TemplateObject m_templateObject = null;
        string m_exePath;
        string m_workingPath;
        bool isOk = false;
        public BulkMetadataForm(string exePath, string workingPath)
        {
            m_exePath = exePath;
            m_workingPath = workingPath;
            InitializeComponent();
            GetProperties();
            SetProperties();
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

        void SetProperties()
        {
            if (isOk == false)
            {
                return;
            }
            this.textBoxTitle.Text = m_templateObject.Title;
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

        }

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
    }

   
}

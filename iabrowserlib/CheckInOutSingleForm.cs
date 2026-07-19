using iaforms;
using iabase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IWshRuntimeLibrary;
using System.Xml;
using System.Diagnostics;

namespace iabrowserlib
{
    public partial class CheckInOutSingleForm : Form
    {
        public XMLPropertiesReader xmlPropertiesReader = null;
        public ImageProperties imageProperties = null;
        public XmlDocument document = null;
        public String imageFilename;
        CheckedType ckeckStatus;



        public CheckInOutSingleForm(string fn, CheckedType cs)
        {
            InitializeComponent();
            string fName = Path.GetFileName(fn);
            string fpath = Path.GetDirectoryName(fn);
            string filename = fpath + "\\.imga\\metadata\\" + fName + ".xml";
            ckeckStatus = cs;
            imageFilename = fn;

            FileInfo fileInfo = new FileInfo(filename);
            string name = Path.GetFileNameWithoutExtension(filename);

            this.Text = "Image: " + name;
            if (fileInfo.Exists == false)
            {
                MessageBox.Show("File \"" + fileInfo.Name + "\" not found", "ImgAchive Properties");
                return;
            }
            String ext = fileInfo.Extension;
            string filenameOnly = fileInfo.Name;
            if (ext.Equals(".lnk"))
            {
                //FileStream fileStream = fileInfo.Open(FileMode.Open);
                //ileStream.
                WshShell shell = new WshShell();
                String p = fileInfo.ToString();
                IWshShortcut link = (IWshShortcut)shell.CreateShortcut(p);

                FileInfo doesItExist = new FileInfo(link.TargetPath);
                if (doesItExist.Exists == false)
                {
                    MessageBox.Show("File \"" + fileInfo.Name + "\" not found", "ImgAchive Propertes");
                    return;
                }
                xmlPropertiesReader = new XMLPropertiesReader(link.TargetPath);
                xmlPropertiesReader.Process();
                imageProperties = xmlPropertiesReader.ImageProperties;
                document = xmlPropertiesReader.XMLDocument;

            }
            else if (ext.Equals(".xml"))
            {
                XMLPropertiesReader xmlPropertiesReader = new XMLPropertiesReader(fileInfo.FullName);
                xmlPropertiesReader.Process();
                imageProperties = xmlPropertiesReader.ImageProperties;
                document = xmlPropertiesReader.XMLDocument;
            }
            else
            {
                return;
            }
        }

        private void CheckInOutSingleForm_Load(object sender, EventArgs e)
        {
            textBoxImage.Text = imageProperties.filename;
            textBoxFolder.Text = imageProperties.filePath;
            textBoxDateModified.Text = imageProperties.lastModified;
            textBoxType.Text = imageProperties.mediaType;
            textBoxSize.Text = imageProperties.size;
            string version = (Int16.Parse(imageProperties.version) == 0) ? "Inital" : imageProperties.version;
            textBoxVersion.Text = version;
            updateIcon();

            if (ckeckStatus == CheckedType.checkedOut)
            {
                labelStatus.Text = "Checked Out";
                buttonAction.Text = "Check In";
            }
            else if (ckeckStatus == CheckedType.EditedChkOut)
            {
                labelStatus.Text = "Checked Out & Edited";
                buttonAction.Text = "Check In";
            }
            else
            {
                labelStatus.Text = "Checked In";
                buttonAction.Text = "Check Out";
            }



        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void buttonProperties_Click(object sender, EventArgs e)
        {
            //string fullXMLPath = Path.Combine(folder.FullName, focusedItem.Text);
            //(new PropertiesForm(imageFilename)).Show();
        }

        private void textBoxFolder_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonAction_Click(object sender, EventArgs e)
        {
            actionAsync();
        }

        private async Task actionAsync()
        {
            string fileAddress = imageProperties.filePath + "/" + imageProperties.filename;

            LaunchCommandLine launchCommandLine = LaunchCommandLine.Instance;
            launchCommandLine.ExePath = "c:\\Development\\ImgArchive\\x64\\Debug";
            launchCommandLine.FilePath = fileAddress;
            if (ckeckStatus == CheckedType.checkedOut)
            {
                launchCommandLine.Arguments = "checkin --scope=\"" + fileAddress + "\"";
            }
            else if (ckeckStatus == CheckedType.EditedChkOut)
            {
                launchCommandLine.Arguments = "checkin --scope=\"" + fileAddress + "\"";
            }
            else
            {
                launchCommandLine.Arguments = "checkout --scope=\"" + fileAddress + "\"";
            }
            
            await launchCommandLine.LaunchCommand();

            LaunchCommandLine.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            //labelComment.Text = LaunchCommandLine.ProcessReturnString;
            
            switch (exitCode)
            {
                
                case LaunchCommandLine.ExitCode.Success:
                    if (ckeckStatus == CheckedType.EditedChkOut || ckeckStatus == CheckedType.checkedOut)
                    {
                        ckeckStatus = CheckedType.checkedIn;
                        labelStatus.Text = "Checked In Successfully";
                        buttonAction.Text = "Check Out";
                    } else {
                        ckeckStatus = CheckedType.checkedOut;
                        labelStatus.Text = "Checked Out Successfully";
                        buttonAction.Text = "Check In";
                    }
                    updateIcon();
                    break;
                case LaunchCommandLine.ExitCode.Warnings:
                    labelStatus.Text = "Checked In";
                    buttonAction.Text = "Check Out";
                    break;
                case LaunchCommandLine.ExitCode.Errors:
                    labelStatus.Text = "Checked In";
                    buttonAction.Text = "Check Out";
                    break;
                case LaunchCommandLine.ExitCode.Fatal:
                    labelStatus.Text = "Checked In";
                    buttonAction.Text = "Check Out";
                    break;
                default:
                    labelStatus.Text = "Checked In";
                    buttonAction.Text = "Check Out";
                    break;
                
            }
            
        }

        void updateIcon()
        {
            if (ckeckStatus == CheckedType.checkedOut)
            {
                pictureBoxCheckInOut.Image = Properties.Resources.ckkout64Image_bmp;
            }
            else if (ckeckStatus == CheckedType.EditedChkOut)
            {
                pictureBoxCheckInOut.Image = Properties.Resources.chkoutchanged64;
            }
            else
            {
                pictureBoxCheckInOut.Image = Properties.Resources.chkIn64;
            }
        }
    }
}

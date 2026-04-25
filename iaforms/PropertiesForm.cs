using iaforms.Properties;
using IWshRuntimeLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.XPath;
using static iaforms.PropertiesForm;
using static System.Net.WebRequestMethods;
using iabase;

namespace iaforms
{

    public partial class PropertiesForm : Form
    {
        enum CheckedStatus : ushort
        {
            CheckedOut,
            CheckedIn,
            Changed
        }
        CheckedStatus checkedStatus = CheckedStatus.CheckedIn;
        public XMLPropertiesReader xmlPropertiesReader = null;
        public ImageProperties imageProperties = null;
        public XmlDocument document = null;
        public String imageFilename;
        string hashTagString;
        string keywordString;
        string m_exePath;
        string m_workingPath;
        string m_userspacePath;
        private string m_workspacePath;


        string fName;
        string fpath;
        string filename;
        string address = "";
        string m_output;
        string m_prop;
        string m_value;
        bool m_workerCompleted;
        ShellTasks shellTasks = new ShellTasks();
        const string emptystring = "-------------";

        public PropertiesForm(string exe, string working, string fn, string workspacePath, string userspacePath)
        {
            InitializeComponent();
            m_exePath = exe;
            m_workingPath = working;
            m_userspacePath = userspacePath;
            m_workspacePath = workspacePath;

            fName = Path.GetFileName(fn);
            fpath = Path.GetDirectoryName(fn);
            filename = fpath + "\\.imga\\metadata\\" + fName + ".xml";
            address = Path.GetFileName(fpath) + "\\" + fName;

            CheckStatusObject.read(address.Substring(0, 10), workspacePath);
            SetCheckedImageIndex(CheckStatusObject.findIsCheckout(address.Substring(0, 10), fName));
            
            imageFilename = fn;
            ShellTaskProps.setup(m_exePath, m_workingPath);


            backgroundWorkerChangeProps.RunWorkerAsync(50000);

            
            string name = Path.GetFileNameWithoutExtension(filename);

            this.Text = name + " Properties";
            FileInfo fileInfo = new FileInfo(filename);
            Debug.WriteLine(filename);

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

        private void SetCheckedImageIndex(CheckedType checkedType)
        {
            switch (checkedType)
            {
                case CheckedType.checkedIn:
                    pictureBoxCheckStatus.Image = Resources.chkedout; // yellow
                    labelCheckedStatus.Text = "Checked-in";
                    break;
                case CheckedType.checkedOut:
                    pictureBoxCheckStatus.Image = Resources.chkedin; // green
                    labelCheckedStatus.Text = "Checked-out";
                    break;
                case CheckedType.EditedChkOut:
                    pictureBoxCheckStatus.Image = Resources.changed;
                    labelCheckedStatus.Text = "Changed and Checked-out";
                    break;
                case CheckedType.EditedChkIn:
                    pictureBoxCheckStatus.Image = Resources.added;
                    labelCheckedStatus.Text = "Changed and NOT Checked-out";
                    break;
            }
 
        }
        public static Image resizeImage(Image imgToResize, Size size)
        {
            int sourceWidth = imgToResize.Width;
            //Get the image current height  
            int sourceHeight = imgToResize.Height;
            float nPercent = 0;
            float nPercentW = 0;
            float nPercentH = 0;
            //Calulate  width with new desired size  
            nPercentW = ((float)size.Width / (float)sourceWidth);
            //Calculate height with new desired size  
            nPercentH = ((float)size.Height / (float)sourceHeight);
            if (nPercentH < nPercentW)
                nPercent = nPercentH;
            else
                nPercent = nPercentW;
            //New Width  
            int destWidth = (int)(sourceWidth * nPercent);
            //New Height  
            int destHeight = (int)(sourceHeight * nPercent);

            Size newSize = new Size(destWidth, destHeight);

            return (Image)(new Bitmap(imgToResize, newSize));
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            ExifContainer exifContainer = new ExifContainer();
            exifPropertyGrid.SelectedObject = exifContainer;
            //timerRefresh.Start();
            LoadTagList();
            LoadKeywordList();
            // These are the title text in blue for each tab
            labelTitleGeneral.Text = imageProperties.filePath + '\\' + imageProperties.filename;
            labelTitleImage.Text = imageProperties.filePath + '\\' + imageProperties.filename;
            labelTitlePhoto.Text = imageProperties.filePath + '\\' + imageProperties.filename;
            labelTitleTags.Text = imageProperties.filePath + '\\' + imageProperties.filename;
            labelTitleCamera.Text = imageProperties.filePath + '\\' + imageProperties.filename;
            labelTitleIPTC.Text = imageProperties.filePath + '\\' + imageProperties.filename;
            labelNumber.Text = imageProperties.number;
            string version;
            if (imageProperties.version.Length != 0)
            {
                version = (Int16.Parse(imageProperties.version) == 0) ? "Inital" : imageProperties.version;
            } else
            {
                version = "Unknown";
            }
            labelRevision.Text = version;
            // Jounal
            //labelTimesBackedUp.Text = imageProperties.timesBackedUp;
            //labelInPrimaryStpublic String number;

            //labelCheckedStatus.Text = imageProperties.checkedStatus;
            // File
            /*
             public String filename;
            public String originalFile;
            public String filePath;
            public String uUID;
            public String description;
            public String label;
            public String rating;
            public String ratingPercent;
            public String mediaType;
            public String sha;
            public String crc;
            public String size;
            public String dateCreate;
            public String lastModified;
            public String dateAdded; orage.Text = imageProperties.inPrimaryStorage;
             */
            // File
            exifContainer.SequenceId = imageProperties.number;

            labelFile.Text = imageProperties.filename;
            exifContainer.Filename = imageProperties.filename;
            labelOriginalFileName.Text = imageProperties.originalFile;
            exifContainer.OrginalName = imageProperties.originalFile;
            labelSize.Text = imageProperties.size;
            exifContainer.FileSize = imageProperties.size;
            labelCRC.Text = imageProperties.crc;
            exifContainer.Crc = imageProperties.crc;
            labelMD5.Text = imageProperties.sha;
            exifContainer.Sha256 = imageProperties.sha;
            labelAddress.Text = imageProperties.filePath;
            exifContainer.Filepath = imageProperties.filePath;
            labelMediaType.Text = imageProperties.mediaType;
            exifContainer.MediaType = imageProperties.mediaType;
            labelUUID.Text = imageProperties.uUID;
            exifContainer.Uuid = imageProperties.uUID;
            labelDateCreated.Text = imageProperties.dateCreate;
            exifContainer.DateCreate = imageProperties.dateCreate;
            labelDateModified.Text = imageProperties.lastModified;
            exifContainer.DateModified = imageProperties.lastModified;
            labelDateAdded.Text = imageProperties.dateAdded;
            exifContainer.DateAdded = imageProperties.dateAdded;

            // Details
            labelTitle.Text = string.IsNullOrEmpty(imageProperties.title) ? emptystring : imageProperties.title;
            exifContainer.Title = imageProperties.title;
            labelDescription.Text = string.IsNullOrEmpty(imageProperties.description) ? emptystring : imageProperties.description;
            exifContainer.Description = imageProperties.description;
            labelSubject.Text = string.IsNullOrEmpty(imageProperties.subject) ? emptystring : imageProperties.subject;
            exifContainer.Subject = imageProperties.subject;


            labelLabel.Text = string.IsNullOrEmpty(imageProperties.label) ? emptystring : imageProperties.label;
            exifContainer.Label = imageProperties.label;
            labelRating.Text = string.IsNullOrEmpty(imageProperties.rating) ? emptystring : imageProperties.rating;
            exifContainer.Rating = imageProperties.rating;
            labelRatingPercent.Text = string.IsNullOrEmpty(imageProperties.ratingPercent) ? emptystring : imageProperties.ratingPercent;
            exifContainer.RatingPercent = imageProperties.ratingPercent;
            labelComments.Text = string.IsNullOrEmpty(imageProperties.comments) ? emptystring : imageProperties.comments;
            exifContainer.Comment = imageProperties.comments;

            //labelHeight.Text = imageProperties.editor;
            //labelrunit.Text = imageProperties.language;
            //labelAuthor.Text = string.IsNullOrEmpty(imageProperties.author) ? emptystring : imageProperties.author;
            //labelTitle.Text = imageProperties.keywords;
            //labeType.Text = imageProperties.type;
            //labelTitle.Text = imageProperties.tags;


            labelWidth.Text = string.IsNullOrEmpty(imageProperties.width) ? emptystring : imageProperties.width;
            exifContainer.Width = imageProperties.width;
            labelHeight.Text = string.IsNullOrEmpty(imageProperties.height) ? emptystring : imageProperties.height;
            exifContainer.Height = imageProperties.height;
            ViewOrientation vo;
            Enum.TryParse(imageProperties.viewRotation, out vo);
            labelViewRotation.Text = exifContainer.GetOrientationText(vo);
            exifContainer.Orientation = labelViewRotation.Text;

            labelBitsPerSample.Text = string.IsNullOrEmpty(imageProperties.bitsPerSample) ? emptystring : imageProperties.bitsPerSample;
            exifContainer.CompressedBitsPerPixel = imageProperties.bitsPerSample;
            exifContainer.BitsPerSample = imageProperties.bitsPerSample;

            labelXResolution.Text = string.IsNullOrEmpty(imageProperties.xresolution) ? emptystring : imageProperties.xresolution;
            exifContainer.XResolution = imageProperties.width;

            labelYResolution.Text = string.IsNullOrEmpty(imageProperties.yresolution) ? emptystring : imageProperties.yresolution;
            exifContainer.YResolution = imageProperties.height;

            labelResolutionUnit.Text = string.IsNullOrEmpty(imageProperties.resolutionUnit) ? emptystring : imageProperties.resolutionUnit;
            exifContainer.ResolutionUnit = imageProperties.resolutionUnit;

            labelCompression.Text = string.IsNullOrEmpty(imageProperties.compression) ? emptystring : imageProperties.compression;
            exifContainer.Compression = imageProperties.compression;


            labelCameraMaker.Text = string.IsNullOrEmpty(imageProperties.maker) ? emptystring : imageProperties.maker;
            exifContainer.Make = imageProperties.maker;

            labelCameraModel.Text = string.IsNullOrEmpty(imageProperties.model) ? emptystring : imageProperties.model;
            exifContainer.Model = imageProperties.model;

            labelExposureTime.Text = string.IsNullOrEmpty(imageProperties.exposureTime) ? emptystring : imageProperties.exposureTime;
            exifContainer.ExposureTime = imageProperties.exposureTime;

            labelAperture.Text = string.IsNullOrEmpty(imageProperties.aperture) ? emptystring : imageProperties.aperture;
            exifContainer.F_Number = imageProperties.aperture;

            labelISORating.Text = string.IsNullOrEmpty(imageProperties.isoSpeedRating) ? emptystring : imageProperties.isoSpeedRating;
            exifContainer.ISOSpeedRating = imageProperties.isoSpeedRating;

            labelExposureBias.Text = string.IsNullOrEmpty(imageProperties.exposureBias) ? emptystring : imageProperties.exposureBias;
            exifContainer.ExposureBiasValue = imageProperties.exposureBias;

            labelExposureProgram.Text = string.IsNullOrEmpty(imageProperties.exposureProgram) ? emptystring : imageProperties.exposureProgram;
            exifContainer.ExposureProgram = imageProperties.exposureProgram;

            labelSubjectDistance.Text = string.IsNullOrEmpty(imageProperties.subjectDistance) ? emptystring : imageProperties.subjectDistance;
            exifContainer.SubjectDistance = imageProperties.subjectDistance;

            labelFocalLength.Text = string.IsNullOrEmpty(imageProperties.focalLength) ? emptystring : imageProperties.focalLength;
            exifContainer.FocalLength = imageProperties.focalLength;

            labelFocalLenghtIn35mm.Text = string.IsNullOrEmpty(imageProperties.focalLenghtIn35mm) ? emptystring : imageProperties.focalLenghtIn35mm;
            exifContainer.FocalLength35 = imageProperties.focalLenghtIn35mm;

            labelFlash.Text = string.IsNullOrEmpty(imageProperties.flash) ? emptystring : imageProperties.flash;
            exifContainer.Flash = imageProperties.flash;

            labelMeteringMode.Text = string.IsNullOrEmpty(imageProperties.meteringMode) ? emptystring : imageProperties.meteringMode;
            exifContainer.MeteringMode = imageProperties.meteringMode;

            labelDigitalZoom.Text = string.IsNullOrEmpty(imageProperties.digitalZoom) ? emptystring : imageProperties.digitalZoom;
            exifContainer.DigitalZoomRatio = imageProperties.digitalZoom;



            exifContainer.UserComment = imageProperties.comments;
            labelComments.Text = string.IsNullOrEmpty(imageProperties.comments) ? emptystring : imageProperties.comments;
            exifContainer.Author = imageProperties.author;
            labelAuthor.Text = string.IsNullOrEmpty(imageProperties.author) ? emptystring : imageProperties.author;
            exifContainer.CaptureDate = imageProperties.captureDate;
            labelCaptureDate.Text = string.IsNullOrEmpty(imageProperties.captureDate) ? emptystring : imageProperties.captureDate;
            exifContainer.SubsetTimeOriginal = imageProperties.subsetTimeOriginal;
            // missing?
            labelCopyright.Text = string.IsNullOrEmpty(imageProperties.copyright) ? emptystring : imageProperties.captureDate;
            exifContainer.Copyright = imageProperties.copyright;
            
            
            


            labelLightSource.Text = string.IsNullOrEmpty(imageProperties.lightSource) ? emptystring : imageProperties.lightSource;
            exifContainer.LightSource = imageProperties.lightSource;

            labelColorSpace.Text = string.IsNullOrEmpty(imageProperties.colorSpace) ? emptystring : imageProperties.colorSpace;
            exifContainer.ColorSpace = imageProperties.colorSpace;

            labelWhiteBalance.Text = string.IsNullOrEmpty(imageProperties.whiteBalance) ? emptystring : imageProperties.whiteBalance;
            exifContainer.WhiteBalance = imageProperties.whiteBalance;

            labelSceneCaptureType.Text = string.IsNullOrEmpty(imageProperties.sceneCaptureType) ? emptystring : imageProperties.sceneCaptureType;
            exifContainer.SceneCaptureType = imageProperties.sceneCaptureType;

            labelContrast.Text = string.IsNullOrEmpty(imageProperties.contrast) ? emptystring : imageProperties.contrast;
            exifContainer.Contrast = imageProperties.contrast;

            labelSaturation.Text = string.IsNullOrEmpty(imageProperties.saturation) ? emptystring : imageProperties.saturation;
            exifContainer.Saturation = imageProperties.saturation;

            labelSharpness.Text = string.IsNullOrEmpty(imageProperties.sharpness) ? emptystring : imageProperties.sharpness;
            exifContainer.Sharpness = imageProperties.sharpness;
            // Ordinarily it is given in the range of - 99.99 to 99.99.Note
            labelBrightnessValue.Text = string.IsNullOrEmpty(imageProperties.brightnessValue) ? emptystring : imageProperties.brightnessValue;
            exifContainer.BrightnessValue = imageProperties.brightnessValue;

            labelSubjectDistanceRange.Text = string.IsNullOrEmpty(imageProperties.subjectDistanceRange) ? emptystring : imageProperties.subjectDistanceRange;
            exifContainer.SubjectDistanceRange = imageProperties.subjectDistanceRange;

            labelMaxAperture.Text = string.IsNullOrEmpty(imageProperties.maxAperture) ? emptystring : imageProperties.maxAperture;
            exifContainer.MaxApertureValue = imageProperties.maxAperture;

            labelCompressedBitsPerPixel.Text = string.IsNullOrEmpty(imageProperties.compressedBitsPerPixel) ? emptystring : imageProperties.compressedBitsPerPixel;
            exifContainer.CompressedBitsPerPixel = imageProperties.compressedBitsPerPixel;

            labelFlashEnergy.Text = string.IsNullOrEmpty(imageProperties.flashEnergy) ? emptystring : imageProperties.flashEnergy;
            exifContainer.FlashEnergy = imageProperties.flashEnergy;

            labelExifVersion.Text = string.IsNullOrEmpty(imageProperties.exifVersion) ? emptystring : imageProperties.exifVersion;
            exifContainer.ExifVersion = imageProperties.exifVersion;

            labelSoftware.Text = string.IsNullOrEmpty(imageProperties.software) ? emptystring : imageProperties.software;
            exifContainer.Software = imageProperties.software;

            labelPhotometricInterpretation.Text = string.IsNullOrEmpty(imageProperties.photometricInterpretation) ? emptystring : imageProperties.photometricInterpretation;
            exifContainer.PhotometricInterpretation = imageProperties.photometricInterpretation;

            labelGpsTimeStamp.Text = string.IsNullOrEmpty(imageProperties.gpsTimeStamp) ? emptystring : imageProperties.gpsTimeStamp;

            exifContainer.Latitude = imageProperties.latitude;
            exifContainer.Longitude = imageProperties.longitude;
            exifContainer.Location = imageProperties.location;
            exifContainer.Scene = imageProperties.scene;

            /*
              <SourceUrl/>
        <UsageRights/>
        <CopyrightUrl/>
        <Headline/>
        <Category/>
        <Source/>
        <Instructions/>
        <Creator/>
        <JobTitle/>
        <Address/>
        <City/>
        <State/>
        <PostalCode/>
        <Country/>
        <Phone/>
        <Email/>
        <Website/>
        </IPTC>
             */
            
           

           
            //labelExposureProgram.Text = imageProperties.metering;
            //labelShutter.Text = imageProperties.shutter;
            //labelExposureTime.Text = imageProperties.aperture;
            //labelAperture.Text = imageProperties.modeExp;
            //labelISORating.Text = imageProperties.focalLength;
            //labelExposureBias.Text = imageProperties.flashMode;

            // Location
            labelLatitude.Text = string.IsNullOrEmpty(imageProperties.latitude) ? emptystring : imageProperties.latitude;
            labelLongitude.Text = string.IsNullOrEmpty(imageProperties.longitude) ? emptystring : imageProperties.longitude;
            labelLocation.Text = string.IsNullOrEmpty(imageProperties.location) ? emptystring : imageProperties.location;
            labelScene.Text = string.IsNullOrEmpty(imageProperties.scene) ? emptystring : imageProperties.scene;
            exifContainer.Latitude = imageProperties.latitude;
            exifContainer.Longitude = imageProperties.longitude;
            exifContainer.Location = imageProperties.location;
            exifContainer.Scene = imageProperties.scene;
            // IPTC

            labelSourceUrl.Text = string.IsNullOrEmpty(imageProperties.sourceUrl) ? emptystring : imageProperties.sourceUrl;
            labelUsageRights.Text = string.IsNullOrEmpty(imageProperties.usageRights) ? emptystring : imageProperties.usageRights;
            labelCopyrightUrl.Text = string.IsNullOrEmpty(imageProperties.copyrightUrl) ? emptystring : imageProperties.copyrightUrl;
            labelHeadline.Text = string.IsNullOrEmpty(imageProperties.headline) ? emptystring : imageProperties.headline;
            labelCategory.Text = string.IsNullOrEmpty(imageProperties.category) ? emptystring : imageProperties.category;
            labelSource.Text = string.IsNullOrEmpty(imageProperties.source) ? emptystring : imageProperties.source;
            labelInstructions.Text = string.IsNullOrEmpty(imageProperties.instructions) ? emptystring : imageProperties.instructions;
            labelCreator.Text = string.IsNullOrEmpty(imageProperties.creator) ? emptystring : imageProperties.creator;
            labelJobTitle.Text = string.IsNullOrEmpty(imageProperties.jobTitle) ? emptystring : imageProperties.jobTitle;
            labelLocationAddress.Text = string.IsNullOrEmpty(imageProperties.address) ? emptystring : imageProperties.address;
            labelCity.Text = string.IsNullOrEmpty(imageProperties.city) ? emptystring : imageProperties.city;
            labelState.Text = string.IsNullOrEmpty(imageProperties.state) ? emptystring : imageProperties.state;
            labelPostCode.Text = string.IsNullOrEmpty(imageProperties.postalCode) ? emptystring : imageProperties.postalCode;
            labelCountry.Text = string.IsNullOrEmpty(imageProperties.country) ? emptystring : imageProperties.country;
            labelPhone.Text = string.IsNullOrEmpty(imageProperties.phone) ? emptystring : imageProperties.phone;
            labelEmail.Text = string.IsNullOrEmpty(imageProperties.email) ? emptystring : imageProperties.email;
            labelWebsite.Text = string.IsNullOrEmpty(imageProperties.website) ? emptystring : imageProperties.website;

            exifContainer.SourceUrl = imageProperties.sourceUrl;
            exifContainer.UsageRights = imageProperties.usageRights;
            exifContainer.CopyrightUrl = imageProperties.copyrightUrl;
            exifContainer.Headline = imageProperties.headline;
            exifContainer.Category = imageProperties.category;
            exifContainer.Source = imageProperties.source;
            exifContainer.Instructions = imageProperties.instructions;
            exifContainer.Creator = imageProperties.creator;
            exifContainer.JobTitle = imageProperties.jobTitle;
            exifContainer.Address = imageProperties.address;
            exifContainer.City = imageProperties.city;
            exifContainer.State = imageProperties.state;
            exifContainer.PostalCode = imageProperties.postalCode;
            exifContainer.Country = imageProperties.country;
            exifContainer.Phone = imageProperties.phone;
            exifContainer.Email = imageProperties.email;
            exifContainer.Website = imageProperties.website;


            exifContainer.Make = "-----";

            try
            {

                //Image img = Image.FromFile(@"E:\workspace\2017\2017-07-15\_8005649_00001L.JPG");
                Image img = Image.FromFile(imageFilename);
                Bitmap imgbitmap = new Bitmap(img);
                Image resizedImage = resizeImage(imgbitmap, new Size(previewPage.Width, previewPage.Height));
                previewPage.BackgroundImageLayout = ImageLayout.Center;
                previewPage.BackgroundImage = resizedImage;
            }
            catch
            {
                tabControlMain.TabPages.Remove(previewPage);
            }


        }

        private void buttonTagChange_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeTagForm form = new ChangeTagForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                //document = newDocument;
                tagListBox.Items.Clear();
                //LoadTagList();
                hashTagString = form.HashTagString;
                //UpdateTagList();
                char[] separators = new char[] { ' ', '.' };
                string[] subs = hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                foreach (var sub in subs)
                {
                    tagListBox.Items.Add(sub);
                }
                ShellTaskProps shellTaskTags = new ShellTaskProps("Tags", hashTagString, address);
                shellTasks.addTask(shellTaskTags);
            }
            else
            {
                return;
            }
        }

        private void buttonKeywordsChange_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeKeywordForm form = new ChangeKeywordForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                //document = newDocument;
                keywordListBox.Items.Clear();
                keywordString = form.getKeywordString();
                UpdateKeywordList();

            }
            else
            {
                return;
            }
        }



        private void LoadTagList()
        {
            XmlNodeList nodeList = document.GetElementsByTagName("Tags");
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
                        char[] separators = new char[] { ' ', '.' };
                        hashTagString = childNode.InnerText;
                        string[] subs = hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var sub in subs)
                        {
                            tagListBox.Items.Add(sub);
                        }
                    }
                }

            }
        }

        private void UpdateTagList()
        {
            XmlNodeList nodeList = document.GetElementsByTagName("Tags");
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
                        childNode.InnerText = hashTagString;
                        char[] separators = new char[] { ' ', '.' };
                        string[] subs = hashTagString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var sub in subs)
                        {
                            tagListBox.Items.Add(sub);
                        }
                    }
                }

            }
            
        }

        private void LoadKeywordList()
        {
            XmlNodeList nodeList = document.GetElementsByTagName("Keywords");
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
                        keywordListBox.Items.Add(childNode.InnerText);
                    }
                }

            }
        }

        private void UpdateKeywordList()
        {
            XmlNodeList nodeList = document.GetElementsByTagName("Keywords");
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
                        childNode.InnerText = keywordString;
                        char[] separators = new char[] { ' ', '.' };
                        string[] subs = keywordString.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var sub in subs)
                        {
                            keywordListBox.Items.Add(sub);
                        }
                    }
                }

            }
        }

        private void buttonChangeDetails_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeDetailsForm form = new ChangeDetailsForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                document = newDocument;
               

                //LoadKeywordList();
            }
            else
            {
                return;
            }
        }

        private void buttonChangeTitle_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeTitleForm form = new ChangeTitleForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                labelTitle.Text = form.Title;
                labelSubject.Text = form.Subject;
                ShellTaskProps shellTaskTitle = new ShellTaskProps("Title", labelTitle.Text, address);
                shellTasks.addTask(shellTaskTitle);
                ShellTaskProps shellTaskSubject = new ShellTaskProps("Subject", labelSubject.Text, address);
                shellTasks.addTask(shellTaskSubject);
                document = newDocument;

            }
            else
            {
                return;
            }
        }

        private void ChangeButton_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            CameraChangeForm form = new CameraChangeForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                document = newDocument;
            }
            else
            {
                return;
            }
        }

        public static void GetAddress(string path, out string address)
        {
            string firstPart;
            string addressPart;
            addressPart = path.Substring(0, path.LastIndexOf('\\'));
            firstPart = addressPart.Substring(0, addressPart.LastIndexOf('\\'));

            address = path.Substring(addressPart.Length + 1, 10);
        }

        private void buttonLog_Click(object sender, EventArgs e)
        {
            /*
            file = item.SubItems[0].Text;
            string path = item.SubItems[4].Text;
            //string fullPath = path + "\\.imga\\metadata\\" + file + ".xml";
            fullPath = path + "\\" + file;
            */
            RegSetting regSetting = new RegSetting();
            regSetting.ReadRegister();
            string fName = Path.GetFileName(imageFilename);
            string fpath = Path.GetDirectoryName(imageFilename);
            string address;
            String workPath = regSetting.TempPath;
            String exePath = regSetting.IaexePath;
            GetAddress(fpath, out address);
            (new LogForm(address, fName, m_exePath, m_workingPath, m_userspacePath)).Show();
            // public LogForm(String p, string f, string e, string w, string u)
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            exifPropertyGrid.Refresh();
        }

        public class ShellTaskProps : ShellTask
        {
            string m_prop;
            string m_value;
            string m_address;
            static string m_exePath;
            static string m_workingPath;
            string m_output;
            static public void setup(string exePath, string workingPath)
            {
                m_exePath = exePath;
                m_workingPath = workingPath;
            }
            public ShellTaskProps(string prop, string value, string address)
            {
                m_prop = prop;
                m_value = value;
                m_address = address;
            }
            public override bool task()
            {
                int res = GetRes();
                return res == 0;
            }

            private int GetRes()
            {


                LaunchCommandLine launchCommandLine = LaunchCommandLine.Instance;
                launchCommandLine.ExePath = m_exePath;
                launchCommandLine.Path = m_workingPath;

                LaunchCommandLine.StatusChanged += OnStatusChanged;
                //ProgressChanged += OnProgressChanged;


                TimeSpan elapsed;
                //await Task.Delay(2000);

                string name;
                //GetAddress(file, out address);
                //GetFile(file, out name);
                //m_currentFile = name;

                // log --scope=2017-07-15/_8005619_00000N_000001.JPG --format-type=xml

                // = m_path + '/' + m_file;
                //launchCommandLine.FilePath = fileAddress;
                launchCommandLine.Arguments = "prop --scope=\"" + m_address + "\" --set " + m_prop + "=\"" + m_value + "\""; // --format-type=xml";



                Debug.WriteLine("Arguments:" + launchCommandLine.Arguments);
                launchCommandLine.LaunchBackgroudCommand();

                LaunchCommandLine.ExitCode exitCode = launchCommandLine.ProcessExitCode;
                m_output = launchCommandLine.Output;
                Debug.WriteLine("Output:" + m_output);


                /*
                selectedItems.BeginUpdate();
                switch (exitCode)
                {
                    case LaunchCommandLine.ExitCode.Success:
                        selectedItems.Items[idx].ImageIndex = 1;
                        break;
                    case LaunchCommandLine.ExitCode.Warnings:
                        selectedItems.Items[idx].ImageIndex = 2;
                        break;
                    case LaunchCommandLine.ExitCode.Errors:
                        selectedItems.Items[idx].ImageIndex = 3;
                        break;
                    case LaunchCommandLine.ExitCode.Fatal:
                        selectedItems.Items[idx].ImageIndex = 4;
                        break;
                    default:
                        selectedItems.Items[idx].ImageIndex = 4;
                        break;
                }
                selectedItems.EndUpdate();
                */



                //ProgressChanged();


                return 42;
            }

            private void OnStatusChanged(LaunchCommandLine.Status param)
            {
                //throw new NotImplementedException();
                //timerImportRun.Stop();
                //ListViewItem item = listViewImportFiles.Items[0];
                //item.ImageIndex = 0;
                //CloudBackupOutputHandler.m_running = false;
                Debug.WriteLine("Status:" + param);

            }
        }

        /*
        public int ProgressTask(string prop, string value)
        {
            m_prop = prop;
            m_value = value;

            LaunchCommandLine launchCommandLine = LaunchCommandLine.Instance;
            launchCommandLine.ExePath = m_exePath;
            launchCommandLine.Path = m_workingPath;

            LaunchCommandLine.StatusChanged += OnStatusChanged;
            //ProgressChanged += OnProgressChanged;


            TimeSpan elapsed;
            //await Task.Delay(2000);

            string name;
            //GetAddress(file, out address);
            //GetFile(file, out name);
            //m_currentFile = name;

            // log --scope=2017-07-15/_8005619_00000N_000001.JPG --format-type=xml

            // = m_path + '/' + m_file;
            //launchCommandLine.FilePath = fileAddress;
            launchCommandLine.Arguments = "prop --scope=\"" + address + "\" --set " + m_prop + "=\"" + m_value + "\""; // --format-type=xml";
            Debug.WriteLine("Arguments:" + launchCommandLine.Arguments);
            launchCommandLine.LaunchBackgroudCommand();

            LaunchCommandLine.ExitCode exitCode = launchCommandLine.ProcessExitCode;
            m_output = launchCommandLine.Output;
            Debug.WriteLine("Output:" + m_output);


            


            //ProgressChanged();


            return 42;
        }
        */

        private void OnStatusChanged(LaunchCommandLine.Status param)
        {
            //throw new NotImplementedException();
            //timerImportRun.Stop();
            //ListViewItem item = listViewImportFiles.Items[0];
            //item.ImageIndex = 0;
            //CloudBackupOutputHandler.m_running = false;
            Debug.WriteLine("Status:" + param);
            backgroundWorkerChangeProps.CancelAsync();
            m_workerCompleted = true;
        }

        void OnProgressChanged()
        {
            //ActionLabel.Text = progressBar.Value + "% complete";
            //timeRemainingLabel.Text = m_timeRemaining;
            //this.nameLabel.Text = m_currentFile;

        }

        private void backgroundWorkerChangeProps_DoWork(object sender, DoWorkEventArgs e)
        {
            m_workerCompleted = false;
            shellTasks.run();
            //ProgressData();
        }

        private void backgroundWorkerChangeProps_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            m_workerCompleted = true;
        }




        private void buttonChangeIPTC_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeIPTCForm form = new ChangeIPTCForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                document = newDocument;
                if (form.isSourceUrlChanged == true)
                {
                    labelSourceUrl.Text = form.SourceUrl;
                    ShellTaskProps shellTaskSourceUrl = new ShellTaskProps("SourceUrl", labelSourceUrl.Text, address);
                    shellTasks.addTask(shellTaskSourceUrl);
                }
                if (form.isUsageRightsChanged == true)
                {
                    labelUsageRights.Text = form.UsageRights;
                    ShellTaskProps shellTaskUsageRights = new ShellTaskProps("UsageRights", labelUsageRights.Text, address);
                    shellTasks.addTask(shellTaskUsageRights);
                }
                if (form.isCopyrightUrlChanged == true)
                {
                    labelCopyrightUrl.Text = form.CopyrightUrl;
                    ShellTaskProps shellTaskCopyrightUrl = new ShellTaskProps("CopyrightUrl", labelCopyrightUrl.Text, address);
                    shellTasks.addTask(shellTaskCopyrightUrl);
                }
                if (form.isHeadlineChanged == true)
                {
                    labelHeadline.Text = form.Headline;
                    ShellTaskProps shellTaskHeadline = new ShellTaskProps("Headline", labelHeadline.Text, address);
                    shellTasks.addTask(shellTaskHeadline);
                }
                if (form.isCategoryChanged == true)
                {
                    labelCategory.Text = form.Category;
                    ShellTaskProps shellTaskCategory = new ShellTaskProps("Category", labelCategory.Text, address);
                    shellTasks.addTask(shellTaskCategory);
                }
                if (form.isSourceChanged == true)
                {
                    labelSource.Text = form.Source;
                    ShellTaskProps shellTaskSource = new ShellTaskProps("Source", labelSource.Text, address);
                    shellTasks.addTask(shellTaskSource);
                }
                if (form.isInstructionsChanged == true)
                {
                    labelInstructions.Text = form.Instructions;
                    ShellTaskProps shellTaskInstructions = new ShellTaskProps("Instructions", labelInstructions.Text, address);
                    shellTasks.addTask(shellTaskInstructions);
                }
                if (form.isCreatorChanged == true)
                {
                    labelCreator.Text = form.Creator;
                    ShellTaskProps shellTaskCreator = new ShellTaskProps("Creator", labelCreator.Text, address);
                    shellTasks.addTask(shellTaskCreator);
                }
                if (form.isJobTitleChanged == true)
                {
                    labelJobTitle.Text = form.JobTitle;
                    ShellTaskProps shellTaskJobTitle = new ShellTaskProps("JobTitle", labelJobTitle.Text, address);
                    shellTasks.addTask(shellTaskJobTitle);
                }
            }
            else
            {
                return;
            }
        }



        private void buttonChangeOwnership_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeOwnershipForm form = new ChangeOwnershipForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {


                document = newDocument;
                if (form.isAddressChanged == true)
                {
                    labelLocationAddress.Text = form.LocationAddress;
                    ShellTaskProps shellTaskAddress = new ShellTaskProps("Address", labelLocationAddress.Text, address);
                    shellTasks.addTask(shellTaskAddress);
                }
                if (form.isCityChanged == true)
                {
                    labelCity.Text = form.City;
                    ShellTaskProps shellTaskCity = new ShellTaskProps("City", labelCity.Text, address);
                    shellTasks.addTask(shellTaskCity);
                }
                if (form.isStateChanged == true)
                {
                    labelState.Text = form.State;
                    ShellTaskProps shellTaskState = new ShellTaskProps("State", labelState.Text, address);
                    shellTasks.addTask(shellTaskState);
                }
                if (form.isPostalCodeChanged == true)
                {
                    labelPostCode.Text = form.PostalCode;
                    ShellTaskProps shellTaskPostalCode = new ShellTaskProps("PostalCode", labelPostCode.Text, address);
                    shellTasks.addTask(shellTaskPostalCode);
                }
                if (form.isCountryChanged == true)
                {
                    labelCountry.Text = form.Country;
                    ShellTaskProps shellTaskCountry = new ShellTaskProps("Country", labelCountry.Text, address);
                    shellTasks.addTask(shellTaskCountry);
                }
                if (form.isPhoneChanged == true)
                {
                    labelPhone.Text = form.Phone;
                    ShellTaskProps shellTaskPhone = new ShellTaskProps("Phone", labelPhone.Text, address);
                    shellTasks.addTask(shellTaskPhone);
                }
                if (form.isEmailChanged == true)
                {
                    labelEmail.Text = form.Email;
                    ShellTaskProps shellTaskEmail = new ShellTaskProps("Email", labelEmail.Text, address);
                    shellTasks.addTask(shellTaskEmail);
                }
                if (form.isWebsiteChanged == true)
                {
                    labelWebsite.Text = form.Website;
                    ShellTaskProps shellTaskWebsite = new ShellTaskProps("Website", labelWebsite.Text, address);
                    shellTasks.addTask(shellTaskWebsite);
                }










                /*
                ShellTaskProps shellTaskTitle = new ShellTaskProps("Title", labelTitle.Text, address);
                shellTasks.addTask(shellTaskTitle);
                ShellTaskProps shellTaskSubject = new ShellTaskProps("Subject", labelSubject.Text, address);
                shellTasks.addTask(shellTaskSubject);
                */
                document = newDocument;

            }
            else
            {
                return;
            }
        }

        private void buttonDetails_Click(object sender, EventArgs e)
        {
            XmlDocument newDocument = (XmlDocument)document.Clone();
            ChangeDetailsForm form = new ChangeDetailsForm(newDocument);
            form.ShowDialog();
            if (form.DialogResult == DialogResult.OK)
            {
                document = newDocument;
                

            }
        }

        private void buttonImage_Click(object sender, EventArgs e)
        {

        }

        private void buttonLocation_Click(object sender, EventArgs e)
        {

        }

        private void SetCheckedStatus()
        {
            checkedStatus = CheckedStatus.CheckedOut;
            switch (checkedStatus)
            {
                case CheckedStatus.CheckedOut:
                    pictureBoxCheckStatus.Image = Resources.red64;
                    break;
                case CheckedStatus.CheckedIn:
                    pictureBoxCheckStatus.Image = Resources.yellow;
                    break;
                default:
                    pictureBoxCheckStatus.Image = Resources.green64;
                    break;
            }
        }
    }
}
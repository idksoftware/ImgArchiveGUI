using iabase;
using iaforms;
using IWshRuntimeLibrary;
using Microsoft.VisualBasic.ApplicationServices;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
//using iachkin;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Policy;
using System.Security.Principal;
using System.Windows.Forms;
using System.Xml.Linq;
using static iabrowserlib.CheckInOutSingleForm;
using static iabrowserlib.IconUtils;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using ListView = System.Windows.Forms.ListView;

namespace iabrowserlib
{

    public partial class MainBrowserForm : Form
    {
        static SplashScreenForm splashScreenForm = null;
        XMLArchive m_xmlArchive = null;
        private AlbumInfo m_currentAlbumInfo = null;
        private GalleryInfo m_currentGalleryInfo = null;
        private FindInfo m_currentFindInfo = null;

        bool m_picturesEnabled;
        bool m_workspaceEnabled;
        string m_picturesPath;
        string m_albumsPath;
        string m_galleriesPath;
        string m_workspacePath;
        string m_findPath;
        private string m_userspacePath;
        String installPath;
        String workPath;
        String exePath;

        string rawimage;


        public MainBrowserForm(string w, string e, string i)
        {
            // Splash screen
            Thread t = new Thread(new ThreadStart(StartForm));
            t.Start();
            Thread.Sleep(5000);
            InitializeComponent();

            workPath = w;
            exePath = e;
            installPath = i;

            statusStripBottom.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            toolStripStatusCurrentAlbum.Alignment = ToolStripItemAlignment.Right;
            toolStripStatusCurrentGallery.Alignment = ToolStripItemAlignment.Right;

        }

        public void StartForm()
        {
            //splashScreenForm = new SplashScreenForm();
            //System.Windows.Forms.Application.Run(splashScreenForm);
        }



        private void MainBrowserForm_Load(object sender, EventArgs e)
        {

            GetUserPaths();

            /*
             * Tree View
             */
            DirectoryInfo di = new DirectoryInfo(m_picturesPath);
            toolStripStatusCurrentPath.Text = "Current: Pictures";
            toolStripStatusCurrentAlbum.Text = "Album: none";
            toolStripStatusCurrentGallery.Text = "Gallery: none";
            DirectoryInfo[] rootInfo = di.GetDirectories();
            int size = rootInfo.Length;
            TreeNode[] yearArray = new TreeNode[size];
            int count = 0;
            foreach (DirectoryInfo years in rootInfo)
            {

                Trace.WriteLine(years.Name);
                DirectoryInfo year = new DirectoryInfo(years.FullName);
                //if (year.Name.Equals(".imga"))
                //{
                //   continue;
                //}
                DirectoryInfo[] days = year.GetDirectories();
                size = days.Length;
                TreeNode[] dayArray = new TreeNode[size];
                int dayCount = 0;
                foreach (DirectoryInfo day in days)
                {

                    int fileCount = Directory.GetFiles(day.FullName).Length;
                    string lable = string.Format("{0} ({1})", day.Name, fileCount);
                    dayArray[dayCount] = new TreeNode(lable);
                    dayArray[dayCount].Tag = day;
                    DirectoryInfo test = (DirectoryInfo)dayArray[dayCount].Tag;
                    Trace.WriteLine(test.Name);
                    dayCount++;
                }

                yearArray[count] = new TreeNode(years.Name, 0, 0, dayArray);
                count++;
            }

            treeViewPictures.ImageList = this.StateImageList;

            TreeNode mainNode = new TreeNode("Pictures", 0, 0, yearArray);
            treeViewPictures.Nodes.Add(mainNode);

            this.toolStripStatusCurrentPath.Text = "Current: \\2019\\2019-10-19";


            // Album
            m_albumsPath = m_userspacePath + "\\album\\.imga\\library";
            AlbumManager.Initialize(m_albumsPath, m_picturesPath);
            AlbumManager albumManager = AlbumManager.Instance;
            AlbumManager.LoadAlbums();
            Dictionary<string, AlbumInfo> albumList = albumManager.AlbumList;
            foreach (var key in albumList)
            {
                ListViewItem lvi = new ListViewItem(key.Value.Title);
                lvi.SubItems.Add(key.Value.Size.ToString());
                lvi.SubItems.Add(key.Value.LastUpdated);
                listViewAlbum.Items.Add(lvi);
            }
            // Gallery
            m_galleriesPath = m_userspacePath + "\\galleries\\.imga\\library";
            GalleryManager.Initialize(m_galleriesPath, m_picturesPath);
            GalleryManager galleryManager = GalleryManager.Instance;
            GalleryManager.LoadGalleries();
            Dictionary<string, GalleryInfo> galleryList = galleryManager.GalleryList;
            foreach (var key in galleryList)
            {
                ListViewItem lvi = new ListViewItem(key.Value.Title);
                lvi.SubItems.Add(key.Value.Size.ToString());
                lvi.SubItems.Add(key.Value.LastUpdated);
                listViewGalleries.Items.Add(lvi);
            }
            // Find
            m_findPath = m_userspacePath + "\\Find\\.imga\\library";
            FindManager.Initialize(m_findPath, m_picturesPath);
            FindManager findManager = FindManager.Instance;
            FindManager.LoadFinds();
            Dictionary<string, FindInfo> findList = findManager.FindList;
            foreach (var key in findList)
            {
                ListViewItem lvi = new ListViewItem(key.Value.Title);
                lvi.SubItems.Add(key.Value.Size.ToString());
                lvi.SubItems.Add(key.Value.LastUpdated);
                listViewFind.Items.Add(lvi);
            }

            processWorkspaceTree();
        }

        private void treeViewPictures_AfterSelect(object sender, TreeViewEventArgs e)
        {

            Trace.WriteLine(treeViewPictures.SelectedNode.Name);
            Trace.WriteLine(treeViewPictures.SelectedNode.Text);
            DirectoryInfo folder = (DirectoryInfo)treeViewPictures.SelectedNode.Tag;

            processPictureImages(folder);
        }

        private void treeViewWorkspace_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Trace.WriteLine(treeViewWorkspace.SelectedNode.Name);
            Trace.WriteLine(treeViewWorkspace.SelectedNode.Text);
            DirectoryInfo folder = (DirectoryInfo)treeViewWorkspace.SelectedNode.Tag;

            processWorkspaceImages(folder);
        }
        private void processPictureImages(DirectoryInfo folder)
        {
            int fileCount = 0;
            if (folder != null)
            {
                Trace.WriteLine(folder.FullName);
                toolStripStatusCurrentPath.Text = "Current: " + folder.FullName;
                fileCount = Directory.GetFiles(folder.FullName).Length;
            }
            else
            {
                toolStripStatusCurrentPath.Text = "Current: " + treeViewPictures.SelectedNode.Text;
            }

            //Trace.WriteLine(treeViewPictures.SelectedNode.Parent.Text.ToString());


            /*
             * List View
             */

            if (folder != null)
            {
                listViewPictures.Items.Clear();
                imageListPicturesLarge.Images.Clear();
                System.Drawing.Image rawImage = System.Drawing.Image.FromFile(installPath + "\\config\\rawimage.jpg");

                DirectoryInfo di = new DirectoryInfo(folder.FullName);
                FileInfo[] images = di.GetFiles();
                int size = images.Length;
                int count = 0;
                //
                // read checkout file
                //
                CheckStatusObject.clear();
                CheckStatusObject.read(di.Name, m_workspacePath);
                /*
                string chkinFilePath = m_workspacePath;
                string year = di.Name.Substring(0, 4);
                chkinFilePath += "\\"; chkinFilePath += year;
                chkinFilePath += "\\"; chkinFilePath += di.Name;
                chkinFilePath += "\\.imga\\chkout.dat";
                ReadChkinFile(chkinFilePath);
                */
                this.SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
                this.SetStyle(ControlStyles.UserPaint, true);

                //listViewPictures.OwnerDraw = true;
                count = 0;
                //listViewPictures.BeginUpdate();
                foreach (FileInfo image in images)
                {

                    toolStripStatusCurrentPath.Text = String.Format("Loading image: {0}, Images: {1}", count + 1, fileCount);
                    if (!isImage(image.Extension))
                    {
                        continue;
                    }

                    ListViewItem lvi = new ListViewItem(image.Name);

                    DateTime dt = image.CreationTime;

                    //string timeStr = dt.Hour.ToString() + ":" + dt.Minute.ToString();
                    lvi.SubItems.Add(dt.ToShortDateString());
                    lvi.SubItems.Add(image.Extension);
                    lvi.SubItems.Add(image.Length.ToString());

                    string key = Path.GetFileNameWithoutExtension(image.Name); //"pic" + (count + 1).ToString();
                    string ext = image.Extension;
                    string metadataPath = image.DirectoryName + "\\.imga\\metadata\\" + image.Name;
                    ImageProperties imageProperties = GetMetadata(metadataPath);
                    string rating = imageProperties.rating;
                    lvi.ToolTipText = ToolTipText(imageProperties);

                    CheckedType checkedType = CheckStatusObject.findIsCheckout(image.Name);


                    ext = ext.ToLower();
                    if (ext == ".jpg" || ext == ".bmp" || ext == ".gif" || ext == ".png" || ext == ".tiff" ||
                        ext == ".tif")
                    {
                        checkIfUpToDate(image.DirectoryName, image.FullName, image.Name);
                        IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
                        string fileName = Path.GetFileNameWithoutExtension(image.FullName);
                        fileName = fileName + ".thumb.jpg";
                        string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\", fileName);
                        FileInfo fileInfo = new FileInfo(thumbPath);
                        System.Drawing.Image img = null;
                        if (fileInfo.Exists)
                        {
                            img = System.Drawing.Image.FromFile(thumbPath);
                        }
                        else
                        {
                            System.Drawing.Image imgTemp = System.Drawing.Image.FromFile(image.FullName);
                            Size imgSize = imgTemp.Size;
                            imgSize.Height = imgSize.Height / 2;
                            imgSize.Width = imgSize.Width / 2;
                            img = IconUtils.ResizeImage(imgTemp, imgSize);
                            Bitmap bitMap = new Bitmap(img);
                            bitMap.Save(thumbPath, ImageFormat.Jpeg);
                        }


                        System.Drawing.Image rimg = IconUtils.PadImage(img, rating, checkedType);
                        //imageListPicturesLarge.Images.Add(key, rimg);

                        imageListPicturesLarge.Images.Add(rimg);
                    }
                    else
                    {


                        checkIfUpToDate(image.DirectoryName, image.FullName, image.Name);
                        IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
                        string fileName = Path.GetFileNameWithoutExtension(image.FullName);
                        fileName = fileName + ".thumb.jpg";
                        string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\", fileName);
                        FileInfo fileInfo = new FileInfo(thumbPath);

                        if (fileInfo.Exists)
                        {

                            System.Drawing.Image img = System.Drawing.Image.FromFile(fileInfo.FullName);
                            System.Drawing.Image rimg = IconUtils.PadImage(img, rating, checkedType);
                            //imageListPicturesLarge.Images.Add(key, rimg);
                            imageListPicturesLarge.Images.Add(rimg);

                        }
                        else
                        {
                            //imageListPicturesLarge.Images.Add(key, rawImage);
                            imageListPicturesLarge.Images.Add(rawImage);

                        }


                    }

                    //lvi.ImageKey = key;
                    lvi.ImageIndex = count;
                    listViewPictures.Items.Add(lvi);

                    count++;


                }
                //listViewPictures.EndUpdate();
                listViewPictures.LargeImageList = imageListPicturesLarge;
                // Test only

            }

            if (folder != null)
            {
                Trace.WriteLine(folder.FullName);
                toolStripStatusCurrentPath.Text = "Current: " + folder.FullName;
            }
            else
            {
                toolStripStatusCurrentPath.Text = "Current: " + treeViewPictures.SelectedNode.Text;
            }


        }

        private void processWorkspaceImages(DirectoryInfo folder)
        {
            int fileCount = 0;
            if (folder != null)
            {
                Trace.WriteLine(folder.FullName);
                toolStripStatusCurrentPath.Text = "Current: " + folder.FullName;
                fileCount = Directory.GetFiles(folder.FullName).Length;
            }
            else
            {
                toolStripStatusCurrentPath.Text = "Current: " + treeViewWorkspace.SelectedNode.Text;
            }

            //Trace.WriteLine(treeViewWorkspace.SelectedNode.Parent.Text.ToString());


            /*
             * List View
             */

            if (folder != null)
            {
                listViewWorkspaceImages.Items.Clear();
                imageListWorkspaceImagesLarge.Images.Clear();
                System.Drawing.Image rawImage = System.Drawing.Image.FromFile(installPath + "\\config\\rawimage.jpg");

                DirectoryInfo di = new DirectoryInfo(folder.FullName);
                FileInfo[] images = di.GetFiles();
                int size = images.Length;
                int count = 0;
                //
                // read checkout file
                //
                CheckStatusObject.clear();
                CheckStatusObject.read(di.Name, m_workspacePath);
                /*
                string chkinFilePath = m_workspacePath;
                string year = di.Name.Substring(0, 4);
                chkinFilePath += "\\"; chkinFilePath += year;
                chkinFilePath += "\\"; chkinFilePath += di.Name;
                chkinFilePath += "\\.imga\\chkout.dat";
                ReadChkinFile(chkinFilePath);
                */
                this.SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
                this.SetStyle(ControlStyles.UserPaint, true);

                //listViewWorkspaceImages.OwnerDraw = true;
                count = 0;
                //listViewWorkspaceImages.BeginUpdate();
                foreach (FileInfo image in images)
                {

                    toolStripStatusCurrentPath.Text = String.Format("Loading image: {0}, Images: {1}", count + 1, fileCount);
                    if (!isImage(image.Extension))
                    {
                        continue;
                    }

                    ListViewItem lvi = new ListViewItem(image.Name);

                    DateTime dt = image.CreationTime;

                    //string timeStr = dt.Hour.ToString() + ":" + dt.Minute.ToString();
                    lvi.SubItems.Add(dt.ToShortDateString());
                    lvi.SubItems.Add(image.Extension);
                    lvi.SubItems.Add(image.Length.ToString());

                    string key = Path.GetFileNameWithoutExtension(image.Name); //"pic" + (count + 1).ToString();
                    string ext = image.Extension;
                    string metadataPath = image.DirectoryName + "\\.imga\\metadata\\" + image.Name;
                    ImageProperties imageProperties = GetMetadata(metadataPath);
                    string rating = imageProperties.rating;
                    lvi.ToolTipText = ToolTipText(imageProperties);

                    CheckedType checkedType = CheckStatusObject.findIsCheckout(image.Name);


                    ext = ext.ToLower();
                    if (ext == ".jpg" || ext == ".bmp" || ext == ".gif" || ext == ".png" || ext == ".tiff" ||
                        ext == ".tif")
                    {
                        checkIfUpToDate(image.DirectoryName, image.FullName, image.Name);
                        IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
                        string fileName = Path.GetFileNameWithoutExtension(image.FullName);
                        fileName = fileName + ".thumb.jpg";
                        string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\", fileName);
                        FileInfo fileInfo = new FileInfo(thumbPath);
                        System.Drawing.Image img = null;
                        if (fileInfo.Exists)
                        {
                            img = System.Drawing.Image.FromFile(thumbPath);
                        }
                        else
                        {
                            System.Drawing.Image imgTemp = System.Drawing.Image.FromFile(image.FullName);
                            Size imgSize = imgTemp.Size;
                            imgSize.Height = imgSize.Height / 2;
                            imgSize.Width = imgSize.Width / 2;
                            img = IconUtils.ResizeImage(imgTemp, imgSize);
                            Bitmap bitMap = new Bitmap(img);
                            bitMap.Save(thumbPath, ImageFormat.Jpeg);
                        }


                        System.Drawing.Image rimg = IconUtils.PadImage(img, rating, checkedType);
                        //imageListWorkspaceImagesLarge.Images.Add(key, rimg);

                        imageListWorkspaceImagesLarge.Images.Add(rimg);
                    }
                    else
                    {


                        checkIfUpToDate(image.DirectoryName, image.FullName, image.Name);
                        IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
                        string fileName = Path.GetFileNameWithoutExtension(image.FullName);
                        fileName = fileName + ".thumb.jpg";
                        string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\", fileName);
                        FileInfo fileInfo = new FileInfo(thumbPath);

                        if (fileInfo.Exists)
                        {

                            System.Drawing.Image img = System.Drawing.Image.FromFile(fileInfo.FullName);
                            System.Drawing.Image rimg = IconUtils.PadImage(img, rating, checkedType);
                            //imageListWorkspaceImagesLarge.Images.Add(key, rimg);
                            imageListWorkspaceImagesLarge.Images.Add(rimg);

                        }
                        else
                        {
                            //imageListWorkspaceImagesLarge.Images.Add(key, rawImage);
                            imageListWorkspaceImagesLarge.Images.Add(rawImage);

                        }


                    }

                    //lvi.ImageKey = key;
                    lvi.ImageIndex = count;
                    listViewWorkspaceImages.Items.Add(lvi);

                    count++;


                }
                //listViewWorkspaceImages.EndUpdate();
                listViewWorkspaceImages.LargeImageList = imageListWorkspaceImagesLarge;
                // Test only

            }

            if (folder != null)
            {
                Trace.WriteLine(folder.FullName);
                toolStripStatusCurrentPath.Text = "Current: " + folder.FullName;
            }
            else
            {
                toolStripStatusCurrentPath.Text = "Current: " + treeViewWorkspace.SelectedNode.Text;
            }


        }
        public bool ThumbnailCallback()
        {
            return false;
        }

        private void largeIconToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listViewPictures.View = View.LargeIcon;
            listViewWorkspaceImages.View = View.LargeIcon;
            listViewAlbumImages.View = View.LargeIcon;
            listViewFindImages.View = View.LargeIcon;
            listViewGalleriesImages.View = View.LargeIcon;


        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listViewPictures.View = View.Details;
            listViewWorkspaceImages.View = View.Details;
            listViewAlbumImages.View = View.Details;
            listViewFindImages.View = View.Details;
            listViewGalleriesImages.View = View.Details;
        }

        private ImageProperties GetMetadata(string metadataPath)
        {
            string path = metadataPath + ".xml";
            XMLPropertiesReader xmlPropertiesReader = new XMLPropertiesReader(path);
            xmlPropertiesReader.Process();

            return xmlPropertiesReader.ImageProperties;
        }

        string ToolTipText(ImageProperties ip)
        {
            string text;
            text = ip.filename + "\n" + ip.dateCreate + "\n" + "F" +
                   ip.aperture + " " + ip.exposureTime + "s " + ip.isoSpeedRating + "iso\n";
            return text;
        }

        bool checkIfUpToDate(string dir, string fullPath, string fileNamr)
        {
            return true;
        }

        private void listViewPictures_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var focusedItem = listViewPictures.FocusedItem;
                if (focusedItem != null && focusedItem.Bounds.Contains(e.Location))
                {
                    contextMenuStripPictures.Show(Cursor.Position);
                }
            }
        }



        private void contextMenuStripPictures_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            ToolStripItem item = e.ClickedItem;
            string name = item.Name;
            DirectoryInfo folder = (DirectoryInfo)treeViewPictures.SelectedNode.Tag;
            var focusedItem = listViewPictures.FocusedItem;
            string itemText = focusedItem.Text;


            if (name == "toolStripMenuItemExplorer")
            {
                if (folder != null)
                {
                    Trace.WriteLine(folder.FullName);
                    try
                    {
                        string args = null;
                        if (listViewPictures.SelectedItems.Count == 0)
                        {
                            args = folder.FullName;
                        }
                        else if (listViewPictures.SelectedItems.Count == 1)
                        {
                            args = folder.FullName + "\\" + focusedItem.Text;
                            Process.Start(@"explorer", args);
                        }
                        else
                        {
                            ListView.SelectedListViewItemCollection selectedList = listViewPictures.SelectedItems;

                            foreach (ListViewItem selItem in selectedList)
                            {

                                args = folder.FullName + "\\" + selItem.Text;
                                Process.Start(@"explorer", args);

                            }
                        }

                    }
                    catch (Win32Exception win32Exception)
                    {
                        //The system cannot find the file specified...
                        Trace.WriteLine(win32Exception.Message);
                    }

                    //explorer /n /e,/root c:\Users\iferg\ImgArchive\Pictures\2004\2004-09-09 /select,DSC_0009.jpg
                }


            }

            if (name == "ToolStripMenuItemProperties")
            {
                if (listViewPictures.SelectedItems.Count > 0)
                {

                    ListView.SelectedListViewItemCollection selectedList = listViewPictures.SelectedItems;

                    foreach (ListViewItem selItem in selectedList)
                    {

                        string fullXMLPath = folder.FullName + "\\" + selItem.Text;
                        PropertiesForm form = new PropertiesForm(exePath, workPath, fullXMLPath, m_workspacePath, m_userspacePath);
                        form.Show();
                    }
                }
                else
                {

                    string fullXMLPath = Path.Combine(folder.FullName, focusedItem.Text);
                    PropertiesForm form = new PropertiesForm(exePath, workPath, fullXMLPath, m_workspacePath, m_userspacePath);
                    form.Show();
                }

            }

            if (name == "toolStripMenuItemPreview")
            {
                if (listViewPictures.SelectedItems.Count > 0)
                {

                    ListView.SelectedListViewItemCollection selectedList = listViewPictures.SelectedItems;

                    foreach (ListViewItem selItem in selectedList)
                    {

                        string fullPath = Path.Combine(folder.FullName, focusedItem.Text);
                        (new ImagePreview(fullPath, "xxxx")).Show();
                    }
                }
                else
                {

                    string fullPath = Path.Combine(folder.FullName, focusedItem.Text);
                    (new ImagePreview(fullPath, "xxxx")).Show();
                }

            }

            if (name == "checkInOutToolStripMenuItem")
            {
                CheckedType checkedType = CheckStatusObject.findIsCheckout(focusedItem.Text);

                string fullXMLPath = Path.Combine(folder.FullName, focusedItem.Text);
                (new CheckInOutSingleForm(fullXMLPath, checkedType)).Show();

            }
        }



        void LoadImage(string file)
        {
            /*
            Image img = System.Drawing.Image.FromFile(file);
            ImageView.Image = img;
            if (img.Height < 600)
                Height = img.Height + 25;
            if (img.Width < 1200)
                Width = img.Width;
            if (img.Height > 600 && img.Width > 1200)
            {
                Width = 1200;
                Height = 600;
                ImageView.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
                ImageView.SizeMode = PictureBoxSizeMode.Normal;
            //Rotate.Visible = true;

            Trace.WriteLine("H:" + img.Height.ToString());
            Trace.WriteLine("W:" + img.Width.ToString());
            */
        }




        private volatile bool threadRun;

        private void UpdateTab()
        {
            // Create panel for animation
            Panel loadingPanel = new Panel();
            // Label, where the text will change
            Label loadingLabel = new Label();
            loadingLabel.Text = "Loading";

            loadingPanel.Controls.Add(loadingLabel);
            this.Controls.Add(loadingPanel);

            // thread loading animation
            threadRun = true;

            Task.Factory.StartNew(() =>
            {
                int i = 0;
                string labelText;
                while (threadRun)
                {
                    Thread.Sleep(500);
                    switch (i)
                    {
                        case 0:
                            labelText = "Loading.";
                            i = 1;
                            break;
                        case 1:
                            labelText = "Loading..";
                            i = 2;
                            break;
                        default:
                            labelText = "Loading...";
                            i = 0;
                            break;
                    }

                    loadingLabel.BeginInvoke(new Action(() => loadingLabel.Text = labelText));
                }
            });

            // thread update DataGridView   
            Thread update = new Thread(ThreadUpdateTab);
            update.Start();
        }

        private void ThreadUpdateTab()
        {
            // SQL Query...
            //listViewPictures.Invoke(new Action(() => myDataGridView1.DataSource = myDataSet1.Tables[0]));
            // ...
            //listViewPictures.Invoke(new Action(() => myDataGridView10.DataSource = myDataSet10.Tables[0]));

            threadRun = false;
        }

        private void contextMenuStripPictures_Opening(object sender, CancelEventArgs e)
        {
            Console.WriteLine("contextMenuStripPictures_Opening");

        }


        private void toolStripMenuItemExplorer_Click(object sender, EventArgs e)
        {
            Console.WriteLine("toolStripMenuItemExplorer_Click");
        }

        private void Explorer_Click(object sender, EventArgs e)
        {
            string node = treeViewPictures.SelectedNode.Text;
            string dir = makeImageAddress(node);


            if (dir != null)
            {
                Trace.WriteLine(dir);
                try
                {
                    string args = dir.Replace('/', '\\');
                    /*
                    string args = null;
                    if (listViewPictures.SelectedItems.Count == 0)
                    {
                        args = folder.FullName;
                    }
                    else
                    {
                        args = folder.FullName + "\\" + focusedItem.Text;
                    }
                    */
                    //args = "C:\\Users\\iferg\\ImgArchive\\Pictures\\2014";

                    Process.Start(@"explorer.exe", args);
                }
                catch (Win32Exception win32Exception)
                {
                    //The system cannot find the file specified...
                    Trace.WriteLine(win32Exception.Message);
                }

                //explorer /n /e,/root c:\Users\iferg\ImgArchive\Pictures\2004\2004-09-09 /select,DSC_0009.jpg
            }
        }

        private void listViewPictures_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = tabControlMain.SelectedIndex;
            if (idx == 1)
            {

            }
        }

        private void listViewAlbum_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            /*
            string title;

            ListView.SelectedListViewItemCollection selectedList = listViewAlbum.SelectedItems;
            bool ret = false;
            List<string> list = null;
            foreach (ListViewItem item in selectedList)
            {
                title = item.SubItems[0].Text;
                toolStripStatusCurrentAlbum.Text = "Album: " + title;
                //string fileName = Album.(title, ret);

                list = AlbumManager.getImageFileList(title);
            }

            processAlbumImages(list);
            */

            if (listViewAlbum.SelectedItems.Count > 0)
            {
                string title = listViewAlbum.SelectedItems[0].SubItems[0].Text;
                m_currentAlbumInfo = AlbumManager.GetAlbumInfo(title);
                toolStripStatusCurrentAlbum.Text = "Album: " + title;

                List<string> list = AlbumManager.getImageFileList(title);
                processAlbumImages(list);
            }
            else
            {
                m_currentAlbumInfo = null;
            }

        }



        private void listViewAlbum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listViewGalleries_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (listViewGalleries.SelectedItems.Count > 0)
            {
                string title = listViewGalleries.SelectedItems[0].SubItems[0].Text;
                m_currentGalleryInfo = GalleryManager.GetGalleryInfo(title);
                toolStripStatusCurrentGallery.Text = "Gallery: " + title;

                List<string> list = GalleryManager.getImageFileList(title);
                processGalleryImages(list);
            }
            else
            {
                m_currentGalleryInfo = null;
            }
        }

        private void listViewGalleries_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listViewFind_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (listViewFind.SelectedItems.Count > 0)
            {
                string title = listViewFind.SelectedItems[0].SubItems[0].Text;
                m_currentFindInfo = FindManager.GetFindInfo(title);
                //toolStripStatusCurrentFind.Text = "Find: " + title;

                List<string> list = FindManager.getImageFileList(title);
                processFindImages(list);
            }
            else
            {
                m_currentFindInfo = null;
            }
        }

        private void toolStripMenuItemCheckBox_Click(object sender, EventArgs e)
        {
            if (toolStripMenuItemCheckBox.Checked == true)
            {
                toolStripMenuItemCheckBox.CheckState = CheckState.Unchecked;
                listViewPictures.CheckBoxes = false;
                listViewAlbumImages.CheckBoxes = false;
                listViewCatalogueImages.CheckBoxes = false;
                listViewFindImages.CheckBoxes = false;
            }
            else
            {
                toolStripMenuItemCheckBox.CheckState = CheckState.Checked;
                listViewPictures.CheckBoxes = true;
                listViewAlbumImages.CheckBoxes = true;
                listViewCatalogueImages.CheckBoxes = true;
                listViewFindImages.CheckBoxes = true;
            }
        }

        private void toolStripMenuItemAddAlbum_Click(object sender, EventArgs e)
        {
            AlbumInfoForm form = new AlbumInfoForm();
            form.LibraryPath = m_albumsPath;
            DialogResult dialogResult = form.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                AlbumInfo digAlbumInfo = form.AlbumInfo;
                AlbumManager.Add(digAlbumInfo.Title, digAlbumInfo.Discription);
                AlbumInfo albumInfo = AlbumManager.GetAlbumInfo(digAlbumInfo.Title);
                ListViewItem lvi = new ListViewItem(albumInfo.Title);
                lvi.SubItems.Add(albumInfo.Size.ToString());
                lvi.SubItems.Add("New");
                listViewAlbum.Items.Add(lvi);

            }
        }

        private void toolStripMenuItemNewGallery_Click(object sender, EventArgs e)
        {
            GalleryInfoForm form = new GalleryInfoForm();
            form.LibraryPath = m_galleriesPath;
            DialogResult dialogResult = form.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                GalleryInfo digGalleryInfo = form.GalleryInfo;
                GalleryManager.Add(digGalleryInfo.Title, digGalleryInfo.Discription);
                GalleryInfo galleryInfo = GalleryManager.GetGalleryInfo(digGalleryInfo.Title);
                ListViewItem lvi = new ListViewItem(galleryInfo.Title);
                lvi.SubItems.Add(galleryInfo.Size.ToString());
                lvi.SubItems.Add("New");
                listViewGalleries.Items.Add(lvi);

            }
        }

        private void toolStripMenuItemNewFind_Click(object sender, EventArgs e)
        {
            FindInfoForm form = new FindInfoForm();
            form.LibraryPath = m_findPath;
            DialogResult dialogResult = form.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                FindInfo digFindInfo = form.FindInfo;
                FindManager.Add(digFindInfo.Title, digFindInfo.Discription);
                FindInfo findInfo = FindManager.GetFindInfo(digFindInfo.Title);
                ListViewItem lvi = new ListViewItem(findInfo.Title);
                lvi.SubItems.Add(findInfo.Size.ToString());
                lvi.SubItems.Add("New");
                listViewFind.Items.Add(lvi);

            }
        }

        private void fromFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FolderImportForm form = new FolderImportForm(workPath, exePath);
            //DialogResult res = form.ShowDialog();
            //if (res == DialogResult.Cancel)
            //{
            //    return;
            //}
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            (new BrowserAboutBox()).ShowDialog();
        }

        private void toolStripMenuItemAlbumListDetails_Click(object sender, EventArgs e)
        {
            if (listViewAlbum.SelectedItems.Count > 0)
            {
                ListView.SelectedListViewItemCollection selectedList = listViewAlbum.SelectedItems;

                foreach (ListViewItem item in selectedList)
                {
                    string title = item.SubItems[0].Text;
                    AlbumInfo albumInfo = AlbumManager.GetAlbumInfo(title);

                    // Create and show the AlbumInfoForm
                    AlbumInfoForm form = new AlbumInfoForm(albumInfo);
                    form.LibraryPath = m_albumsPath;
                    form.Show(); // or form.ShowDialog() for modal
                }
            }
        }

        private void toolStripMenuItemAlbumCurrent_Click(object sender, EventArgs e)
        {
            // Get checked image paths
            List<string> checkedImagePaths = GetCheckedImagePaths();

            if (checkedImagePaths.Count == 0)
            {
                MessageBox.Show("No images selected. Please check the images you want to add to the album.",
                    "No Images Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Get currently selected album
            if (listViewAlbum.SelectedItems.Count == 0)
            {
                MessageBox.Show("No album selected. Please select an album from the Albums tab.",
                    "No Album Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListView.SelectedListViewItemCollection selectedList = listViewAlbum.SelectedItems;
            string albumTitle = selectedList[0].SubItems[0].Text;

            try
            {
                // Add images to the album
                foreach (string imagePath in checkedImagePaths)
                {

                    AlbumManager.AddImageToAlbum(albumTitle, imagePath);
                }

                if (AlbumManager.SaveAlbum(albumTitle) == false)
                {
                    MessageBox.Show("Unable to save current album.",
                    "No Album Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Update album info in the list view
                AlbumInfo albumInfo = AlbumManager.GetAlbumInfo(albumTitle);
                selectedList[0].SubItems[1].Text = albumInfo.Size.ToString();
                selectedList[0].SubItems[2].Text = albumInfo.LastUpdated;

                // Show success message
                MessageBox.Show($"{checkedImagePaths.Count} image(s) added to album '{albumTitle}'.",
                    "Images Added", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh the album images view if this album is currently displayed
                List<string> list = AlbumManager.getImageFileList(albumTitle);
                processAlbumImages(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding images to album: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripMenuItemDeleteItems_Click(object sender, EventArgs e)
        {
            // Get list of checked image paths
            List<string> checkedImagePaths = GetCheckedAlbumImagePaths();

            if (checkedImagePaths.Count == 0)
            {
                MessageBox.Show("No images selected. Please check the images you want to remove.",
                    "No Images Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AlbumInfo currentAlbum = GetCurrentAlbumInfo();
            if (currentAlbum != null)
            {
                // Confirm deletion
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to remove {checkedImagePaths.Count} image(s) from album '{currentAlbum.Title}'?",
                    "Confirm Removal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }

                string title = currentAlbum.Title;
                List<string> imagePaths = currentAlbum.ImageList;


                // Remove from album's image list
                RemoveSelectedItemFromList(checkedImagePaths, imagePaths);
                currentAlbum.ImageList = imagePaths;
                // Save the updated album
                if (!AlbumManager.SaveAlbum(title))
                {
                    MessageBox.Show("Unable to save album changes.",
                        "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Remove items from ListView
                List<ListViewItem> itemsToRemove = new List<ListViewItem>();
                foreach (ListViewItem item in listViewAlbumImages.Items)
                {
                    if (item.Checked)
                    {
                        itemsToRemove.Add(item);
                    }
                }

                foreach (ListViewItem item in itemsToRemove)
                {
                    listViewAlbumImages.Items.Remove(item);
                }

                // Update album info in the albums list view
                foreach (ListViewItem item in listViewAlbum.Items)
                {
                    if (item.SubItems[0].Text == title)
                    {
                        //AlbumInfo updatedAlbumInfo = AlbumManager.GetAlbumInfo(title);
                        item.SubItems[1].Text = currentAlbum.Size.ToString();
                        item.SubItems[2].Text = currentAlbum.LastUpdated;
                        break;
                    }
                }

                MessageBox.Show($"{checkedImagePaths.Count} image(s) removed from album '{title}'.",
                    "Images Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No album selected.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void RemoveSelectedItemFromList(List<string> checkedImagePaths, List<string> imagePaths)
        {
            var pathsToRemove = new HashSet<string>(checkedImagePaths);
            imagePaths.RemoveAll(path => pathsToRemove.Contains(path));
        }

        private AlbumInfo GetCurrentAlbumInfo()
        {
            if (listViewAlbum.SelectedItems.Count == 0)
            {
                return null;
            }

            // Get the title from the first selected item
            string albumTitle = listViewAlbum.SelectedItems[0].SubItems[0].Text;

            // Retrieve the AlbumInfo from AlbumManager
            AlbumInfo currentAlbumInfo = AlbumManager.GetAlbumInfo(albumTitle);

            return currentAlbumInfo;
        }

        private void toolStripMenuItemAlbumOther_Click(object sender, EventArgs e)
        {

            AlbumListForm form = new AlbumListForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var albumInfo = form.SelectedAlbum;
                InsertSelectedIntoAlbum(albumInfo);
            }
        }

        private void InsertSelectedIntoAlbum(AlbumInfo albumInfo)
        {
            // Get checked image paths
            List<string> checkedImagePaths = GetCheckedImagePaths();

            if (checkedImagePaths.Count == 0)
            {
                MessageBox.Show("No images selected. Please check the images you want to add to the album.",
                    "No Images Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Add to albumInfo, checking for duplicates
            foreach (var path in checkedImagePaths)
            {
                if (!albumInfo.ImageList.Contains(path))
                {
                    albumInfo.ImageList.Add(path);
                }
            }
            UpdateAlbumInListView(albumInfo.Title);


        }

        private void UpdateAlbumInListView(string albumTitle)
        {
            // Get the latest album info
            AlbumInfo albumInfo = AlbumManager.GetAlbumInfo(albumTitle);
            if (albumInfo == null)
            {
                return;
            }

            // Find and update the album in the list view
            foreach (ListViewItem item in listViewAlbum.Items)
            {
                if (item.SubItems[0].Text == albumTitle)
                {
                    item.SubItems[1].Text = albumInfo.Size.ToString();
                    item.SubItems[2].Text = albumInfo.LastUpdated;
                    break;
                }
            }
        }

        private void RefreshAlbumListView()
        {
            listViewAlbum.Items.Clear();
            AlbumManager.LoadAlbums();
            AlbumManager albumManager = AlbumManager.Instance;
            Dictionary<string, AlbumInfo> albumList = albumManager.AlbumList;

            foreach (var key in albumList)
            {
                ListViewItem lvi = new ListViewItem(key.Value.Title);
                lvi.SubItems.Add(key.Value.Size.ToString());
                lvi.SubItems.Add(key.Value.LastUpdated);
                listViewAlbum.Items.Add(lvi);
            }
        }

        private void importImagesToolStripMenuItemImport_Click(object sender, EventArgs e)
        {
            ImportQueueForm form = new ImportQueueForm(installPath, exePath);
            form.ShowDialog();
        }

        private void exportToolStripMenuItemExport_Click(object sender, EventArgs e)
        {

        }

        private void getToolStripMenuItemGet_Click(object sender, EventArgs e)
        {

        }

        private void findToolStripMenuItemFind_Click(object sender, EventArgs e)
        {

        }

        private void checkinToolStripMenuItemCheckIn_Click(object sender, EventArgs e)
        {

        }

        private void checkoutToolStripMenuItemCheckout_Click(object sender, EventArgs e)
        {

        }

        private void toolToolStripMenuItemNewFind_Click(object sender, EventArgs e)
        {

        }

        #region toolStripMenuItemWorkspaceImage
        private void toolStripMenuItemWorkspaceImageExplorer_Click(object sender, EventArgs e)
        {
            //ToolStripItem item = e.ClickedItem;
            //string name = item.Name;
            DirectoryInfo folder = (DirectoryInfo)treeViewWorkspace.SelectedNode.Tag;
            var focusedItem = listViewWorkspaceImages.FocusedItem;
            string itemText = focusedItem.Text;


            if (folder != null)
            {
                Trace.WriteLine(folder.FullName);
                try
                {
                    string args = null;
                    if (listViewWorkspaceImages.SelectedItems.Count == 0)
                    {
                        args = folder.FullName;
                    }
                    else if (listViewWorkspaceImages.SelectedItems.Count == 1)
                    {
                        args = folder.FullName + "\\" + focusedItem.Text;
                        Process.Start(@"explorer", args);
                    }
                    else
                    {
                        ListView.SelectedListViewItemCollection selectedList = listViewWorkspaceImages.SelectedItems;

                        foreach (ListViewItem selItem in selectedList)
                        {

                            args = folder.FullName + "\\" + selItem.Text;
                            Process.Start(@"explorer", args);

                        }
                    }

                }
                catch (Win32Exception win32Exception)
                {
                    //The system cannot find the file specified...
                    Trace.WriteLine(win32Exception.Message);
                }

                //explorer /n /e,/root c:\Users\iferg\ImgArchive\Pictures\2004\2004-09-09 /select,DSC_0009.jpg
            }
        }

        private void toolStripMenuItemWorkspaceImageProperties_Click(object sender, EventArgs e)
        {
            DirectoryInfo folder = (DirectoryInfo)treeViewWorkspace.SelectedNode.Tag;
            var focusedItem = listViewWorkspaceImages.FocusedItem;
            string itemText = focusedItem.Text;

            if (listViewWorkspaceImages.SelectedItems.Count > 0)
            {

                ListView.SelectedListViewItemCollection selectedList = listViewWorkspaceImages.SelectedItems;

                foreach (ListViewItem selItem in selectedList)
                {

                    string fullXMLPath = folder.FullName + "\\" + selItem.Text;
                    PropertiesForm form = new PropertiesForm(exePath, workPath, fullXMLPath, m_workspacePath, m_userspacePath);
                    form.Show();
                }
            }
            else
            {

                string fullXMLPath = Path.Combine(folder.FullName, focusedItem.Text);
                PropertiesForm form = new PropertiesForm(exePath, workPath, fullXMLPath, m_workspacePath, m_userspacePath);
                form.Show();
            }
        }

        private void toolStripMenuItemWorkspaceImagePreview_Click(object sender, EventArgs e)
        {
            DirectoryInfo folder = (DirectoryInfo)treeViewWorkspace.SelectedNode.Tag;
            var focusedItem = listViewWorkspaceImages.FocusedItem;
            string itemText = focusedItem.Text;

            if (listViewWorkspaceImages.SelectedItems.Count > 0)
            {

                ListView.SelectedListViewItemCollection selectedList = listViewWorkspaceImages.SelectedItems;

                foreach (ListViewItem selItem in selectedList)
                {

                    string fullPath = Path.Combine(folder.FullName, focusedItem.Text);
                    (new ImagePreview(fullPath, "xxxx")).Show();
                }
            }
            else
            {

                string fullPath = Path.Combine(folder.FullName, focusedItem.Text);
                (new ImagePreview(fullPath, "xxxx")).Show();
            }
        }

        private void toolStripMenuItemWorkspaceImageCheckInOut_Click(object sender, EventArgs e)
        {
            DirectoryInfo folder = (DirectoryInfo)treeViewWorkspace.SelectedNode.Tag;
            var focusedItem = listViewWorkspaceImages.FocusedItem;
            string itemText = focusedItem.Text;

            CheckedType checkedType = CheckStatusObject.findIsCheckout(focusedItem.Text);

            string fullXMLPath = Path.Combine(folder.FullName, focusedItem.Text);
            (new CheckInOutSingleForm(fullXMLPath, checkedType)).Show();
        }
        #endregion

        private void toolStripMenuItemWorkspaceTreeExplorer_Click(object sender, EventArgs e)
        {
            string node = treeViewWorkspace.SelectedNode.Text;
            string dir = makeImageAddress(node);


            if (dir != null)
            {
                Trace.WriteLine(dir);
                try
                {
                    string args = dir.Replace('/', '\\');
                    /*
                    string args = null;
                    if (listViewPictures.SelectedItems.Count == 0)
                    {
                        args = folder.FullName;
                    }
                    else
                    {
                        args = folder.FullName + "\\" + focusedItem.Text;
                    }
                    */
                    //args = "C:\\Users\\iferg\\ImgArchive\\Pictures\\2014";

                    Process.Start(@"explorer.exe", args);
                }
                catch (Win32Exception win32Exception)
                {
                    //The system cannot find the file specified...
                    Trace.WriteLine(win32Exception.Message);
                }

                //explorer /n /e,/root c:\Users\iferg\ImgArchive\Pictures\2004\2004-09-09 /select,DSC_0009.jpg
            }
        }
    }
}


/*
 
 */
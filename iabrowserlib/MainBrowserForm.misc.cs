using iabase;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace iabrowserlib
{
    /// <summary>
    /// Partial class containing miscellaneous utility methods for MainBrowserForm.
    /// Provides image processing, path management, and archive interaction functionality.
    /// </summary>
    partial class MainBrowserForm
    {
        /// <summary>
        /// Asynchronously retrieves user paths and workspace configuration from the ImgArchive system.
        /// </summary>
        /// <remarks>
        /// This method launches an admin command to retrieve archive settings in XML format,
        /// processes the XML response, and populates member variables with user space paths,
        /// workspace paths, and pictures paths. If a fatal error occurs, displays an error
        /// message and exits the application.
        /// </remarks>
        private async void GetUserPaths()
        {
            iawizardlib.LaunchAdmin launchCommand = iawizardlib.LaunchAdmin.Instance;
            launchCommand.ExePath = exePath;
            launchCommand.Path = workPath;
            launchCommand.Arguments = "show --silent --setting=archive --format-type=xml";
            //launchCommand.FilePath = UpdateChanges.FilePath;

            await launchCommand.LaunchCommand();
            string output = launchCommand.Output;
            if (launchCommand.ProcessExitCode == iawizardlib.LaunchAdmin.ExitCode.Fatal)
            {
                string box_msg = output;

                string box_title = "ImgArchive Error";

                MessageBox.Show(box_msg, box_title, MessageBoxButtons.OK);
                System.Windows.Forms.Application.Exit();
            }


            m_xmlArchive = new XMLArchive(output);
            m_xmlArchive.Process();
            ArchiveObject archiveObject = m_xmlArchive.Archive;

            ArchiveObject.UserSpaceObject userSpace = archiveObject.UserSpace;
            Trace.WriteLine(output);

            ArchiveObject.Workspace workspace = userSpace.Workspace;
            ArchiveObject.ImageSpace pictures = userSpace.Pictures;


            m_userspacePath = userSpace.Path;
            m_picturesEnabled = (pictures.AutoView.CompareTo("True") == 0);
            m_workspaceEnabled = (workspace.AutoView.CompareTo("True") == 0);
            m_picturesPath = pictures.Path;
            m_workspacePath = workspace.Path;


            rawimage = m_picturesPath + "\\.imga\\rawimage.jpg";
        }

        /// <summary>
        /// Creates a square bitmap from the provided image by cropping the excess dimension.
        /// </summary>
        /// <param name="bmp">The source bitmap to convert to a square.</param>
        /// <param name="size">The desired size for the square bitmap. This parameter is overridden based on the larger dimension of the source bitmap.</param>
        /// <returns>A square bitmap with dimensions equal to the larger dimension of the source image.</returns>
        /// <remarks>
        /// The method determines the size based on the larger dimension (height or width) of the source bitmap.
        /// Centers the image by cropping from the edges of the longer dimension.
        /// Fills the background with white color. Saves temporary test files ("Test1.bmp" and "Test2.bmp").
        /// </remarks>
        public Bitmap MakeSquarePhoto(Bitmap bmp, int size)
        {
            if (bmp.Height > bmp.Width)
            {
                size = bmp.Height;
            }
            else
            {
                size = bmp.Width;
            }

            Bitmap res = new Bitmap(size, size);
            try
            {

                Graphics g = Graphics.FromImage(res);
                g.FillRectangle(new SolidBrush(Color.White), 0, 0, size, size);
                int t = 0, l = 0;
                if (bmp.Height > bmp.Width)
                    t = (bmp.Height - bmp.Width) / 2;
                else
                    l = (bmp.Width - bmp.Height) / 2;
                bmp.Save("Test1.bmp");
                g.DrawImage(bmp, new Rectangle(0, 0, size, size),
                    new Rectangle(l, t, bmp.Width - l * 2, bmp.Height - t * 2), GraphicsUnit.Pixel);
                bmp.Save("Test2.bmp");
            }
            catch
            {
            }

            return res;
        }

        /// <summary>
        /// Resizes a bitmap to fit within a target size while maintaining aspect ratio and placing it on a white canvas.
        /// </summary>
        /// <param name="bmpOriginal">The original bitmap to resize.</param>
        /// <param name="szTarget">The target size for the resulting bitmap.</param>
        /// <param name="Stretch">If true, stretches the image to fill the entire canvas. If false, maintains aspect ratio and centers the image.</param>
        /// <returns>A new bitmap with the specified target dimensions containing the resized image on a white background.</returns>
        /// <remarks>
        /// When stretching is disabled, the method calculates aspect ratios and positions the image centered
        /// on the canvas while preserving the original aspect ratio. Uses nearest neighbor interpolation
        /// for image scaling.
        /// </remarks>
        public static Bitmap ResizeBitmapOnWhiteCanvas(Bitmap bmpOriginal, Size szTarget, bool Stretch)
        {
            Bitmap result = new Bitmap(szTarget.Width, szTarget.Height);
            using (Graphics g = Graphics.FromImage((System.Drawing.Image)result))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.FillRectangle(Brushes.White, new Rectangle(0, 0, szTarget.Width, szTarget.Height));
                if (Stretch)
                {
                    g.DrawImage(bmpOriginal, 0, 0, szTarget.Width, szTarget.Height); // fills the square (stretch)
                }
                else
                {
                    float OriginalAR = bmpOriginal.Width / bmpOriginal.Height;
                    float TargetAR = szTarget.Width / szTarget.Height;
                    if (OriginalAR >= TargetAR)
                    {
                        // Original is wider than target
                        float X = 0F;
                        float Y = ((float)szTarget.Height / 2F) -
                                  ((float)szTarget.Width / (float)bmpOriginal.Width * (float)bmpOriginal.Height) / 2F;
                        float Width = szTarget.Width;
                        float Height = (float)szTarget.Width / (float)bmpOriginal.Width * (float)bmpOriginal.Height;
                        g.DrawImage(bmpOriginal, X, Y, Width, Height);
                    }
                    else
                    {
                        // Original is narrower than target
                        float X = ((float)szTarget.Width / 2F) -
                                  ((float)szTarget.Height / (float)bmpOriginal.Height * (float)bmpOriginal.Width) / 2F;
                        float Y = 0F;
                        float Width = (float)szTarget.Height / (float)bmpOriginal.Height * (float)bmpOriginal.Width;
                        float Height = szTarget.Height;
                        g.DrawImage(bmpOriginal, X, Y, Width, Height);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Asynchronously runs the dcraw utility to extract embedded thumbnails from RAW image files.
        /// </summary>
        /// <param name="inputImagePath">The path to the input RAW image file.</param>
        /// <param name="outputImagePath">The path where the extracted thumbnail should be saved.</param>
        /// <remarks>
        /// Uses the dcraw.exe utility with the -e flag to extract embedded thumbnails and -T flag for TIFF output.
        /// The method waits for the dcraw process to complete and logs the exit code to the console.
        /// Requires dcraw.exe to be present in the application's executable directory.
        /// </remarks>
        private async void runDcraw(string inputImagePath, string outputImagePath)
        {
            string dcrawPath = exePath + "\\dcraw.exe";
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            startInfo.FileName = dcrawPath;
            string commandArg1 = string.Format("\"{0}\"", outputImagePath);
            string commandArg2 = string.Format("\"{0}\"", inputImagePath);
            startInfo.Arguments = "-u ";
            startInfo.Arguments += commandArg1;
            startInfo.Arguments += " -e ";
            startInfo.Arguments += commandArg2;
            startInfo.Arguments += " -T";
            using (Process exeProcess = Process.Start(startInfo))
            {
                exeProcess.WaitForExit();
                string stdout = exeProcess.StandardOutput.ReadToEnd();
                string stderr = exeProcess.StandardError.ReadToEnd();
                Console.WriteLine("Exit code : {0}", exeProcess.ExitCode);
            }
        }

        /// <summary>
        /// Processes a list of image file paths and populates the album images list view with thumbnails and metadata.
        /// </summary>
        /// <param name="list">List of full file paths to image files to be processed.</param>
        /// <remarks>
        /// For each image in the list, this method:
        /// - Creates thumbnails if they don't exist
        /// - Retrieves and displays metadata (rating, creation date, file size, extension)
        /// - Adds overlay indicators for ratings and checkout status
        /// - Populates the listViewAlbumImages control with image information and thumbnails
        /// - Handles both standard formats (JPG, BMP, GIF, PNG, TIFF) and RAW image formats
        /// Thumbnails are cached in the .imga subdirectory of the image folder.
        /// </remarks>
        private void processAlbumImages(List<string> list)
        {

            if (list == null || list.Count == 0)
            {
                return;
            }
            if (list.Count != 0)
            {
                listViewAlbumImages.Items.Clear();
                imageListAlbumLarge.Images.Clear();
                System.Drawing.Image rawImage = System.Drawing.Image.FromFile(installPath + "\\config\\rawimage.jpg");

                int count = 0;
                foreach (string item in list)
                {
                    FileInfo image = new FileInfo(item);
                    if (!File.Exists(image.FullName))
                    {
                        continue;
                    }

                    //toolStripStatusCurrentPath.Text = String.Format("Loading image: {0}, Age: {1}", count, fileCount);
                    if (!isImage(image.Extension))
                    {
                        continue;
                    }

                    ListViewItem lvi = new ListViewItem(image.Name);
                    lvi.Tag = image.FullName; // Add this line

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
                        //IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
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

                        imageListAlbumLarge.Images.Add(rimg);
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
                            imageListAlbumLarge.Images.Add(rimg);
                        }
                        else
                        {
                            //imageListPicturesLarge.Images.Add(key, rawImage);
                            imageListAlbumLarge.Images.Add(rawImage);

                        }
                    }
                    //lvi.ImageKey = key;
                    lvi.ImageIndex = count;
                    listViewAlbumImages.Items.Add(lvi);
                    count++;
                }
                listViewAlbumImages.LargeImageList = imageListAlbumLarge;
                // Test only
            }

        }

        private void processGalleryImages(List<string> list)
        {
            // Implementation for processing gallery images

            if (list == null || list.Count == 0)
            {
                return;
            }
            if (list.Count != 0)
            {
                listViewGalleriesImages.Items.Clear();
                imageListGalleryLarge.Images.Clear();
                System.Drawing.Image rawImage = System.Drawing.Image.FromFile(installPath + "\\config\\rawimage.jpg");

                int count = 0;
                foreach (string item in list)
                {
                    FileInfo image = new FileInfo(item);
                    if (!File.Exists(image.FullName))
                    {
                        continue;
                    }

                    //toolStripStatusCurrentPath.Text = String.Format("Loading image: {0}, Age: {1}", count, fileCount);
                    if (!isImage(image.Extension))
                    {
                        continue;
                    }

                    ListViewItem lvi = new ListViewItem(image.Name);
                    lvi.Tag = image.FullName; // Add this line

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
                        //IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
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

                        imageListGalleryLarge.Images.Add(rimg);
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
                            imageListGalleryLarge.Images.Add(rimg);
                        }
                        else
                        {
                            //imageListPicturesLarge.Images.Add(key, rawImage);
                            imageListGalleryLarge.Images.Add(rawImage);

                        }
                    }
                    //lvi.ImageKey = key;
                    lvi.ImageIndex = count;
                    listViewGalleriesImages.Items.Add(lvi);
                    count++;
                }
                listViewGalleriesImages.LargeImageList = imageListGalleryLarge;
                // Test only
            }
        }

        private void processFindImages(List<string> list)
        {
            if (list == null || list.Count == 0)
            {
                return;
            }
            if (list.Count != 0)
            {
                listViewFindImages.Items.Clear();
                imageListFindLarge.Images.Clear();
                System.Drawing.Image rawImage = System.Drawing.Image.FromFile(installPath + "\\config\\rawimage.jpg");

                int count = 0;
                foreach (string item in list)
                {
                    FileInfo image = new FileInfo(item);
                    if (!File.Exists(image.FullName))
                    {
                        continue;
                    }

                    //toolStripStatusCurrentPath.Text = String.Format("Loading image: {0}, Age: {1}", count, fileCount);
                    if (!isImage(image.Extension))
                    {
                        continue;
                    }

                    ListViewItem lvi = new ListViewItem(image.Name);
                    lvi.Tag = image.FullName; // Add this line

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
                        //IconUtils.makeThumbnails(image.DirectoryName, image.FullName, image.Name);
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

                        imageListFindLarge.Images.Add(rimg);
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
                            imageListFindLarge.Images.Add(rimg);
                        }
                        else
                        {
                            //imageListPicturesLarge.Images.Add(key, rawImage);
                            imageListFindLarge.Images.Add(rawImage);

                        }
                    }
                    //lvi.ImageKey = key;
                    lvi.ImageIndex = count;
                    listViewFindImages.Items.Add(lvi);
                    count++;
                }
                listViewFindImages.LargeImageList = imageListFindLarge;
                // Test only
            }
        }

        private void processWorkspaceTree()
        {
            /*
             * Tree View
             */
            DirectoryInfo di = new DirectoryInfo(m_workspacePath);
            toolStripStatusCurrentPath.Text = "Current: Workspace";
            DirectoryInfo[] rootInfo = di.GetDirectories();
            int size = rootInfo.Length;
            TreeNode[] yearArray = new TreeNode[size - 1];
            int count = 0;
            foreach (DirectoryInfo years in rootInfo)
            {

                Trace.WriteLine(years.Name);
                DirectoryInfo year = new DirectoryInfo(years.FullName);
                if (year.Name.Equals(".imga"))
                {
                    continue;
                }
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

            treeViewWorkspace.ImageList = this.StateImageList;

            TreeNode mainNode = new TreeNode("Workspace", 0, 0, yearArray);
            treeViewWorkspace.Nodes.Add(mainNode);

            this.toolStripStatusCurrentPath.Text = "Current: Workspace";
        }
        /// <summary>
        /// Retrieves the names of all checked (selected) images from the pictures list view.
        /// </summary>
        /// <returns>A list of image file names (not full paths) that are currently checked in the pictures list view.</returns>
        private List<string> GetCheckedImages()
        {
            List<string> checkedImages = new List<string>();

            foreach (ListViewItem item in listViewPictures.CheckedItems)
            {
                checkedImages.Add(item.Text);
            }

            return checkedImages;
        }

        /// <summary>
        /// Retrieves the full file paths of all checked (selected) images from the pictures list view.
        /// </summary>
        /// <returns>A list of full file paths for images that are currently checked in the pictures list view.
        /// Returns an empty list if no folder is selected in the tree view.</returns>
        /// <remarks>
        /// Combines the currently selected folder from treeViewPictures with each checked item's filename
        /// to construct the complete file path.
        /// </remarks>
        private List<string> GetCheckedImagePaths()
        {
            List<string> checkedImagePaths = new List<string>();
            DirectoryInfo folder = (DirectoryInfo)treeViewPictures.SelectedNode?.Tag;

            if (folder != null)
            {
                foreach (ListViewItem item in listViewPictures.CheckedItems)
                {
                    string fullPath = Path.Combine(folder.FullName, item.Text);
                    checkedImagePaths.Add(fullPath);
                }
            }

            return checkedImagePaths;
        }

        /// <summary>
        /// Retrieves the full file paths of all checked (selected) images from the album images list view.
        /// </summary>
        /// <returns>A list of full file paths for images that are currently checked in the album images list view.
        /// Returns an empty list if no items are checked.</returns>
        /// <remarks>
        /// This method retrieves paths from the Tag property of each checked ListViewItem.
        /// Note: The processAlbumImages method should be modified to store full paths in the Tag property.
        /// </remarks>
        private List<string> GetCheckedAlbumImagePaths()
        {
            List<string> checkedImagePaths = new List<string>();

            foreach (ListViewItem item in listViewAlbumImages.CheckedItems)
            {
                // If the full path is stored in the Tag property
                if (item.Tag is string fullPath)
                {
                    checkedImagePaths.Add(fullPath);
                }
            }

            return checkedImagePaths;
        }

        /// <summary>
        /// Determines whether a given file extension represents a supported image format.
        /// </summary>
        /// <param name="e">The file extension to check (e.g., ".jpg", ".png").</param>
        /// <returns>True if the extension is found in the supported extensions configuration file; otherwise, false.</returns>
        /// <remarks>
        /// Reads supported image extensions from the configuration file located at "{installPath}\config\ext.dat".
        /// The configuration file should contain one extension per line in the format "ext:description".
        /// Comparison is case-insensitive.
        /// </remarks>
        
        Boolean isImage(String e)
        {
            String extPath = installPath + "\\config\\ext.dat";
            if (!File.Exists(extPath))
            {
                return false;
            }

            string line;
            using (StreamReader sr = new StreamReader(extPath))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                    int idx = line.IndexOf(':');
                    String ext = line.Substring(0, idx);
                    ext = "." + ext;
                    if (string.Equals(e, ext, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Constructs the full directory path for an image based on its text representation.
        /// </summary>
        /// <param name="text">The text containing date or year information to construct the path.</param>
        /// <returns>The full directory path to the image location within the pictures archive.</returns>
        /// <remarks>
        /// Supports two formats:
        /// - If the first word is 4 characters (a year): returns "{m_picturesPath}\{year}"
        /// - If the first word is 10 characters (a full date): extracts the year and returns "{m_picturesPath}\{year}\{date}"
        /// - Otherwise: returns the original text as the path
        /// </remarks>
        string makeImageAddress(string text)
        {
            string dir = text;
            string[] words = text.Split(' ');
            if (words[0].Length == 4)
            {
                return (m_picturesPath + "\\" + words[0]);
            }

            if (words[0].Length == 10)
            {
                string year = words[0].Substring(0, 4);
                return (m_picturesPath + "\\" + year + "\\" + words[0]);
            }

            return dir;
        }


    }
}
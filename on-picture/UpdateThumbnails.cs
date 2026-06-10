using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace on_picture
{
    class UpdateThumbnails
    {

        static public void ProcessPicture(string file)
        {
            FileInfo image = new FileInfo(file);
            string fileName = Path.GetFileNameWithoutExtension(image.FullName);
            fileName = fileName + "_preview.jpg";
            string previewPath = Path.Combine(image.DirectoryName + "\\.imga\\Previews", fileName);
            System.Drawing.Image img = null;
            System.Drawing.Image imgPTemp = System.Drawing.Image.FromFile(file);
            Size imgPSize = imgPTemp.Size;
            imgPSize.Height = imgPSize.Height / 2;
            imgPSize.Width = imgPSize.Width / 2;
            img = ResizeImage(imgPTemp, imgPSize);
            Bitmap bitPMap = new Bitmap(img);
            bitPMap.Save(previewPath, ImageFormat.Jpeg);

            fileName = Path.GetFileNameWithoutExtension(image.FullName);
            fileName = fileName + "_thumbnail.jpg";
            System.Drawing.Image imgTTemp = System.Drawing.Image.FromFile(file);
            Size imgTSize = imgTTemp.Size;
            imgTSize.Height = imgTSize.Height / 4;
            imgTSize.Width = imgTSize.Width / 4;
            img = ResizeImage(imgTTemp, imgTSize);
            Bitmap bitTMap = new Bitmap(img);
            string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\Thumbnails", fileName);
            bitTMap.Save(thumbPath, ImageFormat.Jpeg);
            

        }

        static public void ProcessRaw(string file)
        {
            FileInfo image = new FileInfo(file);
            extractThumbnail(image.DirectoryName, image.FullName, image.Name);
            string fileName = Path.GetFileNameWithoutExtension(image.FullName);
            fileName = fileName + "_preview.jpg";
            string previewPath = Path.Combine(image.DirectoryName + "\\.imga\\Previews", fileName);
            FileInfo fileInfo = new FileInfo(previewPath);

            Bitmap bitmap = WindowsThumbnailProviderV2.GetThumbnail(image.FullName, 3000, 3000, ThumbnailOptions.None);

            //if (!fileInfo.Exists)
            //{
                bitmap.Save(previewPath, ImageFormat.Jpeg);
            //}
            bitmap.Dispose();

            fileName = Path.GetFileNameWithoutExtension(image.FullName);
            fileName = fileName + "_thumbnail.jpg";
            string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\Thumbnails", fileName);
            fileInfo = new FileInfo(thumbPath);
            bitmap = WindowsThumbnailProviderV2.GetThumbnail(image.FullName, 356, 356, ThumbnailOptions.ThumbnailOnly);
            //if (!fileInfo.Exists)
            //{
                bitmap.Save(thumbPath, ImageFormat.Jpeg);
            //}
            bitmap.Dispose();
        }
        static public void MakeThumbnails(string file)
        {

            
            //System.Drawing.Image rawImage = System.Drawing.Image.FromFile(installPath + "\\config\\rawimage.jpg");


            FileInfo image = new FileInfo(file);
            
            //int count = 0;

            //Size isize = new Size(256, 256);

            DateTime dt = image.CreationTime;
            string timeStr = dt.Hour.ToString() + ":" + dt.Minute.ToString();
           
            
            string ext = image.Extension;
            ext = ext.ToLower();
            // picture
            if (ext == ".jpg" || ext == ".bmp" || ext == ".gif" || ext == ".png" || ext == ".tiff" || ext == ".tif")
            {

                extractThumbnail(image.DirectoryName, image.FullName, image.Name);
                string fileName = Path.GetFileNameWithoutExtension(image.FullName);
                fileName = fileName + "_thumb.jpg";
                string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\Thumbnails", fileName);
                FileInfo fileInfo = new FileInfo(thumbPath);
                System.Drawing.Image img = null;
                if (!fileInfo.Exists)
                {
                    System.Drawing.Image imgTemp = System.Drawing.Image.FromFile(image.FullName);
                    Size imgSize = imgTemp.Size;
                    imgSize.Height = imgSize.Height / 2;
                    imgSize.Width = imgSize.Width / 2;
                    img = ResizeImage(imgTemp, imgSize);
                    Bitmap bitMap = new Bitmap(img);
                    bitMap.Save(thumbPath, ImageFormat.Jpeg);
                }
            }
            // RAW
            else
            {

                extractThumbnail(image.DirectoryName, image.FullName, image.Name);
                string fileName = Path.GetFileNameWithoutExtension(image.FullName);
                fileName = fileName + "_thumb.jpg";
                string thumbPath = Path.Combine(image.DirectoryName + "\\.imga\\Thumbnails", fileName);
                FileInfo fileInfo = new FileInfo(thumbPath);
            } 
           
        }

        public static System.Drawing.Image PadImage(System.Drawing.Image originalImage)
        {
            int largestDimension = Math.Max(originalImage.Height, originalImage.Width);
            Size squareSize = new Size(largestDimension, largestDimension);
            Bitmap squareImage = new Bitmap(squareSize.Width, squareSize.Height);
            using (Graphics graphics = Graphics.FromImage(squareImage))
            {
                graphics.FillRectangle(Brushes.LightGray, 0, 0, squareSize.Width, squareSize.Height);
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                graphics.DrawImage(originalImage, (squareSize.Width / 2) - (originalImage.Width / 2),
                    (squareSize.Height / 2) - (originalImage.Height / 2), originalImage.Width, originalImage.Height);
            }

            return squareImage;
        }

        /*
        static public Bitmap extractThumbnailBitmap(string workingPath, string inputImagePath, string imageName)
        {
            string fileName = Path.GetFileNameWithoutExtension(inputImagePath);
           
            string thumbPath = Path.Combine(workingPath, fileName);
            FileInfo fileInfo = new FileInfo(thumbPath);
            thumbPath = Path.Combine(workingPath + "\\.imga", fileName);
            FileInfo fileInfoImga = new FileInfo(thumbPath);
            if (fileInfoImga.Exists)
            {
                return;
            }

            Bitmap bitmap = WindowsThumbnailProviderV1.GetThumbnail(inputImagePath, 384, 384, ThumbnailOptions.ThumbnailOnly);
            fileName = Path.GetFileNameWithoutExtension(inputImagePath);
            fileName = fileName + ".thumb.jpg";
            thumbPath = Path.Combine(workingPath, fileName);
            fileInfo = new FileInfo(thumbPath);
            thumbPath = Path.Combine(workingPath + "\\.imga", fileName);
            fileInfoImga = new FileInfo(thumbPath);
            if (!fileInfoImga.Exists)
            {
                bitmap.Save(thumbPath, ImageFormat.Jpeg);
            }
            bitmap.Dispose();



        }
        */

        static public void extractThumbnail(string workingPath, string inputImagePath, string imageName)
        {
            string fileName = Path.GetFileNameWithoutExtension(inputImagePath);
            fileName = fileName + ".thumb.jpg";
            string thumbPath = Path.Combine(workingPath, fileName);
            FileInfo fileInfo = new FileInfo(thumbPath);
            thumbPath = Path.Combine(workingPath + "\\.imga", fileName);
            FileInfo fileInfoImga = new FileInfo(thumbPath);
            if (fileInfoImga.Exists)
            {
                return;
            }

            Bitmap bitmap = WindowsThumbnailProviderV2.GetThumbnail(inputImagePath, 384, 384, ThumbnailOptions.ThumbnailOnly);
            fileName = Path.GetFileNameWithoutExtension(inputImagePath);
            fileName = fileName + ".thumb.jpg";
            thumbPath = Path.Combine(workingPath, fileName);
            fileInfo = new FileInfo(thumbPath);
            thumbPath = Path.Combine(workingPath + "\\.imga", fileName);
            fileInfoImga = new FileInfo(thumbPath);
            if (!fileInfoImga.Exists)
            {
                bitmap.Save(thumbPath, ImageFormat.Jpeg);
            }
            bitmap.Dispose();
            


        }

        public static System.Drawing.Image ResizeImage(System.Drawing.Image imgToResize, Size size)
        {
            // Get the image current width
            int sourceWidth = imgToResize.Width;
            // Get the image current height
            int sourceHeight = imgToResize.Height;
            float nPercent = 0;
            float nPercentW = 0;
            float nPercentH = 0;
            // Calculate width and height with new desired size
            nPercentW = ((float)size.Width / (float)sourceWidth);
            nPercentH = ((float)size.Height / (float)sourceHeight);
            nPercent = Math.Min(nPercentW, nPercentH);
            // New Width and Height
            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);
            Bitmap b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage((System.Drawing.Image)b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            // Draw image with new width and height
            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();
            return (System.Drawing.Image)b;
        }

        
    }
}

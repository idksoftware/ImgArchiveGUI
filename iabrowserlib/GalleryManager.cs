using iabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace iabrowserlib
{
    internal class GalleryManager
    {
        private static GalleryManager m_instance;
        private static readonly object m_lock = new object();

        /// <summary>
        /// Dictionary storing gallery information keyed by gallery title.
        /// </summary>
        private static Dictionary<string, GalleryInfo> m_GalleryList = new Dictionary<string, GalleryInfo>();

        /// <summary>
        /// File system path to the gallery directory.
        /// </summary>
        private static string m_galleryPath;

        /// <summary>
        /// File system path to the pictures directory.
        /// </summary>
        private static string m_picturesPath;

        /// <summary>
        /// Gets the singleton instance of the GalleryManager.
        /// </summary>
        public static GalleryManager Instance
        {
            get
            {
                if (m_instance == null)
                {
                    throw new InvalidOperationException("GalleryManager must be initialized before accessing Instance. Call Initialize() first.");
                }
                return m_instance;
            }
        }

        /// <summary>
        /// Initializes the GalleryManager singleton with specified paths.
        /// </summary>
        /// <param name="galleryPath">The file system path where gallery files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        public static void Initialize(string galleryPath, string picturesPath)
        {
            lock (m_lock)
            {
                if (m_instance == null)
                {
                    m_instance = new GalleryManager(galleryPath, picturesPath);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the GalleryManager class with specified paths.
        /// </summary>
        /// <param name="galleryPath">The file system path where gallery files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        private GalleryManager(string galleryPath, string picturesPath)
        {
            m_galleryPath = galleryPath;
            m_picturesPath = picturesPath;
        }

        /// <summary>
        /// Loads all galleries from the galleries directory into the in-memory collection.
        /// Reads each gallery file and populates gallery information.
        /// </summary>
        /// <returns>True if galleries were loaded successfully; false if the galleries directory does not exist.</returns>
        public static bool LoadGalleries()
        {
            GalleryManager.GalleryRWritter galleryRWritter = new GalleryManager.GalleryRWritter();
            DirectoryInfo galleryDirectoryInfo = new DirectoryInfo(m_galleryPath);
            if (!Directory.Exists(m_galleryPath))
            {
                // error
                return false;
            }
            foreach (FileInfo fileInfo in galleryDirectoryInfo.GetFiles("*.xml"))
            {
                GalleryInfo galleryInfo = new GalleryInfo(fileInfo.Name, fileInfo.LastWriteTime.ToShortTimeString());
                galleryRWritter.galleryReader(galleryInfo);
                ListViewItem lvi = new ListViewItem(galleryRWritter.Heading);
            }
            return true;
        }


        /// <summary>
        /// Adds a new gallery to the collection with the specified title and description.
        /// Generates a valid filename from the title and stores the gallery information.
        /// </summary>
        /// <param name="title">The title of the gallery.</param>
        /// <param name="discription">The description of the gallery (currently unused).</param>
        /// <returns>True if the gallery was added successfully.</returns>

        public static bool Add(string title, string discription)
        {
            GalleryInfo galleryInfo = new GalleryInfo(title);
            string filename = GalleryInfo.MakeValidFileName(title, '_', false);
            galleryInfo.Filename = filename;
            m_GalleryList.Add(title, galleryInfo);
            return true;
        }

        /// <summary>
        /// Retrieves gallery information for the specified gallery title.
        /// </summary>
        /// <param name="name">The title/name of the gallery to retrieve.</param>
        /// <returns>The GalleryInfo object if found; otherwise null.</returns>
        public static GalleryInfo GetGalleryInfo(string name)
        {
            GalleryInfo galleryInfo = null;
            bool ret = m_GalleryList.TryGetValue(name, out galleryInfo);

            return galleryInfo;
        }

        public static void AddImageToGallery(string galleryTitle, string imagePath)
        {
            GalleryInfo galleryInfo = GetGalleryInfo(galleryTitle);
            if (galleryInfo != null)
            {
                galleryInfo.AddImage(imagePath);
                galleryInfo.LastUpdated = DateTime.Now.ToShortTimeString();
            }
        }

        /// <summary>
        /// Saves the specified gallery to an XML file.
        /// </summary>
        /// <param name="galleryTitle">The title of the gallery to save.</param>
        /// <returns>True if the gallery was saved successfully; false if the gallery was not found.</returns>
        public static bool SaveGallery(string galleryTitle)
        {
            GalleryInfo galleryInfo = GetGalleryInfo(galleryTitle);
            if (galleryInfo == null)
            {
                return false;
            }

            GalleryRWritter galleryRWritter = new GalleryRWritter();
            string path = m_galleryPath + "\\" + galleryInfo.Filename;
            GalleryCollection galleryCollection = galleryInfo.ToGalleryCollection();
            galleryRWritter.WriteGallery(path, galleryCollection);
            return true;
        }

        /// <summary>
        /// Retrieves a list of full file paths for all images in the specified gallery.
        /// Reads the gallery file and constructs full paths based on year/month directory structure.
        /// </summary>
        /// <param name="title">The title of the gallery.</param>
        /// <returns>A list of full file paths to images in the gallery. Returns an empty list if the gallery is empty or not found.</returns>
        public static List<string> getImageFileList(string title)
        {
            bool ret = false;
            GalleryInfo galleryInfo = GetGalleryInfo(title);

            return galleryInfo.ImageList;
        }



        /// <summary>
        /// Gets the dictionary of all loaded galleries keyed by gallery title.
        /// </summary>
        public Dictionary<string, GalleryInfo> GalleryList { get => m_GalleryList; }






        /// <summary>
        /// Internal helper class for reading gallery files and populating gallery information.
        /// </summary>
        internal class GalleryRWritter
        {
            private string m_heading;


            private List<string> m_imageList = new List<string>();

            /// <summary>
            /// Initializes a new instance of the GalleryRWritter class.
            /// </summary>
            public GalleryRWritter() //string rootPath)
            {
                //m_rootPath = rootPath;
            }


            /// <summary>
            /// Reads a gallery file and populates the provided GalleryInfo object.
            /// The first line of the file is treated as the gallery title, subsequent lines are image references.
            /// </summary>
            /// <param name="galleryInfo">The GalleryInfo object to populate with data from the file.</param>
            /// <returns>True if the gallery was read successfully.</returns>
            /// 


            public bool galleryReader(GalleryInfo galleryInfo)
            {
                bool firstLine = true;
                string path = m_galleryPath + "\\" + galleryInfo.Filename;


                GalleryCollection galleryCollection = ReadGallery(path);
                galleryInfo.LoadFromGalleryCollection(galleryCollection);
                /*
                IEnumerable<string> lines = File.ReadLines(path);
                foreach (string line in lines)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        galleryInfo.Title = line;
                        m_GalleryList.Add(galleryInfo.Title, galleryInfo);
                    }
                    else
                    {
                        galleryInfo.ImageList.Add(line);
                    }
                }

                galleryInfo.Size = galleryInfo.ImageList.Count;
                */
                m_GalleryList.Add(galleryInfo.Title, galleryInfo);
                return true;
            }
            public GalleryCollection ReadGallery(string xmlFilePath)
            {
                var serializer = new XmlSerializer(typeof(GalleryCollection));
                using var fileStream = new FileStream(xmlFilePath, FileMode.Open);
                return (GalleryCollection)serializer.Deserialize(fileStream);
            }
            /// <summary>
            /// Writes a GalleryCollection to an XML file.

            /// </summary>
            /// <param name="xmlFilePath">The path where the XML file will be saved.</param>
            /// <param name="galleryCollection">The GalleryCollection to serialize.</param>
            public void WriteGallery(string xmlFilePath, GalleryCollection galleryCollection)
            {
                var serializer = new XmlSerializer(typeof(GalleryCollection));
                using var fileStream = new FileStream(xmlFilePath, FileMode.Create);
                serializer.Serialize(fileStream, galleryCollection);
            }

            /// <summary>
            /// Gets or sets the heading for the gallery.
            /// </summary>
            public string Heading
            {
                get => m_heading; set => m_heading = value;
            }

            /// <summary>
            /// Gets or sets the list of image references for the gallery.
            /// </summary>
            public List<string> ImageList
            {
                get => m_imageList; set => m_imageList = value;
            }

        }
    }


}


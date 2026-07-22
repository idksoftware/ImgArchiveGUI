using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
//using static iabrowserlib.Album;
using iabase;

namespace iabrowserlib
{
    
    
    /// <summary>
    /// Manages album operations including loading, adding, and retrieving album information.
    /// Handles album file I/O operations and maintains an in-memory collection of albums.
    /// </summary>
    internal class AlbumManager
    {
        private static AlbumManager m_instance;
        private static readonly object m_lock = new object();

        /// <summary>
        /// Dictionary storing album information keyed by album title.
        /// </summary>
        private static Dictionary<string, AlbumInfo> m_AlbumList = new Dictionary<string, AlbumInfo>();

        /// <summary>
        /// File system path to the albums directory.
        /// </summary>
        private static string m_albumsPath;

        /// <summary>
        /// File system path to the pictures directory.
        /// </summary>
        private static string m_picturesPath;

        /// <summary>
        /// Gets the singleton instance of the AlbumManager.
        /// </summary>
        public static AlbumManager Instance
        {
            get
            {
                if (m_instance == null)
                {
                    throw new InvalidOperationException("AlbumManager must be initialized before accessing Instance. Call Initialize() first.");
                }
                return m_instance;
            }
        }

        /// <summary>
        /// Initializes the AlbumManager singleton with specified paths.
        /// </summary>
        /// <param name="albumsPath">The file system path where album files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        public static void Initialize(string albumsPath, string picturesPath)
        {
            lock (m_lock)
            {
                if (m_instance == null)
                {
                    m_instance = new AlbumManager(albumsPath, picturesPath);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the AlbumManager class with specified paths.
        /// </summary>
        /// <param name="albumsPath">The file system path where album files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        private AlbumManager(string albumsPath, string picturesPath)
        {
            m_albumsPath = albumsPath;
            m_picturesPath = picturesPath;
        }

        /// <summary>
        /// Loads all albums from the albums directory into the in-memory collection.
        /// Reads each album file and populates album information.
        /// </summary>
        /// <returns>True if albums were loaded successfully; false if the albums directory does not exist.</returns>
        public static bool LoadAlbums()
        {
            AlbumManager.AlbumRWritter albumRWritter = new AlbumManager.AlbumRWritter();
            DirectoryInfo albumDirectoryInfo = new DirectoryInfo(m_albumsPath);
            if (!Directory.Exists(m_albumsPath))
            {
                // error
                return false;
            }
            foreach (FileInfo fileInfo in albumDirectoryInfo.GetFiles("*.xml"))
            {
                AlbumInfo albumInfo = new AlbumInfo(fileInfo.Name, fileInfo.LastWriteTime.ToShortTimeString());
                albumRWritter.albumReader(albumInfo);
                ListViewItem lvi = new ListViewItem(albumRWritter.Heading);
            }
            return true;
        }


        /// <summary>
        /// Adds a new album to the collection with the specified title and description.
        /// Generates a valid filename from the title and stores the album information.
        /// </summary>
        /// <param name="title">The title of the album.</param>
        /// <param name="discription">The description of the album (currently unused).</param>
        /// <returns>True if the album was added successfully.</returns>
 
        public static bool Add(string title, string discription)
        {
            AlbumInfo albumInfo = new AlbumInfo(title);
            string filename = AlbumInfo.MakeValidFileName(title, '_', false);
            albumInfo.Filename = filename;
            m_AlbumList.Add(title, albumInfo);
            return true;
        }

        /// <summary>
        /// Retrieves album information for the specified album title.
        /// </summary>
        /// <param name="name">The title/name of the album to retrieve.</param>
        /// <returns>The AlbumInfo object if found; otherwise null.</returns>
        public static AlbumInfo GetAlbumInfo(string name)
        {
            AlbumInfo albumInfo = null;
            bool ret = m_AlbumList.TryGetValue(name, out albumInfo);

            return albumInfo;
        }

        public static void AddImageToAlbum(string albumTitle, string imagePath)
        {
            AlbumInfo albumInfo = GetAlbumInfo(albumTitle);
            if (albumInfo != null)
            {
                albumInfo.AddImage(imagePath);
                albumInfo.LastUpdated = DateTime.Now.ToShortTimeString();
            }
        }

        /// <summary>
        /// Saves the specified album to an XML file.
        /// </summary>
        /// <param name="albumTitle">The title of the album to save.</param>
        /// <returns>True if the album was saved successfully; false if the album was not found.</returns>
        public static bool SaveAlbum(string albumTitle)
        {
            AlbumInfo albumInfo = GetAlbumInfo(albumTitle);
            if (albumInfo == null)
            {
                return false;
            }

            AlbumRWritter albumRWritter = new AlbumRWritter();
            string path = m_albumsPath + "\\" + albumInfo.Filename;
            AlbumCollection albumCollection = albumInfo.ToAlbumCollection();
            albumRWritter.WriteAlbum(path, albumCollection);
            return true;
        }

        /// <summary>
        /// Retrieves a list of full file paths for all images in the specified album.
        /// Reads the album file and constructs full paths based on year/month directory structure.
        /// </summary>
        /// <param name="title">The title of the album.</param>
        /// <returns>A list of full file paths to images in the album. Returns an empty list if the album is empty or not found.</returns>
        public static List<string> getImageFileList(string title)
        {
            bool ret = false;
            AlbumInfo albumInfo = GetAlbumInfo(title);
            
            return albumInfo.ImageList;
        }



        /// <summary>
        /// Gets the dictionary of all loaded albums keyed by album title.
        /// </summary>
        public Dictionary<string, AlbumInfo> AlbumList { get => m_AlbumList; }

        

        
    

        /// <summary>
        /// Internal helper class for reading album files and populating album information.
        /// </summary>
        internal class AlbumRWritter
        {
            private string m_heading;


            private List<string> m_imageList = new List<string>();

            /// <summary>
            /// Initializes a new instance of the AlbumRWritter class.
            /// </summary>
            public AlbumRWritter() //string rootPath)
            {
                //m_rootPath = rootPath;
            }


            /// <summary>
            /// Reads an album file and populates the provided AlbumInfo object.
            /// The first line of the file is treated as the album title, subsequent lines are image references.
            /// </summary>
            /// <param name="albumInfo">The AlbumInfo object to populate with data from the file.</param>
            /// <returns>True if the album was read successfully.</returns>
            /// 
            

            public bool albumReader(AlbumInfo albumInfo)
            {
                bool firstLine = true;
                string path = m_albumsPath + "\\" + albumInfo.Filename;


                AlbumCollection albumCollection = ReadAlbum(path);
                albumInfo.LoadFromAlbumCollection(albumCollection);
                /*
                IEnumerable<string> lines = File.ReadLines(path);
                foreach (string line in lines)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        albumInfo.Title = line;
                        m_AlbumList.Add(albumInfo.Title, albumInfo);
                    }
                    else
                    {
                        albumInfo.ImageList.Add(line);
                    }
                }

                albumInfo.Size = albumInfo.ImageList.Count;
                */
                m_AlbumList.Add(albumInfo.Title, albumInfo);
                return true;
            }
            public AlbumCollection ReadAlbum(string xmlFilePath)
            {
                var serializer = new XmlSerializer(typeof(AlbumCollection));
                using var fileStream = new FileStream(xmlFilePath, FileMode.Open);
                return (AlbumCollection)serializer.Deserialize(fileStream);
            }
            /// <summary>
            /// Writes an AlbumCollection to an XML file.
            /// </summary>
            /// <param name="xmlFilePath">The path where the XML file will be saved.</param>
            /// <param name="albumCollection">The AlbumCollection to serialize.</param>
            public void WriteAlbum(string xmlFilePath, AlbumCollection albumCollection)
            {
                var serializer = new XmlSerializer(typeof(AlbumCollection));
                using var fileStream = new FileStream(xmlFilePath, FileMode.Create);
                serializer.Serialize(fileStream, albumCollection);
            }

            /// <summary>
            /// Gets or sets the heading for the album.
            /// </summary>
            public string Heading
            {
                get => m_heading; set => m_heading = value;
            }

            /// <summary>
            /// Gets or sets the list of image references for the album.
            /// </summary>
            public List<string> ImageList
            {
                get => m_imageList; set => m_imageList = value;
            }

        }
    }

    
    
   
}


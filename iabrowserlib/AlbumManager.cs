using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using static iabrowserlib.Album;
using iabase;

namespace iabrowserlib
{
    
    /*
    class AlbumInfo
    {


        private string m_title;
        private string m_discription;
        private int m_size;
        private string m_lastUpdated;
        private string m_filename;
        private List<string> m_ImageList = new List<string>();
        private string m_type;
        private string m_label;
        private string m_subject;
        private string m_tags;
        private string m_keywords;
        private string m_comment;
        private string m_author;
        private string m_copyright;
        private TitleImage m_titleImage;

        public AlbumInfo(string title, string discription, int size, string lastUpdated, string filename)
        {
            m_title = title;
            m_discription = discription;
            m_size = size;
            m_lastUpdated = lastUpdated;
            m_filename = filename;
        }

        public AlbumInfo(string title)
        {
            m_title = title;

        }

        public AlbumInfo(string filename, string lastUpdated)
        {
            m_filename = filename;
            m_lastUpdated = lastUpdated;
        }



        public string Title { get => m_title; set => m_title = value; }
        public string Discription { get => m_discription; set => m_discription = value; }
        public int Size { get => m_size; set => m_size = value; }
        public string LastUpdated { get => m_lastUpdated; }
        public string Filename { get => m_filename; set => m_filename = value; }
        public List<string> ImageList { get => m_ImageList; set => m_ImageList = value; }
        public string Type { get => m_type; set => m_type = value; }
        public string Label { get => m_label; set => m_label = value; }
        public string Subject { get => m_subject; set => m_subject = value; }
        public string Tags { get => m_tags; set => m_tags = value; }
        public string Keywords { get => m_keywords; set => m_keywords = value; }
        public string Comment { get => m_comment; set => m_comment = value; }
        public string Author { get => m_author; set => m_author = value; }
        public string Copyright { get => m_copyright; set => m_copyright = value; }
        public TitleImage TitleImage { get => m_titleImage; set => m_titleImage = value; }

        /// <summary>
        /// Loads album data from an AlbumCollection object into this AlbumInfo instance.
        /// </summary>
        /// <param name="albumCollection">The AlbumCollection containing the album data to load.</param>
        public void LoadFromAlbumCollection(AlbumCollection albumCollection)
        {
            if (albumCollection?.Header != null)
            {
                m_title = albumCollection.Header.Title;
                m_discription = albumCollection.Header.Description;
                m_type = albumCollection.Header.Type;
                m_label = albumCollection.Header.Label;
                m_subject = albumCollection.Header.Subject;
                m_tags = albumCollection.Header.Tags;
                m_keywords = albumCollection.Header.Keywords;
                m_comment = albumCollection.Header.Comment;
                m_author = albumCollection.Header.Author;
                m_copyright = albumCollection.Header.Copyright;
                m_titleImage = albumCollection.Header.TitleImage;
            }

            if (albumCollection?.Images != null)
            {
                m_ImageList = new List<string>(albumCollection.Images);
                m_size = m_ImageList.Count;
            }
        }
    }
    */
    /// <summary>
    /// Manages album operations including loading, adding, and retrieving album information.
    /// Handles album file I/O operations and maintains an in-memory collection of albums.
    /// </summary>
    internal class AlbumManager
    {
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
        /// Initializes a new instance of the AlbumManager class with specified paths.
        /// </summary>
        /// <param name="albumsPath">The file system path where album files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        public AlbumManager(string albumsPath, string picturesPath)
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
            string filename = MakeValidFileName(title, '_', false);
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

        static char[] _invalids;

        /// <summary>Replaces characters in <c>text</c> that are not allowed in 
        /// file names with the specified replacement character.</summary>
        /// <param name="text">Text to make into a valid filename. The same string is returned if it is valid already.</param>
        /// <param name="replacement">Replacement character, or null to simply remove bad characters.</param>
        /// <param name="fancy">Whether to replace quotes and slashes with the non-ASCII characters " and ⁄.</param>
        /// <returns>A string that can be used as a filename. If the output string would otherwise be empty, returns "_".</returns>
        public static string MakeValidFileName(string text, char? replacement = '_', bool fancy = true)
        {
            StringBuilder sb = new StringBuilder(text.Length);
            var invalids = _invalids ?? (_invalids = Path.GetInvalidFileNameChars());
            bool changed = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (invalids.Contains(c))
                {
                    changed = true;
                    var repl = replacement ?? '\0';
                    if (fancy)
                    {
                        if (c == '"') repl = '”'; // U+201D right double quotation mark
                        else if (c == '\'') repl = '’'; // U+2019 right single quotation mark
                        else if (c == '/') repl = '⁄'; // U+2044 fraction slash
                    }
                    if (repl != '\0')
                        sb.Append(repl);
                }
                else
                {
                    sb.Append(c);
                }
            }
            if (sb.Length == 0)
                return "_";
            return changed ? sb.ToString() : text;
        }

    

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

    
    /*
    [XmlRoot("Collection")]
    public class AlbumCollection
    {
        [XmlElement("Header")]
        public AlbumHeader Header { get; set; }

        [XmlArray("Contents")]
        [XmlArrayItem("image")]
        public List<string> Images { get; set; } = new();
    }

    

    public class AlbumHeader
    {
        [XmlElement("Type")]
        public string Type { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("Label")]
        public string Label { get; set; }

        [XmlElement("Title")]
        public string Title { get; set; }

        [XmlElement("Subject")]
        public string Subject { get; set; }

        [XmlElement("Tags")]
        public string Tags { get; set; }

        [XmlElement("Keywords")]
        public string Keywords { get; set; }

        [XmlElement("Comment")]
        public string Comment { get; set; }

        [XmlElement("Author")]
        public string Author { get; set; }

        [XmlElement("Copyright")]
        public string Copyright { get; set; }

        [XmlElement("TitleImage")]
        public TitleImage TitleImage { get; set; }
    }

    
    public class TitleImage
    {
        [XmlElement("Path")]
        public string Path { get; set; }

        [XmlElement("Title")]
        public string Title { get; set; }
    }
    */
   
}


using iabase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace iabrowserlib
{
    internal class FindManager
    {
        private static FindManager m_instance;
        private static readonly object m_lock = new object();

        /// <summary>
        /// Dictionary storing find information keyed by find title.
        /// </summary>
        private static Dictionary<string, FindInfo> m_FindList = new Dictionary<string, FindInfo>();

        /// <summary>
        /// File system path to the finds directory.
        /// </summary>
        private static string m_findsPath;

        /// <summary>
        /// File system path to the pictures directory.
        /// </summary>
        private static string m_picturesPath;

        /// <summary>
        /// Gets the singleton instance of the FindManager.
        /// </summary>
        public static FindManager Instance
        {
            get
            {
                if (m_instance == null)
                {
                    throw new InvalidOperationException("FindManager must be initialized before accessing Instance. Call Initialize() first.");
                }
                return m_instance;
            }
        }

        /// <summary>
        /// Initializes the FindManager singleton with specified paths.
        /// </summary>
        /// <param name="findsPath">The file system path where find files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        public static void Initialize(string findsPath, string picturesPath)
        {
            lock (m_lock)
            {
                if (m_instance == null)
                {
                    m_instance = new FindManager(findsPath, picturesPath);
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the FindManager class with specified paths.
        /// </summary>
        /// <param name="findsPath">The file system path where find files are stored.</param>
        /// <param name="picturesPath">The file system path where picture files are stored.</param>
        private FindManager(string findsPath, string picturesPath)
        {
            m_findsPath = findsPath;
            m_picturesPath = picturesPath;
        }

        /// <summary>
        /// Loads all finds from the finds directory into the in-memory collection.
        /// Reads each find file and populates find information.
        /// </summary>
        /// <returns>True if finds were loaded successfully; false if the finds directory does not exist.</returns>
        public static bool LoadFinds()
        {
            FindManager.FindRWritter findRWritter = new FindManager.FindRWritter();
            DirectoryInfo findDirectoryInfo = new DirectoryInfo(m_findsPath);
            if (!Directory.Exists(m_findsPath))
            {
                // error
                return false;
            }
            foreach (FileInfo fileInfo in findDirectoryInfo.GetFiles("*.xml"))
            {
                FindInfo findInfo = new FindInfo(fileInfo.Name, fileInfo.LastWriteTime.ToShortTimeString());
                findRWritter.findReader(findInfo);
                ListViewItem lvi = new ListViewItem(findRWritter.Heading);
            }
            return true;
        }


        /// <summary>
        /// Adds a new find to the collection with the specified title and description.
        /// Generates a valid filename from the title and stores the find information.
        /// </summary>
        /// <param name="title">The title of the find.</param>
        /// <param name="discription">The description of the find (currently unused).</param>
        /// <returns>True if the find was added successfully.</returns>

        public static bool Add(string title, string discription)
        {
            FindInfo findInfo = new FindInfo(title);
            string filename = FindInfo.MakeValidFileName(title, '_', false);
            findInfo.Filename = filename;
            m_FindList.Add(title, findInfo);
            return true;
        }

        /// <summary>
        /// Retrieves find information for the specified find title.
        /// </summary>
        /// <param name="name">The title/name of the find to retrieve.</param>
        /// <returns>The FindInfo object if found; otherwise null.</returns>
        public static FindInfo GetFindInfo(string name)
        {
            FindInfo findInfo = null;
            bool ret = m_FindList.TryGetValue(name, out findInfo);

            return findInfo;
        }

        public static void AddImageToFind(string findTitle, string imagePath)
        {
            FindInfo findInfo = GetFindInfo(findTitle);
            if (findInfo != null)
            {
                findInfo.AddImage(imagePath);
                findInfo.LastUpdated = DateTime.Now.ToShortTimeString();
            }
        }

        /// <summary>
        /// Saves the specified find to an XML file.
        /// </summary>
        /// <param name="findTitle">The title of the find to save.</param>
        /// <returns>True if the find was saved successfully; false if the find was not found.</returns>
        public static bool SaveFind(string findTitle)
        {
            FindInfo findInfo = GetFindInfo(findTitle);
            if (findInfo == null)
            {
                return false;
            }

            FindRWritter findRWritter = new FindRWritter();
            string path = m_findsPath + "\\" + findInfo.Filename;
            FindCollection findCollection = findInfo.ToFindCollection();
            findRWritter.WriteFind(path, findCollection);
            return true;
        }

        /// <summary>
        /// Retrieves a list of full file paths for all images in the specified find.
        /// Reads the find file and constructs full paths based on year/month directory structure.
        /// </summary>
        /// <param name="title">The title of the find.</param>
        /// <returns>A list of full file paths to images in the find. Returns an empty list if the find is empty or not found.</returns>
        public static List<string> getImageFileList(string title)
        {
            bool ret = false;
            FindInfo findInfo = GetFindInfo(title);

            return findInfo.ImageList;
        }



        /// <summary>
        /// Gets the dictionary of all loaded finds keyed by find title.
        /// </summary>
        public Dictionary<string, FindInfo> FindList { get => m_FindList; }






        /// <summary>
        /// Internal helper class for reading find files and populating find information.
        /// </summary>
        internal class FindRWritter
        {
            private string m_heading;


            private List<string> m_imageList = new List<string>();

            /// <summary>
            /// Initializes a new instance of the FindRWritter class.
            /// </summary>
            public FindRWritter() //string rootPath)
            {
                //m_rootPath = rootPath;
            }


            /// <summary>
            /// Reads an find file and populates the provided FindInfo object.
            /// The first line of the file is treated as the find title, subsequent lines are image references.
            /// </summary>
            /// <param name="findInfo">The FindInfo object to populate with data from the file.</param>
            /// <returns>True if the find was read successfully.</returns>
            /// 


            public bool findReader(FindInfo findInfo)
            {
                bool firstLine = true;
                string path = m_findsPath + "\\" + findInfo.Filename;


                FindCollection findCollection = ReadFind(path);
                findInfo.LoadFromFindCollection(findCollection);
                /*
                IEnumerable<string> lines = File.ReadLines(path);
                foreach (string line in lines)
                {
                    if (firstLine)
                    {
                        firstLine = false;
                        findInfo.Title = line;
                        m_FindList.Add(findInfo.Title, findInfo);
                    }
                    else
                    {
                        findInfo.ImageList.Add(line);
                    }
                }

                findInfo.Size = findInfo.ImageList.Count;
                */
                m_FindList.Add(findInfo.Title, findInfo);
                return true;
            }
            public FindCollection ReadFind(string xmlFilePath)
            {
                var serializer = new XmlSerializer(typeof(FindCollection));
                using var fileStream = new FileStream(xmlFilePath, FileMode.Open);
                return (FindCollection)serializer.Deserialize(fileStream);
            }
            /// <summary>
            /// Writes an FindCollection to an XML file.
            /// </summary>
            /// <param name="xmlFilePath">The path where the XML file will be saved.</param>
            /// <param name="findCollection">The FindCollection to serialize.</param>
            public void WriteFind(string xmlFilePath, FindCollection findCollection)
            {
                var serializer = new XmlSerializer(typeof(FindCollection));
                using var fileStream = new FileStream(xmlFilePath, FileMode.Create);
                serializer.Serialize(fileStream, findCollection);
            }

            /// <summary>
            /// Gets or sets the heading for the find.
            /// </summary>
            public string Heading
            {
                get => m_heading; set => m_heading = value;
            }

            /// <summary>
            /// Gets or sets the list of image references for the find.
            /// </summary>
            public List<string> ImageList
            {
                get => m_imageList; set => m_imageList = value;
            }

        }
    }
}

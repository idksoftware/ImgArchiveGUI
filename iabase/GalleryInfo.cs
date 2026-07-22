using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace iabase
{
    public class GalleryInfo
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
        private GalleryTitleImage m_titleImage;

        public GalleryInfo(string title, string discription, int size, string lastUpdated, string filename)
        {
            m_title = title;
            m_discription = discription;
            m_size = size;
            m_lastUpdated = lastUpdated;
            m_filename = filename;
        }

        public GalleryInfo(string title)
        {
            m_title = title;

        }

        public GalleryInfo(string filename, string lastUpdated)
        {
            m_filename = filename;
            m_lastUpdated = lastUpdated;
        }

        public GalleryInfo()
        {
            // used for new Gallery
        }

        public string Title { get => m_title; set => m_title = value; }
        public string Discription { get => m_discription; set => m_discription = value; }
        public int Size { get => m_ImageList.Count; }
        public string LastUpdated { get => m_lastUpdated; set => m_lastUpdated = value; }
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
        public GalleryTitleImage TitleImage { get => m_titleImage; set => m_titleImage = value; }

        /// <summary>
        /// Loads gallery data from a GalleryCollection object into this GalleryInfo instance.
        /// </summary>
        /// <param name="galleryCollection">The GalleryCollection containing the gallery data to load.</param>
        public void LoadFromGalleryCollection(GalleryCollection galleryCollection)
        {
            if (galleryCollection?.Header != null)
            {
                m_title = galleryCollection.Header.Title;
                m_discription = galleryCollection.Header.Description;
                m_type = galleryCollection.Header.Type;
                m_label = galleryCollection.Header.Label;
                m_subject = galleryCollection.Header.Subject;
                m_tags = galleryCollection.Header.Tags;
                m_keywords = galleryCollection.Header.Keywords;
                m_comment = galleryCollection.Header.Comment;
                m_author = galleryCollection.Header.Author;
                m_copyright = galleryCollection.Header.Copyright;
                m_titleImage = galleryCollection.Header.TitleImage;
            }

            if (galleryCollection?.Images != null)
            {
                m_ImageList = new List<string>(galleryCollection.Images);
                m_size = m_ImageList.Count;
            }
        }
        public GalleryCollection ToGalleryCollection()
        {
            var galleryCollection = new GalleryCollection
            {
                Header = new GalleryHeader
                {
                    Title = m_title,
                    Description = m_discription,
                    Type = m_type,
                    Label = m_label,
                    Subject = m_subject,
                    Tags = m_tags,
                    Keywords = m_keywords,
                    Comment = m_comment,
                    Author = m_author,
                    Copyright = m_copyright,
                    TitleImage = m_titleImage
                }
            };

            if (m_ImageList != null)
            {
                galleryCollection.Images = new List<string>(m_ImageList);
            }

            return galleryCollection;

        }

        public void UpdateFromGalleryCollection(GalleryCollection galleryCollection)
        {
            if (galleryCollection?.Header != null)
            {
                m_title = galleryCollection.Header.Title;
                m_discription = galleryCollection.Header.Description;
                m_type = galleryCollection.Header.Type;
                m_label = galleryCollection.Header.Label;
                m_subject = galleryCollection.Header.Subject;
                m_tags = galleryCollection.Header.Tags;
                m_keywords = galleryCollection.Header.Keywords;
                m_comment = galleryCollection.Header.Comment;
                m_author = galleryCollection.Header.Author;
                m_copyright = galleryCollection.Header.Copyright;
                m_titleImage = galleryCollection.Header.TitleImage;
            }
            if (galleryCollection?.Images != null)
            {
                m_ImageList = new List<string>(galleryCollection.Images);
                m_size = m_ImageList.Count;
            }
        }

        public bool saveToXml(string filePath)
        {
            try
            {
                var galleryCollection = ToGalleryCollection();
                var serializer = new XmlSerializer(typeof(GalleryCollection));
                using (var writer = new StreamWriter(filePath))
                {
                    serializer.Serialize(writer, galleryCollection);
                }
                return true;
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error)
                Console.WriteLine($"Error saving to XML: {ex.Message}");
                return false;
            }
        }

        /// <summary>Replaces characters in <c>text</c> that are not allowed in 
        /// file names with the specified replacement character.</summary>
        /// <param name="text">Text to make into a valid filename. The same string is returned if it is valid already.</param>
        /// <param name="replacement">Replacement character, or null to simply remove bad characters.</param>
        /// <param name="fancy">Whether to replace quotes and slashes with the non-ASCII characters " and ⁄.</param>
        /// <returns>A string that can be used as a filename. If the output string would otherwise be empty, returns "_".</returns>
        /// 
        static char[] _invalids;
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
        /// Adds an image to the collection if it doesn't already exist.
        /// </summary>
        /// <param name="imagePath">The path or name of the image to add.</param>
        /// <returns>True if the image was added; false if it was a duplicate or invalid.</returns>
        public bool AddImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return false;

            if (m_ImageList.Contains(imagePath))
                return false;

            m_ImageList.Add(imagePath);
            m_size = m_ImageList.Count;
            return true;
        }

    }

    [XmlRoot("Collection")]
    public class GalleryCollection
    {
        [XmlElement("Header")]
        public GalleryHeader Header { get; set; }

        [XmlArray("Contents")]
        [XmlArrayItem("image")]
        public List<string> Images { get; set; } = new();
    }

    public class GalleryHeader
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
        public GalleryTitleImage TitleImage { get; set; }
    }


    public class GalleryTitleImage
    {
        [XmlElement("Path")]
        public string Path { get; set; }

        [XmlElement("Title")]
        public string Title { get; set; }
    }
}

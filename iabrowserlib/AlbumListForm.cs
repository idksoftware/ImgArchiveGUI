using iabase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iabrowserlib
{
    public partial class AlbumListForm : Form
    {
        public AlbumInfo SelectedAlbum { get; private set; }

        public AlbumListForm()
        {
            InitializeComponent();
            AlbumListBox.SelectedIndexChanged += AlbumListBox_SelectedIndexChanged;
        }

        private void AlbumListForm_Load(object sender, EventArgs e)
        {
            LoadAlbums();
        }

        private void LoadAlbums()
        {
            AlbumListBox.Items.Clear();
            
            var albumManager = AlbumManager.Instance;
            var albums = albumManager.AlbumList.Values;
            
            AlbumListBox.DisplayMember = "Title";
            foreach (var album in albums)
            {
                AlbumListBox.Items.Add(album);
            }
        }

        private void AlbumListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectedAlbum = AlbumListBox.SelectedItem as AlbumInfo;
        }
    }
}

namespace iabrowserlib
{
    partial class MainBrowserForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainBrowserForm));
            tabControlMain = new TabControl();
            contextMenuStripAlbumList = new ContextMenuStrip(components);
            toolStripMenuItemAlbumListDetails = new ToolStripMenuItem();
            tabPageCameraRoll = new TabPage();
            splitContainer2 = new SplitContainer();
            treeViewPictures = new TreeView();
            contextMenuPicuresTree = new ContextMenuStrip(components);
            Explorer = new ToolStripMenuItem();
            StateImageList = new ImageList(components);
            listViewPictures = new ListView();
            columnHeaderName = new ColumnHeader();
            columnHeaderModified = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            contextMenuStripPictures = new ContextMenuStrip(components);
            toolStripMenuItemExplorer = new ToolStripMenuItem();
            ToolStripMenuItemProperties = new ToolStripMenuItem();
            toolStripMenuItemPreview = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            checkInOutToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItemExport = new ToolStripMenuItem();
            tabPageAlbums = new TabPage();
            splitContainer1 = new SplitContainer();
            listViewAlbum = new ListView();
            columnHeaderTitle = new ColumnHeader();
            columnHeaderNumberOfImages = new ColumnHeader();
            columnHeaderDateUpdated = new ColumnHeader();
            listViewAlbumImages = new ListView();
            columnHeaderAlbumImageName = new ColumnHeader();
            columnHeaderAlbumImageDateModified = new ColumnHeader();
            columnHeaderAlbumImagetype = new ColumnHeader();
            columnHeaderAlbumImageSize = new ColumnHeader();
            contextMenuStripAlbumImages = new ContextMenuStrip(components);
            toolStripMenuItemDeleteItems = new ToolStripMenuItem();
            imageListAlbumLarge = new ImageList(components);
            tabPageGalleries = new TabPage();
            splitContainer3 = new SplitContainer();
            listViewGalleries = new ListView();
            columnHeaderTitleGallery = new ColumnHeader();
            columnHeaderGallerySize = new ColumnHeader();
            columnHeaderGalleryDateUpdated = new ColumnHeader();
            listViewGalleriesImages = new ListView();
            imageListPicturesLarge = new ImageList(components);
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItemNew = new ToolStripMenuItem();
            toolStripMenuItemAddAlbum = new ToolStripMenuItem();
            toolStripMenuItemNewGallery = new ToolStripMenuItem();
            toolStripMenuItemSave = new ToolStripMenuItem();
            quitToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            largeIconToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            toolStripMenuItemCheckBox = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            toolStripMenuItemAlbumAction = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItemAlbumCurrent = new ToolStripMenuItem();
            toolStripMenuItemAlbumOther = new ToolStripMenuItem();
            actionsToolStripMenuItem = new ToolStripMenuItem();
            importImagesToolStripMenuItemImport = new ToolStripMenuItem();
            exportToolStripMenuItemExport = new ToolStripMenuItem();
            getToolStripMenuItemGet = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            findToolStripMenuItemFind = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            checkinToolStripMenuItemCheckIn = new ToolStripMenuItem();
            checkoutToolStripMenuItemCheckout = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            statusStripBottom = new StatusStrip();
            toolStripStatusLabelCurrentPath = new ToolStripStatusLabel();
            toolStripStatusCurrentPath = new ToolStripStatusLabel();
            toolStripStatusCurrentAlbum = new ToolStripStatusLabel();
            toolStripStatusCurrentGallery = new ToolStripStatusLabel();
            tabControlMain.SuspendLayout();
            contextMenuStripAlbumList.SuspendLayout();
            tabPageCameraRoll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            contextMenuPicuresTree.SuspendLayout();
            contextMenuStripPictures.SuspendLayout();
            tabPageAlbums.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            contextMenuStripAlbumImages.SuspendLayout();
            tabPageGalleries.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            menuStrip1.SuspendLayout();
            statusStripBottom.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.ContextMenuStrip = contextMenuStripAlbumList;
            tabControlMain.Controls.Add(tabPageCameraRoll);
            tabControlMain.Controls.Add(tabPageAlbums);
            tabControlMain.Controls.Add(tabPageGalleries);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 30);
            tabControlMain.Margin = new Padding(4);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(989, 813);
            tabControlMain.TabIndex = 0;
            tabControlMain.SelectedIndexChanged += tabControlMain_SelectedIndexChanged;
            // 
            // contextMenuStripAlbumList
            // 
            contextMenuStripAlbumList.ImageScalingSize = new Size(20, 20);
            contextMenuStripAlbumList.Items.AddRange(new ToolStripItem[] { toolStripMenuItemAlbumListDetails });
            contextMenuStripAlbumList.Name = "contextMenuStripAlbumList";
            contextMenuStripAlbumList.Size = new Size(125, 28);
            // 
            // toolStripMenuItemAlbumListDetails
            // 
            toolStripMenuItemAlbumListDetails.Name = "toolStripMenuItemAlbumListDetails";
            toolStripMenuItemAlbumListDetails.Size = new Size(124, 24);
            toolStripMenuItemAlbumListDetails.Text = "Details";
            toolStripMenuItemAlbumListDetails.Click += toolStripMenuItemAlbumListDetails_Click;
            // 
            // tabPageCameraRoll
            // 
            tabPageCameraRoll.Controls.Add(splitContainer2);
            tabPageCameraRoll.Location = new Point(4, 29);
            tabPageCameraRoll.Margin = new Padding(4);
            tabPageCameraRoll.Name = "tabPageCameraRoll";
            tabPageCameraRoll.Padding = new Padding(4);
            tabPageCameraRoll.Size = new Size(981, 780);
            tabPageCameraRoll.TabIndex = 0;
            tabPageCameraRoll.Text = "Camera Roll";
            tabPageCameraRoll.UseVisualStyleBackColor = true;
            tabPageCameraRoll.Click += tabPage1_Click;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(4, 4);
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(treeViewPictures);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(listViewPictures);
            splitContainer2.Size = new Size(973, 772);
            splitContainer2.SplitterDistance = 355;
            splitContainer2.SplitterWidth = 3;
            splitContainer2.TabIndex = 2;
            // 
            // treeViewPictures
            // 
            treeViewPictures.BackColor = SystemColors.WindowFrame;
            treeViewPictures.ContextMenuStrip = contextMenuPicuresTree;
            treeViewPictures.Dock = DockStyle.Fill;
            treeViewPictures.ForeColor = SystemColors.ControlLightLight;
            treeViewPictures.Location = new Point(0, 0);
            treeViewPictures.Margin = new Padding(4);
            treeViewPictures.Name = "treeViewPictures";
            treeViewPictures.Size = new Size(355, 772);
            treeViewPictures.StateImageList = StateImageList;
            treeViewPictures.TabIndex = 0;
            treeViewPictures.AfterSelect += treeViewPictures_AfterSelect;
            // 
            // contextMenuPicuresTree
            // 
            contextMenuPicuresTree.ImageScalingSize = new Size(24, 24);
            contextMenuPicuresTree.Items.AddRange(new ToolStripItem[] { Explorer });
            contextMenuPicuresTree.Name = "contextMenuPicuresTree";
            contextMenuPicuresTree.Size = new Size(134, 28);
            // 
            // Explorer
            // 
            Explorer.Name = "Explorer";
            Explorer.Size = new Size(133, 24);
            Explorer.Text = "Explorer";
            Explorer.Click += Explorer_Click;
            // 
            // StateImageList
            // 
            StateImageList.ColorDepth = ColorDepth.Depth32Bit;
            StateImageList.ImageStream = (ImageListStreamer)resources.GetObject("StateImageList.ImageStream");
            StateImageList.TransparentColor = Color.Transparent;
            StateImageList.Images.SetKeyName(0, "");
            StateImageList.Images.SetKeyName(1, "");
            // 
            // listViewPictures
            // 
            listViewPictures.BackColor = SystemColors.WindowFrame;
            listViewPictures.CheckBoxes = true;
            listViewPictures.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderModified, columnHeaderType, columnHeaderSize });
            listViewPictures.ContextMenuStrip = contextMenuStripPictures;
            listViewPictures.Dock = DockStyle.Fill;
            listViewPictures.ForeColor = SystemColors.ControlLightLight;
            listViewPictures.FullRowSelect = true;
            listViewPictures.Location = new Point(0, 0);
            listViewPictures.Margin = new Padding(4);
            listViewPictures.Name = "listViewPictures";
            listViewPictures.ShowItemToolTips = true;
            listViewPictures.Size = new Size(615, 772);
            listViewPictures.TabIndex = 1;
            listViewPictures.TileSize = new Size(1000, 1000);
            listViewPictures.UseCompatibleStateImageBehavior = false;
            listViewPictures.View = View.Details;
            listViewPictures.SelectedIndexChanged += listViewPictures_SelectedIndexChanged;
            listViewPictures.MouseClick += listViewPictures_MouseClick;
            // 
            // columnHeaderName
            // 
            columnHeaderName.Text = "Name";
            columnHeaderName.Width = 250;
            // 
            // columnHeaderModified
            // 
            columnHeaderModified.Text = "Date Modified";
            columnHeaderModified.Width = 150;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Type";
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Size";
            columnHeaderSize.Width = 100;
            // 
            // contextMenuStripPictures
            // 
            contextMenuStripPictures.ImageScalingSize = new Size(24, 24);
            contextMenuStripPictures.Items.AddRange(new ToolStripItem[] { toolStripMenuItemExplorer, ToolStripMenuItemProperties, toolStripMenuItemPreview, toolStripSeparator1, checkInOutToolStripMenuItem, toolStripMenuItemExport });
            contextMenuStripPictures.Name = "contextMenuStripPictures";
            contextMenuStripPictures.Size = new Size(164, 130);
            contextMenuStripPictures.Text = "Explorer";
            contextMenuStripPictures.Opening += contextMenuStripPictures_Opening;
            contextMenuStripPictures.ItemClicked += contextMenuStripPictures_ItemClicked;
            // 
            // toolStripMenuItemExplorer
            // 
            toolStripMenuItemExplorer.Name = "toolStripMenuItemExplorer";
            toolStripMenuItemExplorer.Size = new Size(163, 24);
            toolStripMenuItemExplorer.Text = "Explorer";
            toolStripMenuItemExplorer.Click += toolStripMenuItemExplorer_Click;
            // 
            // ToolStripMenuItemProperties
            // 
            ToolStripMenuItemProperties.Name = "ToolStripMenuItemProperties";
            ToolStripMenuItemProperties.Size = new Size(163, 24);
            ToolStripMenuItemProperties.Text = "Properties";
            // 
            // toolStripMenuItemPreview
            // 
            toolStripMenuItemPreview.Name = "toolStripMenuItemPreview";
            toolStripMenuItemPreview.Size = new Size(163, 24);
            toolStripMenuItemPreview.Text = "Preview";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(160, 6);
            // 
            // checkInOutToolStripMenuItem
            // 
            checkInOutToolStripMenuItem.Name = "checkInOutToolStripMenuItem";
            checkInOutToolStripMenuItem.Size = new Size(163, 24);
            checkInOutToolStripMenuItem.Text = "Check In/Out";
            // 
            // toolStripMenuItemExport
            // 
            toolStripMenuItemExport.Name = "toolStripMenuItemExport";
            toolStripMenuItemExport.Size = new Size(163, 24);
            toolStripMenuItemExport.Text = "Export";
            // 
            // tabPageAlbums
            // 
            tabPageAlbums.Controls.Add(splitContainer1);
            tabPageAlbums.Location = new Point(4, 29);
            tabPageAlbums.Margin = new Padding(4);
            tabPageAlbums.Name = "tabPageAlbums";
            tabPageAlbums.Padding = new Padding(4);
            tabPageAlbums.Size = new Size(981, 780);
            tabPageAlbums.TabIndex = 1;
            tabPageAlbums.Text = "Albums";
            tabPageAlbums.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(4, 4);
            splitContainer1.Margin = new Padding(1);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(listViewAlbum);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(listViewAlbumImages);
            splitContainer1.Size = new Size(973, 772);
            splitContainer1.SplitterDistance = 321;
            splitContainer1.SplitterWidth = 3;
            splitContainer1.TabIndex = 0;
            // 
            // listViewAlbum
            // 
            listViewAlbum.AllowColumnReorder = true;
            listViewAlbum.BackColor = SystemColors.GrayText;
            listViewAlbum.Columns.AddRange(new ColumnHeader[] { columnHeaderTitle, columnHeaderNumberOfImages, columnHeaderDateUpdated });
            listViewAlbum.Dock = DockStyle.Fill;
            listViewAlbum.ForeColor = SystemColors.HighlightText;
            listViewAlbum.Location = new Point(0, 0);
            listViewAlbum.Margin = new Padding(1);
            listViewAlbum.Name = "listViewAlbum";
            listViewAlbum.Size = new Size(321, 772);
            listViewAlbum.TabIndex = 0;
            listViewAlbum.UseCompatibleStateImageBehavior = false;
            listViewAlbum.View = View.Details;
            listViewAlbum.ItemSelectionChanged += listViewAlbum_ItemSelectionChanged;
            listViewAlbum.SelectedIndexChanged += listViewAlbum_SelectedIndexChanged;
            // 
            // columnHeaderTitle
            // 
            columnHeaderTitle.Text = "Title";
            columnHeaderTitle.Width = 150;
            // 
            // columnHeaderNumberOfImages
            // 
            columnHeaderNumberOfImages.Text = "Size";
            columnHeaderNumberOfImages.Width = 80;
            // 
            // columnHeaderDateUpdated
            // 
            columnHeaderDateUpdated.Text = "Updated";
            columnHeaderDateUpdated.Width = 100;
            // 
            // listViewAlbumImages
            // 
            listViewAlbumImages.BackColor = SystemColors.WindowFrame;
            listViewAlbumImages.CheckBoxes = true;
            listViewAlbumImages.Columns.AddRange(new ColumnHeader[] { columnHeaderAlbumImageName, columnHeaderAlbumImageDateModified, columnHeaderAlbumImagetype, columnHeaderAlbumImageSize });
            listViewAlbumImages.ContextMenuStrip = contextMenuStripAlbumImages;
            listViewAlbumImages.Dock = DockStyle.Fill;
            listViewAlbumImages.ForeColor = SystemColors.HighlightText;
            listViewAlbumImages.LargeImageList = imageListAlbumLarge;
            listViewAlbumImages.Location = new Point(0, 0);
            listViewAlbumImages.Margin = new Padding(1);
            listViewAlbumImages.Name = "listViewAlbumImages";
            listViewAlbumImages.Size = new Size(649, 772);
            listViewAlbumImages.TabIndex = 0;
            listViewAlbumImages.UseCompatibleStateImageBehavior = false;
            listViewAlbumImages.View = View.Details;
            // 
            // columnHeaderAlbumImageName
            // 
            columnHeaderAlbumImageName.Text = "Name";
            // 
            // columnHeaderAlbumImageDateModified
            // 
            columnHeaderAlbumImageDateModified.Text = "Date Modified";
            // 
            // columnHeaderAlbumImagetype
            // 
            columnHeaderAlbumImagetype.Text = "type";
            // 
            // columnHeaderAlbumImageSize
            // 
            columnHeaderAlbumImageSize.Text = "Size";
            // 
            // contextMenuStripAlbumImages
            // 
            contextMenuStripAlbumImages.ImageScalingSize = new Size(20, 20);
            contextMenuStripAlbumImages.Items.AddRange(new ToolStripItem[] { toolStripMenuItemDeleteItems });
            contextMenuStripAlbumImages.Name = "contextMenuStripAlbumImages";
            contextMenuStripAlbumImages.Size = new Size(123, 28);
            // 
            // toolStripMenuItemDeleteItems
            // 
            toolStripMenuItemDeleteItems.Name = "toolStripMenuItemDeleteItems";
            toolStripMenuItemDeleteItems.Size = new Size(122, 24);
            toolStripMenuItemDeleteItems.Text = "Delete";
            toolStripMenuItemDeleteItems.Click += toolStripMenuItemDeleteItems_Click;
            // 
            // imageListAlbumLarge
            // 
            imageListAlbumLarge.ColorDepth = ColorDepth.Depth24Bit;
            imageListAlbumLarge.ImageSize = new Size(320, 320);
            imageListAlbumLarge.TransparentColor = Color.Transparent;
            // 
            // tabPageGalleries
            // 
            tabPageGalleries.Controls.Add(splitContainer3);
            tabPageGalleries.Location = new Point(4, 29);
            tabPageGalleries.Margin = new Padding(1);
            tabPageGalleries.Name = "tabPageGalleries";
            tabPageGalleries.Size = new Size(981, 780);
            tabPageGalleries.TabIndex = 2;
            tabPageGalleries.Text = "Galleries";
            tabPageGalleries.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Margin = new Padding(1);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(listViewGalleries);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(listViewGalleriesImages);
            splitContainer3.Size = new Size(981, 780);
            splitContainer3.SplitterDistance = 325;
            splitContainer3.SplitterWidth = 3;
            splitContainer3.TabIndex = 0;
            // 
            // listViewGalleries
            // 
            listViewGalleries.BackColor = SystemColors.GrayText;
            listViewGalleries.Columns.AddRange(new ColumnHeader[] { columnHeaderTitleGallery, columnHeaderGallerySize, columnHeaderGalleryDateUpdated });
            listViewGalleries.Dock = DockStyle.Fill;
            listViewGalleries.ForeColor = SystemColors.InfoText;
            listViewGalleries.Location = new Point(0, 0);
            listViewGalleries.Name = "listViewGalleries";
            listViewGalleries.Size = new Size(325, 780);
            listViewGalleries.TabIndex = 0;
            listViewGalleries.UseCompatibleStateImageBehavior = false;
            listViewGalleries.View = View.Details;
            // 
            // columnHeaderTitleGallery
            // 
            columnHeaderTitleGallery.Text = "Title";
            // 
            // columnHeaderGallerySize
            // 
            columnHeaderGallerySize.Text = "Size";
            // 
            // columnHeaderGalleryDateUpdated
            // 
            columnHeaderGalleryDateUpdated.Text = "Date Updated";
            // 
            // listViewGalleriesImages
            // 
            listViewGalleriesImages.BackColor = SystemColors.InfoText;
            listViewGalleriesImages.Dock = DockStyle.Fill;
            listViewGalleriesImages.ForeColor = SystemColors.HighlightText;
            listViewGalleriesImages.Location = new Point(0, 0);
            listViewGalleriesImages.Name = "listViewGalleriesImages";
            listViewGalleriesImages.Size = new Size(653, 780);
            listViewGalleriesImages.TabIndex = 0;
            listViewGalleriesImages.UseCompatibleStateImageBehavior = false;
            // 
            // imageListPicturesLarge
            // 
            imageListPicturesLarge.ColorDepth = ColorDepth.Depth24Bit;
            imageListPicturesLarge.ImageSize = new Size(320, 320);
            imageListPicturesLarge.TransparentColor = Color.Transparent;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, viewToolStripMenuItem, toolStripMenuItemAlbumAction, actionsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(989, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemNew, toolStripMenuItemSave, quitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // toolStripMenuItemNew
            // 
            toolStripMenuItemNew.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAddAlbum, toolStripMenuItemNewGallery });
            toolStripMenuItemNew.Name = "toolStripMenuItemNew";
            toolStripMenuItemNew.Size = new Size(123, 26);
            toolStripMenuItemNew.Text = "New";
            // 
            // toolStripMenuItemAddAlbum
            // 
            toolStripMenuItemAddAlbum.Name = "toolStripMenuItemAddAlbum";
            toolStripMenuItemAddAlbum.Size = new Size(138, 26);
            toolStripMenuItemAddAlbum.Text = "Album";
            toolStripMenuItemAddAlbum.Click += toolStripMenuItemAddAlbum_Click;
            // 
            // toolStripMenuItemNewGallery
            // 
            toolStripMenuItemNewGallery.Name = "toolStripMenuItemNewGallery";
            toolStripMenuItemNewGallery.Size = new Size(138, 26);
            toolStripMenuItemNewGallery.Text = "Gallery";
            // 
            // toolStripMenuItemSave
            // 
            toolStripMenuItemSave.Name = "toolStripMenuItemSave";
            toolStripMenuItemSave.Size = new Size(123, 26);
            toolStripMenuItemSave.Text = "Save";
            // 
            // quitToolStripMenuItem
            // 
            quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            quitToolStripMenuItem.Size = new Size(123, 26);
            quitToolStripMenuItem.Text = "Quit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { largeIconToolStripMenuItem, detailsToolStripMenuItem, toolStripSeparator2, toolStripMenuItemCheckBox, toolStripSeparator3 });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(55, 24);
            viewToolStripMenuItem.Text = "View";
            // 
            // largeIconToolStripMenuItem
            // 
            largeIconToolStripMenuItem.Name = "largeIconToolStripMenuItem";
            largeIconToolStripMenuItem.Size = new Size(196, 26);
            largeIconToolStripMenuItem.Text = "Thumbnails";
            largeIconToolStripMenuItem.Click += largeIconToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(196, 26);
            detailsToolStripMenuItem.Text = "Details";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(193, 6);
            // 
            // toolStripMenuItemCheckBox
            // 
            toolStripMenuItemCheckBox.Checked = true;
            toolStripMenuItemCheckBox.CheckState = CheckState.Checked;
            toolStripMenuItemCheckBox.Name = "toolStripMenuItemCheckBox";
            toolStripMenuItemCheckBox.Size = new Size(196, 26);
            toolStripMenuItemCheckBox.Text = "Selection Boxes";
            toolStripMenuItemCheckBox.Click += toolStripMenuItemCheckBox_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(193, 6);
            // 
            // toolStripMenuItemAlbumAction
            // 
            toolStripMenuItemAlbumAction.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            toolStripMenuItemAlbumAction.Name = "toolStripMenuItemAlbumAction";
            toolStripMenuItemAlbumAction.Size = new Size(67, 24);
            toolStripMenuItemAlbumAction.Text = "Album";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAlbumCurrent, toolStripMenuItemAlbumOther });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(138, 26);
            toolStripMenuItem1.Text = "Add to";
            // 
            // toolStripMenuItemAlbumCurrent
            // 
            toolStripMenuItemAlbumCurrent.Name = "toolStripMenuItemAlbumCurrent";
            toolStripMenuItemAlbumCurrent.Size = new Size(188, 26);
            toolStripMenuItemAlbumCurrent.Text = "Current Album";
            toolStripMenuItemAlbumCurrent.Click += toolStripMenuItemAlbumCurrent_Click;
            // 
            // toolStripMenuItemAlbumOther
            // 
            toolStripMenuItemAlbumOther.Name = "toolStripMenuItemAlbumOther";
            toolStripMenuItemAlbumOther.Size = new Size(188, 26);
            toolStripMenuItemAlbumOther.Text = "Other ...";
            toolStripMenuItemAlbumOther.Click += toolStripMenuItemAlbumOther_Click;
            // 
            // actionsToolStripMenuItem
            // 
            actionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { importImagesToolStripMenuItemImport, exportToolStripMenuItemExport, getToolStripMenuItemGet, toolStripSeparator4, findToolStripMenuItemFind, toolStripSeparator5, checkinToolStripMenuItemCheckIn, checkoutToolStripMenuItemCheckout });
            actionsToolStripMenuItem.Name = "actionsToolStripMenuItem";
            actionsToolStripMenuItem.Size = new Size(72, 24);
            actionsToolStripMenuItem.Text = "Actions";
            // 
            // importImagesToolStripMenuItemImport
            // 
            importImagesToolStripMenuItemImport.Name = "importImagesToolStripMenuItemImport";
            importImagesToolStripMenuItemImport.Size = new Size(224, 26);
            importImagesToolStripMenuItemImport.Text = "Import";
            importImagesToolStripMenuItemImport.Click += importImagesToolStripMenuItemImport_Click;
            // 
            // exportToolStripMenuItemExport
            // 
            exportToolStripMenuItemExport.Name = "exportToolStripMenuItemExport";
            exportToolStripMenuItemExport.Size = new Size(224, 26);
            exportToolStripMenuItemExport.Text = "Export";
            exportToolStripMenuItemExport.Click += exportToolStripMenuItemExport_Click;
            // 
            // getToolStripMenuItemGet
            // 
            getToolStripMenuItemGet.Name = "getToolStripMenuItemGet";
            getToolStripMenuItemGet.Size = new Size(224, 26);
            getToolStripMenuItemGet.Text = "Get";
            getToolStripMenuItemGet.Click += getToolStripMenuItemGet_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(221, 6);
            // 
            // findToolStripMenuItemFind
            // 
            findToolStripMenuItemFind.Name = "findToolStripMenuItemFind";
            findToolStripMenuItemFind.Size = new Size(224, 26);
            findToolStripMenuItemFind.Text = "Find";
            findToolStripMenuItemFind.Click += findToolStripMenuItemFind_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(221, 6);
            // 
            // checkinToolStripMenuItemCheckIn
            // 
            checkinToolStripMenuItemCheckIn.Name = "checkinToolStripMenuItemCheckIn";
            checkinToolStripMenuItemCheckIn.Size = new Size(224, 26);
            checkinToolStripMenuItemCheckIn.Text = "Check-in";
            checkinToolStripMenuItemCheckIn.Click += checkinToolStripMenuItemCheckIn_Click;
            // 
            // checkoutToolStripMenuItemCheckout
            // 
            checkoutToolStripMenuItemCheckout.Name = "checkoutToolStripMenuItemCheckout";
            checkoutToolStripMenuItemCheckout.Size = new Size(224, 26);
            checkoutToolStripMenuItemCheckout.Text = "Check-out";
            checkoutToolStripMenuItemCheckout.Click += checkoutToolStripMenuItemCheckout_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(133, 26);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // statusStripBottom
            // 
            statusStripBottom.ImageScalingSize = new Size(24, 24);
            statusStripBottom.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelCurrentPath, toolStripStatusCurrentPath, toolStripStatusCurrentAlbum, toolStripStatusCurrentGallery });
            statusStripBottom.Location = new Point(0, 817);
            statusStripBottom.Name = "statusStripBottom";
            statusStripBottom.Padding = new Padding(1, 0, 16, 0);
            statusStripBottom.Size = new Size(989, 26);
            statusStripBottom.TabIndex = 2;
            statusStripBottom.Text = "statusStrip1";
            // 
            // toolStripStatusLabelCurrentPath
            // 
            toolStripStatusLabelCurrentPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            toolStripStatusLabelCurrentPath.Name = "toolStripStatusLabelCurrentPath";
            toolStripStatusLabelCurrentPath.Size = new Size(0, 20);
            // 
            // toolStripStatusCurrentPath
            // 
            toolStripStatusCurrentPath.Name = "toolStripStatusCurrentPath";
            toolStripStatusCurrentPath.Size = new Size(151, 20);
            toolStripStatusCurrentPath.Text = "toolStripStatusLabel1";
            // 
            // toolStripStatusCurrentAlbum
            // 
            toolStripStatusCurrentAlbum.Name = "toolStripStatusCurrentAlbum";
            toolStripStatusCurrentAlbum.Size = new Size(151, 20);
            toolStripStatusCurrentAlbum.Text = "toolStripStatusLabel1";
            // 
            // toolStripStatusCurrentGallery
            // 
            toolStripStatusCurrentGallery.Name = "toolStripStatusCurrentGallery";
            toolStripStatusCurrentGallery.Size = new Size(151, 20);
            toolStripStatusCurrentGallery.Text = "toolStripStatusLabel2";
            // 
            // MainBrowserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(989, 843);
            Controls.Add(statusStripBottom);
            Controls.Add(tabControlMain);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "MainBrowserForm";
            Text = "Image Archive - Image browser";
            Load += MainBrowserForm_Load;
            tabControlMain.ResumeLayout(false);
            contextMenuStripAlbumList.ResumeLayout(false);
            tabPageCameraRoll.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            contextMenuPicuresTree.ResumeLayout(false);
            contextMenuStripPictures.ResumeLayout(false);
            tabPageAlbums.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            contextMenuStripAlbumImages.ResumeLayout(false);
            tabPageGalleries.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStripBottom.ResumeLayout(false);
            statusStripBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControlMain;
        private TabPage tabPageCameraRoll;
        private TabPage tabPageAlbums;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem quitToolStripMenuItem;
        private StatusStrip statusStripBottom;
        private ToolStripStatusLabel toolStripStatusLabelCurrentPath;
        private TreeView treeViewPictures;
        private ImageList StateImageList;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem largeIconToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ImageList imageListPicturesLarge;
        private ToolStripStatusLabel toolStripStatusCurrentPath;
        private ContextMenuStrip contextMenuStripPictures;
        private ToolStripMenuItem toolStripMenuItemExplorer;
        private ToolStripMenuItem ToolStripMenuItemProperties;
        private ToolStripMenuItem toolStripMenuItemPreview;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem checkInOutToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItemExport;
        private ContextMenuStrip contextMenuPicuresTree;
        private ToolStripMenuItem Explorer;
        private SplitContainer splitContainer1;
        private ListView listViewAlbum;
        private ListView listViewAlbumImages;
        private ColumnHeader columnHeaderTitle;
        private ColumnHeader columnHeaderNumberOfImages;
        private ColumnHeader columnHeaderDateUpdated;
        private ImageList imageListAlbumLarge;
        private ListView listViewPictures;
        private ColumnHeader columnHeaderName;
        private ColumnHeader columnHeaderModified;
        private ColumnHeader columnHeaderType;
        private ColumnHeader columnHeaderSize;
        private SplitContainer splitContainer2;
        private ToolStripMenuItem toolStripMenuItemCheckBox;
        private TabPage tabPageGalleries;
        private SplitContainer splitContainer3;
        private ListView listViewGalleries;
        private ListView listViewGalleriesImages;
        private ColumnHeader columnHeaderTitleGallery;
        private ColumnHeader columnHeaderGallerySize;
        private ColumnHeader columnHeaderGalleryDateUpdated;
        private ToolStripStatusLabel toolStripStatusCurrentAlbum;
        private ToolStripStatusLabel toolStripStatusCurrentGallery;
        private TreeView treeView1;
        private ToolStripMenuItem toolStripMenuItemNew;
        private ToolStripMenuItem toolStripMenuItemSave;
        private ToolStripMenuItem toolStripMenuItemEditAlbum;
        private ToolStripMenuItem toolStripMenuItemEditGallery;
        private ToolStripMenuItem toolStripMenuItemAddAlbum;
        private ToolStripMenuItem toolStripMenuItemNewGallery;
        private ToolStripMenuItem toolStripMenuItemAlbumAction;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItemAlbumCurrent;
        private ToolStripMenuItem toolStripMenuItemAlbumOther;
        private ToolStripMenuItem actionsToolStripMenuItem;
        private ToolStripMenuItem importImagesToolStripMenuItemImport;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ContextMenuStrip contextMenuStripAlbumList;
        private ToolStripMenuItem toolStripMenuItemAlbumListDetails;
        private ColumnHeader columnHeaderAlbumImageName;
        private ColumnHeader columnHeaderAlbumImageSize;
        private ColumnHeader columnHeaderAlbumImagetype;
        private ColumnHeader columnHeaderAlbumImageDateModified;
        private ContextMenuStrip contextMenuStripAlbumImages;
        private ToolStripMenuItem toolStripMenuItemDeleteItems;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem exportToolStripMenuItemExport;
        private ToolStripMenuItem getToolStripMenuItemGet;
        private ToolStripMenuItem findToolStripMenuItemFind;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem checkinToolStripMenuItemCheckIn;
        private ToolStripMenuItem checkoutToolStripMenuItemCheckout;
    }
}
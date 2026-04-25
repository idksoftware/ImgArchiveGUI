using System.Diagnostics;

namespace iaforms
{
    public partial class FolderImportForm : Form
    {

        public FolderImportForm()
        {
            InitializeComponent();
        }

        private void FolderImportForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            DialogResult result = this.folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string foldername = this.folderBrowserDialog.SelectedPath;
                //foreach (string f in Directory.GetFiles(foldername))
                //    this.listBox1.Items.Add(f); 
                Debug.Print(
                    "folder name:{0, 15}",
                    foldername);
                this.importFolder.Text = foldername;
            }

        }

        private void FolderImportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
            {
                DialogResult = DialogResult.Cancel;
            }
        }

        public String ImportFolder
        {
            get { return importFolder.Text; }

        }

    }
}

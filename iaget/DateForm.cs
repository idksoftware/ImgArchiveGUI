using System.Windows.Forms;
using System.ComponentModel;

namespace iaget
{
    public partial class DateForm : Form
    {
        private string m_filenameExtention;
        private List<string> m_dateStrings = new List<string>();
        public DateForm()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string selected = "";
            if (DateStringListBox.SelectedItems.Count == 1)
            {
                selected = DateStringListBox.GetItemText(DateStringListBox.SelectedItem);
            }

            EditDateForm form = new EditDateForm(selected);
            DialogResult res = form.ShowDialog();
            if (res == DialogResult.OK)
            {
                string ds = form.DateString;
                bool isDup = false;
                foreach (string item in m_dateStrings)
                {
                    if (item.Equals(ds) == true)
                    {
                        isDup = true;
                    }
                }

                if (!isDup)
                {
                    m_dateStrings.Add(ds);
                    DateStringListBox.Items.Add(ds);
                }
            }
        }

        private void textBoxFilename_TextChanged(object sender, EventArgs e)
        {

        }

       
        private void label2_Click(object sender, EventArgs e)
        {

        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilenameExtention
        {
            get => m_filenameExtention;
            set => m_filenameExtention = value;
        }
    }
}

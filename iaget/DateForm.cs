using System.ComponentModel;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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

        private bool toogle = false;
        private void DateStringListBox_Click(object sender, EventArgs e)
        {
            if (DateStringListBox.Items.Count == 1)
            {
                if (toogle)
                {
                    DateStringListBox.SelectedItems.Clear();
                    toogle = false;
                }
                else
                {
                    toogle = true;
                }

            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            
            if (DateStringListBox.SelectedItems.Count > 0)
            {
                foreach (string item in DateStringListBox.SelectedItems)
                    DateStringListBox.Items.Remove(item);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilenameExtention
        {
            get => m_filenameExtention;
            set => m_filenameExtention = value;
        }
    }
}

namespace Assignment4_Dobrynin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!validate())
            {
                return;
            }

            MVisit MV;
            if (textBoxID.Text == "")
            {
                string date = dateTimePicker1.Text;
                int kilometrage = int.Parse(textBoxKM.Text);
                string activity = textBoxActivity.Text;
                string materials = textBoxMaterials.Text;
                string company = textBoxCompany.Text;
                string companyphone = textBoxCompanyPhone.Text;
                string companyemail = textBoxCompanyEmail.Text;
                int nextregvisit = int.Parse(textBoxNextRegVisit.Text);
                string comments = textBoxComments.Text;

                MV = new MVisit(date, kilometrage, activity, materials, company, companyphone, companyemail, nextregvisit, comments);
                textBoxID.Text = MV.GetID().ToString();
            }
            else
            {
                MV = MVisit.GetByID(int.Parse(textBoxID.Text));
                MV.date = dateTimePicker1.Text;
                MV.kilometrage = int.Parse(textBoxKM.Text);
                MV.activity = textBoxActivity.Text;
                MV.materials = textBoxMaterials.Text;
                MV.company = textBoxCompany.Text;
                MV.companyphone = textBoxCompanyPhone.Text;
                MV.companyemail = textBoxCompanyEmail.Text;
                MV.nextregvisit = int.Parse(textBoxNextRegVisit.Text);
                MV.comments = textBoxComments.Text;
            }
            MVisit.SaveAll();
            string currentId = this.textBoxID.Text;
            DisplayAllEntries();
            InitFilter();
            foreach (DataGridViewRow row in dataGridViewAll.Rows)
                if (row.Cells[0].Value.ToString() == currentId)
                {
                    row.Selected = true;
                    dataGridViewAll.CurrentCell = row.Cells[0];
                    break;
                }
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            textBoxID.Text = string.Empty;
            dateTimePicker1.Text = string.Empty;
            textBoxKM.Text = string.Empty;
            textBoxActivity.Text = string.Empty;
            textBoxMaterials.Text = string.Empty;
            textBoxCompany.Text = string.Empty;
            textBoxCompanyPhone.Text = string.Empty;
            textBoxCompanyEmail.Text = string.Empty;
            textBoxNextRegVisit.Text = string.Empty;
            textBoxComments.Text = string.Empty;
            dateTimePicker1.Focus();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (textBoxID.Text == "")
                return;
            int MVID = int.Parse(textBoxID.Text);
            MVisit.RemoveByID(MVID);
            MVisit.SaveAll();
            DisplayAllEntries();
            InitFilter();
        }

        private void dataGridViewAll_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewAll.Rows.Count == 0)
                return;
            if (dataGridViewAll.Rows[e.RowIndex].Cells[0].Value == null)
                return;

            int MVID = int.Parse(dataGridViewAll.Rows[e.RowIndex].Cells[0].Value.ToString());
            MVisit MV = MVisit.GetByID(MVID);
            if (MV == null)
                return;

            DisplayEntry(MV);
        }

        private void DisplayAllEntries()
        {
            dataGridViewAll.Rows.Clear();
            List<MVisit> all = MVisit.GetAllMVisits();
            foreach (MVisit mvisit in all)
            {
                if (!mvisit.activity.Contains(comboBoxFilter.Text)) continue;
                dataGridViewAll.Rows.Add(mvisit.GetID().ToString(), mvisit.date, mvisit.kilometrage.ToString(), mvisit.activity,
                    mvisit.materials, mvisit.company, mvisit.companyphone.ToString(), mvisit.companyemail, mvisit.nextregvisit.ToString(),
                    mvisit.comments);
            }
        }

        private void InitFilter()
        {
            comboBoxFilter.Items.Clear();
            comboBoxFilter.Items.AddRange(MVisit.GetAllActivities().ToArray());
        }

        private void DisplayEntry(MVisit MV)
        {
            textBoxID.Text = MV.GetID().ToString();
            dateTimePicker1.Text = MV.date;
            textBoxKM.Text = MV.kilometrage.ToString();
            textBoxActivity.Text = MV.activity;
            textBoxMaterials.Text = MV.materials;
            textBoxCompany.Text = MV.company;
            textBoxCompanyPhone.Text = MV.companyphone.ToString();
            textBoxCompanyEmail.Text = MV.companyemail;
            textBoxNextRegVisit.Text = MV.nextregvisit.ToString();
            textBoxComments.Text = MV.comments;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MVisit.Load();
            DisplayAllEntries();
            InitFilter();
        }

        private void comboBoxFilter_TextChanged(object sender, EventArgs e)
        {
            DisplayAllEntries();
        }

        private bool validate()
        {
            if (textBoxKM.Text.Trim() == "" || textBoxKM.Text.Contains('|') || !int.TryParse(textBoxKM.Text, out int kilometrage))
            {
                MessageBox.Show("Kilometrage must be an integer and it must not be empty.");
                textBoxKM.Focus();
                return false;
            }

            if (textBoxActivity.Text.Trim() == "" || textBoxActivity.Text.Contains('|'))
            {
                MessageBox.Show("Activity must not be empty. Note: For filter to function activities must be divided by commas.");
                textBoxActivity.Focus();
                return false;
            }

            if (textBoxMaterials.Text.Trim() == "" || textBoxMaterials.Text.Contains('|'))
            {
                MessageBox.Show("Materials must not be empty.");
                textBoxMaterials.Focus();
                return false;
            }

            if (textBoxCompany.Text.Trim() == "" || textBoxCompany.Text.Contains('|'))
            {
                MessageBox.Show("Company name must not be empty.");
                textBoxCompany.Focus();
                return false;
            }

            if (textBoxCompanyPhone.Text.Trim() == "" || textBoxCompanyPhone.Text.Contains('|')) //I decided not to validate phone number and email to allow users to use their own way of writing missing data
            {
                MessageBox.Show("Company phone must not be empty.");
                textBoxCompanyPhone.Focus();
                return false;
            }

            if (textBoxCompanyEmail.Text.Trim() == "" || textBoxCompanyEmail.Text.Contains('|') || !MVisit.ValidateEmail(textBoxCompanyEmail.Text))
            {
                MessageBox.Show("Email address is not valid");
                textBoxCompanyEmail.Focus();
                return false;
            }

            if (textBoxNextRegVisit.Text.Trim() == "" || textBoxNextRegVisit.Text.Contains('|') || !int.TryParse(textBoxNextRegVisit.Text, out int nextregvisit))
            {
                MessageBox.Show("Next regular visit (in km) must be an integer and it must not be empty.");
                textBoxNextRegVisit.Focus();
                return false;
            }

            if (textBoxComments.Text.Trim() == "" || textBoxComments.Text.Contains('|'))
            {
                MessageBox.Show("Comments must not be empty.");
                textBoxComments.Focus();
                return false;
            }

            return true;
        }
    }
}

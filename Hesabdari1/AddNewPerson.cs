using Hesabdari1.Models;
using Microsoft.VisualBasic;

namespace Hesabdari1
{
    public partial class AddNewPerson : Form
    {
        public bool New { get; set; }
        public int id { get; set; }

        public AddNewPerson(bool New = true, int id = 0)
        {
            InitializeComponent();
            this.New = New;
            this.id = id;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAdr.Text.Trim();
            string note = txtDesc.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("لطفا نام را وارد کنید.");
                return;
            }

            if (!string.IsNullOrEmpty(phone) && !phone.All(char.IsDigit))
            {
                MessageBox.Show("شماره فقط باید شامل عدد باشد.");
                return;
            }

            var person = new Person { Name = name, Phone = phone, Address = address, Notes = note};

            try
            {
                if (New)
                {
                    Database.AddPerson(person);
                } else
                {
                    Database.EditPersonByID(person, id);
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AddNewPerson_Load(object sender, EventArgs e)
        {
            if (!New)
            {
                Text = "ویرایش";
                Person person = Database.GetPersonById(id);
                if (person != null)
                {
                    txtName.Text = person.Name;
                    txtPhone.Text = person.Phone;
                    txtAdr.Text = person.Address;
                    txtDesc.Text = person.Notes;
                }
            }
            
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}

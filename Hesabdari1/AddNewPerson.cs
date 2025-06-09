using Hesabdari1.Models;
using Microsoft.VisualBasic;
using System;
using System.Windows.Forms;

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

        private void AddNewPerson_Load(object sender, EventArgs e)
        {
            // Set form title based on mode
            Text = New ? "افزودن شخص جدید" : "ویرایش";

            // Display current profile name for context
            if (AppContext.CurrentProfile != null)
            {
                lblCurrentProfile.Text = $"{AppContext.CurrentProfile.Name}";
            }
            else
            {
                lblCurrentProfile.Text = "نامشخص";
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (!New)
            {
                Person person = Database.GetPersonById(id);
                if (person != null)
                {
                    txtName.Text = person.Name;
                    txtPhone.Text = person.Phone;
                    txtAdr.Text = person.Address;
                    txtDesc.Text = person.Notes;
                    // Note: ProfileId is not editable; it will be set to AppContext.CurrentProfileId on save
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAdr.Text.Trim();
            string note = txtDesc.Text.Trim();

            // Validate name
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("لطفا نام را وارد کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate phone (if provided)
            if (!string.IsNullOrEmpty(phone) && !phone.All(char.IsDigit))
            {
                MessageBox.Show("شماره فقط باید شامل عدد باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var person = new Person
            {
                Name = name,
                Phone = phone,
                Address = address,
                Notes = note,
                ProfileId = AppContext.CurrentProfileId // Use current profile ID
            };

            try
            {
                if (New)
                {
                    Database.AddPerson(person, person.ProfileId);
                    MessageBox.Show("شخص با موفقیت اضافه شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    bool updated = Database.EditPersonById(person, id);
                    if (updated)
                    {
                        MessageBox.Show("شخص با موفقیت ویرایش شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("ویرایش شخص انجام نشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Empty event handler (can be removed if not needed)
        }
    }
}
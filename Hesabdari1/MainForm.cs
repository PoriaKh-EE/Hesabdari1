using Hesabdari1.Models;
using Microsoft.Data.Sqlite;
using System.Drawing;
using System.Globalization;

namespace Hesabdari1
{
    public partial class MainForm : Form
    {

        public int selectedId { get; set; } = -1;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            AddNewPerson addForm = new();
            addForm.FormClosed += (s, e) => LoadPersons();
            addForm.ShowDialog();
        }

        private void btnViewAccount_Click(object sender, EventArgs e)
        {
            if (selectedId >= 0)
            {

                var accForm = new AccountForm(selectedId);
                accForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("لطفا یک ردیف را انتخاب کنید");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeletePerson_Click(object sender, EventArgs e)
        {
            if (selectedId >= 0)
            {
                var result = MessageBox.Show(
                "آیا از حذف این شخص مطمئن هستید؟", // The message to display
                "تأیید حذف", // The title of the message box
                MessageBoxButtons.OKCancel, // Show OK and Cancel buttons
                MessageBoxIcon.Question // Show a question icon
                );

                if (result == DialogResult.OK)
                {
                    Database.DropPersonById(selectedId);
                    LoadPersons();
                }
            }

        }

        public class ListBoxItem
        {
            public string Name { get; set; }
            public int Tag { get; set; }

            public override string ToString()
            {
                return Name; // Display the name in the ListBox
            }
        }

        public void LoadPersons()
        {
            lstPeople.Items.Clear();
            selectedId = -1;
            Person[] persons = Database.GetPersons();

            foreach (Person person in persons)
            {
                if (person != null)
                {
                    lstPeople.Items.Add(new ListBoxItem { Name = person.Name, Tag = person.Id });

                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadPersons();

            cmbCurrency.Text = cmbCurrency.Items[0].ToString(); // Set default currency to the first item
            txtYearFrom.Text = "1390"; txtMonthFrom.Text = "01"; txtDayFrom.Text = "01"; // Set default date to 01/01/1390
            PersianCalendar cal = new PersianCalendar();
            DateTime today = DateTime.Now;
            txtDayTo.Text = cal.GetDayOfMonth(today).ToString();
            txtMonthTo.Text = cal.GetMonth(today).ToString();
            txtYearTo.Text = cal.GetYear(today).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedId >= 0)
            {
                AddNewPerson addNewPerson = new AddNewPerson(false, selectedId);
                addNewPerson.FormClosed += (s, e) => LoadPersons();
                addNewPerson.ShowDialog();
            }

        }

        private void lstPeople_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPeople.SelectedItems.Count > 0)
            {
                var selecteditem = lstPeople.SelectedItems[0];

                if (selecteditem != null)
                {
                    int personId = ((ListBoxItem)selecteditem).Tag;

                    selectedId = personId;
                }
            }
        }

        private void lstPeople_DoubleClick(object sender, EventArgs e)
        {
            if (lstPeople.SelectedItems.Count > 0)
            {
                var selectedItem = lstPeople.SelectedItems[0];

                if (selectedItem != null)
                {
                    AddNewPerson addNewPerson = new AddNewPerson(false, ((ListBoxItem)selectedItem).Tag);
                    addNewPerson.FormClosed += (s, e) => LoadPersons();
                    addNewPerson.ShowDialog();
                }
            }
        }

        private void btnDelAll_Click(object sender, EventArgs e)
        {
            var result1 = MessageBox.Show(
                "آیا از حذف تمام اشخاص مطمئن هستید؟", // The message to display
                "تأیید حذف", // The title of the message box
                MessageBoxButtons.OKCancel, // Show OK and Cancel buttons
                MessageBoxIcon.Question // Show a question icon
            );

            if (result1 == DialogResult.OK)
            {
                var result2 = MessageBox.Show(
                    "آیا از حذف تمام اشخاص مطمئن هستید؟", // The message to display
                    "تأیید حذف", // The title of the message box
                    MessageBoxButtons.OKCancel, // Show OK and Cancel buttons
                    MessageBoxIcon.Question // Show a question icon
                );

                if (result2 == DialogResult.OK)
                {
                    Database.WipePersons();
                    LoadPersons();
                }

            }
        }

        private void checkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (checkAll.Checked)
            {
                txtDayFrom.ReadOnly = true; txtDayTo.ReadOnly = true;
                txtMonthFrom.ReadOnly = true; txtMonthTo.ReadOnly = true;
                txtYearFrom.ReadOnly = true; txtYearTo.ReadOnly = true;
            }
            else
            {
                txtDayFrom.ReadOnly = false; txtDayTo.ReadOnly = false;
                txtMonthFrom.ReadOnly = false; txtMonthTo.ReadOnly = false;
                txtYearFrom.ReadOnly = false; txtYearTo.ReadOnly = false;
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                int dayFrom = Convert.ToInt32(txtDayFrom.Text);
                int dayTo = Convert.ToInt32(txtDayTo.Text);
                int monthFrom = Convert.ToInt32(txtMonthFrom.Text);
                int monthTo = Convert.ToInt32(txtMonthTo.Text);
                int yearFrom = Convert.ToInt32(txtYearFrom.Text);
                int yearTo = Convert.ToInt32(txtYearTo.Text);

                if (!TransactionForm.IsValidPersianDate(yearFrom, monthFrom, dayFrom) ||
                    !TransactionForm.IsValidPersianDate(yearTo, monthTo, dayTo))
                {
                    MessageBox.Show("تاریخ به درستی وارد نشده است!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool all = checkAll.Checked;
                bool dones = checkDones.Checked;
                string startDate = $"{yearFrom:0000}/{monthFrom:00}/{dayFrom:00}";
                string endDate = $"{yearTo:0000}/{monthTo:00}/{dayTo:00}";
                string currency = cmbCurrency.SelectedItem?.ToString() ?? "تومان";

                GlobalReport globalReport = new GlobalReport(currency, all, dones, startDate, endDate);
                globalReport.FormClosed += (s, e) => LoadPersons();
                globalReport.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در پردازش اطلاعات: {ex.Message}", "خطا",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

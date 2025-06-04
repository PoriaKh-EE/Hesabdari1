using Hesabdari1.Models;
using Microsoft.Data.Sqlite;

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
                    // Assuming you have a method to get person details by ID
                    var person = Database.GetPersonById(((ListBoxItem)selectedItem).Tag);

                    if (person != null)
                    {
                        string message = $"Person Information:\n\n" +
                                        $"ID: {person.Id}\n" +
                                        $"نام: {person.Name}\n" +
                                        // Add other properties you want to display
                                        $"شماره تماس: {person.Phone}\n" +
                                        $"آدرس: {person.Address}\n" +
                                        $"توضیحات: {person.Notes}";

                        MessageBox.Show(message, "Person Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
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
    }
}

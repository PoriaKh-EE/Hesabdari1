using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Hesabdari1
{
    public partial class TransactionForm : Form
    {
        public int PersonId { get; set; }
        public int TransactionId { get; set; }

        public TransactionForm(int personId, int transactionId = -1)
        {
            PersonId = personId;
            TransactionId = transactionId;
            InitializeComponent();
            TransactionId = transactionId;
        }

        public static bool IsValidPersianDate(int year, int month, int day)
        {
            PersianCalendar pc = new();

            // Check if the month is valid (1 to 12)
            if (month < 1 || month > 12 || year <= 0)
                return false;

            // Get the number of days in the given month and year
            int daysInMonth = pc.GetDaysInMonth(year, month);

            // Check if the day is valid
            return day >= 1 && day <= daysInMonth && year > 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool validAmount = decimal.TryParse(txtAmount.Text, out decimal amount);
            if (!validAmount)
            {
                MessageBox.Show($"مقدار درست نمی باشد.");
                return;
            }

            int day = Convert.ToInt32(txtDay.Text);
            int month = Convert.ToInt32(txtMonth.Text);
            int year = Convert.ToInt32(txtYear.Text);

            if (!IsValidPersianDate(year, month, day))
            {
                MessageBox.Show($"تاریخ درست نمی باشد.");
                return;
            }

            string currency = cmbCurrency.SelectedItem?.ToString() ?? "تومان";
            string type = cmbType.SelectedItem?.ToString() ?? "بدهی";
            string description = txtDesc.Text.Trim();
            bool done = checkDone.Checked;
            if (string.IsNullOrEmpty(description))
            {
                description = "بدون توضیحات";
            }

            

            // Create a new ListViewItem
            Models.Transaction tx = new Models.Transaction() {PersonId = PersonId, Amount = (double)amount, Date = $"{year}/{month:D2}/{day:D2}", Type = type, Description = description, Currency = currency, Done = done };

            if (TransactionId >= 0)
            {
                Database.EditTransactionById(TransactionId, tx);
                Close();
                return;
            }

            var suc = Database.AddTransaction(tx);
            if (!suc)
            {
                MessageBox.Show("Error");
            }
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string currentText = textBox.Text;
            int cursorPos = textBox.SelectionStart;
            bool hasDecimal = currentText.Contains('.');

            // Allow: digits (0-9), backspace, and single decimal point
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            // Decimal point rules
            if (e.KeyChar == '.')
            {
                // Prevent if:
                // - Already has a decimal point
                // - At start of text (can't start with .)
                // - Empty text box
                if (hasDecimal || cursorPos == 0 || string.IsNullOrEmpty(currentText))
                {
                    e.Handled = true;
                    return;
                }
            }

            // Prevent leading zeros (e.g., "0123" → "123")
            if (char.IsDigit(e.KeyChar) && cursorPos == 0 && currentText.Length > 0 && currentText[0] == '0' && !hasDecimal)
            {
                textBox.Text = e.KeyChar.ToString() + currentText.Substring(1);
                textBox.SelectionStart = 1;
                e.Handled = true;
                return;
            }
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            // Format when leaving the textbox
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                txtAmount.Text = amount.ToString("N2");
            }
            else
            {
                txtAmount.Text = "0";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtDay_TextChanged(object sender, EventArgs e)
        {

        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            PersianCalendar cal = new PersianCalendar();
            DateTime today = DateTime.Now;
            txtDay.Text = cal.GetDayOfMonth(today).ToString();
            txtMonth.Text = cal.GetMonth(today).ToString();
            txtYear.Text = cal.GetYear(today).ToString();
            cmbCurrency.SelectedIndex = 0; // Default to "تومان"
            cmbType.SelectedIndex = 0;

            if (TransactionId >= 0)
            {
                Models.Transaction tx = Database.GetTransactionById(TransactionId);
                if (tx != null)
                {
                    txtAmount.Text = tx.Amount.ToString("N2");
                    cmbCurrency.Text = tx.Currency;
                    cmbType.Text = tx.Type;
                    txtDesc.Text = tx.Description;
                    string[] dateParts = tx.Date.Split('/');
                    txtDay.Text = dateParts[2];  // Day
                    txtMonth.Text = dateParts[1]; // Month
                    txtYear.Text = dateParts[0];  // Year
                    checkDone.Checked = tx.Done;
                }
            }
        }

        private void txtMonth_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, backspace, and decimal point
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
                return;
            }
        }

        private void txtDay_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, backspace, and decimal point
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
                return;
            }
        }

        private void txtYear_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, backspace, and decimal point
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
                return;
            }
        }

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

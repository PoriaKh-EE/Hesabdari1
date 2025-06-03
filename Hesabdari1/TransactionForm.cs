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
        public TransactionForm()
        {
            InitializeComponent();
        }

        static bool IsValidPersianDate(int year, int month, int day)
        {
            PersianCalendar pc = new PersianCalendar();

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
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                int day = Convert.ToInt32(txtDay.Text);
                int month = Convert.ToInt32(txtMonth.Text);
                int year = Convert.ToInt32(txtYear.Text);

                if (IsValidPersianDate(year, month, day))
                {
                    MessageBox.Show("درست");
                }
            }
            else
            {
                MessageBox.Show($"Error amount");

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, backspace, and decimal point
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
                return;
            }
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            // Format when leaving the textbox
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                txtAmount.Text = amount.ToString("N0");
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
    }
}

using System;
using System.Globalization;
using System.Windows.Forms;
using Hesabdari1.Models;
using Hesabdari1.Properties;

namespace Hesabdari1
{
    public partial class BankTransactionForm : Form
    {
        public int BankId { get; set; }
        public int TransactionId { get; set; }
        private BankAccount bank;

        public BankTransactionForm(int bankId, int transactionId = -1)
        {
            BankId = bankId;
            TransactionId = transactionId;
            InitializeComponent();
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            // Validate bank account
            bank = Database.GetBankAccountById(BankId);
            if (bank == null)
            {
                MessageBox.Show("حساب نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            PersianCalendar cal = new PersianCalendar();
            DateTime today = DateTime.Now;

            txtDay.Text = cal.GetDayOfMonth(today).ToString();
            txtMonth.Text = cal.GetMonth(today).ToString();
            txtYear.Text = cal.GetYear(today).ToString();

            // Set ComboBox items to match schema
            cmbType.Items.Clear();
            cmbType.Items.AddRange(new object[] { "واریز", "برداشت" });

            // Load default settings for new transactions
            if (TransactionId < 0)
            {
                if (!string.IsNullOrEmpty(Settings.Default.DefaultTransactionType) && cmbType.Items.Contains(Settings.Default.DefaultTransactionType))
                {
                    cmbType.SelectedItem = Settings.Default.DefaultTransactionType;
                }
                else
                {
                    cmbType.SelectedIndex = 0; // Default to "واریز"
                }

                txtAmount.Text = Settings.Default.DefaultAmount.ToString(bank.Currency == "تومان" ? "N0" : "N2");
                txtBalanceBefore.Text = bank.Balance.ToString(bank.Currency == "تومان" ? "N0" : "N2"); // Default to current bank balance
                txtDesc.Text = Settings.Default.DefaultDesc ?? "";
            }
            else
            {
                // Load existing transaction data
                var tx = Database.GetBankTransactionById(TransactionId);
                if (tx == null || tx.BankId != BankId)
                {
                    MessageBox.Show("تراکنش یافت نشد یا با حساب مطابقت ندارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                txtAmount.Text = tx.Amount.ToString(bank.Currency == "تومان" ? "N0" : "N2");
                cmbType.SelectedItem = tx.Type == "deposit" ? "واریز" : "برداشت";
                txtBalanceBefore.Text = tx.BalanceBefore.ToString(bank.Currency == "تومان" ? "N0" : "N2");

                txtDesc.Text = tx.Description ?? "";

                string[] dateParts = tx.Date.Split('/');
                if (dateParts.Length == 3)
                {
                    txtYear.Text = dateParts[0];
                    txtMonth.Text = dateParts[1];
                    txtDay.Text = dateParts[2];
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            txtYear.BackColor = Color.White;
            txtMonth.BackColor = Color.White;
            txtDay.BackColor = Color.White;
            txtAmount.BackColor = Color.White;
            txtBalanceBefore.BackColor = Color.White;

            // Validate amount
            string normalizedAmount = ConvertToEnglishDigits(txtAmount.Text);
            if (!decimal.TryParse(normalizedAmount, out decimal amount) || amount < 0)
            {
                txtAmount.BackColor = Color.MistyRose;
                MessageBox.Show("مبلغ باید یک عدد معتبر و غیرمنفی باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate balance before
            string normalizedBalanceBefore = ConvertToEnglishDigits(txtBalanceBefore.Text);
            if (!decimal.TryParse(normalizedBalanceBefore, out decimal balanceBefore))
            {
                txtBalanceBefore.BackColor = Color.MistyRose;
                MessageBox.Show("موجودی قبل باید یک عدد معتبر باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate date
            if (!int.TryParse(txtYear.Text, out int year) || !int.TryParse(txtMonth.Text, out int month) || !int.TryParse(txtDay.Text, out int day))
            {
                txtYear.BackColor = Color.MistyRose;
                txtMonth.BackColor = Color.MistyRose;
                txtDay.BackColor = Color.MistyRose;
                MessageBox.Show("تاریخ باید شامل اعداد معتبر باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidPersianDate(year, month, day))
            {
                txtYear.BackColor = Color.MistyRose;
                txtMonth.BackColor = Color.MistyRose;
                txtDay.BackColor = Color.MistyRose;
                MessageBox.Show("تاریخ وارد شده معتبر نیست.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate type
            string typeDisplay = cmbType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(typeDisplay) || (typeDisplay != "واریز" && typeDisplay != "برداشت"))
            {
                MessageBox.Show("نوع تراکنش باید 'واریز' یا 'برداشت' باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string type = typeDisplay == "واریز" ? "deposit" : "withdrawal";

            string description = string.IsNullOrWhiteSpace(txtDesc.Text) ? "بدون توضیحات" : txtDesc.Text.Trim();

            // Save settings
            Settings.Default.DefaultTransactionType = typeDisplay;
            Settings.Default.DefaultAmount = amount;
            Settings.Default.DefaultDesc = description;
            Settings.Default.Save();

            // Create or update transaction
            var tx = new Models.BankTransaction
            {
                Id = TransactionId,
                BankId = BankId,
                Date = $"{year}/{month:D2}/{day:D2}",
                Type = type,
                Amount = amount,
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceBefore + amount * (type == "deposit" ? 1 : -1),
                Description = description
            };

            bool success = TransactionId >= 0
                ? Database.EditBankTransactionById(TransactionId, tx)
                : Database.AddBankTransaction(tx) >= 0;

            if (!success)
            {
                MessageBox.Show("خطا در ثبت تراکنش.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string currentText = textBox.Text;
            int cursorPos = textBox.SelectionStart;
            bool hasDecimal = currentText.Contains('.');

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && (hasDecimal || cursorPos == 0 || string.IsNullOrEmpty(currentText)))
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(e.KeyChar) && cursorPos == 0 && currentText.StartsWith("0") && !hasDecimal)
            {
                textBox.Text = e.KeyChar + currentText.Substring(1);
                textBox.SelectionStart = 1;
                e.Handled = true;
            }
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            string normalized = ConvertToEnglishDigits(txtAmount.Text);
            if (decimal.TryParse(normalized, out decimal amount))
            {
                txtAmount.Text = amount.ToString(bank.Currency == "تومان" ? "N0" : "N2");
            }
            else
            {
                txtAmount.Text = "0.00";
            }
        }

        private void txtBalanceBefore_Leave(object sender, EventArgs e)
        {
            string normalized = ConvertToEnglishDigits(txtBalanceBefore.Text);
            if (decimal.TryParse(normalized, out decimal balanceBefore))
            {
                txtBalanceBefore.Text = balanceBefore.ToString(bank.Currency == "تومان" ? "N0" : "N2");
            }
            else
            {
                txtBalanceBefore.Text = "0.00";
            }
        }

        private string ConvertToEnglishDigits(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "0";

            char[] persianDigits = { '۰', '۱', '۲', '۳', '۴', '۵', '۶', '۷', '۸', '۹' };
            char[] arabicDigits = { '٠', '١', '٢', '٣', '٤', '٥', '٦', '٧', '٨', '٩' };

            for (int i = 0; i < 10; i++)
            {
                input = input.Replace(persianDigits[i], (char)('0' + i));
                input = input.Replace(arabicDigits[i], (char)('0' + i));
            }

            return input;
        }

        public static bool IsValidPersianDate(int year, int month, int day)
        {
            if (month < 1 || month > 12 || year <= 0) return false;

            PersianCalendar pc = new PersianCalendar();
            try
            {
                int daysInMonth = pc.GetDaysInMonth(year, month);
                return day >= 1 && day <= daysInMonth;
            }
            catch
            {
                return false;
            }
        }

        private void txtMonth_KeyPress(object sender, KeyPressEventArgs e) => OnlyAllowDigits(e);
        private void txtDay_KeyPress(object sender, KeyPressEventArgs e) => OnlyAllowDigits(e);
        private void txtYear_KeyPress(object sender, KeyPressEventArgs e) => OnlyAllowDigits(e);

        private void OnlyAllowDigits(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtDay_TextChanged(object sender, EventArgs e) { }
    }
}
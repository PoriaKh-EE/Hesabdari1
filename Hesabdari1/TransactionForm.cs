using System;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;
using Hesabdari1.Models;
using Hesabdari1.Properties; // For Settings.settings access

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
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // Validate person belongs to current profile
            var person = Database.GetPersonById(PersonId);
            if (person == null || person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
            reload_bankaccs();

            PersianCalendar cal = new PersianCalendar();
            DateTime today = DateTime.Now;

            txtDay.Text = cal.GetDayOfMonth(today).ToString();
            txtMonth.Text = cal.GetMonth(today).ToString();
            txtYear.Text = cal.GetYear(today).ToString();

            // Load default settings for new transactions
            if (TransactionId < 0)
            {
                if (!string.IsNullOrEmpty(Settings.Default.DefaultCurrency) && cmbCurrency.Items.Contains(Settings.Default.DefaultCurrency))
                {
                    cmbCurrency.SelectedItem = Settings.Default.DefaultCurrency;
                }
                else
                {
                    cmbCurrency.SelectedIndex = 0; // Fallback to default
                }

                if (!string.IsNullOrEmpty(Settings.Default.DefaultTransactionType) && cmbType.Items.Contains(Settings.Default.DefaultTransactionType))
                {
                    cmbType.SelectedItem = Settings.Default.DefaultTransactionType;
                }
                else
                {
                    cmbType.SelectedIndex = 0; // Fallback to default
                }

                txtAmount.Text = Settings.Default.DefaultAmount.ToString(cmbCurrency.SelectedItem?.ToString() == "تومان" ? "N0" : "N2");
                checkDone.Checked = Settings.Default.DefaultDone;
                txtDesc.Text = Settings.Default.DefaultDesc;
            }
            else
            {
                // Load existing transaction data
                var tx = Database.GetTransactionById(TransactionId);
                if (tx != null)
                {
                    // Validate transaction belongs to the person
                    if (tx.PersonId != PersonId)
                    {
                        MessageBox.Show("تراکنش انتخاب‌شده با شخص مطابقت ندارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Close();
                        return;
                    }

                    cmbCurrency.Text = tx.Currency;
                    txtAmount.Text = tx.Amount.ToString(cmbCurrency.Text == "تومان" ? "N0" : "N2");
                    cmbType.Text = tx.Type;
                    txtDesc.Text = tx.Description;

                    string[] dateParts = tx.Date.Split('/');
                    txtYear.Text = dateParts[0];
                    txtMonth.Text = dateParts[1];
                    txtDay.Text = dateParts[2];
                    checkDone.Checked = tx.Done;

                    if (tx.Done)
                    {
                        var txset = Database.GetTransactionSettlementByTxId(tx.Id);
                        dateParts = txset.Date.Split('/');
                        txtYearSet.Text = dateParts[0];
                        txtMonthSet.Text = dateParts[1];
                        txtDaySet.Text = dateParts[2];
                        cmbBank.SelectedValue = txset.BankTransactionId;
                    }
                }
                else
                {
                    MessageBox.Show("تراکنش یافت نشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }
            }
        }
        private void reload_bankaccs()
        {
            cmbBank.Items.Clear();
            List<BankAccount> banks = Database.GetBankAccounts();
            cmbBank.DisplayMember = "Name";
            cmbBank.ValueMember = "Id";
            cmbBank.Items.AddRange(banks.ToArray());

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate person belongs to current profile
            var person = Database.GetPersonById(PersonId);
            if (person == null || person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtYear.BackColor = Color.White;
            txtMonth.BackColor = Color.White;
            txtDay.BackColor = Color.White;

            string normalizedAmount = ConvertToEnglishDigits(txtAmount.Text);
            if (!decimal.TryParse(normalizedAmount, out decimal amount))
            {
                txtAmount.BackColor = Color.MistyRose;
                MessageBox.Show("مقدار درست نمی‌باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int year = Convert.ToInt32(txtYear.Text);
            int month = Convert.ToInt32(txtMonth.Text);
            int day = Convert.ToInt32(txtDay.Text);

            if (!IsValidPersianDate(year, month, day))
            {
                txtYear.BackColor = Color.MistyRose;
                txtMonth.BackColor = Color.MistyRose;
                txtDay.BackColor = Color.MistyRose;
                MessageBox.Show("تاریخ درست نمی‌باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string currency = cmbCurrency.SelectedItem?.ToString() ?? "تومان";
            string type = cmbType.SelectedItem?.ToString() ?? "بدهی";
            string description = string.IsNullOrWhiteSpace(txtDesc.Text) ? "بدون توضیحات" : txtDesc.Text.Trim();
            bool done = checkDone.Checked;

            // Save entered values to settings
            Settings.Default.DefaultCurrency = currency;
            Settings.Default.DefaultTransactionType = type;
            Settings.Default.DefaultAmount = amount;
            Settings.Default.DefaultDone = done;
            Settings.Default.DefaultDesc = description;
            Settings.Default.Save();

            var tx = new Models.Transaction
            {
                PersonId = PersonId,
                Amount = amount,
                Date = $"{year}/{month:D2}/{day:D2}",
                Type = type,
                Description = description,
                Currency = currency,
                Done = done
            };

            bool success = TransactionId >= 0
                ? Database.EditTransactionById(TransactionId, tx)
                : Database.AddTransaction(tx);

            if (checkDone.Checked)
            {
                if (TransactionId < 0)
                {
                    var txs = Database.GetTransactionsByPersonId(PersonId);
                    TransactionId = txs[txs.Length - 1].Id;
                }

                year = Convert.ToInt32(txtYearSet.Text);
                month = Convert.ToInt32(txtMonthSet.Text);
                day = Convert.ToInt32(txtDaySet.Text);

                if (!IsValidPersianDate(year, month, day))
                {
                    txtYearSet.BackColor = Color.MistyRose;
                    txtMonthSet.BackColor = Color.MistyRose;
                    txtDaySet.BackColor = Color.MistyRose;
                    MessageBox.Show("تاریخ درست نمی‌باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                var txset = new TransactionSettlement { 
                    TxId = TransactionId,
                    BankTransactionId = ((BankAccount)cmbBank.SelectedItem).Id,
                    Date = $"{year}/{month:D2}/{day:D2}"
                };
                success &= Database.AddTransactionSettlement(txset);
            }
            if (!success)
            {
                MessageBox.Show("خطا در ثبت اطلاعات.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (e.KeyChar == '.')
            {
                if (hasDecimal || cursorPos == 0 || string.IsNullOrEmpty(currentText))
                {
                    e.Handled = true;
                    return;
                }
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
                txtAmount.Text = amount.ToString(cmbCurrency.Text == "تومان" ? "N0" : "N2");
            }
            else
            {
                txtAmount.Text = cmbCurrency.Text == "تومان" ? "0" : "0.00";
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
            int daysInMonth = pc.GetDaysInMonth(year, month);

            return day >= 1 && day <= daysInMonth;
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

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void txtDay_TextChanged(object sender, EventArgs e) { }
    }
}
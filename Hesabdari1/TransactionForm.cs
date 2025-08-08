using System;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;
using Hesabdari1.Models;
using Hesabdari1.Properties;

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
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            var person = Database.GetPersonById(PersonId);
            if (person == null || person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtDaySet.Text = cal.GetDayOfMonth(today).ToString();
            txtMonthSet.Text = cal.GetMonth(today).ToString();
            txtYearSet.Text = cal.GetYear(today).ToString();

            if (TransactionId < 0)
            {
                if (!string.IsNullOrEmpty(Settings.Default.DefaultCurrency) && cmbCurrency.Items.Contains(Settings.Default.DefaultCurrency))
                {
                    cmbCurrency.SelectedItem = Settings.Default.DefaultCurrency;
                }
                else
                {
                    cmbCurrency.SelectedIndex = 0;
                }

                if (!string.IsNullOrEmpty(Settings.Default.DefaultTransactionType) && cmbType.Items.Contains(Settings.Default.DefaultTransactionType))
                {
                    cmbType.SelectedItem = Settings.Default.DefaultTransactionType;
                }
                else
                {
                    cmbType.SelectedIndex = 0;
                }

                txtAmount.Text = Settings.Default.DefaultAmount.ToString(cmbCurrency.SelectedItem?.ToString() == "ریال" ? "N0" : "N2");
                checkDone.Checked = Settings.Default.DefaultDone;
                txtDesc.Text = Settings.Default.DefaultDesc;

                cmbBank.Enabled = false;
                txtDaySet.Enabled = false;
                txtMonthSet.Enabled = false;
                txtYearSet.Enabled = false;
                cmbBank.SelectedIndex = cmbBank.Items.IndexOf("غیره");
            }
            else
            {
                var tx = Database.GetTransactionById(TransactionId);
                if (tx != null)
                {
                    if (tx.PersonId != PersonId)
                    {
                        MessageBox.Show("تراکنش انتخاب‌شده با شخص مطابقت ندارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Close();
                        return;
                    }

                    cmbCurrency.Text = tx.Currency;
                    txtAmount.Text = tx.Amount.ToString(cmbCurrency.Text == "ریال" ? "N0" : "N2");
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
                        if (txset != null)
                        {
                            dateParts = txset.Date.Split('/');
                            txtYearSet.Text = dateParts[0];
                            txtMonthSet.Text = dateParts[1];
                            txtDaySet.Text = dateParts[2];

                            if (txset.BankId > 0)
                            {
                                for (int i = 0; i < cmbBank.Items.Count; i++)
                                {
                                    if (((BankAccount)cmbBank.Items[i]).Id == txset.BankId)
                                    {
                                        cmbBank.SelectedIndex = i;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                cmbBank.SelectedIndex = cmbBank.Items.IndexOf("غیره");
                            }
                        }
                    }
                    else
                    {
                        cmbBank.SelectedIndex = cmbBank.Items.IndexOf("غیره");
                        cmbBank.Enabled = false;
                        txtDaySet.Enabled = false;
                        txtMonthSet.Enabled = false;
                        txtYearSet.Enabled = false;
                    }
                }
                else
                {
                    MessageBox.Show("تراکنش یافت نشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }
            }

            cmbBank.Enabled = checkDone.Checked;
            txtDaySet.Enabled = checkDone.Checked;
            txtMonthSet.Enabled = checkDone.Checked;
            txtYearSet.Enabled = checkDone.Checked;
            reload_bankaccs();
            if (!checkDone.Checked)
            {
                cmbBank.SelectedIndex = cmbBank.Items.IndexOf("غیره");
            }
        }

        private void reload_bankaccs()
        {
            cmbBank.Items.Clear();
            List<BankAccount> banks = Database.GetBankAccounts();
            var filteredBanks = banks.Where(x => x.Currency == cmbCurrency.Text).ToArray();

            foreach (var b in filteredBanks)
            {
                cmbBank.Items.Add(b);
            }
            // Filter banks by currency and add to combo box


            // Add "غیره" option
            cmbBank.Items.Add(new BankAccount { Id = -1, Name = "غیره" });

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var person = Database.GetPersonById(PersonId);
            if (person == null || person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtYear.BackColor = txtMonth.BackColor = txtDay.BackColor = Color.White;
            txtAmount.BackColor = Color.White;

            string normalizedAmount = ConvertToEnglishDigits(txtAmount.Text);
            if (!decimal.TryParse(normalizedAmount, out decimal amount))
            {
                txtAmount.BackColor = Color.MistyRose;
                MessageBox.Show("مقدار درست نمی‌باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) ||
                !int.TryParse(txtMonth.Text, out int month) ||
                !int.TryParse(txtDay.Text, out int day) ||
                !IsValidPersianDate(year, month, day))
            {
                txtYear.BackColor = txtMonth.BackColor = txtDay.BackColor = Color.MistyRose;
                MessageBox.Show("تاریخ درست نمی‌باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string currency = cmbCurrency.SelectedItem?.ToString() ?? "ریال";
            string type = cmbType.SelectedItem?.ToString() ?? "بدهی";
            string description = string.IsNullOrWhiteSpace(txtDesc.Text) ? "بدون توضیحات" : txtDesc.Text.Trim();
            bool done = checkDone.Checked;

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

            bool success;
            if (TransactionId >= 0)
            {
                success = Database.EditTransactionById(TransactionId, tx);
            }
            else
            {
                TransactionId = Database.AddTransaction(tx);
                success = TransactionId > 0;
            }

            if (!success)
            {
                MessageBox.Show("خطا در ثبت اطلاعات.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TransactionSettlement? ts = Database.GetTransactionSettlementByTxId(TransactionId);

            if (done)
            {
                if (!int.TryParse(txtYearSet.Text, out int setYear) ||
                    !int.TryParse(txtMonthSet.Text, out int setMonth) ||
                    !int.TryParse(txtDaySet.Text, out int setDay) ||
                    !IsValidPersianDate(setYear, setMonth, setDay))
                {
                    txtYearSet.BackColor = txtMonthSet.BackColor = txtDaySet.BackColor = Color.MistyRose;
                    MessageBox.Show("تاریخ تسویه درست نمی‌باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var selectedBank = cmbBank.SelectedItem as BankAccount;
                if (selectedBank == null)
                {
                    MessageBox.Show("لطفا یک حساب بانکی معتبر انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newSettlement = new TransactionSettlement
                {
                    TxId = TransactionId,
                    BankId = selectedBank.Id,
                    Date = $"{setYear}/{setMonth:D2}/{setDay:D2}",
                    BankTransactionId = -1
                };

                if (ts == null)
                {
                    if (!Database.AddTransactionSettlement(newSettlement, tx))
                    {
                        MessageBox.Show("خطا در ثبت اطلاعات تسویه.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    newSettlement.Id = ts.Id;
                    if (!Database.EditTransactionSettlementById(ts.Id, newSettlement))
                    {
                        MessageBox.Show("خطا در ویرایش اطلاعات تسویه.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            else
            {
                if (ts != null)
                {
                    Database.DeleteTransactionSettlementById(ts.Id);
                }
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
                txtAmount.Text = amount.ToString(cmbCurrency.Text == "ریال" ? "N0" : "N2");
            }
            else
            {
                txtAmount.Text = cmbCurrency.Text == "ریال" ? "0" : "0.00";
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

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            reload_bankaccs();
        }
        private void label1_Click(object sender, EventArgs e) { }
        private void txtDay_TextChanged(object sender, EventArgs e) { }

        private void checkDone_CheckedChanged(object sender, EventArgs e)
        {
            cmbBank.Enabled = checkDone.Checked;
            txtDaySet.Enabled = checkDone.Checked;
            txtMonthSet.Enabled = checkDone.Checked;
            txtYearSet.Enabled = checkDone.Checked;

            if (!checkDone.Checked)
            {
                cmbBank.SelectedIndex = cmbBank.Items.IndexOf("غیره");
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
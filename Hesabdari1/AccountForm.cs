using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows;
using OfficeOpenXml;
using System.Drawing;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Runtime.InteropServices.Marshalling;
using System.Data;

namespace Hesabdari1
{
    public partial class AccountForm : Form
    {
        public Models.Person Person { get; set; }
        public int PersonId { get; set; }
        private int sortColumn = -1; // Tracks the currently sorted column
        private SortOrder sortOrder = SortOrder.None; // Tracks the sort order
        private PersianCalendar cal;
        private DateTime today;

        public AccountForm(int personId)
        {
            cal = new PersianCalendar();
            today = DateTime.Now;

            PersonId = personId;
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Person = Database.GetPersonById(personId);
            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            InitializeComponent();
            lblName.Text = $"نام شخص: {Person.Name}";
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // Validate person belongs to current profile
            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            this.Text = $"{Person.Name}";
            this.AcceptButton = btnSave;
            this.CancelButton = btnSave;  // Esc triggers Cancel
            ResizeColumns();
            Resize += (s, e) => ResizeColumns();

            cmbCur.SelectedIndex = 3;
            cmbType.SelectedIndex = 2;
            cmbDone.SelectedIndex = 2;


            txtDayTo.Text = cal.GetDayOfMonth(today).ToString();
            txtMonthTo.Text = cal.GetMonth(today).ToString();
            txtYearTo.Text = cal.GetYear(today).ToString();

            txtDayFrom.Text = "01";
            txtMonthFrom.Text = "01";
            txtYearFrom.Text = "1390";

            lblToman.Text = "";
            lblGold.Text = "";
            lblDollar.Text = "";


            // Set default sort to Date column (index 0) in ascending order
            sortColumn = 0;
            sortOrder = SortOrder.Ascending;

            reloadTransactions();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var transForm = new TransactionForm(PersonId);
            transForm.FormClosed += (s, e) => reloadTransactions();
            transForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (listTransactions.SelectedItems.Count > 0)
            {
                int txid = Int32.Parse(listTransactions.SelectedItems[0].Tag?.ToString() ?? "-1");
                var transForm = new TransactionForm(PersonId, txid);
                transForm.FormClosed += (s, e) => reloadTransactions();
                transForm.ShowDialog();
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای ویرایش انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (listTransactions.SelectedItems.Count > 0)
            {
                var confirmResult = MessageBox.Show($"آیا از حذف {listTransactions.SelectedItems.Count} عدد تراکنش مطمئن هستید؟",
                                                    "تأیید حذف",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    foreach (ListViewItem transaction in listTransactions.SelectedItems)
                    {
                        Database.DeleteTransactionById((int)transaction.Tag);
                    }
                    reloadTransactions();
                }
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای حذف انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var rf = new RentForm(PersonId, this);
            rf.ShowDialog();
        }

        private void listTransactions_MouseClick(object sender, MouseEventArgs e)
        {
            // Validate person belongs to current profile

            //if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            //{
            //    MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            //{
            //    MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //if (e.Button == MouseButtons.Right && listTransactions.SelectedItems.Count == 1)
            //{
            //    if (MessageBox.Show("آیا از تغییر وضعیت تسویه مطمئن هستید؟", "تأیید", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        Models.Transaction tx = Database.GetTransactionById((int)listTransactions.SelectedItems[0].Tag);
            //        Models.Transaction newtx = tx;
            //        newtx.Done = !tx.Done;
            //        Database.EditTransactionById(tx.Id, newtx);
            //        reloadTransactions();
            //    }
            //}
        }

        private void ListTransactions_DoubleClick(object sender, EventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (listTransactions.SelectedItems.Count > 0)
            {
                int txid = Int32.Parse(listTransactions.SelectedItems[0].Tag?.ToString() ?? "-1");
                var transForm = new TransactionForm(PersonId, txid);
                transForm.FormClosed += (s, e) => reloadTransactions();
                transForm.ShowDialog();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog()
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Save Transactions as Excel",
                    FileName = $"{Person.Name}_Transactions_{DateTime.Now:yyyyMMdd}.xlsx"
                };
                ExcelPackage.License.SetNonCommercialPersonal("davai");
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Transactions");

                        int rowIndex = 1;
                        worksheet.Cells[rowIndex, 2].Value = ":نام شخص";
                        worksheet.Cells[rowIndex, 2].Style.Font.Bold = true;
                        worksheet.Cells[rowIndex, 1].Value = Person.Name;
                        rowIndex++;

                        if (!string.IsNullOrEmpty(Person.Phone))
                        {
                            worksheet.Cells[rowIndex, 2].Value = ":تلفن";
                            worksheet.Cells[rowIndex, 2].Style.Font.Bold = true;
                            worksheet.Cells[rowIndex, 1].Value = Person.Phone;
                            rowIndex++;
                        }
                        rowIndex++;

                        for (int col = 0; col < listTransactions.Columns.Count; col++)
                        {
                            worksheet.Cells[rowIndex, col + 1].Value = listTransactions.Columns[col].Text;
                            worksheet.Cells[rowIndex, col + 1].Style.Font.Bold = true;
                        }
                        int headerRow = rowIndex;
                        rowIndex++;

                        Dictionary<string, decimal> currencyTotals = new Dictionary<string, decimal>();

                        for (int i = 0; i < listTransactions.Items.Count; i++)
                        {
                            ListViewItem item = listTransactions.Items[i];
                            for (int col = 0; col < listTransactions.Columns.Count; col++)
                            {
                                string cellValue = item.SubItems[col].Text;

                                if (listTransactions.Columns[col] == colAmount)
                                {
                                    if (decimal.TryParse(cellValue.Replace(",", ""), out decimal amount))
                                    {
                                        worksheet.Cells[rowIndex, col + 1].Value = amount;

                                        string type = item.SubItems[colType.Index].Text;
                                        decimal multiplier = (type == "بدهی" ? 1 : -1);
                                        bool done = !string.IsNullOrEmpty(item.SubItems[colDone.Index].Text);
                                        multiplier *= done ? 0 : 1;
                                        decimal signedAmount = amount * multiplier;

                                        string currency = item.SubItems[colCur.Index].Text;
                                        if (currencyTotals.ContainsKey(currency))
                                            currencyTotals[currency] += signedAmount;
                                        else
                                            currencyTotals[currency] = signedAmount;

                                        if (currency == "ریال")
                                            worksheet.Cells[rowIndex, col + 1].Style.Numberformat.Format = "#,##0";
                                        else
                                            worksheet.Cells[rowIndex, col + 1].Style.Numberformat.Format = "#,##0.00";
                                    }
                                    else
                                    {
                                        worksheet.Cells[rowIndex, col + 1].Value = cellValue;
                                    }
                                }
                                else
                                {
                                    worksheet.Cells[rowIndex, col + 1].Value = cellValue;
                                }
                            }
                            rowIndex++;
                        }

                        if (currencyTotals.Count > 0)
                        {
                            rowIndex++;

                            foreach (var currency in currencyTotals.Keys)
                            {
                                decimal total = currencyTotals[currency];

                                worksheet.Cells[rowIndex, colAmount.Index + 2].Value = $"جمع {currency}:";
                                worksheet.Cells[rowIndex, colAmount.Index + 2].Style.Font.Bold = true;

                                string amountText = Math.Abs(total).ToString(currency == "ریال" ? "N0" : "N2");
                                string sign = total >= 0 ? " (بدهی)" : " (بستانکاری)";
                                worksheet.Cells[rowIndex, colAmount.Index + 1].Value = $"{amountText}{sign}";

                                worksheet.Cells[rowIndex, colAmount.Index + 1].Style.Font.Bold = true;
                                worksheet.Cells[rowIndex, colAmount.Index + 1].Style.HorizontalAlignment =
                                    OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;

                                rowIndex++;
                            }
                        }

                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        excelPackage.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در export به Excel: {ex.Message}",
                               "خطا",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        public void reloadTransactions()
        {
            try
            {
                // Validate person belongs to current profile
                if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
                {
                    MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
                {
                    MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                listTransactions.Items.Clear();

                Models.Transaction[] txs = Database.GetTransactionsByPersonId(PersonId);

                txtYearTo.BackColor = Color.White;
                txtMonthTo.BackColor = Color.White;
                txtDayTo.BackColor = Color.White;
                txtYearFrom.BackColor = Color.White;
                txtMonthFrom.BackColor = Color.White;
                txtDayFrom.BackColor = Color.White;

                int dayFrom = !string.IsNullOrEmpty(txtDayFrom.Text) ? Convert.ToInt32(txtDayFrom.Text) : 0;
                int dayTo = !string.IsNullOrEmpty(txtDayTo.Text) ? Convert.ToInt32(txtDayTo.Text) : 0;
                int monthFrom = !string.IsNullOrEmpty(txtMonthFrom.Text) ? Convert.ToInt32(txtMonthFrom.Text) : 0;
                int monthTo = !string.IsNullOrEmpty(txtMonthTo.Text) ? Convert.ToInt32(txtMonthTo.Text) : 0;
                int yearFrom = !string.IsNullOrEmpty(txtYearFrom.Text) ? Convert.ToInt32(txtYearFrom.Text) : 0;
                int yearTo = !string.IsNullOrEmpty(txtYearTo.Text) ? Convert.ToInt32(txtYearTo.Text) : 0;

                if (!TransactionForm.IsValidPersianDate(yearFrom, monthFrom, dayFrom))
                {
                    txtYearFrom.BackColor = Color.MistyRose;
                    txtMonthFrom.BackColor = Color.MistyRose;
                    txtDayFrom.BackColor = Color.MistyRose;
                    return;
                }
                if (!TransactionForm.IsValidPersianDate(yearTo, monthTo, dayTo))
                {
                    txtYearTo.BackColor = Color.MistyRose;
                    txtMonthTo.BackColor = Color.MistyRose;
                    txtDayTo.BackColor = Color.MistyRose;
                    return;
                }

                // Apply type, currency, and done filters
                if (cmbType.SelectedIndex < 2)
                {
                    txs = txs.Where(t => t.Type == cmbType.Text).ToArray();
                }

                if (cmbCur.SelectedIndex < 3)
                {
                    txs = txs.Where(t => t.Currency == cmbCur.Text).ToArray();
                }

                if (cmbDone.SelectedIndex < 2)
                {
                    if (cmbDone.SelectedIndex == 0)
                    {
                        txs = txs.Where(t => t.Done).ToArray();
                    }
                    else
                    {
                        txs = txs.Where(t => !t.Done).ToArray();
                    }
                }

                foreach (var tx in txs)
                {
                    if (tx == null) continue;

                    // Parse transaction date
                    string[] dateParts = tx.Date.Split('/');
                    bool isWithinDateRange = true;
                    if (dateParts.Length == 3)
                    {
                        try
                        {
                            int itemYear = Convert.ToInt32(dateParts[0]);
                            int itemMonth = Convert.ToInt32(dateParts[1]);
                            int itemDay = Convert.ToInt32(dateParts[2]);

                            // Check if transaction is within the date range
                            if (itemYear < yearFrom || itemYear > yearTo ||
                                (itemYear == yearFrom && itemMonth < monthFrom) ||
                                (itemYear == yearFrom && itemMonth == monthFrom && itemDay < dayFrom) ||
                                (itemYear == yearTo && itemMonth > monthTo) ||
                                (itemYear == yearTo && itemMonth == monthTo && itemDay > dayTo))
                            {
                                isWithinDateRange = false;
                            }
                        }
                        catch
                        {
                            isWithinDateRange = false; // Invalid date format, treat as out of range
                        }
                    }
                    else
                    {
                        isWithinDateRange = false; // Invalid date format
                    }

                    // Create ListViewItem
                    var item = new ListViewItem(tx.Date.ToString());
                    item.SubItems.Add(tx.Type);
                    item.SubItems.Add(tx.Amount.ToString(tx.Currency == "ریال" ? "N0" : "N2"));
                    item.SubItems.Add(tx.Currency);
                    item.SubItems.Add(tx.Done ? "✔" : "");
                    item.SubItems.Add(tx.Description);
                    item.Tag = tx.Id;

                    // Apply styling
                    if (tx.Done)
                    {
                        item.BackColor = Color.LightGreen;
                    }
                    if (!isWithinDateRange)
                    {
                        item.ForeColor = Color.Gray;
                    }

                    listTransactions.Items.Add(item);
                }

                // Reapply sorting if a column is already sorted
                if (sortColumn != -1)
                {
                    listTransactions.ListViewItemSorter = new ListViewItemComparer(sortColumn, sortOrder);
                    listTransactions.Sort();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری تراکنش‌ها: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResizeColumns()
        {
            int totalWidth = listTransactions.ClientSize.Width;

            colDate.Width = colDate.Width;
            colType.Width = colType.Width;
            colAmount.Width = colAmount.Width;
            colCur.Width = colCur.Width;
            colDone.Width = colDone.Width;

            int usedWidth = colDate.Width + colType.Width + colAmount.Width + colCur.Width + colDone.Width;
            colDesc.Width = totalWidth - usedWidth - 2;
        }

        private void listTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmbCur_SelectedIndexChanged(object sender, EventArgs e)
        {
            reloadTransactions();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            reloadTransactions();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnDate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate person belongs to current profile
                if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
                {
                    MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
                {
                    MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                txtYearTo.BackColor = Color.White;
                txtMonthTo.BackColor = Color.White;
                txtDayTo.BackColor = Color.White;
                txtYearFrom.BackColor = Color.White;
                txtMonthFrom.BackColor = Color.White;
                txtDayFrom.BackColor = Color.White;
                int dayFrom = Convert.ToInt32(txtDayFrom.Text);
                int dayTo = Convert.ToInt32(txtDayTo.Text);
                int monthFrom = Convert.ToInt32(txtMonthFrom.Text);
                int monthTo = Convert.ToInt32(txtMonthTo.Text);
                int yearFrom = Convert.ToInt32(txtYearFrom.Text);
                int yearTo = Convert.ToInt32(txtYearTo.Text);

                if (!TransactionForm.IsValidPersianDate(yearFrom, monthFrom, dayFrom))
                {
                    txtYearFrom.BackColor = Color.MistyRose;
                    txtMonthFrom.BackColor = Color.MistyRose;
                    txtDayFrom.BackColor = Color.MistyRose;
                    MessageBox.Show("تاریخ به درستی وارد نشده است!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!TransactionForm.IsValidPersianDate(yearTo, monthTo, dayTo))
                {
                    txtYearTo.BackColor = Color.MistyRose;
                    txtMonthTo.BackColor = Color.MistyRose;
                    txtDayTo.BackColor = Color.MistyRose;
                    MessageBox.Show("تاریخ به درستی وارد نشده است!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal tomanAmount = 0, dollarAmount = 0, goldAmount = 0;

                foreach (ListViewItem item in listTransactions.Items)
                {
                    if (item == null || !string.IsNullOrEmpty(item.SubItems[colDone.Index].Text)) continue;

                    string[] dateParts = item.SubItems[colDate.Index].Text.Split('/');
                    if (dateParts.Length != 3) continue;

                    int itemYear = Convert.ToInt32(dateParts[0]);
                    int itemMonth = Convert.ToInt32(dateParts[1]);
                    int itemDay = Convert.ToInt32(dateParts[2]);

                    if (itemYear < yearFrom || itemYear > yearTo) continue;
                    if (itemYear == yearFrom && itemMonth < monthFrom) continue;
                    if (itemYear == yearFrom && itemMonth == monthFrom && itemDay < dayFrom) continue;
                    if (itemYear == yearTo && itemMonth > monthTo) continue;
                    if (itemYear == yearTo && itemMonth == monthTo && itemDay > dayTo) continue;

                    string type = item.SubItems[colType.Index].Text;
                    string cur = item.SubItems[colCur.Index].Text;
                    decimal amount = decimal.Parse(item.SubItems[colAmount.Index].Text.Replace(",", ""));

                    decimal multiplier = (type == "بدهی" ? 1 : -1);
                    
                    switch (cur)
                    {
                        case "ریال":
                            tomanAmount += amount * multiplier;
                            break;
                        case "دلار":
                            dollarAmount += amount * multiplier;
                            break;
                        case "طلا":
                            goldAmount += amount * multiplier;
                            break;
                    }
                }

                UpdateAmountDisplay(txtDollar, lblDollar, dollarAmount, "N2");
                UpdateAmountDisplay(txtToman, lblToman, tomanAmount, "N0");
                UpdateAmountDisplay(txtGold, lblGold, goldAmount, "N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در پردازش اطلاعات: {ex.Message}", "خطا",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateAmountDisplay(TextBox amountBox, Label typeLabel, decimal amount, string format)
        {
            if (amount == 0)
            {
                amountBox.Text = "-";
                typeLabel.Text = "";
            }
            else
            {
                amountBox.Text = Math.Abs(amount).ToString(format);
                typeLabel.Text = amount > 0 ? "بدهی" : "بستانکار";
                typeLabel.ForeColor = amount > 0 ? Color.Red : Color.Green;
            }
        }

        private void ValidateNumericInput(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }

            TextBox textBox = (TextBox)sender;
            if (char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                int maxLength = (textBox.Name.Contains("Year")) ? 4 : 2;
                if (textBox.Text.Length >= maxLength && textBox.SelectedText.Length == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private void listTransactions_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            // Validate person belongs to current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Person == null || Person.ProfileId != AppContext.CurrentProfileId)
            {
                MessageBox.Show("شخص انتخاب‌شده در پروفایل جاری وجود ندارد یا نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Determine if the clicked column is already sorted
            if (e.Column == sortColumn)
            {
                // Reverse the sort order
                sortOrder = (sortOrder == SortOrder.Ascending) ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                // Set new column and default to ascending
                sortColumn = e.Column;
                sortOrder = SortOrder.Ascending;
            }

            // Set the ListViewItemSorter property
            listTransactions.ListViewItemSorter = new ListViewItemComparer(e.Column, sortOrder);

            // Perform the sort
            listTransactions.Sort();
        }

        private string PromptInput(string message)
        {
            return Microsoft.VisualBasic.Interaction.InputBox(message, "ورود اطلاعات", "");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            reloadTransactions();
        }

        private void btnAi_Click(object sender, EventArgs e)
        {
            List<string> details = new();
            foreach (ListViewItem item in listTransactions.Items)
            {
                if (item == null) continue;

                string date = item.SubItems[colDate.Index].Text;
                string type = item.SubItems[colType.Index].Text;
                string cur = item.SubItems[colCur.Index].Text;
                string amount = item.SubItems[colAmount.Index].Text.Replace(",", "");
                string desc = item.SubItems[colDesc.Index].Text;
                string done = item.SubItems[colDone.Index].Text;

                details.Add($"{date},{amount},{(type == "بدهی" ? "Debt" : "Credit")},{cur},{(string.IsNullOrEmpty(done) ? "unsetteled" : "setteled")},{(string.IsNullOrEmpty(desc) ? "بدون توضیحات" : desc)}");
            }

            // Join all transaction lines into one line with " | "
            string joined = string.Join("\n", details);

            string persian_date = $"{cal.GetYear(today)}/{cal.GetMonth(today)}/{cal.GetDayOfMonth(today)}";
            string prompt = $@"I want you to generate a formal, professional, and friendly financial report in Persian about this person or company's account named {Person.Name}. Focus on unsettled بدهی‌ها (debts) and بستانکاری‌ها (credits), and highlight any upcoming or recurring transactions.

                    Summarize the overall financial status at the end, including total unsettled debts and credits. Also, provide a final summary that includes (no more than 6 lines):
                    - An explanation of the account situation (e.g., balanced, debt-heavy, etc.)
                    - If there are rent relaited transactions remind them.
                    - A suggestion if further attention is needed (e.g., settle debts soon, review large credits)
                    - A simple, respectful thank-you

                    Use formal Persian language. Round vague or large amounts to cleaner values — for example, 1,234,323 ریال should appear as حدود ۱۲۰۰۰۰۰ ریال for easier reading.

                    Structure the report clearly in these sections:
                    - وضعیت فعلی حساب
                    - تراکنش‌های آینده
                    - خلاصه وضعیت مالی

                    Include today’s Hijri-Shamsi date: {persian_date} and the account name. The report should not exceed 50 lines.

                    The input below includes transaction records in this format: date, amount, type (debt/credit), currency, settled (yes/no), and description.

                    Write **only the report in Persian**, and do not mention the prompt or the prompt structure or offer further help at the end. Close only with the max 6-line final summary as instructed. Emoji usage is not restricted.

                    {joined}";
            var aiForm = new AiReport(prompt);
            aiForm.Show();
        }

        private void txtYearFrom_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtYearTo_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtMonthFrom_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtMonthTo_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtDayFrom_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtDayTo_TextChanged(object sender, EventArgs e) => reloadTransactions();
    }

    // Custom comparer for sorting ListView items
    public class ListViewItemComparer : System.Collections.IComparer
    {
        private int col;
        private SortOrder order;

        public ListViewItemComparer(int column, SortOrder sortOrder)
        {
            col = column;
            order = sortOrder;
        }

        public int Compare(object x, object y)
        {
            int returnVal = 0;
            ListViewItem itemX = (ListViewItem)x;
            ListViewItem itemY = (ListViewItem)y;

            // Handle different columns
            switch (col)
            {
                case 0: // Date column
                    // Assuming date format is Persian (yyyy/mm/dd)
                    string[] dateXParts = itemX.SubItems[col].Text.Split('/');
                    string[] dateYParts = itemY.SubItems[col].Text.Split('/');
                    if (dateXParts.Length == 3 && dateYParts.Length == 3)
                    {
                        try
                        {
                            DateTime dateX = new PersianCalendar().ToDateTime(
                                int.Parse(dateXParts[0]), int.Parse(dateXParts[1]), int.Parse(dateXParts[2]), 0, 0, 0, 0);
                            DateTime dateY = new PersianCalendar().ToDateTime(
                                int.Parse(dateYParts[0]), int.Parse(dateYParts[1]), int.Parse(dateYParts[2]), 0, 0, 0, 0);
                            returnVal = DateTime.Compare(dateX, dateY);
                        }
                        catch
                        {
                            returnVal = string.Compare(itemX.SubItems[col].Text, itemY.SubItems[col].Text);
                        }
                    }
                    else
                    {
                        returnVal = string.Compare(itemX.SubItems[col].Text, itemY.SubItems[col].Text);
                    }
                    break;
                case 2: // Amount column
                    // Parse amounts, removing commas
                    decimal amountX = 0, amountY = 0;
                    if (decimal.TryParse(itemX.SubItems[col].Text.Replace(",", ""), out decimal tempX))
                        amountX = tempX;
                    if (decimal.TryParse(itemY.SubItems[col].Text.Replace(",", ""), out decimal tempY))
                        amountY = tempY;
                    returnVal = amountX.CompareTo(amountY);
                    break;
                default: // Other columns (Type, Currency, Done, Description)
                    returnVal = string.Compare(itemX.SubItems[col].Text, itemY.SubItems[col].Text);
                    break;
            }

            // Adjust for sort order
            if (order == SortOrder.Descending)
                returnVal *= -1;

            return returnVal;
        }
    }
}
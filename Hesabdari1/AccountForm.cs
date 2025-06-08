using System;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;
using OfficeOpenXml;

namespace Hesabdari1
{
    public partial class AccountForm : Form
    {
        public Models.Person Person { get; set; }
        public int PersonId { get; set; }

        public AccountForm(int personId)
        {
            InitializeComponent();
            PersonId = personId;
            Person = Database.GetPersonById(personId);
            lblName.Text = $"نام شخص: {Person.Name}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var transForm = new TransactionForm(PersonId);
            transForm.FormClosed += (s, e) => reloadTransactions();
            transForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                var confirmResult = MessageBox.Show($"آیا از حذف {listTransactions.SelectedItems.Count} عدد تراکنش مطمعن هستید؟",
                                                        "تأیید حذف",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Question);
                // Loop through each selected transaction and delete it
                if (confirmResult == DialogResult.Yes)
                {
                    foreach (var transaction in listTransactions.SelectedItems)
                    {
                        Database.DeleteTransactionById((int)((ListViewItem)transaction).Tag);
                    }
                }
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای حذف انتخاب کنید.");

            reloadTransactions();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Placeholder for future save functionality
            Close();
        }

        private string PromptInput(string message)
        {
            // Simple way to get input from user
            return Microsoft.VisualBasic.Interaction.InputBox(message, "ورود اطلاعات", "");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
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

                        // Write person info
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
                        rowIndex++; // Add blank row

                        // Write column headers
                        for (int col = 0; col < listTransactions.Columns.Count; col++)
                        {
                            worksheet.Cells[rowIndex, col + 1].Value = listTransactions.Columns[col].Text;
                            worksheet.Cells[rowIndex, col + 1].Style.Font.Bold = true;
                        }
                        int headerRow = rowIndex;
                        rowIndex++;

                        // Create dictionary to store currency totals
                        Dictionary<string, decimal> currencyTotals = new Dictionary<string, decimal>();

                        // Write data rows
                        for (int i = 0; i < listTransactions.Items.Count; i++)
                        {
                            ListViewItem item = listTransactions.Items[i];
                            for (int col = 0; col < listTransactions.Columns.Count; col++)
                            {
                                string cellValue = item.SubItems[col].Text;

                                // Special handling for Amount column
                                if (listTransactions.Columns[col] == colAmount)
                                {
                                    // Remove thousands separators and parse as decimal
                                    if (decimal.TryParse(cellValue.Replace(",", ""), out decimal amount))
                                    {
                                        worksheet.Cells[rowIndex, col + 1].Value = amount;

                                        // Determine multiplier based on transaction type
                                        string type = item.SubItems[colType.Index].Text;
                                        decimal multiplier = (type == "بدهی" ? 1 : -1);
                                        bool done = !string.IsNullOrEmpty(item.SubItems[colDone.Index].Text);
                                        multiplier *= done ? 0 : 1;
                                        decimal signedAmount = amount * multiplier;

                                        // Update currency total
                                        string currency = item.SubItems[colCur.Index].Text;
                                        if (currencyTotals.ContainsKey(currency))
                                            currencyTotals[currency] += signedAmount;
                                        else
                                            currencyTotals[currency] = signedAmount;

                                        // Set number format
                                        if (currency == "تومان")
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

                        // Write currency totals if any exist
                        if (currencyTotals.Count > 0)
                        {
                            rowIndex++; // Add blank row before totals

                            foreach (var currency in currencyTotals.Keys)
                            {
                                decimal total = currencyTotals[currency];

                                // Write currency label
                                worksheet.Cells[rowIndex, colAmount.Index + 2].Value = $"جمع {currency}:";
                                worksheet.Cells[rowIndex, colAmount.Index + 2].Style.Font.Bold = true;

                                // Write total value (use absolute value with sign indication)
                                string amountText = Math.Abs(total).ToString(currency == "تومان" ? "N0" : "N2");
                                string sign = total >= 0 ? " (بدهی)" : " (بستانکاری)";
                                worksheet.Cells[rowIndex, colAmount.Index + 1].Value = $"{amountText}{sign}";

                                // Format and style
                                worksheet.Cells[rowIndex, colAmount.Index + 1].Style.Font.Bold = true;
                                worksheet.Cells[rowIndex, colAmount.Index + 1].Style.HorizontalAlignment =
                                    OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;

                                rowIndex++;
                            }
                        }

                        // Auto-fit columns
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Save file
                        excelPackage.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to Excel: {ex.Message}",
                               "Error",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void ResizeColumns()
        {
            int totalWidth = listTransactions.ClientSize.Width;

            // عرض ثابت برای بقیه ستون‌ها
            colDate.Width = colDate.Width;
            colType.Width = colType.Width;
            colAmount.Width = colAmount.Width;
            colCur.Width = colCur.Width;

            // محاسبه‌ی باقی‌مانده برای توضیحات
            int usedWidth = colDate.Width + colType.Width + colAmount.Width + colCur.Width;
            colDesc.Width = totalWidth - usedWidth - 2; // -2 برای اطمینان از عدم نمایش اسکرول افقی
        }

        public void reloadTransactions()
        {
            listTransactions.Items.Clear();

            Models.Transaction[] txs = Database.GetTransactionsByPersonId(PersonId);

            // Apply filters at query level if possible (more efficient)
            if (cmbType.SelectedIndex < 2)
            {
                txs = txs.Where(t => t.Type == cmbType.Text).ToArray();
            }

            if (cmbCur.SelectedIndex < 3)
            {
                txs = txs.Where(t => t.Currency == cmbCur.Text).ToArray();
            }

            foreach (var tx in txs.OrderByDescending(t => t.Date))
            {
                var item = new ListViewItem(tx.Date.ToString());
                item.SubItems.Add(tx.Type);
                item.SubItems.Add(tx.Amount.ToString(tx.Currency == "تومان" ? "N0" : "N2"));
                item.SubItems.Add(tx.Currency);
                item.SubItems.Add(tx.Done ? "✔" : "");
                item.SubItems.Add(tx.Description);
                item.Tag = tx.Id;
                listTransactions.Items.Add(item);
            }
        }


        private void AccountForm_Load(object sender, EventArgs e)
        {
            this.Text = $"{Person.Name}";
            ResizeColumns();
            Resize += (s, e) => ResizeColumns();
            // listTransactions.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            reloadTransactions();
            cmbCur.SelectedIndex = 3;
            cmbType.SelectedIndex = 2;

            PersianCalendar cal = new PersianCalendar();
            DateTime today = DateTime.Now;
            txtDayTo.Text = cal.GetDayOfMonth(today).ToString();
            txtMonthTo.Text = cal.GetMonth(today).ToString();
            txtYearTo.Text = cal.GetYear(today).ToString();

            // Set default date range to last transaction date or today
            if (listTransactions.Items.Count > 0)
            {
                // Get the last transaction date from the list
                string[] lastDate = listTransactions.Items[^1].SubItems[colDate.Index].Text.Split("/");
                txtDayFrom.Text = lastDate[2].ToString();
                txtMonthFrom.Text = lastDate[1].ToString();
                txtYearFrom.Text = lastDate[0].ToString();
            }
            else
            {
                // If no transactions, set to today
                txtDayFrom.Text = cal.GetDayOfMonth(today).ToString();
                txtMonthFrom.Text = cal.GetMonth(today).ToString();
                txtYearFrom.Text = cal.GetYear(today).ToString();
            }


            lblToman.Text = "";
            lblGold.Text = "";
            lblDollar.Text = "";
        }

        private void listTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListTransactions_DoubleClick(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                // Retrieve details from subitems
                int txid = Int32.Parse(listTransactions.SelectedItems[0].Tag?.ToString() ?? "-1");
                var transForm = new TransactionForm(PersonId, txid);
                transForm.FormClosed += (s, e) => reloadTransactions();
                transForm.ShowDialog();
            }
        }

        private void cmbCur_SelectedIndexChanged(object sender, EventArgs e)
        {
            reloadTransactions();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                int txid = Int32.Parse(listTransactions.SelectedItems[0].Tag?.ToString() ?? "-1");
                var transForm = new TransactionForm(PersonId, txid);
                transForm.FormClosed += (s, e) => reloadTransactions();
                transForm.ShowDialog();
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای ویرایش انتخاب کنید.");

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

                decimal tomanAmount = 0, dollarAmount = 0, goldAmount = 0;

                foreach (ListViewItem item in listTransactions.Items)
                {
                    if (item == null || !string.IsNullOrEmpty(item.SubItems[colDone.Index].Text)) continue;
                    
                    string[] dateParts = item.SubItems[colDate.Index].Text.Split('/');
                    if (dateParts.Length != 3) continue;

                    int itemYear = Convert.ToInt32(dateParts[0]);
                    int itemMonth = Convert.ToInt32(dateParts[1]);
                    int itemDay = Convert.ToInt32(dateParts[2]);

                    // Skip if outside date range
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
                        case "تومان":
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

                // Update UI with formatted values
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

                // Optional: Set color based on debt/credit
                typeLabel.ForeColor = amount > 0 ? Color.Red : Color.Green;
            }
        }

        private void ValidateNumericInput(object sender, KeyPressEventArgs e)
        {
            // Allow digits (0-9) and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true; // Block the input
            }

            // Optional: Limit length (e.g., 2 digits for day/month, 4 for year)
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

        private void btnRent_Click(object sender, EventArgs e)
        {
            var rf = new RentForm(PersonId, this);
            rf.ShowDialog();
        }

        private void listTransactions_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && listTransactions.SelectedItems.Count == 1)
            {
                Models.Transaction tx = Database.GetTransactionById((int)listTransactions.SelectedItems[0].Tag);
                Models.Transaction newtx = tx;
                newtx.Done = !tx.Done; // Toggle done status
                Database.EditTransactionById(tx.Id, newtx);
                reloadTransactions();
            }
        }
    }
}

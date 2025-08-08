using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;
using System.IO;
using Hesabdari1.Models;

namespace Hesabdari1
{
    public partial class BankManage : Form
    {
        public Models.BankAccount BankAcc { get; set; }
        public int BankId { get; set; }
        private int sortColumn = -1;
        private SortOrder sortOrder = SortOrder.None;
        private PersianCalendar cal;
        private DateTime today;

        public BankManage(int bankId)
        {
            cal = new PersianCalendar();
            today = DateTime.Now;

            InitializeComponent();
            BankId = bankId;
            BankAcc = bankId >= 0 ? Database.GetBankAccountById(bankId) : null;
            listTransactions.OwnerDraw = true; // Enable custom drawing
            listTransactions.DrawSubItem += listTransactions_DrawSubItem;
            listTransactions.DrawColumnHeader += listTransactions_DrawColumnHeader;
        }

        private void BankManageForm_Load(object sender, EventArgs e)
        {
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            this.AcceptButton = btnSave;
            this.CancelButton = btnSave;
            ResizeColumns();
            Resize += (s, e) => ResizeColumns();

            txtDayTo.Text = cal.GetDayOfMonth(today).ToString();
            txtMonthTo.Text = cal.GetMonth(today).ToString();
            txtYearTo.Text = cal.GetYear(today).ToString();

            txtDayFrom.Text = "01";
            txtMonthFrom.Text = "01";
            txtYearFrom.Text = "1390";

            cmbType.Items.Clear();
            cmbType.Items.AddRange(new object[] { "واریز", "برداشت", "همه" });
            cmbType.SelectedIndex = 2;


            // Set default sort to Date column (index 0) in ascending order
            sortColumn = 0;
            sortOrder = SortOrder.Ascending;

            reload_bankaccs();
            reloadTransactions();
        }

        private void UpdateBalanceDisplay()
        {
            if (cmbBank.SelectedItem != null)
            {
                BankAcc = Database.GetBankAccountById(BankId);
                var selectedBank = BankAcc;
                lblBalance.Text = selectedBank.Currency == "ریال" ? $"{selectedBank.Balance:N0} {selectedBank.Currency}" : $"{selectedBank.Balance:N2} {selectedBank.Currency}";
                lblBalance.ForeColor = selectedBank.Balance >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblBalance.Text = "0.00";
                lblBalance.ForeColor = Color.Black;
            }
        }

        private void reload_bankaccs()
        {
            cmbBank.Items.Clear();
            List<BankAccount> banks = Database.GetBankAccounts();
            cmbBank.DisplayMember = "Name";
            cmbBank.ValueMember = "Id";
            cmbBank.Items.AddRange(banks.ToArray());

            for (int i = 0; i < cmbBank.Items.Count; i++)
            {
                if (((BankAccount)cmbBank.Items[i]).Id == BankId)
                {
                    cmbBank.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var banktxform = new BankTransactionForm(BankId);
            banktxform.FormClosed += (s, e) => reloadTransactions();
            banktxform.FormClosed += (s, e) => UpdateBalanceDisplay();
            banktxform.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                int txid = Int32.Parse(listTransactions.SelectedItems[0].Tag?.ToString() ?? "-1");
                var banktxform = new BankTransactionForm(BankId, txid);
                banktxform.FormClosed += (s, e) => reloadTransactions();
                banktxform.ShowDialog();
            }
            else
                MessageBox.Show("لطفاً یک ردیف را برای ویرایش انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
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
                        Database.DeleteBankTransactionById((int)transaction.Tag);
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

        private void ListTransactions_DoubleClick(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                // Implementation for double-click editing (to be added later)
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog()
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Save Transactions as Excel",
                    FileName = $"{BankAcc?.Name ?? "Unknown"}_Transactions_{DateTime.Now:yyyyMMdd}.xlsx"
                };
                ExcelPackage.License.SetNonCommercialPersonal("davai");
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Transactions");

                        int rowIndex = 1;
                        worksheet.Cells[rowIndex, 2].Value = ":نام حساب";
                        worksheet.Cells[rowIndex, 2].Style.Font.Bold = true;
                        worksheet.Cells[rowIndex, 1].Value = BankAcc?.Name;
                        worksheet.Cells[rowIndex, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                        rowIndex++;

                        if (!string.IsNullOrEmpty(BankAcc?.Currency))
                        {
                            worksheet.Cells[rowIndex, 2].Value = ":ارز";
                            worksheet.Cells[rowIndex, 2].Style.Font.Bold = true;
                            worksheet.Cells[rowIndex, 1].Value = BankAcc?.Currency;
                            worksheet.Cells[rowIndex, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                            rowIndex++;
                        }
                        rowIndex++;

                        for (int col = 0; col < listTransactions.Columns.Count; col++)
                        {
                            worksheet.Cells[rowIndex, col + 1].Value = listTransactions.Columns[col].Text;
                            worksheet.Cells[rowIndex, col + 1].Style.Font.Bold = true;
                            worksheet.Cells[rowIndex, col + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }
                        rowIndex++;

                        decimal? finalBalance = null;

                        for (int i = 0; i < listTransactions.Items.Count; i++)
                        {
                            ListViewItem item = listTransactions.Items[i];
                            for (int col = 0; col < listTransactions.Columns.Count; col++)
                            {
                                string cellValue = item.SubItems[col].Text;

                                if (listTransactions.Columns[col] == colAmount ||
                                    listTransactions.Columns[col] == colBalanceBefore ||
                                    listTransactions.Columns[col] == colBalanceAfter)
                                {
                                    if (decimal.TryParse(cellValue.Replace(",", "").Replace("+", "").Replace("-", ""), out decimal amount))
                                    {
                                        worksheet.Cells[rowIndex, col + 1].Value = amount;
                                        worksheet.Cells[rowIndex, col + 1].Style.Numberformat.Format = BankAcc.Currency == "ریال" ? "#,##0" : "#,##0.00";
                                        worksheet.Cells[rowIndex, col + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

                                        if (listTransactions.Columns[col] == colBalanceAfter && amount != 0)
                                        {
                                            finalBalance = amount;
                                        }
                                    }
                                    else
                                    {
                                        worksheet.Cells[rowIndex, col + 1].Value = cellValue;
                                        worksheet.Cells[rowIndex, col + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                    }
                                }
                                else
                                {
                                    worksheet.Cells[rowIndex, col + 1].Value = cellValue;
                                    worksheet.Cells[rowIndex, col + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                }
                            }
                            rowIndex++;
                        }

                        if (listTransactions.Items.Count > 0 && finalBalance.HasValue)
                        {
                            rowIndex++;
                            worksheet.Cells[rowIndex, colBalanceAfter.Index + 1].Value = "موجودی نهایی:";
                            worksheet.Cells[rowIndex, colBalanceAfter.Index + 1].Style.Font.Bold = true;
                            worksheet.Cells[rowIndex, colBalanceAfter.Index].Value = finalBalance.Value.ToString(BankAcc.Currency == "ریال" ? "N0" : "N2");
                            worksheet.Cells[rowIndex, colBalanceAfter.Index].Style.Font.Bold = true;
                            worksheet.Cells[rowIndex, colBalanceAfter.Index].Style.Numberformat.Format = BankAcc.Currency == "ریال" ? "#,##0" : "#,##0.00";
                            worksheet.Cells[rowIndex, colBalanceAfter.Index].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                        }

                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        excelPackage.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در export به Excel: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void reloadTransactions()
        {
            try
            {
                listTransactions.Items.Clear();
                UpdateBalanceDisplay();
                Models.BankTransaction[] txs = Database.GetBankTransactionsByBankId(BankId);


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

                List<Models.BankTransaction> DateFiltered_txs = new List<Models.BankTransaction>();

                foreach (var tx in txs)
                {
                    if (tx == null) continue;

                    string[] dateParts = tx.Date.Split('/');
                    if (dateParts.Length != 3) continue;

                    int itemYear = Convert.ToInt32(dateParts[0]);
                    int itemMonth = Convert.ToInt32(dateParts[1]);
                    int itemDay = Convert.ToInt32(dateParts[2]);

                    if (itemYear < yearFrom || itemYear > yearTo) continue;
                    if (itemYear == yearFrom && itemMonth < monthFrom) continue;
                    if (itemYear == yearFrom && itemMonth == monthFrom && itemDay < dayFrom) continue;
                    if (itemYear == yearTo && itemMonth > monthTo) continue;
                    if (itemYear == yearTo && itemMonth == monthTo && itemDay > dayTo) continue;

                    DateFiltered_txs.Add(tx);
                }

                txs = DateFiltered_txs.ToArray();

                if (cmbType.SelectedIndex < 2)
                {
                    string typeFilter = cmbType.SelectedIndex == 0 ? "deposit" : "withdrawal";
                    txs = txs.Where(t => t.Type == typeFilter).ToArray();
                }

                foreach (var tx in txs)
                {
                    var item = new ListViewItem(tx.Date.ToString());
                    item.SubItems.Add(tx.Type == "deposit" ? "واریز" : "برداشت");
                    item.SubItems.Add((tx.Type == "deposit" ? "+" : "-") + tx.Amount.ToString(BankAcc?.Currency == "ریال" ? "N0" : "N2") ?? "-");
                    item.SubItems.Add(tx.BalanceBefore.ToString(BankAcc?.Currency == "ریال" ? "N0" : "N2") ?? "-");
                    item.SubItems.Add(tx.BalanceAfter.ToString(BankAcc?.Currency == "ریال" ? "N0" : "N2") ?? "-");
                    item.SubItems.Add(tx.Description ?? "");
                    item.Tag = tx.Id;
                    item.UseItemStyleForSubItems = false; // Allow custom subitem styling
                    listTransactions.Items.Add(item);
                }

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

            colDate.Width = 100;
            colType.Width = 150;
            colAmount.Width = 150;
            colBalanceBefore.Width = 150;
            colBalanceAfter.Width = 150;

            int usedWidth = colDate.Width + colType.Width + colAmount.Width + colBalanceBefore.Width + colBalanceAfter.Width;
            colDesc.Width = totalWidth - usedWidth - 2;
        }

        private void listTransactions_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            if (e.ColumnIndex == 2) // Amount column
            {
                string typeText = e.Item.SubItems[1].Text; // "واریز" or "برداشت"
                e.SubItem.ForeColor = typeText == "واریز" ? Color.Green : Color.Red;
                e.DrawText();
            }
            else
            {
                e.DrawDefault = true;
            }
        }

        private void listTransactions_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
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
                typeLabel.Text = amount > 0 ? "واریز" : "برداشت";
                typeLabel.ForeColor = amount > 0 ? Color.Green : Color.Red;
            }
        }

        private void ValidateNumericInput(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            TextBox textBox = (TextBox)sender;
            if (e.KeyChar == '.' && textBox.Text.Contains("."))
            {
                e.Handled = true;
            }

            if (char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
            {
                int maxLength = (textBox.Name.Contains("Year")) ? 4 : 10;
                if (textBox.Text.Length >= maxLength && textBox.SelectedText.Length == 0)
                {
                    e.Handled = true;
                }
            }
        }

        private void listTransactions_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == sortColumn)
            {
                sortOrder = (sortOrder == SortOrder.Ascending) ? SortOrder.Descending : SortOrder.Ascending;
            }
            else
            {
                sortColumn = e.Column;
                sortOrder = SortOrder.Ascending;
            }

            listTransactions.ListViewItemSorter = new ListViewItemComparer(e.Column, sortOrder);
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

        private void cmbBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBank.SelectedItem != null)
            {
                BankId = ((BankAccount)cmbBank.SelectedItem).Id;
                BankAcc = (BankAccount)cmbBank.SelectedItem;
                reloadTransactions();

            }
        }

        private void btnAddAcc_Click(object sender, EventArgs e)
        {
            string name = PromptInput("نام حساب را وارد کنید:");
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("نام حساب نمی‌تواند خالی باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string curInput = PromptInput("ارز را انتخاب کنید (1 برای ریال، 2 برای طلا، 3 برای دلار):");
            string currency;
            switch (curInput.Trim())
            {
                case "1":
                    currency = "ریال";
                    break;
                case "2":
                    currency = "طلا";
                    break;
                case "3":
                    currency = "دلار";
                    break;
                default:
                    MessageBox.Show("انتخاب ارز نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            string balanceInput = PromptInput("موجودی اولیه حساب را وارد کنید:");
            if (!decimal.TryParse(balanceInput, out decimal balance) || balance < 0)
            {
                MessageBox.Show("موجودی باید یک عدد معتبر و غیرمنفی باشد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var bankAcc = new Models.BankAccount
            {
                Name = name.Trim(),
                Currency = currency,
                Balance = balance
            };

            try
            {
                bool newBankId = Database.AddBankAccount(bankAcc);
                if (!newBankId)
                {
                    MessageBox.Show("خطا در افزودن حساب بانکی.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                reload_bankaccs();
                reloadTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در افزودن حساب بانکی: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveAcc_Click(object sender, EventArgs e)
        {
            if (cmbBank.SelectedItem == null)
            {
                MessageBox.Show("لطفاً یک حساب بانکی برای حذف انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedBankId = BankId;
            var bankAcc = Database.GetBankAccountById(selectedBankId);
            if (bankAcc == null)
            {
                MessageBox.Show("حساب انتخاب‌شده نامعتبر است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirmResult = MessageBox.Show($"آیا از حذف حساب '{bankAcc.Name}' مطمئن هستید؟\nاین عمل تمام تراکنش‌های مرتبط را حذف می‌کند.",
                                               "تأیید حذف",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);
            if (confirmResult != DialogResult.Yes)
                return;

            try
            {
                bool success = Database.DeleteBankAccountById(selectedBankId);
                if (!success)
                {
                    MessageBox.Show("خطا در حذف حساب بانکی.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                BankId = -1;
                BankAcc = null;
                reload_bankaccs();
                reloadTransactions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در حذف حساب بانکی: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtYearFrom_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtMonthFrom_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtDayFrom_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtDayTo_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtMonthTo_TextChanged(object sender, EventArgs e) => reloadTransactions();

        private void txtYearTo_TextChanged(object sender, EventArgs e) => reloadTransactions();
    }
}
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

                        // Write column headers
                        for (int col = 0; col < listTransactions.Columns.Count; col++)
                        {
                            worksheet.Cells[1, col + 1].Value = listTransactions.Columns[col].Text;
                            worksheet.Cells[1, col + 1].Style.Font.Bold = true;
                        }

                        // Write data rows
                        for (int row = 0; row < listTransactions.Items.Count; row++)
                        {
                            for (int col = 0; col < listTransactions.Columns.Count; col++)
                            {
                                string cellValue = listTransactions.Items[row].SubItems[col].Text;

                                // Special handling for Amount column (assuming it's colAmount)
                                if (listTransactions.Columns[col] == colAmount) // Replace with your actual amount column
                                {
                                    // Remove thousands separators and parse as decimal
                                    if (decimal.TryParse(cellValue.Replace(",", ""), out decimal amount))
                                    {
                                        worksheet.Cells[row + 2, col + 1].Value = amount;
                                        // Set number format to prevent comma separation
                                        worksheet.Cells[row + 2, col + 1].Style.Numberformat.Format = "0";
                                    }
                                    else
                                    {
                                        worksheet.Cells[row + 2, col + 1].Value = cellValue;
                                    }
                                }
                                else
                                {
                                    worksheet.Cells[row + 2, col + 1].Value = cellValue;
                                }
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

        private void reloadTransactions()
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
                item.SubItems.Add(tx.Amount.ToString("N0"));
                item.SubItems.Add(tx.Currency);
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
        }

        private void listTransactions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ListTransactions_DoubleClick(object sender, EventArgs e)
        {
            if (listTransactions.SelectedItems.Count > 0)
            {
                var item = listTransactions.SelectedItems[0];
                var txId = item.Tag?.ToString() ?? "Null";

                // Retrieve details from subitems
                string date = item.SubItems[0].Text;
                string type = item.SubItems[1].Text;
                string amount = item.SubItems[2].Text;
                string currency = item.SubItems[3].Text;
                string description = item.SubItems[4].Text;

                string message = $"🧾 Transaction ID: {txId}\n📅 Date: {date}\n📄 Type: {type}\n💰 Amount: {amount} {currency}\n📝 Description: {description}";

                MessageBox.Show(message, "Transaction Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    }
}

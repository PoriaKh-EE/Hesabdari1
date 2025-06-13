using Hesabdari1.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hesabdari1
{
    public partial class GlobalReport : Form
    {
        private int sortColumn = -1;
        private SortOrder sortOrder = SortOrder.None; // Tracks the sort order

        public GlobalReport()
        {
            InitializeComponent();

        }

        private void ListPeople_ColumnClick(object sender, ColumnClickEventArgs e)
        {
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
            listPeople.ListViewItemSorter = new ListViewItemComparer(e.Column, sortOrder);

            // Perform the sort
            listPeople.Sort();
        }

        private void GlobalReport_Load(object sender, EventArgs e)
        {
            lblCur.Text = "-";
            lblDate.Text = "-";
            lblNumTx.Text = "0";
            lblSum.Text = "0";
            cmbCurrency.Text = cmbCurrency.Items[0].ToString();
            txtYearFrom.Text = "1390"; txtMonthFrom.Text = "01"; txtDayFrom.Text = "01";
            PersianCalendar cal = new PersianCalendar();
            DateTime today = DateTime.Now;
            txtDayTo.Text = cal.GetDayOfMonth(today).ToString();
            txtMonthTo.Text = cal.GetMonth(today).ToString();
            txtYearTo.Text = cal.GetYear(today).ToString();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            string Cur = cmbCurrency.SelectedItem?.ToString() ?? "تومان";
            bool All = checkDones.Checked;
            string DateFrom = GetPersianDate(txtYearFrom, txtMonthFrom, txtDayFrom);
            string DateTo = GetPersianDate(txtYearTo, txtMonthTo, txtDayTo);

            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog()
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Save Global Report",
                    FileName = $"GlobalReport_{Cur}_{DateTime.Now:yyyyMMdd}.xlsx"
                };

                ExcelPackage.License.SetNonCommercialPersonal("davai");

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Global Report");

                        int rowIndex = 1;

                        worksheet.Cells[rowIndex, 1].Value = "گزارش ارزی";
                        worksheet.Cells[rowIndex, 1].Style.Font.Bold = true;
                        worksheet.Cells[rowIndex, 1].Style.Font.Size = 14;
                        rowIndex++;

                        worksheet.Cells[rowIndex, 2].Value = "ارز:";
                        worksheet.Cells[rowIndex, 1].Value = Cur;
                        rowIndex++;

                        worksheet.Cells[rowIndex, 2].Value = "بازه زمانی:";
                        worksheet.Cells[rowIndex, 1].Value = All ? "تمام تاریخ ها" : $"{DateFrom} - {DateTo}";
                        rowIndex++;

                        worksheet.Cells[rowIndex, 2].Value = "تعداد تراکنش‌ها:";
                        worksheet.Cells[rowIndex, 1].Value = lblNumTx.Text;
                        rowIndex++;

                        worksheet.Cells[rowIndex, 2].Value = "جمع کل:";
                        worksheet.Cells[rowIndex, 1].Value = lblSum.Text;
                        rowIndex += 2;

                        // Headers
                        for (int col = 0; col < listPeople.Columns.Count; col++)
                        {
                            worksheet.Cells[rowIndex, col + 1].Value = listPeople.Columns[col].Text;
                            worksheet.Cells[rowIndex, col + 1].Style.Font.Bold = true;
                            worksheet.Cells[rowIndex, col + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            worksheet.Cells[rowIndex, col + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                        }
                        rowIndex++;

                        // Data Rows
                        for (int i = 0; i < listPeople.Items.Count; i++)
                        {
                            ListViewItem item = listPeople.Items[i];
                            for (int col = 0; col < item.SubItems.Count; col++)
                            {
                                string value = item.SubItems[col].Text;

                                if (col == 2 && decimal.TryParse(value.Replace(",", ""), out decimal amount))
                                {
                                    worksheet.Cells[rowIndex, col + 1].Value = amount;
                                    worksheet.Cells[rowIndex, col + 1].Style.Numberformat.Format =
                                        Cur == "تومان" ? "#,##0" : "#,##0.00";
                                }
                                else
                                {
                                    worksheet.Cells[rowIndex, col + 1].Value = value;
                                }
                            }
                            rowIndex++;
                        }

                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                        excelPackage.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در خروجی گرفتن به Excel: {ex.Message}",
                                "خطا",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void UpdateReportForm(string Cur, bool All, bool Dones, string DateFrom, string DateTo)
        {
            lblCur.Text = Cur;
            lblDate.Text = All ? "تمام تاریخ ها" : $"{DateFrom} - {DateTo}";
            lblNumTx.Text = "0";
            lblSum.Text = "0";

            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفا یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            int sumTx = 0;
            decimal sumTotal = 0;
            Person[] people = Database.GetPersons(AppContext.CurrentProfileId); // Filter by current profile
            var persianCalendar = new PersianCalendar();
            listPeople.Items.Clear();
            foreach (Person person in people)
            {
                decimal sum = 0;
                Transaction[] transactions = Database.GetTransactionsByPersonId(person.Id);

                foreach (Transaction transaction in transactions)
                {
                    if (transaction.Currency == Cur)
                    {
                        if (transaction.Done && !Dones) continue;

                        bool TryParsePersianDate(string dateString, out DateTime result)
                        {
                            result = default;
                            try
                            {
                                var parts = dateString.Split('/');
                                if (parts.Length != 3) return false;

                                int year = int.Parse(parts[0]);
                                int month = int.Parse(parts[1]);
                                int day = int.Parse(parts[2]);

                                result = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
                                return true;
                            }
                            catch
                            {
                                return false;
                            }
                        }

                        // Inside your logic
                        if (All ||
                            (TryParsePersianDate(transaction.Date, out DateTime transDate) &&
                        TryParsePersianDate(DateFrom, out DateTime fromDate) &&
                             TryParsePersianDate(DateTo, out DateTime toDate) &&
                             transDate >= fromDate && transDate <= toDate))
                        {
                            int multiplier = transaction.Type == "بدهی" ? -1 : 1;
                            sum += (decimal)transaction.Amount * multiplier;
                            sumTx++;
                        }
                    }
                }

                if (sum != 0)
                {
                    sumTotal += sum;
                    var item = new ListViewItem(person.Name);
                    item.SubItems.Add(sum > 0 ? "بستانکاری" : "بدهی");
                    item.SubItems.Add(Math.Abs(sum).ToString(Cur == "تومان" ? "N0" : "N2"));
                    listPeople.Items.Add(item);
                }
            }

            lblNumTx.Text = sumTx.ToString();
            lblSum.Text = Math.Abs(sumTotal).ToString(Cur == "تومان" ? "N0" : "N2") + " " + (sumTotal != 0 ? (sumTotal > 0 ? "(بستانکاری)" : "(بدهی)") : "(صفر)");
        }

        private void checkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (checkAll.Checked)
            {
                txtDayFrom.ReadOnly = true; txtDayTo.ReadOnly = true;
                txtMonthFrom.ReadOnly = true; txtMonthTo.ReadOnly = true;
                txtYearFrom.ReadOnly = true; txtYearTo.ReadOnly = true;
            }
            else
            {
                txtDayFrom.ReadOnly = false; txtDayTo.ReadOnly = false;
                txtMonthFrom.ReadOnly = false; txtMonthTo.ReadOnly = false;
                txtYearFrom.ReadOnly = false; txtYearTo.ReadOnly = false;
            }
        }

        private string GetPersianDate(TextBox tbyear, TextBox tbmonth, TextBox tbday)
        {
            int day = Convert.ToInt32(tbday.Text);
            int month = Convert.ToInt32(tbmonth.Text);
            int year = Convert.ToInt32(tbyear.Text);

            if (!TransactionForm.IsValidPersianDate(year, month, day))
            {
                MessageBox.Show("تاریخ به درستی وارد نشده است!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }

            return $"{year:0000}/{month:00}/{day:00}";
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validate current profile
            if (AppContext.CurrentProfileId <= 0 || AppContext.CurrentProfile == null)
            {
                MessageBox.Show("پروفایل جاری تنظیم نشده است. لطفاً یک پروفایل انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string startDate = GetPersianDate(txtYearFrom, txtMonthFrom, txtDayFrom);
                string endDate = GetPersianDate(txtYearTo, txtMonthTo, txtDayTo);

                if (string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate))
                {
                    MessageBox.Show("تاریخ به درستی وارد نشده است!", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool all = checkAll.Checked;
                bool dones = checkDones.Checked;

                string currency = cmbCurrency.SelectedItem?.ToString() ?? "تومان";

                UpdateReportForm(currency, all, dones, startDate, endDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در پردازش اطلاعات: {ex.Message}", "خطا",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
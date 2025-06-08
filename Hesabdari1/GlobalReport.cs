using Hesabdari1.Models;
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

namespace Hesabdari1
{
    public partial class GlobalReport : Form
    {
        private bool All;
        private string Cur;
        private string DateFrom, DateTo;
        private bool Dones;

        public GlobalReport(string cur, bool all, bool dones, string dateFrom, string dateTo)
        {
            InitializeComponent();
            All = all;
            DateFrom = dateFrom;
            DateTo = dateTo;
            Cur = cur;
            Dones = dones;
        }

        private void GlobalReport_Load(object sender, EventArgs e)
        {
            lblCur.Text = Cur;
            lblDate.Text = All ? "تمام تاریخ ها" : $"{DateFrom} - {DateTo}";
            lblNumTx.Text = "0";
            lblSum.Text = "0";

            int sumTx = 0;
            decimal sumTotal = 0;
            Person[] people = Database.GetPersons();
            var persianCalendar = new PersianCalendar();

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
            lblSum.Text = Math.Abs(sumTotal).ToString(Cur == "تومان" ? "N0" : "N2") + " " + (sumTotal > 0 ? "(بستانکاری)" : "(بدهی)");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hesabdari1.Models
{
    public class BankTransaction()
    {
        public int Id { get; set; } = -1;
        public int BankId { get; set; } = -1;
        public string Date { get; set; } = ""; // You may use DateTime if you prefer
        public string Type { get; set; } = ""; // بدهی / بستانکاری
        public decimal Amount { get; set; } = 0;
        public string Description { get; set; } = "";

        public decimal BalanceBefore = 0;
        public decimal BalanceAfter = 0;
    }
}

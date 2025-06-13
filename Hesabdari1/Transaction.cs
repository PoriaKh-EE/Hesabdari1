using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hesabdari1.Models
{
    public class Transaction()
    {
        public int Id { get; set; } = -1;
        public int PersonId { get; set; } = -1;
        public string Date { get; set; } = ""; // You may use DateTime if you prefer
        public string Type { get; set; } = ""; // بدهی / بستانکاری
        public decimal Amount { get; set; } = 0;
        public string Currency { get; set; } = ""; // تومان / دلار / طلا
        public string Description { get; set; } = "";

        public bool Done { get; set; } = false;

        public int SettleId { get; set; } = -1;
    }
}

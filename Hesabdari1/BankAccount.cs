using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hesabdari1.Models
{
    public class BankAccount()
    {

        public int Id { get; set; } = -1;
        public string Name { get; set; } = "";
        public decimal Balance { get; set; } = 0;

        public string Currency { get; set; } = "";

        public override string ToString()
        {
            return Currency == "تومان" ? $"{Balance:N0} {Currency} - {Name}" : $"{Balance:N2} {Currency} - {Name}";
        }
    }


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hesabdari1.Models
{
    public class TransactionSettlement()
    {
        public int Id { get; set; } = -1;
        public int TxId { get; set; } = -1;
        public string Date { get; set; } = "";
        public int BankTransactionId { get; set; } = -1;
        public int BankId { get; set; } = -1;
    }
}

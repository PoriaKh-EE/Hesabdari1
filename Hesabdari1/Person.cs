using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hesabdari1.Models
{
    public class Person()
    {
        public string Name { get; set; } = ""; // Assigning parameter to property
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Notes { get; set; } = "";
        public int Id { get; set; } = -1;       // Assigning parameter to property

        public int ProfileId { get; set; } = -1; // Foreign key
        public override string ToString()
        {
            return Name;
        }
    }

}

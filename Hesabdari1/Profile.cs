using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hesabdari1.Models
{
    public class Profile()
    {
        public int Id { get; set; } = -1;
        public string Name { get; set; } = "";  // "Personal", "Business", etc.
        public string Type { get; set; } = "";  // Optional: Categorize further
    }
}

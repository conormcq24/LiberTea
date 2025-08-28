using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liber_Tea_Customer_Directory.Models
{
    public class Customer
    {
        public int id { get; set; } 
        public string lastName { get; set; } = string.Empty;
        public string firstName { get; set; } = string.Empty;
        public string street { get; set; } = string.Empty;
        public string city { get; set; } = string.Empty; 
        public string zip { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public DateOnly dob { get; set; }

    }
}

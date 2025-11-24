using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Worker.Models
{
    public class Contact
    {
        private string? office;
        private int floor;

        public Contact(string? office, int floor)
        {
            this.office = office;
            this.floor = floor;
        }
    }
}

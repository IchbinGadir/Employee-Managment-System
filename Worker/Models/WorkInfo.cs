using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worker.Models
{
    public struct WorkInfo
    {
        public string OfficeNumber { get; set; }
        public int Floor { get; set; }

        public WorkInfo(string officeNumber, int floor) 
        {
            if (string.IsNullOrWhiteSpace(officeNumber))
            {
                throw new ArgumentException("Office number cannot be null or empty.", nameof(officeNumber));
            }
            if (floor < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(floor), "Floor number cannot be negative.");
            }
            OfficeNumber = officeNumber;
            Floor = floor;
        }
    }
}

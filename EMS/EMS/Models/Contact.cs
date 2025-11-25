using EMS.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Models
{
    public struct Contact
    {
        public string OfficeNumber { get; set; }
        public int Floor { get; set; }
        public Contact(string officeNumber, int floor)
        {
            if (floor < 0)
            {
                throw new InvalidWorkInfoException();
            }
            if (string.IsNullOrWhiteSpace(officeNumber))
            {
                throw new InvalidWorkInfoException();
            }
            OfficeNumber = officeNumber;
            Floor = floor;
        }
    }
}

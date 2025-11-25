using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Exceptions
{
    public class NameLengthException : Exception
    {
        public NameLengthException() : base("Name must be bigger than 3 and less than 25") { }
        public NameLengthException(string message) : base(message) { }
    }
}

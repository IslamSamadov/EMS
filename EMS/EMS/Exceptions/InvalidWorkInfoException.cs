using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Exceptions
{
    public class InvalidWorkInfoException : Exception
    {
        public InvalidWorkInfoException() : base("Work info is invalid.") { }
        public InvalidWorkInfoException(string message) : base(message) { }
    }
}

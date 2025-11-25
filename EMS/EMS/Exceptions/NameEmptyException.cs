using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Exceptions
{
    public class NameEmptyException : Exception
    {
        public NameEmptyException() : base("Name is empty.") { }
        public NameEmptyException(string message) : base(message) { }
    }
}

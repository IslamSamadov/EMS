using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Exceptions
{
    public class DuplicateEmployeeException : Exception
    {
        public DuplicateEmployeeException() : base("Employee already exists.") { }
        public DuplicateEmployeeException(string message) : base(message) { }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Exceptions
{
    public class InvalidSalaryException : Exception
    {
        public InvalidSalaryException() : base("Salary must be greater than zero") { }
        public InvalidSalaryException(string message) : base(message) { }
    }
}

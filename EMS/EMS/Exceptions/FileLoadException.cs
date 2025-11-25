using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Exceptions
{
    public class FileLoadException : Exception
    {
        public FileLoadException() : base("Couldn't load file.") { }
        public FileLoadException(string message) : base(message) { }
    }
}

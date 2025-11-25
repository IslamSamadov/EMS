using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMS.Exceptions;
using EMS.Models;

namespace EMS.Models
{
    public abstract class Person
    {
        public int Id { get; set; }
        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                if (value.Length < 3 || value.Length > 25)
                {
                    throw new NameLengthException();
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new NameEmptyException();
                }
                name = value;
            }
        }
        public abstract void PrintInfo();
        public Person(int id,string name)
        {
            Id = id;
            Name = name;
        }
    }
}

using EMS.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Models
{
    public class Employee : Person
    {
        public DateOnly HireDate { get; set; }
        private string department;
        public string Department
        {
            get { return department; }
            set
            {
                if (value.Length < 5 || value.Length > 6)
                {
                    throw new NameLengthException();
                }
                if (string.IsNullOrEmpty(value))
                {
                    throw new NameEmptyException();
                }
                value = department;
            }
        }
        private decimal salary;
        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                {
                    throw new InvalidSalaryException();
                }
                salary = value;
            }
        }
        public Position? Position { get; set; }
        public Contact WorkInfo { get; set; }
        public Employee(int id, 
            string name,
            string department,
            decimal salary,
            Position position,
            string officeNumber,
            int floor):base(id,name)
        {
            Salary = salary;
            HireDate = DateOnly.FromDateTime(DateTime.Now);
            Department = department;
            Position = position;
            WorkInfo = new Contact(officeNumber,floor);
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"Id: {Id} | Name: {Name} | Position: {Position} " +
                $"| Salary: {Salary} | Office Number: {WorkInfo.OfficeNumber} | " +
                $"Floor: {WorkInfo.Floor} | Hired Date: {HireDate}");
        }
    }
}

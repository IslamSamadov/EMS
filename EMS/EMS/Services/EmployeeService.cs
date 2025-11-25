using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMS.Models;
using EMS.Exceptions;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Newtonsoft.Json.Linq;

namespace EMS.Services
{
    public static class EmployeeService
    {
        public static List<Employee> employees = new List<Employee>();
        public static void IdCheck(int id)
        {
            if (employees.Any(e => e.Id == id))
            {
                throw new DuplicateEmployeeException();
            }
        }
        public static void NameCheck(string name)
        {
            if (name.Length < 3 || name.Length > 25)
            {
                throw new NameLengthException();
            }
            if (string.IsNullOrEmpty(name))
            {
                throw new NameEmptyException();
            }
        }
        public static void SalaryCheck(decimal salary)
        {
            if (salary < 0)
            {
                throw new InvalidSalaryException();
            }
        }
        public static void AddEmployee()
        {
            Console.WriteLine("Employee id daxil edin.");
            int id = int.Parse(Console.ReadLine());
            IdCheck(id);
            Console.WriteLine("Employee adi daxil edin.");
            string name = Console.ReadLine();
            NameCheck(name);
            Console.WriteLine("Position elave edin.");
            Position position = Enum.Parse<Position>(Console.ReadLine(), true);
            Console.WriteLine("Salary elave edin.");
            decimal salary = decimal.Parse(Console.ReadLine());
            SalaryCheck(salary);
            Console.WriteLine("Department elave edin.");
            string department = Console.ReadLine();
            if (department.Length < 5 || department.Length > 6)
            {
                throw new NameLengthException();
            }
            if (string.IsNullOrEmpty(department))
            {
                throw new NameEmptyException();
            }
            Console.WriteLine("Office Number elave edin.");
            string officeNumber = Console.ReadLine();
            Console.WriteLine("Floor elave edin.");
            int floor = int.Parse(Console.ReadLine());
            employees.Add(new Employee(id, name, department, salary, position, officeNumber, floor));
        }
        public static void RemoveEmployee()
        {
            if (employees.Count == 0)
            {
                throw new ArgumentException("There are no employees.");
            }
            Console.WriteLine("Employee id daxil edin.");
            int id = int.Parse(Console.ReadLine());
            if (!employees.Any(e => e.Id == id))
            {
                throw new ArgumentException("Id not found");
            }
            employees.RemoveAll(e => e.Id == id);
        }
        public static void SearchEmployee()
        {
            if (employees.Count == 0)
            {
                throw new ArgumentException("There are no employees.");
            }
            Console.WriteLine("Employee id daxil edin.");
            int id = int.Parse(Console.ReadLine());
            if (!employees.Any(e => e.Id == id))
            {
                throw new ArgumentException("Id not found");
            }
            foreach (Employee employee in employees)
            {
                if (employee.Id == id)
                    employee.PrintInfo();
            }
        }
        public static void UpdateEmployee()
        {
            if (employees.Count == 0)
            {
                throw new ArgumentException("There are no employees.");
            }
            Console.WriteLine("Employee id daxil edin.");
            int id = int.Parse(Console.ReadLine());
            if (!employees.Any(e => e.Id == id))
            {
                throw new ArgumentException("Id not found");
            }
            Console.WriteLine("Employee neyini update etmek isteyirsiz\n" +
                "1. Id\n" +
                "2. Name\n" +
                "3. Position\n" +
                "4. Salary");
            int line = int.Parse(Console.ReadLine());
            switch (line)
            {
                case 1:
                    Console.WriteLine("Employee id daxil edin.");
                    int employeeId = int.Parse(Console.ReadLine());
                    employees.Find(e => e.Id == id).Id = employeeId;
                    break;
                case 2:
                    Console.WriteLine("Employee adi daxil edin.");
                    string name = Console.ReadLine();
                    NameCheck(name);
                    employees.Find(e => e.Id == id).Name = name;
                    break;
                case 3:
                    Console.WriteLine("Position elave edin.");
                    Position position = Enum.Parse<Position>(Console.ReadLine(), true);
                    employees.Find(e => e.Id == id).Position = position;
                    break;
                case 4:
                    Console.WriteLine("Salary elave edin.");
                    decimal salary = decimal.Parse(Console.ReadLine());
                    SalaryCheck(salary);
                    employees.Find(e => e.Id == id).Salary = salary;
                    break;
                default:
                    break;
            }
        }
        public static void ListEmployees()
        {
            if (employees.Count == 0)
            {
                throw new ArgumentException("There are no employees.");
            }
            employees.ForEach(e => e.PrintInfo());
        }
        public static void SortEmployee()
        {
            if (employees.Count == 0)
            {
                throw new ArgumentException("There are no employees.");
            }
            Console.WriteLine("Ne uzre sort etmek isteyirsiniz\n" +
            "1. Id\n" +
            "2. Name\n" +
            "3. Hire date\n" +
            "4. Salary");
            int line = int.Parse(Console.ReadLine());
            switch (line)
            {
                case 1:
                    employees.OrderBy(e => e.Id).ToList().ForEach(e => e.PrintInfo());
                    break;
                case 2:
                    employees.OrderBy(e => e.Name).ToList().ForEach(e => e.PrintInfo());
                    break;
                case 3:
                    employees.OrderBy(e => e.HireDate).ToList().ForEach(e => e.PrintInfo());
                    break;
                case 4:
                    employees.OrderBy(e => e.Salary).ToList().ForEach(e => e.PrintInfo());
                    break;
                default:
                    break;
            }
        }
        public static void FilterEmployee()
        {
            if (employees.Count == 0)
            {
                throw new ArgumentException("There are no employees.");
            }
            Console.WriteLine("Ne uzre filter etmek isteyirsiniz\n" +
            "1. Name\n" +
            "2. Min Max Salary\n");
            int line = int.Parse(Console.ReadLine());
            switch (line)
            {
                case 1:
                    Console.WriteLine("Employee adi daxil edin.");
                    string name = Console.ReadLine();
                    NameCheck(name);
                    if (!employees.Any(e => e.Name == name))
                    {
                        throw new ArgumentException("Bu adli employee yoxdur.");
                    }
                    employees.FindAll(e => e.Name == name).ForEach(e => e.PrintInfo());
                    break;
                case 2:
                    Console.WriteLine("Min ve Max salary daxil edin");
                    int min = int.Parse(Console.ReadLine());
                    int max = int.Parse(Console.ReadLine());
                    if (min < 0 || max < 0 || min > max)
                    {
                        throw new ArgumentException("Min ve Max sifirdan boyuk " +
                            "olmalidir ve Min Maxdan kicik olmalidir");
                    }
                    employees.OrderBy(e => e.Salary > min && e.Salary < max).ToList().ForEach(e => e.PrintInfo());
                    break;
                default:
                    break;
            }
        }
    }
}

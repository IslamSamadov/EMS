using EMS.Models;
using EMS.Exceptions;
using EMS.Services;
using System.Xml.Linq;
using Newtonsoft;


Console.WriteLine("---Employee Management System---");
bool stop = false;
while (!stop)
{
    Console.WriteLine("\n1. Add Employee.");
    Console.WriteLine("2. Remove Employee.");
    Console.WriteLine("3. Search Employee.");
    Console.WriteLine("4. Update Employee.");
    Console.WriteLine("5. List Employees.");
    Console.WriteLine("6. Sort Employees.");
    Console.WriteLine("7. Filter Employees.");
    Console.WriteLine("0. Exit.");
    int line = int.Parse(Console.ReadLine());
    switch (line)
    {
        case 1:
            try
            {
                EmployeeService.AddEmployee();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 2:
            try
            {
                EmployeeService.RemoveEmployee();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 3:
            try
            {
                EmployeeService.SearchEmployee();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 4:
            try
            {
                EmployeeService.UpdateEmployee();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 5:
            try
            {
                EmployeeService.ListEmployees();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 6:
            try
            {
                EmployeeService.SortEmployee();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 7:
            try
            {
                EmployeeService.FilterEmployee();
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                break;
            }
        case 0:
            stop = true;
            break;
        default:
            Console.WriteLine("Menyuda bele bir funksiya yoxdur.");
            break;
    }
}
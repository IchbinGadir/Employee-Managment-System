using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Worker.Exceptions;

namespace Worker.Models
{
    public class Employee : Person, IPrintable
    {
        public Enums? Position { get; set; }

        private decimal? _salary;
        public decimal? Salary 
        {
            get 
            {
                return _salary;
            }
            set 
            {
                if (value.HasValue && value <= 0)
                {
                    throw new InvalidSalaryException("Salary must be a positive value.");
                }
                _salary = value;
            }
        }

        private string _department;
        public string Department
        {
            get 
            {
                return _department;
            }
            set 
            {
                if (string.IsNullOrWhiteSpace(value)) 
                {
                    throw new NameEmptyException("Department name cannot be empty.");
                }
                if (value.Length < 5 || value.Length > 6)
                {
                    throw new NameLengthException("Department name must be between 5 and 6 characters.");
                }
                _department = value;
            }
        }

        public DateTime HireDate { get; private set; }
        public WorkInfo WorkInfo { get; set; }
        public Employee(int id, string name, DateTime hireDate, Contact contact) 
        {
            ID = id;
            Name = name;
            HireDate = hireDate;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Position: {Position?.ToString() ?? "N/A"}");
            Console.WriteLine($"Salary: {(Salary.HasValue ? Salary.ToString() : "N/A")}");
            Console.WriteLine($"Department: {_department ?? "N/A"}");
            Console.WriteLine($"Hire Date: {HireDate.ToString("d.M.Y")}");
            Console.WriteLine($"Office: {WorkInfo.OfficeNumber}");
            Console.WriteLine($"Floor: {WorkInfo.Floor}");
        }
        public interface IPrintable 
        {
            void PrintInfo();
        }
    }
}

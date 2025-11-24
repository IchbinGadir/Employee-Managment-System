using Worker.Models;
using Worker.Services;

namespace Worker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeService service = new EmployeeService();

            while (true)
            {
                Console.WriteLine("-------- Employee Management System --------");
                Console.WriteLine("1) Add Employee");
                Console.WriteLine("2) Remove Employee");
                Console.WriteLine("3) Search Employee");
                Console.WriteLine("4) Update Employee");
                Console.WriteLine("5) List Employees");
                Console.WriteLine("6) Sort Employees");
                Console.WriteLine("7) Filter Employees");
                Console.WriteLine("0) Exit");
                Console.Write("Select a number: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Office: ");
                        string office = Console.ReadLine();

                        Console.Write("Floor: ");
                        int floor = int.Parse(Console.ReadLine());

                        Console.Write("deparment: ");
                        string department = Console.ReadLine();

                        Console.Write("Office number: ");
                        int officenumber = int.Parse(Console.ReadLine());


                        Contact contact = new Contact(office, floor);
                        Employee empl = new Employee(id, name, DateTime.Now, contact);

                        EmployeeService.AddEmployee(empl);

                        break;

                    case 2:
                        Console.Write("ID to remove: ");
                        EmployeeService.RemoveEmployee(int.Parse(Console.ReadLine()));
                        break;

                    case 3:
                        Console.Write("ID to search: ");
                        Employee found = EmployeeService.SearchEmployee(int.Parse(Console.ReadLine()));
                        found.PrintInfo();
                        break;

                    case 4:
                        Console.WriteLine("Enter updated info: ");

                        break;

                    case 5:
                        EmployeeService.ListEmployees();
                        break;

                    case 6:
                        Console.Write("Sort by (id/name/hiredate/salary): ");
                        var sorted = EmployeeService.SortEmployees(Console.ReadLine());
                        sorted.ForEach(e => e.PrintInfo());
                        break;

                    case 7:
                        Console.Write("Filter by name: ");
                        var res = EmployeeService.FilterEmployees(Console.ReadLine(), 1000, 4500);
                        res.ForEach(e => e.PrintInfo());
                        break;

                    case 0:
                        return;
                }
            }
        }
    }
}


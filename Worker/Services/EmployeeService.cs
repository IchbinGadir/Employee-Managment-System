using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Xml;
using Worker.Exceptions;
using Worker.Models;
using FileLoadException = Worker.Exceptions.FileLoadException;
using Newtonsoft.Json;



namespace Worker.Services
{
    public class EmployeeService
    {
        public static List<Employee> employees = new List<Employee>();
        public static string FilePath = "C:\\Users\\user\\Desktop\\isci idare etme\\Worker\\Data\\employees.json";
        private static object employee;
        public static void SaveToFile()
        {
            var json = JsonConvert.SerializeObject(employees, Newtonsoft.Json.Formatting.Indented);
            using (StreamWriter sw = new StreamWriter(FilePath))
            {
                sw.WriteLine(json);
            }   
        }
        public static void LoadFromFile()
        {
            if (!File.Exists(FilePath))
            {
                employees = new List<Employee>();
                return;
            }
            string json;
            try
            {
                using (StreamReader sr = new StreamReader(FilePath))
                {
                    json = sr.ReadToEnd();
                }
                employees = JsonConvert.DeserializeObject<List<Employee>>(json) ?? new List<Employee>();
            }
            catch
            {
                throw new FileLoadException("Fayl oxunarken xeta baş verdi.");
            }
        }
        public static void AddEmployee(Employee employee)
        {
            if (employees.Any(emp => emp.ID == employee.ID)) 
            {
                throw new DuplicateEmployeeException("Bu ID-ə sahib sexs artıq movcuddur.");
            }
            employees.Add(employee);
            SaveToFile();
            Console.WriteLine("Isci elave olundu.");
        }
        public static void RemoveEmployee(int id)
        {
            if (employees.Any(emp => emp.ID == id))
            {
                var found = employees.Find(emp => emp.ID == id);
                employees.Remove(found);

                SaveToFile();
                Console.WriteLine("İsci ugurla silindi.");
            }
            else
            {
                Console.WriteLine("Sistemde bele isci yoxdur.");
            }
        }
        public static Employee SearchEmployee(int id)
        {
            if (employees.Any(emp => emp.ID == id))
            {
                var found = employees.Find(emp => emp.ID == id);
                return found;
            }

            Console.WriteLine("Sistemde bele isci tapilmadi.");
            return null;
        }
        public static List<Employee> ListEmployees()
        {
            return employees.ToList();
        }

        public static List<Employee> SortEmployees(string field)
        {
            switch (field.Trim().ToLower())
            {
                case "id":
                    return employees.OrderBy(emp => emp.ID).ToList();

                case "name":
                    return employees.OrderBy(emp => emp.Name).ToList();

                case "salary":
                    return employees.OrderBy(emp => emp.Salary).ToList();

                case "hiredate":
                    return employees.OrderBy(emp => emp.HireDate).ToList();

                default:
                    return employees;
            }
        }
        public static List<Employee> FilterEmployees(string name, decimal minSalary, decimal maxSalary)
        {
            return employees
                .Where(emp => emp.Name.ToLower().Contains(name.ToLower()))
                .Where(emp => emp.Salary >= minSalary && emp.Salary <= maxSalary)
                .ToList();
        }

    }
}

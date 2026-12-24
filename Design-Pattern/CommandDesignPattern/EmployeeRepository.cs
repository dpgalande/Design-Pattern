using System;
using System.Collections.Generic;
using System.Text;

namespace CommandDesignPattern
{
    public class EmployeeRepository
    {
        private readonly List<Employee> _employees = [];

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
            Console.WriteLine($"Employee {employee.Name} added.");
        }
        public void UpdateEmployee(Employee employee)
        {
            var existingEmployee = _employees.Find(e => e.Id == employee.Id);
            if (existingEmployee != null)
            {
                existingEmployee.Name = employee.Name;
                existingEmployee.Location = employee.Location;
                Console.WriteLine($"Employee {employee.Id} updated.");
            }
        }
        public void RemoveEmployee(Employee employee)
        {
            _employees.Remove(employee);
            Console.WriteLine($"Employee {employee.Id} removed.");
        }
        public List<Employee> GetAllEmployees()
        {
            Console.WriteLine("All employees:");
            foreach (var emp in _employees)
            {
                Console.WriteLine($" - {emp.Name}");
            }
            return _employees;
        }
    }
    public class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
    }
}

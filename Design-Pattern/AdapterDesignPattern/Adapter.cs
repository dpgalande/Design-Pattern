using System;
using System.Collections.Generic;
using System.Text;

namespace AdapterDesignPattern
{
    // Adapter Design Pattern is a structural design pattern that allows objects with incompatible interfaces to work together. It acts as a bridge between two incompatible interfaces, enabling them to communicate and collaborate effectively.
    public interface IAdapter
    {
        List<Employee> GetEmployeeDetailsWithAdapter();
    }
    // The Adapter class implements the IAdapter interface and adapts the IHttpWebApiResponse interface to the IHttpRepositoryResponse interface.
    public class Adapter : IAdapter
    {
        private readonly IHttpWebApiResponse _httpWebApiResponse;

        // The constructor of the Adapter class takes an instance of IHttpWebApiResponse as a parameter and initializes the _httpWebApiResponse field.
        public Adapter(IHttpWebApiResponse httpWebApiResponse)
        {
            _httpWebApiResponse = httpWebApiResponse;
        }
        // The GetEmployeeDetailsWithAdapter method retrieves employee details from the IHttpWebApiResponse interface and converts them into a list of Employee objects compatible with the IHttpRepositoryResponse interface.
        public List<Employee> GetEmployeeDetailsWithAdapter()
        {
            // The method uses LINQ to project the EmployeeDetails objects from the IHttpWebApiResponse into Employee objects, mapping the properties accordingly.
            var employeeDetails = _httpWebApiResponse.GetEmployeeDetails().Select(e => new Employee
            {
                FullName = e.FirstName + " " + e.LastName,
                Address = e.Address.Address,
                PinCode = e.Address.PinCode,
                Salary = e.Salary

            }).ToList();
            return employeeDetails;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AdapterDesignPattern
{
    public interface IHttpRepositoryResponse
    {
        List<Employee> GetEmployeeDetails();
    }
    public class HttpRepositoryResponse : IHttpRepositoryResponse
    {
        private readonly IAdapter _adapter;

        public HttpRepositoryResponse(IAdapter adapter)
        {
            _adapter = adapter;
        }

        public List<Employee> GetEmployeeDetails()
        {
            // The original implementation of GetEmployeeDetails method is commented out, as it has been replaced by the adapter implementation.

            /**
            List<Employee> employees = new List<Employee>();
            employees.Add(new Employee { FullName = "John Doe", Address = "123 Main St", PinCode = "12345", Salary = "50000" });
            employees.Add(new Employee { FullName = "Jane Smith", Address = "456 Elm St", PinCode = "67890", Salary = "60000" });
            employees.Add(new Employee { FullName = "Bob Johnson", Address = "789 Oak Ave", PinCode = "11111", Salary = "55000" });
            return employees;
            **/


            // Use the adapter to get employee details from the IHttpWebApiResponse interface and convert them into a list of Employee objects compatible with the IHttpRepositoryResponse interface.
            return _adapter.GetEmployeeDetailsWithAdapter();
        }
    }
    public class Employee
    {
            public string FullName { get; set; }
            public string Address { get; set; }
            public string PinCode { get; set; }
            public string Salary { get; set; }  
    }
}

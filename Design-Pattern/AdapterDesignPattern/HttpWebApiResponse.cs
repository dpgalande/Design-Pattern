using System;
using System.Collections.Generic;
using System.Text;

namespace AdapterDesignPattern
{

    public interface IHttpWebApiResponse
    {
        List<EmployeeDetails> GetEmployeeDetails();
    }
    public class HttpWebApiResponse : IHttpWebApiResponse
    {
        public List<EmployeeDetails> GetEmployeeDetails()
        {
            List<EmployeeDetails> employees = new List<EmployeeDetails>();
            employees.Add(new EmployeeDetails { FirstName = "John", LastName = "Doe", Address = new AddressDetails { Address = "123 Main St", PinCode = "12345" }, Salary = "50000" });
            employees.Add(new EmployeeDetails { FirstName = "Jane", LastName = "Smith", Address = new AddressDetails { Address = "456 Elm St", PinCode = "67890" }, Salary = "60000" });
            employees.Add(new EmployeeDetails { FirstName = "Bob", LastName = "Johnson", Address = new AddressDetails { Address = "789 Oak Ave", PinCode = "11111" }, Salary = "55000" });
            return employees;
        }
    }


    public class EmployeeDetails
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public AddressDetails Address { get; set; }
        public string Salary { get; set; }
    }
    public class AddressDetails
    {
        public string Address { get; set; }
        public string PinCode { get; set; }
    }
}

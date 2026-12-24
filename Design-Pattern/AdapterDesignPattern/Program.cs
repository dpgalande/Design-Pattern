using AdapterDesignPattern;
using Microsoft.Extensions.DependencyInjection;

public class Program
{
    public static void Main(string[] args)
    {
        var serviceProvider = new ServiceCollection()
            .AddScoped<IHttpRepositoryResponse, HttpRepositoryResponse>()
            .AddScoped<IHttpWebApiResponse, HttpWebApiResponse>()
            .AddScoped<IAdapter, Adapter>()
            .BuildServiceProvider();

        // Resolve the IHttpRepositoryResponse service
        var employeeRepository = serviceProvider.GetService<IHttpRepositoryResponse>();
        var employeeDetails = employeeRepository.GetEmployeeDetails();

        foreach (var employee in employeeDetails)
        {
            Console.WriteLine($"Full Name: {employee.FullName}, Address: {employee.Address}, Pin Code: {employee.PinCode}, Salary: {employee.Salary}");
        }

        Console.WriteLine("\n\n");

        var employeeApi = serviceProvider.GetService<IHttpWebApiResponse>();
        var employeeApiDetails = employeeApi.GetEmployeeDetails();

        foreach (var employee in employeeApiDetails)
        {
            Console.WriteLine($"Full Name: {employee.FirstName} {employee.LastName}, Address: {employee.Address.Address}, Pin Code: {employee.Address.PinCode}, Salary: {employee.Salary}");
        }
    }
}   


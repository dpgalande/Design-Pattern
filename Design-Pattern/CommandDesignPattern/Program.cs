using CommandDesignPattern;

public class Program
{
    public static void Main(string[] args)
    {
       Console.WriteLine("Command Design Pattern Example");
        var employeeRepository = new EmployeeRepository();


        /**
        var employee = new Employee { Id = 1, Name = "John Doe" };
        employeeRepository.AddEmployee(employee);
        employeeRepository.GetAllEmployees();
        employeeRepository.UpdateEmployee(employee);
        employeeRepository.RemoveEmployee(employee);
        **/

        var invoker = new CommandInvoker();
        invoker.AddCommand(new AddEmployeeCommand(employeeRepository, new Employee { Id = 1, Name = "Jane Doe"}));
        invoker.AddCommand(new AddEmployeeCommand(employeeRepository, new Employee { Id = 2, Name = "Bob Smith"}));
        invoker.AddCommand(new AddEmployeeCommand(employeeRepository, new Employee { Id = 3, Name = "Alice Johnson"}));
        invoker.AddCommand(new AddEmployeeCommand(employeeRepository, new Employee { Id = 4, Name = "Charlie Brown"}));
        invoker.AddCommand(new AddEmployeeCommand(employeeRepository, new Employee { Id = 5, Name = "David Wilson"}));

        invoker.ExecuteCommands();

        invoker.UndoCommands();

    }
}

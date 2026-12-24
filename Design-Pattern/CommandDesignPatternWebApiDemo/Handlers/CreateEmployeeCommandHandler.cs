using CommandDesignPatternWebApiDemo.Commands;
using CommandDesignPatternWebApiDemo.Data;
using CommandDesignPatternWebApiDemo.Models;

namespace CommandDesignPatternWebApiDemo.Handlers
{
    public class CreateEmployeeCommandHandler : ICommandHandler<CreateEmployeeCommand, int>
    {
        private readonly AppDbContext _context;

        public CreateEmployeeCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(
            CreateEmployeeCommand command,
            CancellationToken cancellationToken = default)
        {
            var employee = new Employee
            {
                Name = command.Name,
                Email = command.Email,
                Salary = command.Salary,
                Department = command.Department
            };

            await _context.Employees.AddAsync(
                employee, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return employee.Id;
        }
    }
}

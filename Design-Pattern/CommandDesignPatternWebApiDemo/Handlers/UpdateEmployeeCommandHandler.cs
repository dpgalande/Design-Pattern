using CommandDesignPatternWebApiDemo.Commands;
using CommandDesignPatternWebApiDemo.Data;

namespace CommandDesignPatternWebApiDemo.Handlers
{
    public class UpdateEmployeeCommandHandler :
        ICommandHandler<UpdateEmployeeCommand, bool>
    {
        private readonly AppDbContext _context;

        public UpdateEmployeeCommandHandler(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(
            UpdateEmployeeCommand command,
            CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees.FindAsync(
                new object[] { command.Id },
                cancellationToken);

            if (employee == null)
                return false;

            employee.Name = command.Name;
            employee.Email = command.Email;
            employee.Salary = command.Salary;
            employee.Department = command.Department;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

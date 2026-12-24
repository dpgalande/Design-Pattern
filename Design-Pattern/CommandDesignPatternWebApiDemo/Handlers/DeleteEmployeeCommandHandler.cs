using CommandDesignPatternWebApiDemo.Commands;
using CommandDesignPatternWebApiDemo.Data;

namespace CommandDesignPatternWebApiDemo.Handlers
{
    public class DeleteEmployeeCommandHandler :
        ICommandHandler<DeleteEmployeeCommand, bool>
    {
        private readonly AppDbContext _context;

        public DeleteEmployeeCommandHandler(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(
            DeleteEmployeeCommand command,
            CancellationToken cancellationToken = default)
        {
            var employee = await _context.Employees.FindAsync(
                new object[] { command.Id },
                cancellationToken);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

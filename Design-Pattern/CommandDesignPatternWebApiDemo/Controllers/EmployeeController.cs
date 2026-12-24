using CommandDesignPatternWebApiDemo.Commands;
using CommandDesignPatternWebApiDemo.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommandDesignPatternWebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly ICommandHandler<CreateEmployeeCommand, int>
            _createHandler;

        private readonly ICommandHandler<UpdateEmployeeCommand, bool>
            _updateHandler;

        private readonly ICommandHandler<DeleteEmployeeCommand, bool>
            _deleteHandler;

        public EmployeeController(
            AppDbContext context,

            ICommandHandler<CreateEmployeeCommand, int> createHandler,

            ICommandHandler<UpdateEmployeeCommand, bool> updateHandler,

            ICommandHandler<DeleteEmployeeCommand, bool> deleteHandler)
        {
            _context = context;
            _createHandler = createHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        // CREATE EMPLOYEE
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            var employeeId = await _createHandler.Handle(
                command, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employeeId },
                new
                {
                    Message = "Employee created successfully",
                    EmployeeId = employeeId
                });
        }

        // UPDATE EMPLOYEE
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _updateHandler.Handle(
                command, cancellationToken);

            if (!result)
                return NotFound("Employee not found");

            return Ok("Employee updated successfully");
        }

        // DELETE EMPLOYEE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var command = new DeleteEmployeeCommand
            {
                Id = id
            };

            var result = await _deleteHandler.Handle(
                command, cancellationToken);

            if (!result)
                return NotFound("Employee not found");

            return Ok("Employee deleted successfully");
        }

        // GET EMPLOYEE BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // GET ALL EMPLOYEES
        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return Ok(employees);
        }
    }
}

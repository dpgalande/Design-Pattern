using System;
using System.Collections.Generic;
using System.Text;

namespace CommandDesignPattern
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
    public class AddEmployeeCommand : ICommand
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly Employee _employee;
        public AddEmployeeCommand(EmployeeRepository employeeRepository, Employee employee)
        {
            _employeeRepository = employeeRepository;
            _employee = employee;
        }
        public void Execute()
        {
            _employeeRepository.AddEmployee(_employee); // Db Repo Code
        }
        public void Undo()
        {
            _employeeRepository.RemoveEmployee(_employee);
        }
    }

    public class UpdateEmployeeCommand : ICommand
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly Employee _employee;
        public UpdateEmployeeCommand(EmployeeRepository employeeRepository, Employee employee)
        {
            _employeeRepository = employeeRepository;
            _employee = employee;
        }
        public void Execute()
        {
            _employeeRepository.UpdateEmployee(_employee);
        }
        public void Undo()
        {
            _employeeRepository.RemoveEmployee(_employee);
        }
    }

    public class RemoveEmployeeCommand : ICommand
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly Employee _employee;
        public RemoveEmployeeCommand(EmployeeRepository employeeRepository, Employee employee)
        {
            _employeeRepository = employeeRepository;
            _employee = employee;
        }
        public void Execute()
        {
            _employeeRepository.RemoveEmployee(_employee);
        }
        public void Undo()
        {
            _employeeRepository.AddEmployee(_employee);
        }
    }
}

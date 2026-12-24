using System;
using System.Collections.Generic;
using System.Text;

namespace CommandDesignPattern
{
    public class CommandInvoker
    {
        private readonly List<ICommand> _commands = new List<ICommand>();
        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }  
        public void ExecuteCommands()
        {
            foreach (var command in _commands)
            {
                command.Execute();
            }
            _commands.Clear();
        }
        public void UndoCommands()
        {
            for (int i = _commands.Count - 1; i >= 0; i--)
            {
                _commands[i].Undo();
            }
            _commands.Clear();
        }
    }
}

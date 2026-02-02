using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TodoListWPF.ViewModels;

namespace TodoListWPF
{
    internal class AddTodoCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        MainWindowContext context;
        public AddTodoCommand(MainWindowContext context)
        {
            this.context = context;
        }
        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            // this.context.AddTodoItem();
        }
    }
}

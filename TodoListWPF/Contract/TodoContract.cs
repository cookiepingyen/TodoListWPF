using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListWPF.Models.DTO;
using TodoListWPF.ViewModels;

namespace TodoListWPF.Contract
{
    internal class TodoContract
    {
        internal interface ITodoView
        {
            void RenderTodos(List<TodoItemDTO> todos);

        }
        internal interface ITodoPresenter
        {
            void AddTodoItem(string todoText);

            void RemoveTodoItem(string todoText);
        }

    }
}

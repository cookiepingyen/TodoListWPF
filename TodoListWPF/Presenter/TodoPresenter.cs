using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListWPF.Models.DTO;
using TodoListWPF.ViewModels;
using static TodoListWPF.Contract.TodoContract;

namespace TodoListWPF.Presenter
{
    internal class TodoPresenter : ITodoPresenter
    {
        public ITodoView View { get; set; }
        public List<TodoItemDTO> TodoItems { get; set; } = new List<TodoItemDTO>();

        public TodoPresenter(ITodoView view)
        {
            View = view;
        }

        public void AddTodoItem(string todoText)
        {
            TodoItems.Add(new TodoItemDTO(todoText));
            this.View.RenderTodos(TodoItems);
        }

        public void RemoveTodoItem(string todoText)
        {
            TodoItems = TodoItems.Where(x => x.Title != todoText).ToList();
            this.View.RenderTodos(TodoItems);
        }
    }
}

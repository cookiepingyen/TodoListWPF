using IOCServiceCollection;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TodoListWPF.Models.DTO;
using TodoListWPF.Presenter;
using static TodoListWPF.Contract.TodoContract;

namespace TodoListWPF.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    internal class MainWindowContext : ITodoView
    {
        public ITodoPresenter todoPresenter;
        public string TodoText { get; set; }
        public ObservableCollection<TodoItem> TodoItems { get; set; } = new ObservableCollection<TodoItem>();

        public ICommand AddTodoCommand { get; set; }
        public ICommand RemoveTodoCommand { get; set; }

        public MainWindowContext(PresenterFactory presenterFactory)
        {
            todoPresenter = presenterFactory.Create<ITodoPresenter, ITodoView>(this);


            this.AddTodoCommand = new RelayCommand(() =>
            {
                todoPresenter.AddTodoItem(this.TodoText);
                TodoText = "";

            });
            this.RemoveTodoCommand = new RelayCommand<string>(todoPresenter.RemoveTodoItem);
        }

        //public void AddTodoItem()
        //{

        //}

        //public void RemoveTodoItem(TodoItem todoItem)
        //{
        //    todoPresenter.RemoveTodoItem(todoItem.Title);
        //}

        public void RenderTodos(List<TodoItemDTO> todos)
        {
            var todoViewModels = todos.Select(x => new TodoItem(x.Title, x.Status));
            TodoItems = new ObservableCollection<TodoItem>(todoViewModels);
        }
    }
}

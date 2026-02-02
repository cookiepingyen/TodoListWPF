using PropertyChanged;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListWPF.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    internal class TodoItem
    {
        public string Title { get; set; }

        public string StatusText => Status ? "已完成" : "未完成";

        [AlsoNotifyFor(nameof(StatusText))]
        public bool Status { get; set; } = false;

        public TodoItem(string title)
        {
            this.Title = title;
        }

        public TodoItem(string title, bool Status)
        {
            this.Title = title;
            this.Status = Status;
        }

    }
}

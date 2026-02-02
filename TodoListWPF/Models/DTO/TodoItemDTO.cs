using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListWPF.Models.DTO
{
    public class TodoItemDTO
    {
        public string Title { get; set; }

        public bool Status { get; set; } = false;

        public TodoItemDTO(string title)
        {
            this.Title = title;
        }
    }
}

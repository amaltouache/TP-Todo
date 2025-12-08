using Todo.Enums;
using TodoAddVm.ViewModels;

namespace Todo.Models.ModelTodo
{
    public class TodoItem
    {
        public string Libelle { get; set; }
        public DateOnly DateLimiteDate { get; set; }
        public string Description { get; set; }
        public State State { get; set; }

        

       
       
    }
}


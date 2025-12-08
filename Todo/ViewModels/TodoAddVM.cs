using System.ComponentModel.DataAnnotations;
using Todo.Enums;
using Todo.Models.ModelTodo;

namespace TodoAddVm.ViewModels
{
    public class TodoAddVM
    {
        [Required]
        public string Libelle { get; set; }
        [DataType(DataType.Date)]
        public DateOnly DateLimiteDate { get; set; }
        public string Description { get; set; }
        public State state { get; set; }



        
    }
}

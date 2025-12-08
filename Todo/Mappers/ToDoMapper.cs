using TodoAddVm.ViewModels;
using Todo.Models.ModelTodo;

namespace Todo.Mappers
{
    public  class TodoMapper
    {
        public  TodoItem GetTodoItemFromTodoAddVm(TodoAddVM vm)
        {

            TodoItem todoItem = new TodoItem();
            todoItem.Libelle = vm.Libelle;
            todoItem.DateLimiteDate = vm.DateLimiteDate;
            todoItem.Description = vm.Description;
            todoItem.State = vm.state;

            return todoItem;
        }
    }
}
using Todo.Models.ModelTodo;

namespace Todo.Interfaces
{
    public interface IsessionManager
    {
        void Add(HttpContext context, List<TodoItem> todos);

    }
}

using System.Text.Json;
using Todo.Interfaces;
using Todo.Models.ModelTodo;

namespace Todo.Services
{
    public class SessionManager:IsessionManager
    {   public void Add(HttpContext Context, List<TodoItem> todos) { 
         
            string json =JsonSerializer.Serialize(todos);
            Context.Session.SetString("todos",json);
        
        
        
        
        }
    }
}

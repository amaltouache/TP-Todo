using Microsoft.AspNetCore.Mvc;
using Todo.Enums;
using Todo.Filters;
using Todo.Interfaces;
using Todo.Mappers;
using Todo.Models.ModelTodo;
using Todo.Services;
using TodoAddVm.ViewModels;

namespace Todo.Controllers
{
    [AuthFilter]
    [JournauxFilter]
    [ThemeFilter]
    public class TodoAddController : Controller
    {
       

        public IActionResult Index()
        {
            
            return View();
        }

        public IActionResult Add()
        {
            
            return View();
        }
        


        [HttpPost]
        
        public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }


            List<TodoItem> todos = new List<TodoItem>();
            TodoMapper mapper = new TodoMapper();
            TodoItem todoItem = mapper.GetTodoItemFromTodoAddVm(vm);
            todos.Add(todoItem);
            //au niveau de couplage fort = le fait d'appeler une classe X dans une classe Y avec son Nom 
            //pour casser le couplage fort , (faible) , selon la situation bien sur , si on est tjrs dans le cas est ce que on est besoin d'appler cette classe chaque fois pour certains etapes
            //par exemple : l mapper tjrs le controleur est besoin de mapper 
            //mais le stockage au niveau de session ca change , une fois par cookie, une fois par session , une fois par JWT 
            //donc dans ce cas on est dans le cas de creer une interface pour la déserialisation (session/json ) 


            //il faut juste remplacer cela avec l'implemantation de l'interface = cela nous donne un couplage faible;
            IsessionManager sessionManager = new SessionManager();
            sessionManager.Add(HttpContext, todos);
            int count = todos.Count();

            /*SessionManager sessionManager = new SessionManager();
            sessionManager.Add(HttpContext, todos);
            int count =todos.Count();*/





            return RedirectToAction(nameof(Index));
        }


        public IActionResult SetTheme(string theme) { 
            HttpContext.Session.SetString("Theme",theme);

            return RedirectToAction(nameof(Index));
        }
    }
}
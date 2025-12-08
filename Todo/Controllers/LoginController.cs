using Microsoft.AspNetCore.Mvc;
using Todo.Filters;
using Todo.ViewModels;
using TodoAddVm.ViewModels;

namespace Todo.Controllers
{
    
    public class LoginController : Controller
    {

        public IActionResult Index()
        {

            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }


            if(vm.login == "admin" && vm.Password == "admin")
            {
               HttpContext.Session.SetString("Login",vm.login);

                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }



    }
}

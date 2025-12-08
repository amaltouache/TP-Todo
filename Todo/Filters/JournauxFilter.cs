using Microsoft.AspNetCore.Mvc.Filters;
using NuGet.ProjectModel;

namespace Todo.Filters
{
    public class JournauxFilter:ActionFilterAttribute
    {   public override  void OnActionExecuting(ActionExecutingContext Context)
        {
            base.OnActionExecuting(Context);
            //Creation de Dosssier log 
            var DossierLog = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(DossierLog);
            //Creation de fichier LOg 
            var FichierLog = Path.Combine(AppContext.BaseDirectory, "actions_log.txt");


            //les Données a recupere 
            var date =DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            var user = Context.HttpContext.Session.GetString("Login");
            var controller=Context.Controller.GetType().Name;
            var action =Context.ActionDescriptor.DisplayName;


            string aRecuperer = $"{date} |{user} |{controller}| {action}";
            File.AppendAllText(FichierLog, aRecuperer + Environment.NewLine);


        }
    }
}

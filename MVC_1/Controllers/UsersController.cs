using Microsoft.AspNetCore.Mvc;

namespace MVC_1.Controllers
{
    public class UsersController : Controller
    {
        public ViewResult Index()
        {
            List<string> users = new List<string>()
            {
                "Sara","Ahmad","Tariq","Kifah","Afefa"
            };
            return View("Index", users);
        }
        public ViewResult Create()
        {
            return View("Create");
        }
    }
}

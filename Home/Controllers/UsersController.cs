using Microsoft.AspNetCore.Mvc;

namespace Home.Controllers
{
    public class UsersController : Controller
    {
       public ViewResult GetAll()
        {
            List<string> users = new List<string>()
        {
            "tarig","anas","aya","shatha","abd"
        };
            return View("Index",users);
        }

        public ViewResult Create()
        {
            return View("Create");
        }

        public ViewResult Details()
        {
            return View("Details");
        }
    }
}

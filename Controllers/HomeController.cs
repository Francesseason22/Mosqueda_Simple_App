using Microsoft.AspNetCore.Mvc;

namespace Mosqueda_Simple_App.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(string name, string email, string message)
        {
            // No back-end logic implemented; just redirect back to Contact
            return View();
        }
    }
}
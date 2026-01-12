using Microsoft.AspNetCore.Mvc;

namespace GR40331LabsUI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Greeting"] = "Лабораторная работа №2";
            return View();
        }
    }
}

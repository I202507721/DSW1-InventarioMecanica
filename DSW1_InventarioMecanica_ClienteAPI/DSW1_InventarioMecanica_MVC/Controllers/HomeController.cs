using DSW1_InventarioMecanica_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;

namespace DSW1_InventarioMecanica_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            string? sesionJson = HttpContext.Session.GetString("UsuarioSesion");
            if (string.IsNullOrEmpty(sesionJson))
            {
                return RedirectToAction("Login", "Auth");
            }

            UsuarioSesion usuario = JsonConvert.DeserializeObject<UsuarioSesion>(sesionJson)!;
            ViewBag.Usuario = usuario;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
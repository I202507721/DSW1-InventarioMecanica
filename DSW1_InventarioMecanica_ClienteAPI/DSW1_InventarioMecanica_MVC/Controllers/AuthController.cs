using DSW1_InventarioMecanica_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DSW1_InventarioMecanica_MVC.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UsuarioSesion") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest req)
        {
            if (!ModelState.IsValid)
            {
                return View(req);
            }

            try
            {
                using (HttpClient cliente = new HttpClient())
                {
                    StringContent contenido = new StringContent(
                        JsonConvert.SerializeObject(req), Encoding.UTF8, "application/json");

                    HttpResponseMessage respuesta = await cliente.PostAsync(
                        "https://localhost:7254/api/Auth/Login", contenido);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        string cadena = await respuesta.Content.ReadAsStringAsync();
                        HttpContext.Session.SetString("UsuarioSesion", cadena);
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ViewBag.Mensaje = "Usuario o clave incorrectos.";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error de conexión con el servicio: " + ex.Message;
            }

            return View(req);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}
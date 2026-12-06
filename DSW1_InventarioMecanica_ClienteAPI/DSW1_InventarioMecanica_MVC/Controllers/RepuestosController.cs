using DSW1_InventarioMecanica_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace DSW1_InventarioMecanica_MVC.Controllers
{
    public class RepuestosController : Controller
    {
        private readonly string _urlBase = "https://localhost:7254/api/Repuestos";

        private IActionResult? VerificarAdministrador()
        {
            string? sesionJson = HttpContext.Session.GetString("UsuarioSesion");
            if (string.IsNullOrEmpty(sesionJson))
            {
                return RedirectToAction("Login", "Auth");
            }

            UsuarioSesion usuario = JsonConvert.DeserializeObject<UsuarioSesion>(sesionJson)!;
            if (usuario.nombre_rol != "Administrador")
            {
                return RedirectToAction("AccesoDenegado", "Auth");
            }

            return null;
        }

        private async Task CargarCombosAsync(int? idCategoria = null, int? idProveedor = null)
        {
            List<Categoria> categorias = new List<Categoria>();
            List<Proveedor> proveedores = new List<Proveedor>();

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage resCat = await cliente.GetAsync($"{_urlBase}/GetCategorias");
                if (resCat.IsSuccessStatusCode)
                {
                    string jsonCat = await resCat.Content.ReadAsStringAsync();
                    categorias = JsonConvert.DeserializeObject<List<Categoria>>(jsonCat) ?? new List<Categoria>();
                }

                HttpResponseMessage resProv = await cliente.GetAsync($"{_urlBase}/GetProveedores");
                if (resProv.IsSuccessStatusCode)
                {
                    string jsonProv = await resProv.Content.ReadAsStringAsync();
                    proveedores = JsonConvert.DeserializeObject<List<Proveedor>>(jsonProv) ?? new List<Proveedor>();
                }
            }

            ViewBag.Categorias = new SelectList(categorias, "id_categoria", "nombre_categoria", idCategoria);
            ViewBag.Proveedores = new SelectList(proveedores, "id_proveedor", "razon_social", idProveedor);
        }

        public async Task<IActionResult> Index()
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            List<RepuestoListado> lista = new List<RepuestoListado>();

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlBase}/GetRepuestos");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    lista = JsonConvert.DeserializeObject<List<RepuestoListado>>(cadena) ?? new List<RepuestoListado>();
                }
            }

            return View(lista);
        }

        public async Task<IActionResult> Create()
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            await CargarCombosAsync();
            return View(new Repuesto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Repuesto obj)
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(obj.id_categoria, obj.id_proveedor);
                return View(obj);
            }

            using (HttpClient cliente = new HttpClient())
            {
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(obj), Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync($"{_urlBase}/PostRepuesto", contenido);
                string mensaje = await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] = mensaje;
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Mensaje = mensaje;
            }

            await CargarCombosAsync(obj.id_categoria, obj.id_proveedor);
            return View(obj);
        }

        public async Task<IActionResult> Edit(int id)
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            Repuesto? obj = null;

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlBase}/GetRepuestoPorId/{id}");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    obj = JsonConvert.DeserializeObject<Repuesto>(cadena);
                }
            }

            if (obj == null)
            {
                return NotFound();
            }

            await CargarCombosAsync(obj.id_categoria, obj.id_proveedor);
            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Repuesto obj)
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(obj.id_categoria, obj.id_proveedor);
                return View(obj);
            }

            using (HttpClient cliente = new HttpClient())
            {
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(obj), Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PutAsync($"{_urlBase}/PutRepuesto", contenido);
                string mensaje = await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] = mensaje;
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Mensaje = mensaje;
            }

            await CargarCombosAsync(obj.id_categoria, obj.id_proveedor);
            return View(obj);
        }

        public async Task<IActionResult> Details(int id)
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            RepuestoListado? item = null;

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlBase}/GetRepuestos");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    var lista = JsonConvert.DeserializeObject<List<RepuestoListado>>(cadena) ?? new List<RepuestoListado>();
                    item = lista.FirstOrDefault(r => r.id_repuesto == id);
                }
            }

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        public async Task<IActionResult> Delete(int id)
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            RepuestoListado? item = null;

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlBase}/GetRepuestos");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    var lista = JsonConvert.DeserializeObject<List<RepuestoListado>>(cadena) ?? new List<RepuestoListado>();
                    item = lista.FirstOrDefault(r => r.id_repuesto == id);
                }
            }

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            IActionResult? acceso = VerificarAdministrador();
            if (acceso != null) return acceso;

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.DeleteAsync($"{_urlBase}/DeleteRepuesto/{id}");
                string mensaje = await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] = mensaje;
                }
                else
                {
                    TempData["Error"] = mensaje;
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
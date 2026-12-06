using DSW1_InventarioMecanica_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DSW1_InventarioMecanica_MVC.Controllers
{
    public class DespachosController : Controller
    {
        private readonly string _urlRepuestos = "https://localhost:7254/api/Repuestos";
        private readonly string _urlDespachos = "https://localhost:7254/api/Despachos";

        private UsuarioSesion? ObtenerUsuarioSesion()
        {
            string? sesionJson = HttpContext.Session.GetString("UsuarioSesion");
            if (string.IsNullOrEmpty(sesionJson))
            {
                return null;
            }
            return JsonConvert.DeserializeObject<UsuarioSesion>(sesionJson);
        }

        private List<DetalleDespachoItem> ObtenerCarrito()
        {
            string? carritoJson = HttpContext.Session.GetString("CarritoDespacho");
            if (string.IsNullOrEmpty(carritoJson))
            {
                return new List<DetalleDespachoItem>();
            }
            return JsonConvert.DeserializeObject<List<DetalleDespachoItem>>(carritoJson) ?? new List<DetalleDespachoItem>();
        }

        private void GuardarCarrito(List<DetalleDespachoItem> carrito)
        {
            HttpContext.Session.SetString("CarritoDespacho", JsonConvert.SerializeObject(carrito));
        }

        public async Task<IActionResult> Registrar()
        {
            UsuarioSesion? usuario = ObtenerUsuarioSesion();
            if (usuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<RepuestoListado> repuestos = new List<RepuestoListado>();

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlRepuestos}/GetRepuestos");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    var lista = JsonConvert.DeserializeObject<List<RepuestoListado>>(cadena) ?? new List<RepuestoListado>();
                    repuestos = lista.Where(r => r.stock_actual > 0).ToList();
                }
            }

            ViewBag.Repuestos = repuestos;
            return View(ObtenerCarrito());
        }

        [HttpPost]
        public async Task<IActionResult> AgregarItem(int id_repuesto, int cantidad)
        {
            if (ObtenerUsuarioSesion() == null)
            {
                return Json(new { ok = false, mensaje = "La sesión ha expirado. Inicie sesión nuevamente." });
            }

            if (id_repuesto <= 0 || cantidad <= 0)
            {
                return Json(new { ok = false, mensaje = "Seleccione un repuesto y una cantidad mayor a cero." });
            }

            Repuesto? repuesto = null;

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlRepuestos}/GetRepuestoPorId/{id_repuesto}");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    repuesto = JsonConvert.DeserializeObject<Repuesto>(cadena);
                }
            }

            if (repuesto == null)
            {
                return Json(new { ok = false, mensaje = "No se encontró el repuesto seleccionado." });
            }

            List<DetalleDespachoItem> carrito = ObtenerCarrito();
            DetalleDespachoItem? existente = carrito.FirstOrDefault(x => x.id_repuesto == id_repuesto);

            int cantidadTotal = cantidad + (existente?.cantidad ?? 0);
            if (cantidadTotal > repuesto.stock_actual)
            {
                return Json(new
                {
                    ok = false,
                    mensaje = $"Stock insuficiente. Disponible: {repuesto.stock_actual} unidades."
                });
            }

            if (existente != null)
            {
                existente.cantidad = cantidadTotal;
                existente.subtotal = existente.cantidad * existente.precio_unitario;
            }
            else
            {
                carrito.Add(new DetalleDespachoItem
                {
                    id_repuesto = repuesto.id_repuesto,
                    codigo_repuesto = repuesto.codigo_repuesto,
                    nombre = repuesto.nombre,
                    marca = repuesto.marca,
                    cantidad = cantidad,
                    precio_unitario = repuesto.precio_unitario,
                    subtotal = cantidad * repuesto.precio_unitario
                });
            }

            GuardarCarrito(carrito);

            return Json(new
            {
                ok = true,
                mensaje = "Repuesto agregado al despacho.",
                items = carrito,
                total = carrito.Sum(x => x.subtotal)
            });
        }

        [HttpPost]
        public IActionResult QuitarItem(int id_repuesto)
        {
            if (ObtenerUsuarioSesion() == null)
            {
                return Json(new { ok = false, mensaje = "La sesión ha expirado." });
            }

            List<DetalleDespachoItem> carrito = ObtenerCarrito();
            carrito.RemoveAll(x => x.id_repuesto == id_repuesto);
            GuardarCarrito(carrito);

            return Json(new
            {
                ok = true,
                items = carrito,
                total = carrito.Sum(x => x.subtotal)
            });
        }

        [HttpPost]
        public IActionResult LimpiarCarrito()
        {
            if (ObtenerUsuarioSesion() == null)
            {
                return Json(new { ok = false, mensaje = "La sesión ha expirado." });
            }

            HttpContext.Session.Remove("CarritoDespacho");
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmarDespacho(string placa_vehiculo, string mecanico_responsable, string? observacion)
        {
            UsuarioSesion? usuario = ObtenerUsuarioSesion();
            if (usuario == null)
            {
                return Json(new { ok = false, mensaje = "La sesión ha expirado. Inicie sesión nuevamente." });
            }

            if (string.IsNullOrWhiteSpace(placa_vehiculo) || string.IsNullOrWhiteSpace(mecanico_responsable))
            {
                return Json(new { ok = false, mensaje = "Ingrese la placa del vehículo y el mecánico responsable." });
            }

            List<DetalleDespachoItem> carrito = ObtenerCarrito();
            if (carrito.Count == 0)
            {
                return Json(new { ok = false, mensaje = "Debe agregar al menos un repuesto al carrito antes de confirmar." });
            }

            OrdenDespachoRequest orden = new OrdenDespachoRequest
            {
                placa_vehiculo = placa_vehiculo.Trim().ToUpper(),
                mecanico_responsable = mecanico_responsable.Trim(),
                observacion = observacion?.Trim() ?? string.Empty,
                id_usuario = usuario.id_usuario,
                total = carrito.Sum(x => x.subtotal),
                detalle = carrito
            };

            using (HttpClient cliente = new HttpClient())
            {
                StringContent contenido = new StringContent(
                    JsonConvert.SerializeObject(orden), Encoding.UTF8, "application/json");

                HttpResponseMessage respuesta = await cliente.PostAsync($"{_urlDespachos}/RegistrarOrden", contenido);
                string mensajeApi = await respuesta.Content.ReadAsStringAsync();

                if (respuesta.IsSuccessStatusCode)
                {
                    HttpContext.Session.Remove("CarritoDespacho");
                    return Json(new { ok = true, mensaje = mensajeApi });
                }

                return Json(new { ok = false, mensaje = mensajeApi });
            }
        }
    }
}
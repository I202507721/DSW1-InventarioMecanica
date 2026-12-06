using DSW1_InventarioMecanica_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace DSW1_InventarioMecanica_MVC.Controllers
{
    public class ReportesController : Controller
    {
        private readonly string _urlReportes = "https://localhost:7254/api/Reportes";
        private readonly string _urlRepuestos = "https://localhost:7254/api/Repuestos";

        private UsuarioSesion? ObtenerUsuarioSesion()
        {
            string? sesionJson = HttpContext.Session.GetString("UsuarioSesion");
            if (string.IsNullOrEmpty(sesionJson))
            {
                return null;
            }
            return JsonConvert.DeserializeObject<UsuarioSesion>(sesionJson);
        }

        public async Task<IActionResult> OrdenesDespacho(string? placa, DateTime? fechaInicio, DateTime? fechaFin, int page = 1)
        {
            UsuarioSesion? usuario = ObtenerUsuarioSesion();
            if (usuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (usuario.nombre_rol != "Administrador")
            {
                return RedirectToAction("AccesoDenegado", "Auth");
            }

            List<OrdenDespachoListado> lista = new List<OrdenDespachoListado>();

            List<string> parametros = new List<string>();
            if (!string.IsNullOrWhiteSpace(placa))
            {
                parametros.Add($"placa={Uri.EscapeDataString(placa.Trim())}");
            }
            if (fechaInicio.HasValue)
            {
                parametros.Add($"fechaInicio={fechaInicio.Value:yyyy-MM-dd}");
            }
            if (fechaFin.HasValue)
            {
                parametros.Add($"fechaFin={fechaFin.Value:yyyy-MM-dd}");
            }

            string queryString = parametros.Count > 0 ? "?" + string.Join("&", parametros) : string.Empty;

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlReportes}/OrdenesDespacho{queryString}");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    lista = JsonConvert.DeserializeObject<List<OrdenDespachoListado>>(cadena) ?? new List<OrdenDespachoListado>();
                }
            }

            int pageSize = 5;
            int totalRegistros = lista.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            if (totalPaginas == 0) totalPaginas = 1;
            if (page < 1) page = 1;
            if (page > totalPaginas) page = totalPaginas;

            List<OrdenDespachoListado> paginados = lista
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            ViewBag.TotalMonto = lista.Sum(x => x.total);
            ViewBag.Placa = placa ?? string.Empty;
            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd") ?? string.Empty;
            ViewBag.FechaFin = fechaFin?.ToString("yyyy-MM-dd") ?? string.Empty;

            return View(paginados);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerDetalleOrden(int id)
        {
            if (ObtenerUsuarioSesion() == null)
            {
                return Json(new { ok = false, mensaje = "La sesión ha expirado." });
            }

            List<DetalleOrdenListado> detalle = new List<DetalleOrdenListado>();

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage respuesta = await cliente.GetAsync($"{_urlReportes}/DetalleOrden/{id}");
                if (respuesta.IsSuccessStatusCode)
                {
                    string cadena = await respuesta.Content.ReadAsStringAsync();
                    detalle = JsonConvert.DeserializeObject<List<DetalleOrdenListado>>(cadena) ?? new List<DetalleOrdenListado>();
                }
            }

            return Json(new { ok = true, items = detalle });
        }

        public async Task<IActionResult> StockCritico(int idCategoria = 0, int page = 1)
        {
            UsuarioSesion? usuario = ObtenerUsuarioSesion();
            if (usuario == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<Categoria> categorias = new List<Categoria>();
            List<StockCriticoListado> lista = new List<StockCriticoListado>();

            using (HttpClient cliente = new HttpClient())
            {
                HttpResponseMessage resCat = await cliente.GetAsync($"{_urlRepuestos}/GetCategorias");
                if (resCat.IsSuccessStatusCode)
                {
                    string jsonCat = await resCat.Content.ReadAsStringAsync();
                    categorias = JsonConvert.DeserializeObject<List<Categoria>>(jsonCat) ?? new List<Categoria>();
                }

                HttpResponseMessage resRep = await cliente.GetAsync($"{_urlReportes}/StockCritico?idCategoria={idCategoria}");
                if (resRep.IsSuccessStatusCode)
                {
                    string jsonRep = await resRep.Content.ReadAsStringAsync();
                    lista = JsonConvert.DeserializeObject<List<StockCriticoListado>>(jsonRep) ?? new List<StockCriticoListado>();
                }
            }

            int pageSize = 5;
            int totalRegistros = lista.Count;
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            if (totalPaginas == 0) totalPaginas = 1;
            if (page < 1) page = 1;
            if (page > totalPaginas) page = totalPaginas;

            List<StockCriticoListado> paginados = lista
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Categorias = new SelectList(categorias, "id_categoria", "nombre_categoria", idCategoria);
            ViewBag.IdCategoria = idCategoria;
            ViewBag.Page = page;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;

            return View(paginados);
        }
    }
}
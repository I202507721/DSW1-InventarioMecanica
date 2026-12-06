using DSW1_InventarioMecanica_WEBAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace DSW1_InventarioMecanica_WEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DespachosController : ControllerBase
    {
        private readonly string _cadena;

        public DespachosController(IConfiguration config)
        {
            _cadena = config.GetConnectionString("cn") ?? string.Empty;
        }

        [HttpPost("RegistrarOrden")]
        public async Task<ActionResult<string>> RegistrarOrden([FromBody] OrdenDespachoRequest req)
        {
            try
            {
                string detalleJson = JsonSerializer.Serialize(req.detalle);
                int idOrdenGenerada = 0;

                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    await cn.OpenAsync();
                    SqlCommand cmd = new SqlCommand("usp_RegistrarOrdenDespacho", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@placa_vehiculo", req.placa_vehiculo);
                    cmd.Parameters.AddWithValue("@mecanico_responsable", req.mecanico_responsable);
                    cmd.Parameters.AddWithValue("@observacion", req.observacion ?? string.Empty);
                    cmd.Parameters.AddWithValue("@id_usuario", req.id_usuario);
                    cmd.Parameters.AddWithValue("@total", req.total);
                    cmd.Parameters.AddWithValue("@detalle_json", detalleJson);

                    var result = await cmd.ExecuteScalarAsync();
                    idOrdenGenerada = Convert.ToInt32(result);
                }

                return Ok($"Orden de despacho #{idOrdenGenerada} registrada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
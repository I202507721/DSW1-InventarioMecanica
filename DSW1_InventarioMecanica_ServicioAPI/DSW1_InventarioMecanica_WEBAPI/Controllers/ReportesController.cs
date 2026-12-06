using DSW1_InventarioMecanica_WEBAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DSW1_InventarioMecanica_WEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly string _cadena;

        public ReportesController(IConfiguration config)
        {
            _cadena = config.GetConnectionString("cn") ?? string.Empty;
        }

        [HttpGet("OrdenesDespacho")]
        public async Task<ActionResult<List<OrdenDespachoListado>>> OrdenesDespacho(
            [FromQuery] string? placa = "",
            [FromQuery] DateTime? fechaInicio = null,
            [FromQuery] DateTime? fechaFin = null)
        {
            List<OrdenDespachoListado> lista = new List<OrdenDespachoListado>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ReporteOrdenesDespacho", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@placa", placa ?? string.Empty);
                cmd.Parameters.AddWithValue("@fecha_inicio", (object?)fechaInicio ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@fecha_fin", (object?)fechaFin ?? DBNull.Value);

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new OrdenDespachoListado
                        {
                            id_orden = Convert.ToInt32(dr["id_orden"]),
                            placa_vehiculo = dr["placa_vehiculo"].ToString() ?? string.Empty,
                            mecanico_responsable = dr["mecanico_responsable"].ToString() ?? string.Empty,
                            observacion = dr["observacion"].ToString() ?? string.Empty,
                            fecha_despacho = Convert.ToDateTime(dr["fecha_despacho"]),
                            usuario_registro = dr["usuario_registro"].ToString() ?? string.Empty,
                            total = Convert.ToDecimal(dr["total"]),
                            estado = dr["estado"].ToString() ?? string.Empty
                        });
                    }
                }
            }

            return Ok(lista);
        }

        [HttpGet("DetalleOrden/{id}")]
        public async Task<ActionResult<List<DetalleOrdenListado>>> DetalleOrden(int id)
        {
            List<DetalleOrdenListado> lista = new List<DetalleOrdenListado>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ObtenerDetalleOrden", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_orden", id);

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new DetalleOrdenListado
                        {
                            id_detalle = Convert.ToInt32(dr["id_detalle"]),
                            id_orden = Convert.ToInt32(dr["id_orden"]),
                            codigo_repuesto = dr["codigo_repuesto"].ToString() ?? string.Empty,
                            repuesto = dr["repuesto"].ToString() ?? string.Empty,
                            marca = dr["marca"].ToString() ?? string.Empty,
                            cantidad = Convert.ToInt32(dr["cantidad"]),
                            precio_unitario = Convert.ToDecimal(dr["precio_unitario"]),
                            subtotal = Convert.ToDecimal(dr["subtotal"])
                        });
                    }
                }
            }

            return Ok(lista);
        }

        [HttpGet("StockCritico")]
        public async Task<ActionResult<List<StockCriticoListado>>> StockCritico([FromQuery] int idCategoria = 0)
        {
            List<StockCriticoListado> lista = new List<StockCriticoListado>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ReporteStockCritico", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_categoria", idCategoria);

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new StockCriticoListado
                        {
                            id_repuesto = Convert.ToInt32(dr["id_repuesto"]),
                            codigo_repuesto = dr["codigo_repuesto"].ToString() ?? string.Empty,
                            nombre = dr["nombre"].ToString() ?? string.Empty,
                            marca = dr["marca"].ToString() ?? string.Empty,
                            nombre_categoria = dr["nombre_categoria"].ToString() ?? string.Empty,
                            razon_social = dr["razon_social"].ToString() ?? string.Empty,
                            precio_unitario = Convert.ToDecimal(dr["precio_unitario"]),
                            stock_actual = Convert.ToInt32(dr["stock_actual"]),
                            stock_minimo = Convert.ToInt32(dr["stock_minimo"]),
                            faltante = Convert.ToInt32(dr["faltante"])
                        });
                    }
                }
            }

            return Ok(lista);
        }
    }
}
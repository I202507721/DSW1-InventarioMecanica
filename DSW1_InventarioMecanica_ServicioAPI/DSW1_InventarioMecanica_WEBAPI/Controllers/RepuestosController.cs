using DSW1_InventarioMecanica_WEBAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DSW1_InventarioMecanica_WEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepuestosController : ControllerBase
    {
        private readonly string _cadena;

        public RepuestosController(IConfiguration config)
        {
            _cadena = config.GetConnectionString("cn") ?? string.Empty;
        }

        [HttpGet("GetCategorias")]
        public async Task<ActionResult<List<Categoria>>> GetCategorias()
        {
            List<Categoria> lista = new List<Categoria>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ListarCategorias", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new Categoria
                        {
                            id_categoria = Convert.ToInt32(dr["id_categoria"]),
                            nombre_categoria = dr["nombre_categoria"].ToString() ?? string.Empty
                        });
                    }
                }
            }

            return Ok(lista);
        }

        [HttpGet("GetProveedores")]
        public async Task<ActionResult<List<Proveedor>>> GetProveedores()
        {
            List<Proveedor> lista = new List<Proveedor>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ListarProveedores", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new Proveedor
                        {
                            id_proveedor = Convert.ToInt32(dr["id_proveedor"]),
                            ruc = dr["ruc"].ToString() ?? string.Empty,
                            razon_social = dr["razon_social"].ToString() ?? string.Empty
                        });
                    }
                }
            }

            return Ok(lista);
        }

        [HttpGet("GetRepuestos")]
        public async Task<ActionResult<List<RepuestoListado>>> GetRepuestos()
        {
            List<RepuestoListado> lista = new List<RepuestoListado>();

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ListarRepuestos", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new RepuestoListado
                        {
                            id_repuesto = Convert.ToInt32(dr["id_repuesto"]),
                            codigo_repuesto = dr["codigo_repuesto"].ToString() ?? string.Empty,
                            nombre = dr["nombre"].ToString() ?? string.Empty,
                            marca = dr["marca"].ToString() ?? string.Empty,
                            id_categoria = Convert.ToInt32(dr["id_categoria"]),
                            nombre_categoria = dr["nombre_categoria"].ToString() ?? string.Empty,
                            id_proveedor = Convert.ToInt32(dr["id_proveedor"]),
                            razon_social = dr["razon_social"].ToString() ?? string.Empty,
                            precio_unitario = Convert.ToDecimal(dr["precio_unitario"]),
                            stock_actual = Convert.ToInt32(dr["stock_actual"]),
                            stock_minimo = Convert.ToInt32(dr["stock_minimo"]),
                            estado = Convert.ToBoolean(dr["estado"])
                        });
                    }
                }
            }

            return Ok(lista);
        }

        [HttpGet("GetRepuestoPorId/{id}")]
        public async Task<ActionResult<Repuesto>> GetRepuestoPorId(int id)
        {
            Repuesto? obj = null;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ObtenerRepuesto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_repuesto", id);

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        obj = new Repuesto
                        {
                            id_repuesto = Convert.ToInt32(dr["id_repuesto"]),
                            codigo_repuesto = dr["codigo_repuesto"].ToString() ?? string.Empty,
                            nombre = dr["nombre"].ToString() ?? string.Empty,
                            marca = dr["marca"].ToString() ?? string.Empty,
                            id_categoria = Convert.ToInt32(dr["id_categoria"]),
                            id_proveedor = Convert.ToInt32(dr["id_proveedor"]),
                            precio_unitario = Convert.ToDecimal(dr["precio_unitario"]),
                            stock_actual = Convert.ToInt32(dr["stock_actual"]),
                            stock_minimo = Convert.ToInt32(dr["stock_minimo"]),
                            estado = Convert.ToBoolean(dr["estado"])
                        };
                    }
                }
            }

            if (obj == null)
                return NotFound($"No se encontró el repuesto con id {id}");

            return Ok(obj);
        }

        [HttpPost("PostRepuesto")]
        public async Task<ActionResult<string>> PostRepuesto([FromBody] Repuesto obj)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    await cn.OpenAsync();
                    SqlCommand cmd = new SqlCommand("usp_RegistrarRepuesto", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@codigo_repuesto", obj.codigo_repuesto);
                    cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                    cmd.Parameters.AddWithValue("@marca", obj.marca);
                    cmd.Parameters.AddWithValue("@id_categoria", obj.id_categoria);
                    cmd.Parameters.AddWithValue("@id_proveedor", obj.id_proveedor);
                    cmd.Parameters.AddWithValue("@precio_unitario", obj.precio_unitario);
                    cmd.Parameters.AddWithValue("@stock_actual", obj.stock_actual);
                    cmd.Parameters.AddWithValue("@stock_minimo", obj.stock_minimo);

                    await cmd.ExecuteNonQueryAsync();
                }

                return Ok($"Repuesto {obj.codigo_repuesto} registrado correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("PutRepuesto")]
        public async Task<ActionResult<string>> PutRepuesto([FromBody] Repuesto obj)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    await cn.OpenAsync();
                    SqlCommand cmd = new SqlCommand("usp_ActualizarRepuesto", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_repuesto", obj.id_repuesto);
                    cmd.Parameters.AddWithValue("@codigo_repuesto", obj.codigo_repuesto);
                    cmd.Parameters.AddWithValue("@nombre", obj.nombre);
                    cmd.Parameters.AddWithValue("@marca", obj.marca);
                    cmd.Parameters.AddWithValue("@id_categoria", obj.id_categoria);
                    cmd.Parameters.AddWithValue("@id_proveedor", obj.id_proveedor);
                    cmd.Parameters.AddWithValue("@precio_unitario", obj.precio_unitario);
                    cmd.Parameters.AddWithValue("@stock_actual", obj.stock_actual);
                    cmd.Parameters.AddWithValue("@stock_minimo", obj.stock_minimo);

                    await cmd.ExecuteNonQueryAsync();
                }

                return Ok($"Repuesto {obj.codigo_repuesto} actualizado correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeleteRepuesto/{id}")]
        public async Task<ActionResult<string>> DeleteRepuesto(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(_cadena))
                {
                    await cn.OpenAsync();
                    SqlCommand cmd = new SqlCommand("usp_EliminarRepuesto", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id_repuesto", id);

                    await cmd.ExecuteNonQueryAsync();
                }

                return Ok($"Repuesto {id} eliminado correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
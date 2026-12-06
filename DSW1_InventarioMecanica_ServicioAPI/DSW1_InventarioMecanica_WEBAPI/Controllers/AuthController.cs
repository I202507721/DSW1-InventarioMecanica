using DSW1_InventarioMecanica_WEBAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DSW1_InventarioMecanica_WEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _cadena;

        public AuthController(IConfiguration config)
        {
            _cadena = config.GetConnectionString("cn") ?? string.Empty;
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UsuarioSesion>> Login([FromBody] LoginRequest req)
        {
            UsuarioSesion? sesion = null;

            using (SqlConnection cn = new SqlConnection(_cadena))
            {
                await cn.OpenAsync();
                SqlCommand cmd = new SqlCommand("usp_ValidarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario", req.usuario);
                cmd.Parameters.AddWithValue("@clave", req.clave);

                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        sesion = new UsuarioSesion
                        {
                            id_usuario = Convert.ToInt32(dr["id_usuario"]),
                            nombre_completo = dr["nombre_completo"].ToString() ?? string.Empty,
                            usuario = dr["usuario"].ToString() ?? string.Empty,
                            id_rol = Convert.ToInt32(dr["id_rol"]),
                            nombre_rol = dr["nombre_rol"].ToString() ?? string.Empty
                        };
                    }
                }
            }

            if (sesion == null)
                return Unauthorized("Usuario o clave incorrectos");

            return Ok(sesion);
        }
    }
}
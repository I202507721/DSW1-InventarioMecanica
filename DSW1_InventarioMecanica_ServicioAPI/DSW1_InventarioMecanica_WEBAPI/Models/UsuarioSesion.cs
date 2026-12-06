namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class UsuarioSesion
    {
        public int id_usuario { get; set; }
        public string nombre_completo { get; set; } = string.Empty;
        public string usuario { get; set; } = string.Empty;
        public int id_rol { get; set; }
        public string nombre_rol { get; set; } = string.Empty;
    }
}
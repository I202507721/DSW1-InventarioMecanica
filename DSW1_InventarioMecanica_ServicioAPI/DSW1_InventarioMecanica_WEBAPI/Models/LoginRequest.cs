namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class LoginRequest
    {
        public string usuario { get; set; } = string.Empty;
        public string clave { get; set; } = string.Empty;
    }
}
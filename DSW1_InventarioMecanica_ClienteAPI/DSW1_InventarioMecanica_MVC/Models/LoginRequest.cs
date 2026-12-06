using System.ComponentModel.DataAnnotations;

namespace DSW1_InventarioMecanica_MVC.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Ingrese su usuario")]
        public string usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su clave")]
        public string clave { get; set; } = string.Empty;
    }
}
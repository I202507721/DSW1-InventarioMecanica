using System.ComponentModel.DataAnnotations;

namespace DSW1_InventarioMecanica_MVC.Models
{
    public class Repuesto
    {
        [Key]
        public int id_repuesto { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [Display(Name = "Código")]
        public string codigo_repuesto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Repuesto")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es obligatoria")]
        [Display(Name = "Marca")]
        public string marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione una categoría")]
        [Display(Name = "Categoría")]
        public int id_categoria { get; set; }

        [Required(ErrorMessage = "Seleccione un proveedor")]
        [Display(Name = "Proveedor")]
        public int id_proveedor { get; set; }

        [Required(ErrorMessage = "Ingrese el precio")]
        [Display(Name = "Precio Unitario")]
        public decimal precio_unitario { get; set; }

        [Required(ErrorMessage = "Ingrese el stock actual")]
        [Display(Name = "Stock Actual")]
        public int stock_actual { get; set; }

        [Required(ErrorMessage = "Ingrese el stock mínimo")]
        [Display(Name = "Stock Mínimo")]
        public int stock_minimo { get; set; }

        public bool estado { get; set; } = true;
    }
}
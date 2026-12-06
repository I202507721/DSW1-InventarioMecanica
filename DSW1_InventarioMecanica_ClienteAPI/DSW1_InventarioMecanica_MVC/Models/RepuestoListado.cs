using System.ComponentModel.DataAnnotations;

namespace DSW1_InventarioMecanica_MVC.Models
{
    public class RepuestoListado
    {
        public int id_repuesto { get; set; }

        [Display(Name = "Código")]
        public string codigo_repuesto { get; set; } = string.Empty;

        [Display(Name = "Repuesto")]
        public string nombre { get; set; } = string.Empty;

        [Display(Name = "Marca")]
        public string marca { get; set; } = string.Empty;

        public int id_categoria { get; set; }

        [Display(Name = "Categoría")]
        public string nombre_categoria { get; set; } = string.Empty;

        public int id_proveedor { get; set; }

        [Display(Name = "Proveedor")]
        public string razon_social { get; set; } = string.Empty;

        [Display(Name = "Precio (S/)")]
        public decimal precio_unitario { get; set; }

        [Display(Name = "Stock")]
        public int stock_actual { get; set; }

        [Display(Name = "Mínimo")]
        public int stock_minimo { get; set; }

        public bool estado { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace DSW1_InventarioMecanica_MVC.Models
{
    public class StockCriticoListado
    {
        public int id_repuesto { get; set; }

        [Display(Name = "Código")]
        public string codigo_repuesto { get; set; } = string.Empty;

        [Display(Name = "Repuesto")]
        public string nombre { get; set; } = string.Empty;

        [Display(Name = "Marca")]
        public string marca { get; set; } = string.Empty;

        [Display(Name = "Categoría")]
        public string nombre_categoria { get; set; } = string.Empty;

        [Display(Name = "Proveedor")]
        public string razon_social { get; set; } = string.Empty;

        [Display(Name = "Precio (S/)")]
        public decimal precio_unitario { get; set; }

        [Display(Name = "Stock Actual")]
        public int stock_actual { get; set; }

        [Display(Name = "Stock Mínimo")]
        public int stock_minimo { get; set; }

        [Display(Name = "Faltante")]
        public int faltante { get; set; }
    }
}
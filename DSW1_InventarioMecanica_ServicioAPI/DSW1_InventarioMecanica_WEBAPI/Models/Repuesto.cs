namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class Repuesto
    {
        public int id_repuesto { get; set; }
        public string codigo_repuesto { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string marca { get; set; } = string.Empty;
        public int id_categoria { get; set; }
        public int id_proveedor { get; set; }
        public decimal precio_unitario { get; set; }
        public int stock_actual { get; set; }
        public int stock_minimo { get; set; }
        public bool estado { get; set; }
    }
}
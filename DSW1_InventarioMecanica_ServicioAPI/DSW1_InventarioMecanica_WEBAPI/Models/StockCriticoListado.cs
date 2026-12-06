namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class StockCriticoListado
    {
        public int id_repuesto { get; set; }
        public string codigo_repuesto { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string marca { get; set; } = string.Empty;
        public string nombre_categoria { get; set; } = string.Empty;
        public string razon_social { get; set; } = string.Empty;
        public decimal precio_unitario { get; set; }
        public int stock_actual { get; set; }
        public int stock_minimo { get; set; }
        public int faltante { get; set; }
    }
}
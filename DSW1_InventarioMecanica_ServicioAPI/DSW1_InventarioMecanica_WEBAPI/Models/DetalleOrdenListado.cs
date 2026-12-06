namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class DetalleOrdenListado
    {
        public int id_detalle { get; set; }
        public int id_orden { get; set; }
        public string codigo_repuesto { get; set; } = string.Empty;
        public string repuesto { get; set; } = string.Empty;
        public string marca { get; set; } = string.Empty;
        public int cantidad { get; set; }
        public decimal precio_unitario { get; set; }
        public decimal subtotal { get; set; }
    }
}
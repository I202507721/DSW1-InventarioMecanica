namespace DSW1_InventarioMecanica_MVC.Models
{
    public class DetalleDespachoItem
    {
        public int id_repuesto { get; set; }
        public string codigo_repuesto { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string marca { get; set; } = string.Empty;
        public int cantidad { get; set; }
        public decimal precio_unitario { get; set; }
        public decimal subtotal { get; set; }
    }
}
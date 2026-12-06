namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class DetalleDespachoItem
    {
        public int id_repuesto { get; set; }
        public int cantidad { get; set; }
        public decimal precio_unitario { get; set; }
        public decimal subtotal { get; set; }
    }
}
namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class OrdenDespachoRequest
    {
        public string placa_vehiculo { get; set; } = string.Empty;
        public string mecanico_responsable { get; set; } = string.Empty;
        public string observacion { get; set; } = string.Empty;
        public int id_usuario { get; set; }
        public decimal total { get; set; }
        public List<DetalleDespachoItem> detalle { get; set; } = new List<DetalleDespachoItem>();
    }
}
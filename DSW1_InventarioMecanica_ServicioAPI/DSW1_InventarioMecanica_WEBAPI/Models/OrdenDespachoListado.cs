namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class OrdenDespachoListado
    {
        public int id_orden { get; set; }
        public string placa_vehiculo { get; set; } = string.Empty;
        public string mecanico_responsable { get; set; } = string.Empty;
        public string observacion { get; set; } = string.Empty;
        public DateTime fecha_despacho { get; set; }
        public string usuario_registro { get; set; } = string.Empty;
        public decimal total { get; set; }
        public string estado { get; set; } = string.Empty;
    }
}
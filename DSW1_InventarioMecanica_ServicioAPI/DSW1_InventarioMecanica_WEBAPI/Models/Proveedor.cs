namespace DSW1_InventarioMecanica_WEBAPI.Models
{
    public class Proveedor
    {
        public int id_proveedor { get; set; }
        public string ruc { get; set; } = string.Empty;
        public string razon_social { get; set; } = string.Empty;
    }
}
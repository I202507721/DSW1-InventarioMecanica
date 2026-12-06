using System.ComponentModel.DataAnnotations;

namespace DSW1_InventarioMecanica_MVC.Models
{
    public class OrdenDespachoListado
    {
        [Display(Name = "N° Orden")]
        public int id_orden { get; set; }

        [Display(Name = "Placa")]
        public string placa_vehiculo { get; set; } = string.Empty;

        [Display(Name = "Mecánico")]
        public string mecanico_responsable { get; set; } = string.Empty;

        [Display(Name = "Observación")]
        public string observacion { get; set; } = string.Empty;

        [Display(Name = "Fecha Despacho")]
        public DateTime fecha_despacho { get; set; }

        [Display(Name = "Registrado por")]
        public string usuario_registro { get; set; } = string.Empty;

        [Display(Name = "Total (S/)")]
        public decimal total { get; set; }

        [Display(Name = "Estado")]
        public string estado { get; set; } = string.Empty;
    }
}
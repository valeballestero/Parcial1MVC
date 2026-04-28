using System.ComponentModel.DataAnnotations;

namespace Parcial1.Models
{
    public class Vehiculo
    {
        [Key]  
        public int Id { get; set; }

        [Required]
        public string Patente { get; set; }= string.Empty;

        [Required]
        [Range(1950, 2100)]
        public int Año { get; set; }

        
        public int TipoVehiculoId { get; set; }
        public TipoVehiculo TipoVehiculo { get; set; }=new TipoVehiculo();

        
        public int DueñoId { get; set; }
        public Dueño Dueño { get; set; }=new Dueño();
    }
}

using System.ComponentModel.DataAnnotations;

namespace Parcial1.Models
{
    public class TipoVehiculo
    {
        [Key]   
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        
        public List<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}

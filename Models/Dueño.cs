using System.ComponentModel.DataAnnotations;

namespace Parcial1.Models
{
    public class Dueño
    {

        [Key]   
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        
        public string Telefono { get; set; }= string.Empty;
    }
}

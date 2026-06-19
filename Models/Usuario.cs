using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusHR.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; }

        [Required]
        [EmailAddress]
        public string Correo { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public bool Activo { get; set; } = true;

        [ForeignKey("Rol")]
        public int RolId { get; set; }

        public Rol? Rol { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusHR.Models
{
    public class Vacacion
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Empleado")]
        public int EmpleadoId { get; set; }

        public Empleado? Empleado { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        public int DiasSolicitados { get; set; }

        public string Motivo { get; set; }

        public string Estatus { get; set; }

        public DateTime FechaSolicitud { get; set; } = DateTime.Now;
    }
}
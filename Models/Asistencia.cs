using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusHR.Models
{
    public class Asistencia
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Empleado")]
        public int EmpleadoId { get; set; }

        public Empleado? Empleado { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        public TimeSpan HoraEntrada { get; set; }

        public TimeSpan HoraSalida { get; set; }

        public string Estatus { get; set; }

        public string Observaciones { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace NexusHR.Models.ViewModels
{
    public class VacacionVM
    {
        public int Id { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFin { get; set; }

        [Required]
        public string Motivo { get; set; }

        public string Estatus { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace NexusHR.Models.ViewModels
{
    public class EmpleadoVM
    {
        public int Id { get; set; }

        [Required]
        public string NumeroEmpleado { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string ApellidoPaterno { get; set; }

        public string ApellidoMaterno { get; set; }

        [Required]
        public string Puesto { get; set; }

        [Required]
        public decimal Salario { get; set; }

        public int DepartamentoId { get; set; }
    }
}
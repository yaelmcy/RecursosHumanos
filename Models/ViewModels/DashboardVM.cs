namespace NexusHR.Models.ViewModels
{
    public class DashboardVM
    {
        public int TotalEmpleados { get; set; }

        public int TotalUsuarios { get; set; }

        public int TotalAsistencias { get; set; }

        public int TotalVacaciones { get; set; }

        public int VacacionesPendientes { get; set; }

        public int VacacionesAprobadas { get; set; }

        public int Retardos { get; set; }

        public int Faltas { get; set; }
    }
}
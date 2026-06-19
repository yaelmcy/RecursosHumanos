using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Services
{
    public class ReporteService
    {
        private readonly NexusHRDbContext _context;

        public ReporteService(
            NexusHRDbContext context)
        {
            _context = context;
        }

        public List<Empleado>
            ReporteEmpleados()
        {
            return _context.Empleados
                .ToList();
        }

        public List<Asistencia>
            ReporteAsistencias()
        {
            return _context.Asistencias
                .ToList();
        }

        public List<Vacacion>
            ReporteVacaciones()
        {
            return _context.Vacaciones
                .ToList();
        }

        public object Dashboard()
        {
            return new
            {
                Empleados =
                    _context.Empleados.Count(),

                Usuarios =
                    _context.Usuarios.Count(),

                Asistencias =
                    _context.Asistencias.Count(),

                Vacaciones =
                    _context.Vacaciones.Count()
            };
        }
    }
}
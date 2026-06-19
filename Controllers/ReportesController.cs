using Microsoft.AspNetCore.Mvc;
using NexusHR.Data;

namespace NexusHR.Controllers
{
    public class ReportesController : Controller
    {
        private readonly NexusHRDbContext _context;

        public ReportesController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult EmpleadosPDF()
        {
            var empleados = _context.Empleados.ToList();

            return View("ReporteEmpleados", empleados);
        }

        public IActionResult AsistenciasPDF()
        {
            var asistencias = _context.Asistencias.ToList();

            return View("ReporteAsistencias", asistencias);
        }

        public IActionResult VacacionesPDF()
        {
            var vacaciones = _context.Vacaciones.ToList();

            return View("ReporteVacaciones", vacaciones);
        }
    }
}
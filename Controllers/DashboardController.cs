using Microsoft.AspNetCore.Mvc;
using NexusHR.Data;
using NexusHR.Models.ViewModels;

namespace NexusHR.Controllers
{
    public class DashboardController : Controller
    {
        private readonly NexusHRDbContext _context;

        public DashboardController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardVM model = new DashboardVM
            {
                TotalEmpleados = _context.Empleados.Count(),
                TotalUsuarios = _context.Usuarios.Count(),
                TotalVacaciones = _context.Vacaciones.Count(),
                TotalAsistencias = _context.Asistencias.Count()
            };

            return View(model);
        }
    }
}
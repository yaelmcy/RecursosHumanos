using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Controllers
{
    public class AsistenciasController : Controller
    {
        private readonly NexusHRDbContext _context;

        public AsistenciasController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var asistencias = _context.Asistencias
                .Include(x => x.Empleado)
                .ToList();

            return View(asistencias);
        }

        public IActionResult Registrar()
        {
            ViewBag.Empleados = _context.Empleados.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Registrar(Asistencia asistencia)
        {
            asistencia.Fecha = DateTime.Now;

            _context.Asistencias.Add(asistencia);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Historial(int id)
        {
            var historial = _context.Asistencias
                .Where(x => x.EmpleadoId == id)
                .ToList();

            return View(historial);
        }
    }
}
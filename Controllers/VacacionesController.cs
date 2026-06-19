using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Controllers
{
    public class VacacionesController : Controller
    {
        private readonly NexusHRDbContext _context;

        public VacacionesController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var lista = _context.Vacaciones
                .Include(x => x.Empleado)
                .ToList();

            return View(lista);
        }

        public IActionResult Solicitar()
        {
            ViewBag.Empleados = _context.Empleados.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Solicitar(Vacacion vacacion)
        {
            vacacion.Estatus = "Pendiente";

            _context.Vacaciones.Add(vacacion);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Aprobar(int id)
        {
            var solicitud = _context.Vacaciones.Find(id);

            if (solicitud == null)
                return NotFound();

            solicitud.Estatus = "Aprobada";

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Rechazar(int id)
        {
            var solicitud = _context.Vacaciones.Find(id);

            if (solicitud == null)
                return NotFound();

            solicitud.Estatus = "Rechazada";

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
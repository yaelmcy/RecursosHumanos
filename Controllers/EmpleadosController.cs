using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly NexusHRDbContext _context;

        public EmpleadosController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var empleados = _context.Empleados
                .Include(x => x.Departamento)
                .ToList();

            return View(empleados);
        }

        public IActionResult Create()
        {
            ViewBag.Departamentos = _context.Departamentos.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                _context.Empleados.Add(empleado);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(empleado);
        }

        public IActionResult Edit(int id)
        {
            var empleado = _context.Empleados.Find(id);

            if (empleado == null)
                return NotFound();

            ViewBag.Departamentos = _context.Departamentos.ToList();

            return View(empleado);
        }

        [HttpPost]
        public IActionResult Edit(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var empleado = _context.Empleados
                .Include(x => x.Departamento)
                .FirstOrDefault(x => x.Id == id);

            return View(empleado);
        }

        public IActionResult Delete(int id)
        {
            var empleado = _context.Empleados.Find(id);

            return View(empleado);
        }

        [HttpPost]
        public IActionResult Delete(Empleado empleado)
        {
            _context.Empleados.Remove(empleado);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
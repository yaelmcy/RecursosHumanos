using Microsoft.AspNetCore.Mvc;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Controllers
{
    public class DepartamentosController : Controller
    {
        private readonly NexusHRDbContext _context;

        public DepartamentosController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Departamentos.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Departamento departamento)
        {
            _context.Departamentos.Add(departamento);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
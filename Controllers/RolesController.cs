using Microsoft.AspNetCore.Mvc;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Controllers
{
    public class RolesController : Controller
    {
        private readonly NexusHRDbContext _context;

        public RolesController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Roles.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Rol rol)
        {
            _context.Roles.Add(rol);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly NexusHRDbContext _context;

        public UsuariosController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var usuarios = _context.Usuarios
                .Include(x => x.Rol)
                .ToList();

            return View(usuarios);
        }

        public IActionResult Create()
        {
            ViewBag.Roles = _context.Roles.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Roles = _context.Roles.ToList();

            return View(_context.Usuarios.Find(id));
        }

        [HttpPost]
        public IActionResult Edit(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Permisos(int id)
        {
            var usuario = _context.Usuarios
                .Include(x => x.Rol)
                .FirstOrDefault(x => x.Id == id);

            return View(usuario);
        }
    }
}
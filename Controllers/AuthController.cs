using Microsoft.AspNetCore.Mvc;
using NexusHR.Data;
using NexusHR.Models;
using NexusHR.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace NexusHR.Controllers
{
    public class AuthController : Controller
    {
        private readonly NexusHRDbContext _context;

        public AuthController(NexusHRDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = _context.Usuarios
                .Include(x => x.Rol)
                .FirstOrDefault(x =>
                    x.Correo == model.Correo &&
                    x.PasswordHash == model.Password);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View(model);
            }

            HttpContext.Session.SetString("Usuario", usuario.Nombre);
            HttpContext.Session.SetString("Rol", usuario.Rol.Nombre);

            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
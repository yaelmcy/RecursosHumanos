using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly NexusHRDbContext _context;

        public UsuarioRepository(
            NexusHRDbContext context)
        {
            _context = context;
        }

        public List<Usuario> ObtenerTodos()
        {
            return _context.Usuarios
                .Include(u => u.Rol)
                .OrderBy(u => u.Nombre)
                .ToList();
        }

        public Usuario ObtenerPorId(int id)
        {
            return _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u => u.Id == id);
        }

        public Usuario ObtenerPorCorreo(
            string correo)
        {
            return _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u =>
                    u.Correo == correo);
        }

        public void Agregar(
            Usuario usuario)
        {
            _context.Usuarios.Add(usuario);

            _context.SaveChanges();
        }

        public void Actualizar(
            Usuario usuario)
        {
            _context.Usuarios.Update(usuario);

            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var usuario =
                _context.Usuarios.Find(id);

            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);

                _context.SaveChanges();
            }
        }

        public Usuario Login(
            string correo,
            string password)
        {
            return _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u =>
                    u.Correo == correo &&
                    u.PasswordHash == password);
        }

        public bool ExisteCorreo(
            string correo)
        {
            return _context.Usuarios
                .Any(u =>
                    u.Correo == correo);
        }
    }
}
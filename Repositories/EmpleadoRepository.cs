using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly NexusHRDbContext _context;

        public EmpleadoRepository(NexusHRDbContext context)
        {
            _context = context;
        }

        public List<Empleado> ObtenerTodos()
        {
            return _context.Empleados
                .Include(e => e.Departamento)
                .OrderBy(e => e.Nombre)
                .ToList();
        }

        public Empleado ObtenerPorId(int id)
        {
            return _context.Empleados
                .Include(e => e.Departamento)
                .FirstOrDefault(e => e.Id == id);
        }

        public void Agregar(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            _context.SaveChanges();
        }

        public void Actualizar(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var empleado = _context.Empleados.Find(id);

            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
                _context.SaveChanges();
            }
        }

        public bool Existe(int id)
        {
            return _context.Empleados
                .Any(e => e.Id == id);
        }

        public int TotalEmpleados()
        {
            return _context.Empleados.Count();
        }
    }
}
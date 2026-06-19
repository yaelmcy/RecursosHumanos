using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Services
{
    public class VacacionService
    {
        private readonly NexusHRDbContext _context;

        public VacacionService(NexusHRDbContext context)
        {
            _context = context;
        }

        public List<Vacacion> ObtenerTodas()
        {
            return _context.Vacaciones
                .Include(x => x.Empleado)
                .ToList();
        }

        public void Solicitar(Vacacion vacacion)
        {
            vacacion.Estatus = "Pendiente";

            vacacion.FechaSolicitud =
                DateTime.Now;

            _context.Vacaciones.Add(vacacion);

            _context.SaveChanges();
        }

        public void Aprobar(int id)
        {
            var solicitud =
                _context.Vacaciones.Find(id);

            if (solicitud != null)
            {
                solicitud.Estatus =
                    "Aprobada";

                _context.SaveChanges();
            }
        }

        public void Rechazar(int id)
        {
            var solicitud =
                _context.Vacaciones.Find(id);

            if (solicitud != null)
            {
                solicitud.Estatus =
                    "Rechazada";

                _context.SaveChanges();
            }
        }

        public int Pendientes()
        {
            return _context.Vacaciones
                .Count(x =>
                    x.Estatus ==
                    "Pendiente");
        }

        public int Aprobadas()
        {
            return _context.Vacaciones
                .Count(x =>
                    x.Estatus ==
                    "Aprobada");
        }
    }
}
using Microsoft.EntityFrameworkCore;
using NexusHR.Data;
using NexusHR.Models;

namespace NexusHR.Services
{
    public class AsistenciaService
    {
        private readonly NexusHRDbContext _context;

        public AsistenciaService(NexusHRDbContext context)
        {
            _context = context;
        }

        public List<Asistencia> ObtenerTodas()
        {
            return _context.Asistencias
                .Include(x => x.Empleado)
                .ToList();
        }

        public void RegistrarEntrada(
            int empleadoId)
        {
            Asistencia asistencia =
                new Asistencia();

            asistencia.EmpleadoId =
                empleadoId;

            asistencia.Fecha =
                DateTime.Today;

            asistencia.HoraEntrada =
                DateTime.Now.TimeOfDay;

            asistencia.Estatus =
                "Presente";

            _context.Asistencias.Add(asistencia);

            _context.SaveChanges();
        }

        public void RegistrarSalida(
            int asistenciaId)
        {
            var asistencia =
                _context.Asistencias
                .Find(asistenciaId);

            if (asistencia != null)
            {
                asistencia.HoraSalida =
                    DateTime.Now.TimeOfDay;

                _context.SaveChanges();
            }
        }

        public List<Asistencia> Historial(
            int empleadoId)
        {
            return _context.Asistencias
                .Where(x =>
                    x.EmpleadoId ==
                    empleadoId)
                .ToList();
        }
    }
}
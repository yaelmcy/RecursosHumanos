using NexusHR.Models;
using NexusHR.Repositories;

namespace NexusHR.Services
{
    public class EmpleadoService
    {
        private readonly IEmpleadoRepository _repository;

        public EmpleadoService(
            IEmpleadoRepository repository)
        {
            _repository = repository;
        }

        public List<Empleado> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public Empleado ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void Crear(Empleado empleado)
        {
            _repository.Agregar(empleado);
        }

        public void Actualizar(Empleado empleado)
        {
            _repository.Actualizar(empleado);
        }

        public void Eliminar(int id)
        {
            _repository.Eliminar(id);
        }
    }
}
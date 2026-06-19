using NexusHR.Models;

namespace NexusHR.Repositories
{
    public interface IEmpleadoRepository
    {
        List<Empleado> ObtenerTodos();

        Empleado ObtenerPorId(int id);

        void Agregar(Empleado empleado);

        void Actualizar(Empleado empleado);

        void Eliminar(int id);

        bool Existe(int id);

        int TotalEmpleados();
    }
}
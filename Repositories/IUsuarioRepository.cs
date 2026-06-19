using NexusHR.Models;

namespace NexusHR.Repositories
{
    public interface IUsuarioRepository
    {
        List<Usuario> ObtenerTodos();

        Usuario ObtenerPorId(int id);

        Usuario ObtenerPorCorreo(string correo);

        void Agregar(Usuario usuario);

        void Actualizar(Usuario usuario);

        void Eliminar(int id);

        Usuario Login(
            string correo,
            string password);

        bool ExisteCorreo(string correo);
    }
}
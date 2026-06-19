using NexusHR.Models;
using NexusHR.Repositories;

namespace NexusHR.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(
            IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public List<Usuario> ObtenerTodos()
        {
            return _repository.ObtenerTodos();
        }

        public Usuario Login(
            string correo,
            string password)
        {
            return _repository.Login(
                correo,
                password);
        }

        public void Crear(
            Usuario usuario)
        {
            _repository.Agregar(usuario);
        }

        public void Actualizar(
            Usuario usuario)
        {
            _repository.Actualizar(usuario);
        }

        public void Eliminar(
            int id)
        {
            _repository.Eliminar(id);
        }
    }
}
using Core.Modules.Usuarios.Domain;
using Core.Shared.Interfaces;

namespace Core.Modules.Usuarios.Application
{
    public interface IUsuarioRepository : IGenericRepository<Usuario>
    {
        // Aqui podrias agregar metodos unicos de usuarios si hiciera falta
    }
}
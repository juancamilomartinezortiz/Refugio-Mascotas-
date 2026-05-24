using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application;
using System.Threading.Tasks;

namespace Core.Modules.Usuarios.Application.UseCases
{
    public class CreateUsuarioUseCase
    {
        private readonly IUsuarioRepository _repository;

        public CreateUsuarioUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<Usuario> Execute(Usuario usuario)
        {
            return await _repository.AddAsync(usuario);
        }
    }
}
using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Modules.Usuarios.Application.UseCases
{
    public class GetAllUsuariosUseCase
    {
        private readonly IUsuarioRepository _repository;

        public GetAllUsuariosUseCase(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Usuario>> Execute()
        {
            return await _repository.GetAllAsync();
        }
    }
}
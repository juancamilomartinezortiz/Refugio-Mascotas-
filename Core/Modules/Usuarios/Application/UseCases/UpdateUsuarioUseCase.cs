using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application;

namespace Core.Modules.Usuarios.Application.UseCases;

public class UpdateUsuarioUseCase
{
    private readonly IUsuarioRepository _repository;
    public UpdateUsuarioUseCase(IUsuarioRepository repository) => _repository = repository;

    public async Task<int> Execute(Usuario usuario) => await _repository.UpdateAsync(usuario);
}
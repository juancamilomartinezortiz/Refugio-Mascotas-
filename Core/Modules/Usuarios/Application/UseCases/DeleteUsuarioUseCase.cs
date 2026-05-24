using Core.Modules.Usuarios.Application;

namespace Core.Modules.Usuarios.Application.UseCases;

public class DeleteUsuarioUseCase
{
    private readonly IUsuarioRepository _repository;
    public DeleteUsuarioUseCase(IUsuarioRepository repository) => _repository = repository;

    public async Task<int> Execute(int id) => await _repository.DeleteAsync(id);
}
using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application;

namespace Core.Modules.Usuarios.Application.UseCases;

public class GetUsuarioByIdUseCase
{
    private readonly IUsuarioRepository _repository;
    public GetUsuarioByIdUseCase(IUsuarioRepository repository) => _repository = repository;

    public async Task<Usuario?> Execute(int id) => await _repository.GetByIdAsync(id);
}
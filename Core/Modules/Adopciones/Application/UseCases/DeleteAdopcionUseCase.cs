using Core.Modules.Adopciones.Application;

namespace Core.Modules.Adopciones.Application.UseCases;

public class DeleteAdopcionUseCase
{
    private readonly IAdopcionRepository _repository;
    public DeleteAdopcionUseCase(IAdopcionRepository repository) => _repository = repository;

    public async Task<int> Execute(int id) => await _repository.DeleteAsync(id);
}
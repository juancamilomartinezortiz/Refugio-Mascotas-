using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application;

namespace Core.Modules.Adopciones.Application.UseCases;

public class UpdateAdopcionUseCase
{
    private readonly IAdopcionRepository _repository;
    public UpdateAdopcionUseCase(IAdopcionRepository repository) => _repository = repository;

    public async Task<int> Execute(Adopcion adopcion) => await _repository.UpdateAsync(adopcion);
}
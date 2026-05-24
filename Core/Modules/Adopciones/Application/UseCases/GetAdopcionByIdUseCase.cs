using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application;

namespace Core.Modules.Adopciones.Application.UseCases;

public class GetAdopcionByIdUseCase
{
    private readonly IAdopcionRepository _repository;
    public GetAdopcionByIdUseCase(IAdopcionRepository repository) => _repository = repository;

    public async Task<Adopcion?> Execute(int id) => await _repository.GetByIdAsync(id);
}
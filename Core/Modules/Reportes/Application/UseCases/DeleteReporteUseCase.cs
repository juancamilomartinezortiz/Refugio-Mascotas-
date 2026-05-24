using Core.Modules.Reportes.Application;

namespace Core.Modules.Reportes.Application.UseCases;

public class DeleteReporteUseCase
{
    private readonly IReporteRepository _repository;
    public DeleteReporteUseCase(IReporteRepository repository) => _repository = repository;

    public async Task<int> Execute(int id) => await _repository.DeleteAsync(id);
}
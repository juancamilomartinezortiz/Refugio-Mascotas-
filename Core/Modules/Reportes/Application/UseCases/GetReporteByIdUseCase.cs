using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application;

namespace Core.Modules.Reportes.Application.UseCases;

public class GetReporteByIdUseCase
{
    private readonly IReporteRepository _repository;
    public GetReporteByIdUseCase(IReporteRepository repository) => _repository = repository;

    public async Task<Reporte?> Execute(int id) => await _repository.GetByIdAsync(id);
}
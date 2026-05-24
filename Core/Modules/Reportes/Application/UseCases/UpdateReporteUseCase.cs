using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application;

namespace Core.Modules.Reportes.Application.UseCases;

public class UpdateReporteUseCase
{
    private readonly IReporteRepository _repository;
    public UpdateReporteUseCase(IReporteRepository repository) => _repository = repository;

    public async Task<int> Execute(Reporte reporte) => await _repository.UpdateAsync(reporte);
}
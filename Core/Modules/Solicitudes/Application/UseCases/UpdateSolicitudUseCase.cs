using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application;

namespace Core.Modules.Solicitudes.Application.UseCases;

public class UpdateSolicitudUseCase
{
    private readonly ISolicitudRepository _repository;
    public UpdateSolicitudUseCase(ISolicitudRepository repository) => _repository = repository;

    public async Task<int> Execute(Solicitud solicitud) => await _repository.UpdateAsync(solicitud);
}
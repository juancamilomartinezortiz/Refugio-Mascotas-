using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application;

namespace Core.Modules.Solicitudes.Application.UseCases;

public class GetSolicitudByIdUseCase
{
    private readonly ISolicitudRepository _repository;
    public GetSolicitudByIdUseCase(ISolicitudRepository repository) => _repository = repository;

    public async Task<Solicitud?> Execute(int id) => await _repository.GetByIdAsync(id);
}
using Core.Modules.Solicitudes.Application;

namespace Core.Modules.Solicitudes.Application.UseCases;

public class DeleteSolicitudUseCase
{
    private readonly ISolicitudRepository _repository;
    public DeleteSolicitudUseCase(ISolicitudRepository repository) => _repository = repository;

    public async Task<int> Execute(int id) => await _repository.DeleteAsync(id);
}
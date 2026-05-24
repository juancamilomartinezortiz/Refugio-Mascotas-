using Core.Modules.Mascotas.Application;

namespace Core.Modules.Mascotas.Application.UseCases;

public class DeleteMascotaUseCase
{
    private readonly IMascotaRepository _repository;
    public DeleteMascotaUseCase(IMascotaRepository repository) => _repository = repository;

    public async Task<int> Execute(int id) => await _repository.DeleteAsync(id);
}
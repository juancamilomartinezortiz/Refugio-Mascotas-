using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application;

namespace Core.Modules.Mascotas.Application.UseCases;

public class GetMascotaByIdUseCase
{
    private readonly IMascotaRepository _repository;
    public GetMascotaByIdUseCase(IMascotaRepository repository) => _repository = repository;

    public async Task<Mascota?> Execute(int id) => await _repository.GetByIdAsync(id);
}
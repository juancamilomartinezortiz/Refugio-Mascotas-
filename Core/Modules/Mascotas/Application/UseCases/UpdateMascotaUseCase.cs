using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application;

namespace Core.Modules.Mascotas.Application.UseCases;

public class UpdateMascotaUseCase
{
    private readonly IMascotaRepository _repository;
    public UpdateMascotaUseCase(IMascotaRepository repository) => _repository = repository;

    public async Task<int> Execute(Mascota mascota) => await _repository.UpdateAsync(mascota);
}
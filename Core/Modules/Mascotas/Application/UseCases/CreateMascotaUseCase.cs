using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application;
using System.Threading.Tasks;

namespace Core.Modules.Mascotas.Application.UseCases
{
    public class CreateMascotaUseCase
    {
        private readonly IMascotaRepository _repository;

        public CreateMascotaUseCase(IMascotaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Mascota> Execute(Mascota mascota)
        {
            return await _repository.AddAsync(mascota);
        }
    }
}
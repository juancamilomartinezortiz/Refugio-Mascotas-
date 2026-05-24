using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Modules.Mascotas.Application.UseCases
{
    public class GetAllMascotasUseCase
    {
        private readonly IMascotaRepository _repository;

        public GetAllMascotasUseCase(IMascotaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Mascota>> Execute()
        {
            return await _repository.GetAllAsync();
        }
    }
}
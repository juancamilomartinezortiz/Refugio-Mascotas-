using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Modules.Adopciones.Application.UseCases
{
    public class GetAllAdopcionesUseCase
    {
        private readonly IAdopcionRepository _repository;

        public GetAllAdopcionesUseCase(IAdopcionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Adopcion>> Execute()
        {
            return await _repository.GetAllAsync();
        }
    }
}
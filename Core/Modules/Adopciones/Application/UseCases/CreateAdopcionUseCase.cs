using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application;
using System.Threading.Tasks;

namespace Core.Modules.Adopciones.Application.UseCases
{
    public class CreateAdopcionUseCase
    {
        private readonly IAdopcionRepository _repository;

        public CreateAdopcionUseCase(IAdopcionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Adopcion> Execute(Adopcion adopcion)
        {
            return await _repository.AddAsync(adopcion);
        }
    }
}
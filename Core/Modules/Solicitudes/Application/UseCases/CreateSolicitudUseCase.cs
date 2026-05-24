using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application;
using System.Threading.Tasks;

namespace Core.Modules.Solicitudes.Application.UseCases
{
    public class CreateSolicitudUseCase
    {
        private readonly ISolicitudRepository _repository;

        public CreateSolicitudUseCase(ISolicitudRepository repository)
        {
            _repository = repository;
        }

        public async Task<Solicitud> Execute(Solicitud solicitud)
        {
            return await _repository.AddAsync(solicitud);
        }
    }
}
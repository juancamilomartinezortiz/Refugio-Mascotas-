using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Modules.Solicitudes.Application.UseCases
{
    public class GetAllSolicitudesUseCase
    {
        private readonly ISolicitudRepository _repository;

        public GetAllSolicitudesUseCase(ISolicitudRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Solicitud>> Execute()
        {
            return await _repository.GetAllAsync();
        }
    }
}
using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Modules.Reportes.Application.UseCases
{
    public class GetAllReportesUseCase
    {
        private readonly IReporteRepository _repository;

        public GetAllReportesUseCase(IReporteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Reporte>> Execute()
        {
            return await _repository.GetAllAsync();
        }
    }
}
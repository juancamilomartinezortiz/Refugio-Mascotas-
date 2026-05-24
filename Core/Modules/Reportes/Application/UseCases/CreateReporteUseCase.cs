using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application;
using System.Threading.Tasks;

namespace Core.Modules.Reportes.Application.UseCases
{
    public class CreateReporteUseCase
    {
        private readonly IReporteRepository _repository;

        public CreateReporteUseCase(IReporteRepository repository)
        {
            _repository = repository;
        }

        public async Task<Reporte> Execute(Reporte reporte)
        {
            return await _repository.AddAsync(reporte);
        }
    }
}
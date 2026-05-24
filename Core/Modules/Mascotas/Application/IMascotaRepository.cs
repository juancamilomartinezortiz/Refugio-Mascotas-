using Core.Modules.Mascotas.Domain;
using Core.Shared.Interfaces;

namespace Core.Modules.Mascotas.Application
{
    public interface IMascotaRepository : IGenericRepository<Mascota>
    {
    }
}
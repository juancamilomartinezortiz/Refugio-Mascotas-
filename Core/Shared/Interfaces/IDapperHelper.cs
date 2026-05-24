using System.Collections.Generic;
using System.Threading.Tasks;

namespace Core.Shared.Interfaces
{
    public interface IDapperHelper
    {
        // Eliminamos GetConnection() para no exponer la conexión ADO.NET
        Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null);
        Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null);
        Task<int> ExecuteAsync(string sql, object? parameters = null);
    }
}
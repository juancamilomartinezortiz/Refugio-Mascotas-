using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application;
using Core.Shared.Interfaces;

namespace Core.Modules.Reportes.Infrastructure
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly IDapperHelper _dapper;
        private const string Table = "reportes";

        public ReporteRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Reporte>> GetAllAsync()
        {
            var sql = $@"SELECT id_reporte AS IdReporte, descripcion, ubicacion, 
                         fecha_reporte AS FechaReporte, estado_reporte AS EstadoReporte, 
                         id_usuario AS IdUsuario, id_mascota AS IdMascota FROM {Table}";
            return await _dapper.QueryAsync<Reporte>(sql);
        }

        public async Task<Reporte?> GetByIdAsync(int id)
        {
            var sql = $@"SELECT id_reporte AS IdReporte, descripcion, ubicacion, 
                         fecha_reporte AS FechaReporte, estado_reporte AS EstadoReporte, 
                         id_usuario AS IdUsuario, id_mascota AS IdMascota 
                         FROM {Table} WHERE id_reporte = @Id";
            return await _dapper.QueryFirstOrDefaultAsync<Reporte>(sql, new { Id = id });
        }

        public async Task<Reporte> AddAsync(Reporte entity)
        {
            var sql = $@"INSERT INTO {Table} (descripcion, ubicacion, estado_reporte, id_usuario, id_mascota) 
                         VALUES (@Descripcion, @Ubicacion, @EstadoReporte, @IdUsuario, @IdMascota);
                         SELECT id_reporte AS IdReporte, descripcion, ubicacion, 
                         fecha_reporte AS FechaReporte, estado_reporte AS EstadoReporte, 
                         id_usuario AS IdUsuario, id_mascota AS IdMascota 
                         FROM {Table} WHERE id_reporte = last_insert_rowid();";
            return await _dapper.QueryFirstOrDefaultAsync<Reporte>(sql, entity)!;
        }

        public async Task<int> UpdateAsync(Reporte entity)
        {
            var sql = $@"UPDATE {Table} SET descripcion = @Descripcion, ubicacion = @Ubicacion, 
                         estado_reporte = @EstadoReporte, id_usuario = @IdUsuario, id_mascota = @IdMascota 
                         WHERE id_reporte = @IdReporte";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {Table} WHERE id_reporte = @Id";
            return await _dapper.ExecuteAsync(sql, new { Id = id });
        }
    }
}
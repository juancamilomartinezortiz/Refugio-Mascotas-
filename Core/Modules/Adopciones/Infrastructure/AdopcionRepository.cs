using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application;
using Core.Shared.Interfaces;

namespace Core.Modules.Adopciones.Infrastructure
{
    public class AdopcionRepository : IAdopcionRepository
    {
        private readonly IDapperHelper _dapper;
        private const string Table = "adopciones";

        public AdopcionRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Adopcion>> GetAllAsync()
        {
            var sql = $@"SELECT id_adopcion AS IdAdopcion, fecha_adopcion AS FechaAdopcion, 
                         observaciones, estado, id_usuario AS IdUsuario, id_mascota AS IdMascota FROM {Table}";
            return await _dapper.QueryAsync<Adopcion>(sql);
        }

        public async Task<Adopcion?> GetByIdAsync(int id)
        {
            var sql = $@"SELECT id_adopcion AS IdAdopcion, fecha_adopcion AS FechaAdopcion, 
                         observaciones, estado, id_usuario AS IdUsuario, id_mascota AS IdMascota 
                         FROM {Table} WHERE id_adopcion = @Id";
            return await _dapper.QueryFirstOrDefaultAsync<Adopcion>(sql, new { Id = id });
        }

        public async Task<Adopcion> AddAsync(Adopcion entity)
        {
            var sql = $@"INSERT INTO {Table} (observaciones, estado, id_usuario, id_mascota) 
                         VALUES (@Observaciones, @Estado, @IdUsuario, @IdMascota);
                         SELECT id_adopcion AS IdAdopcion, fecha_adopcion AS FechaAdopcion, 
                         observaciones, estado, id_usuario AS IdUsuario, id_mascota AS IdMascota 
                         FROM {Table} WHERE id_adopcion = last_insert_rowid();";
            return await _dapper.QueryFirstOrDefaultAsync<Adopcion>(sql, entity)!;
        }

        public async Task<int> UpdateAsync(Adopcion entity)
        {
            var sql = $@"UPDATE {Table} SET observaciones = @Observaciones, estado = @Estado, 
                         id_usuario = @IdUsuario, id_mascota = @IdMascota 
                         WHERE id_adopcion = @IdAdopcion";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {Table} WHERE id_adopcion = @Id";
            return await _dapper.ExecuteAsync(sql, new { Id = id });
        }
    }
}
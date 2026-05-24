using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application;
using Core.Shared.Interfaces;

namespace Core.Modules.Mascotas.Infrastructure
{
    public class MascotaRepository : IMascotaRepository
    {
        private readonly IDapperHelper _dapper;
        private const string Table = "mascotas";

        public MascotaRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Mascota>> GetAllAsync()
        {
            var sql = $@"SELECT id_mascota AS IdMascota, nombre, especie, raza, edad, estado, 
                         fecha_registro AS FechaRegistro, id_usuario AS IdUsuario FROM {Table}";
            return await _dapper.QueryAsync<Mascota>(sql);
        }

        public async Task<Mascota?> GetByIdAsync(int id)
        {
            var sql = $@"SELECT id_mascota AS IdMascota, nombre, especie, raza, edad, estado, 
                         fecha_registro AS FechaRegistro, id_usuario AS IdUsuario 
                         FROM {Table} WHERE id_mascota = @Id";
            return await _dapper.QueryFirstOrDefaultAsync<Mascota>(sql, new { Id = id });
        }

        public async Task<Mascota> AddAsync(Mascota entity)
        {
            var sql = $@"INSERT INTO {Table} (nombre, especie, raza, edad, estado, id_usuario) 
                         VALUES (@Nombre, @Especie, @Raza, @Edad, @Estado, @IdUsuario);
                         SELECT id_mascota AS IdMascota, nombre, especie, raza, edad, estado, 
                         fecha_registro AS FechaRegistro, id_usuario AS IdUsuario 
                         FROM {Table} WHERE id_mascota = last_insert_rowid();";
            return await _dapper.QueryFirstOrDefaultAsync<Mascota>(sql, entity)!;
        }

        public async Task<int> UpdateAsync(Mascota entity)
        {
            var sql = $@"UPDATE {Table} SET nombre = @Nombre, especie = @Especie, raza = @Raza, 
                         edad = @Edad, estado = @Estado, id_usuario = @IdUsuario 
                         WHERE id_mascota = @IdMascota";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {Table} WHERE id_mascota = @Id";
            return await _dapper.ExecuteAsync(sql, new { Id = id });
        }
    }
}
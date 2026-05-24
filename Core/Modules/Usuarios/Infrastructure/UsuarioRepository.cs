using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application;
using Core.Shared.Interfaces;

namespace Core.Modules.Usuarios.Infrastructure
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDapperHelper _dapper;
        private const string Table = "usuarios";

        public UsuarioRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            var sql = $"SELECT id_usuario AS IdUsuario, nombre, apellido, telefono, fecha_registro AS FechaRegistro FROM {Table}";
            return await _dapper.QueryAsync<Usuario>(sql);
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            var sql = $"SELECT id_usuario AS IdUsuario, nombre, apellido, telefono, fecha_registro AS FechaRegistro FROM {Table} WHERE id_usuario = @Id";
            return await _dapper.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
        }

        public async Task<Usuario> AddAsync(Usuario entity)
        {
            var sql = $@"INSERT INTO {Table} (nombre, apellido, telefono) 
                         VALUES (@Nombre, @Apellido, @Telefono);
                         SELECT id_usuario AS IdUsuario, nombre, apellido, telefono, fecha_registro AS FechaRegistro 
                         FROM {Table} WHERE id_usuario = last_insert_rowid();";

            return await _dapper.QueryFirstOrDefaultAsync<Usuario>(sql, entity)!;
        }

        public async Task<int> UpdateAsync(Usuario entity)
        {
            var sql = $"UPDATE {Table} SET nombre = @Nombre, apellido = @Apellido, telefono = @Telefono WHERE id_usuario = @IdUsuario";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {Table} WHERE id_usuario = @Id";
            return await _dapper.ExecuteAsync(sql, new { Id = id });
        }
    }
}
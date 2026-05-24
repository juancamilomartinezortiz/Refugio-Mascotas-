using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application;
using Core.Shared.Interfaces;

namespace Core.Modules.Solicitudes.Infrastructure
{
    public class SolicitudRepository : ISolicitudRepository
    {
        private readonly IDapperHelper _dapper;
        private const string Table = "solicitudes_adopcion";

        public SolicitudRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Solicitud>> GetAllAsync()
        {
            var sql = $@"SELECT id_solicitud AS IdSolicitud, fecha_solicitud AS FechaSolicitud, 
                         estado_solicitud AS EstadoSolicitud, mensaje, 
                         id_usuario AS IdUsuario, id_mascota AS IdMascota FROM {Table}";
            return await _dapper.QueryAsync<Solicitud>(sql);
        }

        public async Task<Solicitud?> GetByIdAsync(int id)
        {
            var sql = $@"SELECT id_solicitud AS IdSolicitud, fecha_solicitud AS FechaSolicitud, 
                         estado_solicitud AS EstadoSolicitud, mensaje, 
                         id_usuario AS IdUsuario, id_mascota AS IdMascota 
                         FROM {Table} WHERE id_solicitud = @Id";
            return await _dapper.QueryFirstOrDefaultAsync<Solicitud>(sql, new { Id = id });
        }

        public async Task<Solicitud> AddAsync(Solicitud entity)
        {
            var sql = $@"INSERT INTO {Table} (estado_solicitud, mensaje, id_usuario, id_mascota) 
                         VALUES (@EstadoSolicitud, @Mensaje, @IdUsuario, @IdMascota);
                         SELECT id_solicitud AS IdSolicitud, fecha_solicitud AS FechaSolicitud, 
                         estado_solicitud AS EstadoSolicitud, mensaje, 
                         id_usuario AS IdUsuario, id_mascota AS IdMascota 
                         FROM {Table} WHERE id_solicitud = last_insert_rowid();";
            return await _dapper.QueryFirstOrDefaultAsync<Solicitud>(sql, entity)!;
        }

        public async Task<int> UpdateAsync(Solicitud entity)
        {
            var sql = $@"UPDATE {Table} SET estado_solicitud = @EstadoSolicitud, mensaje = @Mensaje, 
                         id_usuario = @IdUsuario, id_mascota = @IdMascota 
                         WHERE id_solicitud = @IdSolicitud";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {Table} WHERE id_solicitud = @Id";
            return await _dapper.ExecuteAsync(sql, new { Id = id });
        }
    }
}
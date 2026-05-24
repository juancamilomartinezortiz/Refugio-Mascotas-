using Core.Modules.Solicitudes.Domain;
using Core.Modules.Solicitudes.Application.UseCases;

namespace Api.Endpoints;

public static class SolicitudEndpoints
{
    public static void MapSolicitudEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/solicitudes")
                       .WithTags("Módulo Solicitudes");

        group.MapGet("/", async (GetAllSolicitudesUseCase uc) => Results.Ok(await uc.Execute()));

        group.MapGet("/{id}", async (int id, GetSolicitudByIdUseCase uc) =>
            await uc.Execute(id) is Solicitud s ? Results.Ok(s) : Results.NotFound());

        group.MapPost("/", async (Solicitud s, CreateSolicitudUseCase uc) =>
        {
            var resultado = await uc.Execute(s);
            return resultado.IdSolicitud > 0
                ? Results.Created($"/api/solicitudes/{resultado.IdSolicitud}", resultado)
                : Results.BadRequest();
        });

        group.MapPut("/{id}", async (int id, Solicitud s, UpdateSolicitudUseCase uc) =>
        {
            s.IdSolicitud = id;
            return await uc.Execute(s) > 0 ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id}", async (int id, DeleteSolicitudUseCase uc) =>
            await uc.Execute(id) > 0 ? Results.NoContent() : Results.NotFound());
    }
}
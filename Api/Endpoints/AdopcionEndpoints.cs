using Core.Modules.Adopciones.Domain;
using Core.Modules.Adopciones.Application.UseCases;

namespace Api.Endpoints;

public static class AdopcionEndpoints
{
    public static void MapAdopcionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/adopciones")
                       .WithTags("Módulo Adopciones");

        group.MapGet("/", async (GetAllAdopcionesUseCase uc) => Results.Ok(await uc.Execute()));

        group.MapGet("/{id}", async (int id, GetAdopcionByIdUseCase uc) =>
            await uc.Execute(id) is Adopcion a ? Results.Ok(a) : Results.NotFound());

        group.MapPost("/", async (Adopcion a, CreateAdopcionUseCase uc) =>
        {
            var resultado = await uc.Execute(a);
            return resultado.IdAdopcion > 0
                ? Results.Created($"/api/adopciones/{resultado.IdAdopcion}", resultado)
                : Results.BadRequest();
        });

        group.MapPut("/{id}", async (int id, Adopcion a, UpdateAdopcionUseCase uc) =>
        {
            a.IdAdopcion = id;
            return await uc.Execute(a) > 0 ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id}", async (int id, DeleteAdopcionUseCase uc) =>
            await uc.Execute(id) > 0 ? Results.NoContent() : Results.NotFound());
    }
}
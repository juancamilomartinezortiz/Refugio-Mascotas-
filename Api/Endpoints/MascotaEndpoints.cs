using Core.Modules.Mascotas.Domain;
using Core.Modules.Mascotas.Application.UseCases;

namespace Api.Endpoints;

public static class MascotaEndpoints
{
    public static void MapMascotaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/mascotas")
                       .WithTags("Módulo Mascotas");

        group.MapGet("/", async (GetAllMascotasUseCase uc) => Results.Ok(await uc.Execute()));

        group.MapGet("/{id}", async (int id, GetMascotaByIdUseCase uc) =>
            await uc.Execute(id) is Mascota m ? Results.Ok(m) : Results.NotFound());

        group.MapPost("/", async (Mascota m, CreateMascotaUseCase uc) =>
        {
            var resultado = await uc.Execute(m);
            return resultado.IdMascota > 0
                ? Results.Created($"/api/mascotas/{resultado.IdMascota}", resultado)
                : Results.BadRequest();
        });

        group.MapPut("/{id}", async (int id, Mascota m, UpdateMascotaUseCase uc) =>
        {
            m.IdMascota = id;
            return await uc.Execute(m) > 0 ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id}", async (int id, DeleteMascotaUseCase uc) =>
            await uc.Execute(id) > 0 ? Results.NoContent() : Results.NotFound());
    }
}
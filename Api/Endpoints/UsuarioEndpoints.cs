using Core.Modules.Usuarios.Domain;
using Core.Modules.Usuarios.Application.UseCases;

namespace Api.Endpoints;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/usuarios")
                       .WithTags("Módulo Usuarios");

        group.MapGet("/", async (GetAllUsuariosUseCase uc) => Results.Ok(await uc.Execute()));

        group.MapGet("/{id}", async (int id, GetUsuarioByIdUseCase uc) =>
            await uc.Execute(id) is Usuario u ? Results.Ok(u) : Results.NotFound());

        group.MapPost("/", async (Usuario u, CreateUsuarioUseCase uc) =>
        {
            var resultado = await uc.Execute(u);
            return resultado.IdUsuario > 0
                ? Results.Created($"/api/usuarios/{resultado.IdUsuario}", resultado)
                : Results.BadRequest();
        });

        group.MapPut("/{id}", async (int id, Usuario u, UpdateUsuarioUseCase uc) =>
        {
            u.IdUsuario = id;
            return await uc.Execute(u) > 0 ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id}", async (int id, DeleteUsuarioUseCase uc) =>
            await uc.Execute(id) > 0 ? Results.NoContent() : Results.NotFound());
    }
}
using Core.Modules.Reportes.Domain;
using Core.Modules.Reportes.Application.UseCases;

namespace Api.Endpoints;

public static class ReporteEndpoints
{
    public static void MapReporteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reportes")
                       .WithTags("Módulo Reportes");

        group.MapGet("/", async (GetAllReportesUseCase uc) => Results.Ok(await uc.Execute()));

        group.MapGet("/{id}", async (int id, GetReporteByIdUseCase uc) =>
            await uc.Execute(id) is Reporte r ? Results.Ok(r) : Results.NotFound());

        group.MapPost("/", async (Reporte r, CreateReporteUseCase uc) =>
        {
            var resultado = await uc.Execute(r);
            return resultado.IdReporte > 0
                ? Results.Created($"/api/reportes/{resultado.IdReporte}", resultado)
                : Results.BadRequest();
        });

        group.MapPut("/{id}", async (int id, Reporte r, UpdateReporteUseCase uc) =>
        {
            r.IdReporte = id;
            return await uc.Execute(r) > 0 ? Results.NoContent() : Results.NotFound();
        });

        group.MapDelete("/{id}", async (int id, DeleteReporteUseCase uc) =>
            await uc.Execute(id) > 0 ? Results.NoContent() : Results.NotFound());
    }
}
using Carter;
using HMSApi.app.models.Requests;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.modules;

public class GuestModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var guests = app.MapGroup("/api/guests")
            .WithTags("Guests");

        guests.MapGet("/", async (IGuestService service) =>
        {
            var result = await service.GetAllAsync();
            return Results.Ok(result);
        });

        guests.MapGet("/{id:int}", async (int id, IGuestService service) =>
        {
            var guest = await service.GetByIdAsync(id);

            return guest == null ? Results.NotFound() : Results.Ok(guest);
        });

        guests.MapPost("/", async ( CreateGuestRequest request, IGuestService service) =>
        {
            try
            {
                var guest = await service.CreateAsync(request);

                return Results.Created($"/api/guests/{guest.Id}", guest);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        guests.MapPut("/{id:int}", async (int id, UpdateGuestRequest request, IGuestService service) =>
        {
            try
            {
                var guest = await service.UpdateAsync(id, request);

                return guest == null ? Results.NotFound() : Results.Ok(guest);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        guests.MapGet("/{id:int}/reservations", async (int id, IGuestService service) =>
        {
            var reservations =
                await service.GetReservationHistoryAsync(id);

            return Results.Ok(reservations);
        });
    }
}
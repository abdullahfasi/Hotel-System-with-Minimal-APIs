using Carter;
using HMSApi.app.models.Requests;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.modules;

public class ReservationModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var reservations = app.MapGroup("/api/reservations").WithTags("Reservations");

        reservations.MapGet("/", async (IReservationService service) =>
        {
            var result = await service.GetAllAsync();
            return Results.Ok(result);
        });

        reservations.MapGet("/{id:int}", async (int id, IReservationService service) =>
        {
            var reservation = await service.GetByIdAsync(id);

            return reservation == null? Results.NotFound() : Results.Ok(reservation);
        });

        reservations.MapPost("/", async (CreateReservationRequest request,IReservationService service) =>
        {
            try
            {
                var reservation = await service.CreateAsync(request);

                return Results.Created($"/api/reservations/{reservation.Id}",reservation);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });

        reservations.MapPut("/{id:int}", async (int id,UpdateReservationRequest request,IReservationService service) =>
        {
            try
            {
                var reservation = await service.UpdateAsync(id, request);

                return reservation == null ? Results.NotFound() : Results.Ok(reservation);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest( new { message = ex.Message });
            }
        });

        reservations.MapPut("/{id:int}/cancel", async (int id, IReservationService service) =>
        {
            try
            {
                var cancelled = await service.CancelAsync(id);

                return cancelled ? Results.NoContent() : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest( new { message = ex.Message });
            }
        });

        reservations.MapGet("/availability", async (int roomId,DateTime checkIn, DateTime checkOut, IReservationService service) =>
        {
            try
            {
                var available = await service.IsRoomAvailableAsync(roomId, checkIn, checkOut);
                return Results.Ok(new
                {
                    RoomId = roomId,
                    Available = available
                });
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        });
    }
}
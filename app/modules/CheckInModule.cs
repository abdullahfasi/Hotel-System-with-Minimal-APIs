using Carter;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.modules;

public class CheckInModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var checkIn = app.MapGroup("/api/check-in").WithTags("Check-In");
        checkIn.MapPost("/{reservationId:int}",async (int reservationId, IReservationService service) =>
        {
            try
            {
                var reservation = await service.CheckInAsync(reservationId);
                if (reservation == null)
                {
                    return Results.NotFound(new
                    {
                        message = "Reservation not found."
                    });
                }

                return Results.Ok(reservation);
            }

            catch (ArgumentException ex)
             {
                return Results.BadRequest(new
                {
                    message = ex.Message
                });
            }
            });
    }
}
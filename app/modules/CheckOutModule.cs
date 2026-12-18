using Carter;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.modules;

public class CheckOutModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var checkOut = app.MapGroup("/api/check-out").WithTags("Check-Out");
        checkOut.MapPost("/{reservationId:int}",async (int reservationId, IReservationService service) =>
        {
            try
            {
                var result = await service.CheckOutAsync(reservationId);

                if (result == null)
                {
                    return Results.NotFound(new
                    {
                        message = "Reservation not found."
                    });
                }

                return Results.Ok(result);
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
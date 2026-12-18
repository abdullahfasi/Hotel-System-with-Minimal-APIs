using Carter;
using HMSApi.app.models.Requests;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.modules;

public class PaymentModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var payments = app.MapGroup("/api/payments").WithTags("Payments");

        payments.MapPost("/", async (CreatePaymentRequest request,IPaymentService service) =>
        {
            try
            {
                var payment = await service.RecordPaymentAsync(request);
                return Results.Created($"/api/payments/{payment.Id}", payment);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new
                {
                    message = ex.Message
                });
            }
        });

        payments.MapGet("/{paymentId:int}", async (int paymentId,IPaymentService service) =>
        {
            var payment = await service.GetByIdAsync(paymentId);
            return payment == null ? Results.NotFound(new { message = "Payment not found." }) : Results.Ok(payment);
        });

        payments.MapGet("/reservation/{reservationId:int}", async (int reservationId,IPaymentService service) =>
        {
            try
            {
                var payments = await service.GetByReservationIdAsync(reservationId);
                return Results.Ok(payments);
            }
            catch (ArgumentException ex)
            {
                return Results.NotFound(new
                {
                    message = ex.Message
                });
            }
        });

        payments.MapGet("/reservation/{reservationId:int}/balance",async (int reservationId,IPaymentService service) =>
        {
            try
            {
                var balance = await service.GetBalanceAsync(reservationId);
                return Results.Ok(balance);
            }
            catch (ArgumentException ex)
            {
                return Results.NotFound(new
                {
                    message = ex.Message
                });
            }
        });
    }
}
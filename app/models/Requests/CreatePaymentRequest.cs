using HMSApi.app.models.Entities;

namespace HMSApi.app.models.Requests;

public class CreatePaymentRequest
{
    public int ReservationId { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
}
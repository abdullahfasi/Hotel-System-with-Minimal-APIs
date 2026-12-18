using HMSApi.app.models.Entities;

namespace HMSApi.app.models.Responses;

public class PaymentResponse
{
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public DateTime PaymentDate { get; set; }

    public PaymentStatus PaymentStatus { get; set; }
}
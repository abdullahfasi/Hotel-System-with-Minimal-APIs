namespace HMSApi.app.models.Entities;

public class Payment
{
    public int Id { get; set; }

    public int ReservationId { get; set; }

    public Reservation Reservation { get; set; } = null!;

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Completed;
}
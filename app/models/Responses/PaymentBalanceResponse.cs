namespace HMSApi.app.models.Responses;

public class PaymentBalanceResponse
{
    public int ReservationId { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal AmountPaid { get; set; }

    public decimal OutstandingAmount { get; set; }
}
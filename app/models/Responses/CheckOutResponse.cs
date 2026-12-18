namespace HMSApi.app.models.Responses;

public class CheckOutResponse
{
    public int ReservationId { get; set; }
    public DateTime ActualCheckOutDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OutstandingAmount { get; set; }
    public string Message { get; set; } = string.Empty;
}
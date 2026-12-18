using HMSApi.app.models.Entities;

namespace HMSApi.app.models.Responses;

public class ReservationResponse
{
    public int Id { get; set; }

    public int GuestId { get; set; }

    public int RoomId { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public int NumberOfGuests { get; set; }

    public decimal TotalAmount { get; set; }

    public ReservationStatus Status { get; set; }
}
using HMSApi.app.models.Entities;

namespace HMSApi.app.models.Requests;

public class CreateRoomRequest
{
    public string RoomNumber { get; set; } = string.Empty;

    public RoomType RoomType { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal PricePerNight { get; set; }

    public int Capacity { get; set; }

    public RoomStatus RoomStatus { get; set; }
}
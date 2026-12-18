
namespace HMSApi.app.models.Entities;

public class Room
{
    public int Id { get; set; }

    public string RoomNumber { get; set; } = string.Empty;

    public RoomType RoomType { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal PricePerNight { get; set; }

    public int Capacity { get; set; }

    public RoomStatus RoomStatus { get; set; }
    public ICollection<Reservation> Reservations { get; set; }
    = new List<Reservation>();
}

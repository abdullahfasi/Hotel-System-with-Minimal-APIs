using HMSApi.Data;
using HMSApi.repositories.Interfaces;

namespace HMSApi.repositories.Infrastructure;

public class UnitOfWork(
    HotelDbContext context,
    IRoomRepository roomRepository,
    IGuestRepository guestRepository,
    IReservationRepository reservationRepository,
    IPaymentRepository paymentRepository)
{
    public IRoomRepository Rooms => roomRepository;

    public IGuestRepository Guests => guestRepository;

    public IReservationRepository Reservations =>
        reservationRepository;

    public IPaymentRepository Payments => paymentRepository;

    public async Task<int> SaveChangesAsync()
    {
        return await context.SaveChangesAsync();
    }
}
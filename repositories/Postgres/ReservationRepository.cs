using HMSApi.Data;
using HMSApi.app.models.Entities;
using HMSApi.repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMSApi.repositories.Postgres;

public class ReservationRepository(HotelDbContext context)
    : IReservationRepository
{
    public async Task<List<Reservation>> GetAllAsync()
    {
        return await context.Reservations
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Reservation?> GetByIdAsync(int id)
    {
        return await context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<Reservation>> GetByGuestIdAsync(
        int guestId)
    {
        return await context.Reservations
            .AsNoTracking()
            .Where(r => r.GuestId == guestId)
            .ToListAsync();
    }

    public async Task<bool> HasOverlappingReservationAsync(
        int roomId,
        DateTime checkIn,
        DateTime checkOut,
        int? excludeReservationId = null)
    {
        var query = context.Reservations
            .Where(r =>
                r.RoomId == roomId &&
                (r.Status == ReservationStatus.Confirmed ||
                 r.Status == ReservationStatus.CheckedIn) &&
                r.CheckInDate < checkOut &&
                checkIn < r.CheckOutDate);

        if (excludeReservationId.HasValue)
        {
            query = query.Where(r =>
                r.Id != excludeReservationId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task AddAsync(Reservation reservation)
    {
        await context.Reservations.AddAsync(reservation);
    }

    public void Update(Reservation reservation)
    {
        context.Reservations.Update(reservation);
    }

    public void Delete(Reservation reservation)
    {
        context.Reservations.Remove(reservation);
    }
}
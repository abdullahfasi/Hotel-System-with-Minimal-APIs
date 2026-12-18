using HMSApi.Data;
using HMSApi.app.models.Entities;
using HMSApi.repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMSApi.repositories.Postgres;

public class GuestRepository(HotelDbContext context)
    : IGuestRepository
{
    public async Task<List<Guest>> GetAllAsync()
    {
        return await context.Guests
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Guest?> GetByIdAsync(int id)
    {
        return await context.Guests
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Guest?> GetByEmailAsync(string email)
    {
        return await context.Guests
            .FirstOrDefaultAsync(g => g.Email == email);
    }

    public async Task<Guest?> GetByIdentificationNumberAsync(
        string identificationNumber)
    {
        return await context.Guests
            .FirstOrDefaultAsync(g =>
                g.IdentificationNumber == identificationNumber);
    }

    public async Task<List<Reservation>> GetReservationHistoryAsync(
        int guestId)
    {
        return await context.Reservations
            .AsNoTracking()
            .Where(r => r.GuestId == guestId)
            .ToListAsync();
    }

    public async Task AddAsync(Guest guest)
    {
        await context.Guests.AddAsync(guest);
    }

    public void Update(Guest guest)
    {
        context.Guests.Update(guest);
    }

    public void Delete(Guest guest)
    {
        context.Guests.Remove(guest);
    }
}
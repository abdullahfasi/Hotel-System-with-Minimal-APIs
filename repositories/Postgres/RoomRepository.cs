using HMSApi.Data;
using HMSApi.app.models.Entities;
using HMSApi.repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMSApi.repositories.Postgres;

public class RoomRepository(HotelDbContext context)
    : IRoomRepository
{
    public async Task<List<Room>> GetAllAsync()
    {
        return await context.Rooms
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await context.Rooms
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Room?> GetByRoomNumberAsync(string roomNumber)
    {
        return await context.Rooms
            .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);
    }

    public async Task<List<Room>> FilterAsync(
        RoomType? roomType,
        RoomStatus? roomStatus)
    {
        var query = context.Rooms.AsNoTracking().AsQueryable();

        if (roomType.HasValue)
            query = query.Where(r => r.RoomType == roomType.Value);

        if (roomStatus.HasValue)
            query = query.Where(r => r.RoomStatus == roomStatus.Value);

        return await query.ToListAsync();
    }

    public async Task AddAsync(Room room)
    {
        await context.Rooms.AddAsync(room);
    }

    public void Update(Room room)
    {
        context.Rooms.Update(room);
    }

    public void Delete(Room room)
    {
        context.Rooms.Remove(room);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await context.Rooms.AnyAsync(r => r.Id == id);
    }
}
using HMSApi.app.models.Entities;

namespace HMSApi.repositories.Interfaces;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();

    Task<Room?> GetByIdAsync(int id);

    Task<Room?> GetByRoomNumberAsync(string roomNumber);

    Task<List<Room>> FilterAsync(
        RoomType? roomType,
        RoomStatus? roomStatus);

    Task AddAsync(Room room);

    void Update(Room room);

    void Delete(Room room);

    Task<bool> ExistsAsync(int id);
}
using HMSApi.app.models.Entities;
using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;
using HMSApi.app.services.Interfaces;
using HMSApi.repositories.Infrastructure;

namespace HMSApi.app.services;

public class RoomService(UnitOfWork unitOfWork) : IRoomService
{
    public async Task<List<RoomResponse>> GetAllAsync()
    {
        var rooms = await unitOfWork.Rooms.GetAllAsync();

        return rooms.Select(MapToResponse).ToList();
    }

    public async Task<RoomResponse?> GetByIdAsync(int id)
    {
        var room = await unitOfWork.Rooms.GetByIdAsync(id);

        return room == null ? null : MapToResponse(room);
    }

    public async Task<RoomResponse> CreateAsync(CreateRoomRequest request)
    {
        if (request.PricePerNight <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (request.Capacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.");

        var existingRoom = await unitOfWork.Rooms
            .GetByRoomNumberAsync(request.RoomNumber);

        if (existingRoom != null)
            throw new ArgumentException("Room number already exists.");

        var room = new Room
        {
            RoomNumber = request.RoomNumber,
            RoomType = request.RoomType,
            Description = request.Description,
            PricePerNight = request.PricePerNight,
            Capacity = request.Capacity,
            RoomStatus = request.RoomStatus
        };

        await unitOfWork.Rooms.AddAsync(room);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(room);
    }

    public async Task<RoomResponse?> UpdateAsync(int id, UpdateRoomRequest request)
    {
        var room = await unitOfWork.Rooms.GetByIdAsync(id);

        if (room == null)
            return null;

        if (request.PricePerNight <= 0 || request.Capacity <= 0)
            throw new ArgumentException("Price and capacity must be positive.");

        var existingRoom = await unitOfWork.Rooms
            .GetByRoomNumberAsync(request.RoomNumber);

        if (existingRoom != null && existingRoom.Id != id)
            throw new ArgumentException("Room number already exists.");

        room.RoomNumber = request.RoomNumber;
        room.RoomType = request.RoomType;
        room.Description = request.Description;
        room.PricePerNight = request.PricePerNight;
        room.Capacity = request.Capacity;
        room.RoomStatus = request.RoomStatus;

        unitOfWork.Rooms.Update(room);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(room);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var room = await unitOfWork.Rooms.GetByIdAsync(id);

        if (room == null)
            return false;

        unitOfWork.Rooms.Delete(room);
        await unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<List<RoomResponse>> FilterAsync(
        RoomType? roomType,
        RoomStatus? roomStatus)
    {
        var rooms = await unitOfWork.Rooms
            .FilterAsync(roomType, roomStatus);

        return rooms.Select(MapToResponse).ToList();
    }

    private static RoomResponse MapToResponse(Room room)
    {
        return new RoomResponse
        {
            Id = room.Id,
            RoomNumber = room.RoomNumber,
            RoomType = room.RoomType,
            Description = room.Description,
            PricePerNight = room.PricePerNight,
            Capacity = room.Capacity,
            RoomStatus = room.RoomStatus
        };
    }
}
using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;
using HMSApi.app.models.Entities;

namespace HMSApi.app.services.Interfaces;

public interface IRoomService
{
    Task<List<RoomResponse>> GetAllAsync();

    Task<RoomResponse?> GetByIdAsync(int id);

    Task<RoomResponse> CreateAsync(CreateRoomRequest request);

    Task<RoomResponse?> UpdateAsync(
        int id,
        UpdateRoomRequest request);

    Task<bool> DeleteAsync(int id);

    Task<List<RoomResponse>> FilterAsync(
        RoomType? roomType,
        RoomStatus? roomStatus);
}
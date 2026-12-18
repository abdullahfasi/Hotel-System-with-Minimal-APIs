using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;

namespace HMSApi.app.services.Interfaces;

public interface IGuestService
{
    Task<List<GuestResponse>> GetAllAsync();

    Task<GuestResponse?> GetByIdAsync(int id);

    Task<GuestResponse> CreateAsync(CreateGuestRequest request);

    Task<GuestResponse?> UpdateAsync(int id, UpdateGuestRequest request);

    Task<bool> DeleteAsync(int id);

    Task<List<ReservationResponse>> GetReservationHistoryAsync(int guestId);
}
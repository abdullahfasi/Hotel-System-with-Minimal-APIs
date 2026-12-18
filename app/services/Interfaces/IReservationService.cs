using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;

namespace HMSApi.app.services.Interfaces;

public interface IReservationService
{
    Task<List<ReservationResponse>> GetAllAsync();
    Task<ReservationResponse?> GetByIdAsync(int id);

    Task<ReservationResponse> CreateAsync(CreateReservationRequest request);

    Task<ReservationResponse?> UpdateAsync(int id,UpdateReservationRequest request);

    Task<bool> CancelAsync(int id);

    Task<ReservationResponse?> CheckInAsync(int reservationId);

    Task<CheckOutResponse?> CheckOutAsync(int reservationId);
    Task<bool> IsRoomAvailableAsync(int roomId,DateTime checkIn,DateTime checkOut);
}
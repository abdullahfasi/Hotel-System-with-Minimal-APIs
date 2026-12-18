using HMSApi.app.models.Entities;

namespace HMSApi.repositories.Interfaces;

public interface IReservationRepository
{
    Task<List<Reservation>> GetAllAsync();

    Task<Reservation?> GetByIdAsync(int id);

    Task<List<Reservation>> GetByGuestIdAsync(int guestId);

    Task<bool> HasOverlappingReservationAsync(
        int roomId,
        DateTime checkIn,
        DateTime checkOut,
        int? excludeReservationId = null);

    Task AddAsync(Reservation reservation);

    void Update(Reservation reservation);

    void Delete(Reservation reservation);
}
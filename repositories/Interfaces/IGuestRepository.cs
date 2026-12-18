using HMSApi.app.models.Entities;

namespace HMSApi.repositories.Interfaces;

public interface IGuestRepository
{
    Task<List<Guest>> GetAllAsync();

    Task<Guest?> GetByIdAsync(int id);

    Task<Guest?> GetByEmailAsync(string email);

    Task<Guest?> GetByIdentificationNumberAsync(string identificationNumber);

    Task<List<Reservation>> GetReservationHistoryAsync(int guestId);

    Task AddAsync(Guest guest);

    void Update(Guest guest);

    void Delete(Guest guest);
}
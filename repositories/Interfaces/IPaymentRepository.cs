using HMSApi.app.models.Entities;

namespace HMSApi.repositories.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id);

    Task<List<Payment>> GetByReservationIdAsync(int reservationId);

    Task<decimal> GetCompletedTotalByReservationAsync(int reservationId);

    Task AddAsync(Payment payment);
}
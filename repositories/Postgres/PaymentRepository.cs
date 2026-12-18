using HMSApi.Data;
using HMSApi.app.models.Entities;
using HMSApi.repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HMSApi.repositories.Postgres;

public class PaymentRepository(HotelDbContext context): IPaymentRepository
{
    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Payment>> GetByReservationIdAsync(int reservationId)
    {
        return await context.Payments.AsNoTracking().Where(p => p.ReservationId == reservationId)
            .OrderByDescending(p => p.PaymentDate).ToListAsync();
    }

    public async Task<decimal> GetCompletedTotalByReservationAsync(int reservationId)
    {
        return await context.Payments.Where(p =>
                p.ReservationId == reservationId &&
                p.PaymentStatus == PaymentStatus.Completed)
            .SumAsync(p => (decimal?)p.Amount) ?? 0;
    }

    public async Task AddAsync(Payment payment)
    {
        await context.Payments.AddAsync(payment);
    }
}
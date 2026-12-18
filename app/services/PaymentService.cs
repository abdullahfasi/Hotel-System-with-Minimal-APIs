using HMSApi.app.models.Entities;
using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;
using HMSApi.app.services.Interfaces;
using HMSApi.repositories.Infrastructure;

namespace HMSApi.app.services;

public class PaymentService(UnitOfWork unitOfWork): IPaymentService
{
    public async Task<PaymentResponse> RecordPaymentAsync(CreatePaymentRequest request)
    {
        if (request.Amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        var reservation = await unitOfWork.Reservations.GetByIdAsync(request.ReservationId);

        if (reservation == null)
            throw new ArgumentException("Reservation not found.");

        if (reservation.Status == ReservationStatus.Cancelled)
            throw new ArgumentException("Payment cannot be recorded for a cancelled reservation.");

        if (!Enum.IsDefined(request.PaymentMethod))
            throw new ArgumentException("Invalid payment method.");

        var amountPaid = await unitOfWork.Payments.GetCompletedTotalByReservationAsync(request.ReservationId);

        var outstandingAmount = reservation.TotalAmount - amountPaid;

        if (request.Amount > outstandingAmount)
            throw new ArgumentException($"Payment exceeds the outstanding amount of {outstandingAmount}.");

        var payment = new Payment
        {
            ReservationId = request.ReservationId,
            Amount = request.Amount,
            PaymentMethod = request.PaymentMethod,
            PaymentDate = DateTime.UtcNow,
            PaymentStatus = PaymentStatus.Completed
        };

        await unitOfWork.Payments.AddAsync(payment);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(payment);
    }

    public async Task<PaymentResponse?> GetByIdAsync(int paymentId)
    {
        var payment = await unitOfWork.Payments.GetByIdAsync(paymentId);

        return payment == null ? null : MapToResponse(payment);
    }

    public async Task<List<PaymentResponse>> GetByReservationIdAsync(int reservationId)
    {
        var reservation = await unitOfWork.Reservations.GetByIdAsync(reservationId);
        if (reservation == null)
            throw new ArgumentException("Reservation not found.");

        var payments = await unitOfWork.Payments.GetByReservationIdAsync(reservationId);

        return payments.Select(MapToResponse).ToList();
    }

    public async Task<PaymentBalanceResponse> GetBalanceAsync(int reservationId)
    {
        var reservation = await unitOfWork.Reservations.GetByIdAsync(reservationId);

        if (reservation == null)
            throw new ArgumentException("Reservation not found.");

        var amountPaid = await unitOfWork.Payments.GetCompletedTotalByReservationAsync(reservationId);

        return new PaymentBalanceResponse
        {
            ReservationId = reservationId,
            TotalAmount = reservation.TotalAmount,
            AmountPaid = amountPaid,
            OutstandingAmount = Math.Max( 0, reservation.TotalAmount - amountPaid)
        };
    }

    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse
        {
            Id = payment.Id,
            ReservationId = payment.ReservationId,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            PaymentDate = payment.PaymentDate,
            PaymentStatus = payment.PaymentStatus
        };
    }
}
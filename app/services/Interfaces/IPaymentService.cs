using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;

namespace HMSApi.app.services.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponse> RecordPaymentAsync(CreatePaymentRequest request);

    Task<PaymentResponse?> GetByIdAsync(int paymentId);

    Task<List<PaymentResponse>> GetByReservationIdAsync(int reservationId);

    Task<PaymentBalanceResponse> GetBalanceAsync(int reservationId);
}
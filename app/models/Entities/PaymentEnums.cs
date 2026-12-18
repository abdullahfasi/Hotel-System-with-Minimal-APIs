namespace HMSApi.app.models.Entities;

public enum PaymentMethod
{
    Cash,
    Card,
    BankTransfer
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}
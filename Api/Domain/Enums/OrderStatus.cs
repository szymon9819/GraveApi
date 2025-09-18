namespace Api.Domain.Enums;

public enum OrderStatus : byte
{
    Pending = 0,
    InProgress = 1,
    AwaitingCustomerApproval = 2,
    Approved = 3,
    Rejected = 4,
    Cancelled = 5
}

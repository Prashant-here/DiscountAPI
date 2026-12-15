namespace DiscountServiceApi.Models;
public sealed record DiscountApplication(string Code, decimal OrderAmount, string? CustomerId,
    decimal DiscountAmount, decimal FinalAmount, string Message);

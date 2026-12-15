using DiscountServiceApi.Models;
namespace DiscountServiceApi.DTOs;
public sealed record DiscountResponse(Guid Id, string Code, string Name, string? Description,
    DiscountType Type, decimal Value, decimal? MaximumDiscountAmount, decimal MinimumOrderAmount,
    DateTimeOffset StartsAtUtc, DateTimeOffset EndsAtUtc, int? UsageLimit, int UsageCount,
    bool IsActive, DateTimeOffset CreatedAtUtc)
{
    public static DiscountResponse From(DiscountServiceApi.Models.Discount d) =>
        new(d.Id, d.Code, d.Name, d.Description, d.Type, d.Value, d.MaximumDiscountAmount,
            d.MinimumOrderAmount, d.StartsAtUtc, d.EndsAtUtc, d.UsageLimit, d.UsageCount,
            d.IsActive, d.CreatedAtUtc);
}

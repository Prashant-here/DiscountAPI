using System.ComponentModel.DataAnnotations;
using DiscountServiceApi.Models;
namespace DiscountServiceApi.DTOs;
public sealed class CreateDiscountRequest
{
    [Required, StringLength(40, MinimumLength = 3)] public string Code { get; init; } = "";
    [Required, StringLength(100, MinimumLength = 2)] public string Name { get; init; } = "";
    [StringLength(500)] public string? Description { get; init; }
    [EnumDataType(typeof(DiscountType))] public DiscountType Type { get; init; }
    [Range(typeof(decimal), "0.01", "100000000")] public decimal Value { get; init; }
    [Range(typeof(decimal), "0", "100000000")] public decimal? MaximumDiscountAmount { get; init; }
    [Range(typeof(decimal), "0", "100000000")] public decimal MinimumOrderAmount { get; init; }
    public DateTimeOffset StartsAtUtc { get; init; }
    public DateTimeOffset EndsAtUtc { get; init; }
    [Range(1, int.MaxValue)] public int? UsageLimit { get; init; }
    public bool IsActive { get; init; } = true;
}

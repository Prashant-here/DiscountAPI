using System.ComponentModel.DataAnnotations;
namespace DiscountServiceApi.DTOs;
public sealed class ApplyDiscountRequest
{
    [Required, StringLength(40, MinimumLength = 3)] public string Code { get; init; } = "";
    [Range(typeof(decimal), "0.01", "100000000")] public decimal OrderAmount { get; init; }
    [StringLength(100)] public string? CustomerId { get; init; }
}

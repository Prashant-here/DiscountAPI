using DiscountServiceApi.Data;
using DiscountServiceApi.DTOs;
using DiscountServiceApi.Models;
namespace DiscountServiceApi.Services;

public sealed class DiscountService(InMemoryDiscountStore store) : IDiscountService
{
    public IReadOnlyList<DiscountResponse> GetAll() => store.GetAll().Select(DiscountResponse.From).ToList();
    public DiscountResponse? GetById(Guid id) { var d=store.GetById(id); return d is null?null:DiscountResponse.From(d); }

    public DiscountResponse Create(CreateDiscountRequest r)
    {
        Validate(r.Type,r.Value,r.StartsAtUtc,r.EndsAtUtc,r.MaximumDiscountAmount);
        var code=Normalize(r.Code);
        if(store.CodeExists(code)) throw new ArgumentException($"Discount code '{code}' already exists.");
        var d=new Discount { Id=Guid.NewGuid(), Code=code, Name=r.Name.Trim(), Description=r.Description?.Trim(),
            Type=r.Type, Value=r.Value, MaximumDiscountAmount=r.MaximumDiscountAmount,
            MinimumOrderAmount=r.MinimumOrderAmount, StartsAtUtc=r.StartsAtUtc, EndsAtUtc=r.EndsAtUtc,
            UsageLimit=r.UsageLimit, IsActive=r.IsActive };
        store.Add(d);
        return DiscountResponse.From(d);
    }

    public DiscountResponse? Update(Guid id, UpdateDiscountRequest r)
    {
        var d=store.GetById(id); if(d is null)return null;
        Validate(r.Type,r.Value,r.StartsAtUtc,r.EndsAtUtc,r.MaximumDiscountAmount);
        d.Name=r.Name.Trim(); d.Description=r.Description?.Trim(); d.Type=r.Type; d.Value=r.Value;
        d.MaximumDiscountAmount=r.MaximumDiscountAmount; d.MinimumOrderAmount=r.MinimumOrderAmount;
        d.StartsAtUtc=r.StartsAtUtc; d.EndsAtUtc=r.EndsAtUtc; d.UsageLimit=r.UsageLimit; d.IsActive=r.IsActive;
        return store.Update(d)?DiscountResponse.From(d):null;
    }

    public bool Delete(Guid id) => store.Delete(id);

    public DiscountApplication Apply(ApplyDiscountRequest r)
    {
        var (d,error)=store.Redeem(Normalize(r.Code),r.OrderAmount);
        if(d is null)throw new InvalidOperationException(error??"Discount could not be applied.");
        var discount=d.Type switch
        {
            DiscountType.Percentage => r.OrderAmount*d.Value/100m,
            DiscountType.FixedAmount => d.Value,
            _ => throw new InvalidOperationException("Unsupported discount type.")
        };
        if(d.MaximumDiscountAmount.HasValue) discount=Math.Min(discount,d.MaximumDiscountAmount.Value);
        discount=Math.Round(Math.Min(discount,r.OrderAmount),2,MidpointRounding.AwayFromZero);
        var final=Math.Round(r.OrderAmount-discount,2,MidpointRounding.AwayFromZero);
        return new DiscountApplication(d.Code,r.OrderAmount,r.CustomerId,discount,final,"Discount applied successfully.");
    }

    private static string Normalize(string code)=>code.Trim().ToUpperInvariant();
    private static void Validate(DiscountType type,decimal value,DateTimeOffset start,DateTimeOffset end,decimal? max)
    {
        if(!Enum.IsDefined(type))throw new ArgumentException("Invalid discount type.");
        if(end<=start)throw new ArgumentException("EndsAtUtc must be later than StartsAtUtc.");
        if(type==DiscountType.Percentage&&value>100)throw new ArgumentException("Percentage discount cannot exceed 100.");
        if(max<0)throw new ArgumentException("Maximum discount cannot be negative.");
    }
}

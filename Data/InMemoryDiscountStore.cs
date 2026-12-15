using DiscountServiceApi.Models;
namespace DiscountServiceApi.Data;

/// <summary>Demo-only store. Data resets whenever the API process restarts.</summary>
public sealed class InMemoryDiscountStore
{
    private readonly object _sync = new();
    private readonly List<Discount> _items = new();

    public InMemoryDiscountStore()
    {
        var now = DateTimeOffset.UtcNow;
        _items.AddRange(new[]
        {
            new Discount { Id=Guid.NewGuid(), Code="WELCOME10", Name="Welcome 10%",
                Description="10% off eligible orders", Type=DiscountType.Percentage, Value=10,
                MaximumDiscountAmount=500, MinimumOrderAmount=500, StartsAtUtc=now.AddDays(-30),
                EndsAtUtc=now.AddDays(60), UsageLimit=1000, UsageCount=12 },
            new Discount { Id=Guid.NewGuid(), Code="SAVE200", Name="Save 200",
                Description="Flat 200 off eligible orders", Type=DiscountType.FixedAmount, Value=200,
                MinimumOrderAmount=1000, StartsAtUtc=now.AddDays(-10), EndsAtUtc=now.AddDays(30),
                UsageLimit=250, UsageCount=21 },
            new Discount { Id=Guid.NewGuid(), Code="EXPIRED15", Name="Expired demo coupon",
                Type=DiscountType.Percentage, Value=15, StartsAtUtc=now.AddDays(-20),
                EndsAtUtc=now.AddDays(-2) }
        });
    }

    public List<Discount> GetAll() { lock (_sync) return _items.Select(Clone).ToList(); }
    public Discount? GetById(Guid id) { lock (_sync) { var x=_items.FirstOrDefault(d=>d.Id==id); return x is null?null:Clone(x); } }
    public bool CodeExists(string code, Guid? exceptId=null) { lock (_sync) return _items.Any(d=>d.Code.Equals(code,StringComparison.OrdinalIgnoreCase)&&d.Id!=exceptId); }
    public void Add(Discount d) { lock (_sync) _items.Add(Clone(d)); }
    public bool Update(Discount d) { lock (_sync) { var i=_items.FindIndex(x=>x.Id==d.Id); if(i<0)return false; _items[i]=Clone(d); return true; } }
    public bool Delete(Guid id) { lock (_sync) { var x=_items.FirstOrDefault(d=>d.Id==id); return x is not null&&_items.Remove(x); } }

    public (Discount? Discount, string? Error) Redeem(string code, decimal amount)
    {
        lock (_sync)
        {
            var d=_items.FirstOrDefault(x=>x.Code.Equals(code,StringComparison.OrdinalIgnoreCase));
            if(d is null)return (null,"Discount code was not found.");
            var now=DateTimeOffset.UtcNow;
            if(!d.IsActive)return (null,"This discount is inactive.");
            if(now<d.StartsAtUtc)return (null,"This discount is not active yet.");
            if(now>d.EndsAtUtc)return (null,"This discount has expired.");
            if(d.UsageLimit.HasValue&&d.UsageCount>=d.UsageLimit.Value)return (null,"This discount has reached its usage limit.");
            if(amount<d.MinimumOrderAmount)return (null,$"Minimum order amount is {d.MinimumOrderAmount:0.00}.");
            d.UsageCount++;
            return (Clone(d),null);
        }
    }

    private static Discount Clone(Discount d) => new()
    {
        Id=d.Id, Code=d.Code, Name=d.Name, Description=d.Description, Type=d.Type, Value=d.Value,
        MaximumDiscountAmount=d.MaximumDiscountAmount, MinimumOrderAmount=d.MinimumOrderAmount,
        StartsAtUtc=d.StartsAtUtc, EndsAtUtc=d.EndsAtUtc, UsageLimit=d.UsageLimit,
        UsageCount=d.UsageCount, IsActive=d.IsActive, CreatedAtUtc=d.CreatedAtUtc
    };
}

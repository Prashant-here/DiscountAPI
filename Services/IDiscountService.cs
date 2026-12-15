using DiscountServiceApi.DTOs;
using DiscountServiceApi.Models;
namespace DiscountServiceApi.Services;
public interface IDiscountService
{
    IReadOnlyList<DiscountResponse> GetAll();
    DiscountResponse? GetById(Guid id);
    DiscountResponse Create(CreateDiscountRequest request);
    DiscountResponse? Update(Guid id, UpdateDiscountRequest request);
    bool Delete(Guid id);
    DiscountApplication Apply(ApplyDiscountRequest request);
}

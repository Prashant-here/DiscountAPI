using DiscountServiceApi.DTOs;
using DiscountServiceApi.Services;
using Microsoft.AspNetCore.Mvc;
namespace DiscountServiceApi.Controllers;

[ApiController]
[Route("api/discounts")]
public sealed class DiscountsController(IDiscountService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<DiscountResponse>> GetAll()=>Ok(service.GetAll());

    [HttpGet("{id:guid}")]
    public ActionResult<DiscountResponse> GetById(Guid id)
    {
        var result=service.GetById(id);
        return result is null?NotFound(new {message="Discount not found."}):Ok(result);
    }

    [HttpPost]
    public ActionResult<DiscountResponse> Create([FromBody] CreateDiscountRequest request)
    {
        var result=service.Create(request);
        return CreatedAtAction(nameof(GetById),new {id=result.Id},result);
    }

    [HttpPut("{id:guid}")]
    public ActionResult<DiscountResponse> Update(Guid id,[FromBody] UpdateDiscountRequest request)
    {
        var result=service.Update(id,request);
        return result is null?NotFound(new {message="Discount not found."}):Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)=>service.Delete(id)?NoContent():NotFound(new {message="Discount not found."});

    [HttpPost("apply")]
    public ActionResult Apply([FromBody] ApplyDiscountRequest request)=>Ok(service.Apply(request));
}

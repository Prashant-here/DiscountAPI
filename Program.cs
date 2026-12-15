using DiscountServiceApi.Data;
using DiscountServiceApi.Middleware;
using DiscountServiceApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<InMemoryDiscountStore>();
builder.Services.AddScoped<IDiscountService, DiscountService>();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { service = "Discount Service API", status = "Running", swagger = "/swagger" }));
app.Run();

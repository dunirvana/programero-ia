using OrderApi.Orders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.MapOrderEndpoints();

app.Run();

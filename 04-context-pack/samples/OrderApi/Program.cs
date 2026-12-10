using OrderApi.Orders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<DiscountPolicy>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();
app.MapOrders();
app.Run();

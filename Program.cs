using Microsoft.EntityFrameworkCore;
using ShopApi.Database;
using ShopApi.Interfaces;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<IShopProductService, ShopProductService>();

builder.Services.AddDbContext<ShopDbContext>(ser =>
{
    ser.UseSqlServer(builder.Configuration.GetConnectionString("ShopDb"));
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

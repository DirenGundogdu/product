
using Microsoft.EntityFrameworkCore;
using Product.Application.Mapper;
using Product.Application.Repositories;
using Product.Infrastructure.Database;
using Product.Infrastructure.Repositories;
using Product.Infrastructure.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ProductDbContext>(opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),npgsqlOpt=>
{
    npgsqlOpt.CommandTimeout(60);
}));

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile
    >();
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddStackExchangeRedisCache(redisOpt =>
{
    string connection = builder.Configuration.GetConnectionString("Redis");
    redisOpt.Configuration = connection;
});

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<IProductService,ProductService>();
builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniCommerce.OrderService.Api.Middleware;
using MiniCommerce.OrderService.Application.Interfaces;
using MiniCommerce.OrderService.Application.Mapping;
using MiniCommerce.OrderService.Application.Services;
using MiniCommerce.OrderService.Domain.Interfaces;
using MiniCommerce.OrderService.Infrastructure.Data;
using MiniCommerce.OrderService.Infrastructure.GrpcClients;
using MiniCommerce.OrderService.Infrastructure.Messaging;
using MiniCommerce.OrderService.Infrastructure.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ?? ADD JWT AUTH HERE
var jwt = config.GetSection("JwtSettings");
var secret = jwt["Secret"];
var issuer = jwt["Issuer"];
var audience = jwt["Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;   // BFF runs behind gateway, HTTP is fine
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ? Register the Inventory gRPC client (implements IInventoryClient)
builder.Services.AddSingleton<IInventoryClient>(sp =>
    new InventoryGrpcClient("http://localhost:5001")); // change port to your InventoryService gRPC port

var connection = builder.Configuration.GetConnectionString("Postgres")
    ?? "Host=localhost;Port=5432;Database=orderdb;Username=postgres;Password=postgres";

builder.Services.AddHostedService<PaymentEventsConsumer>();
builder.Services.AddAutoMapper(typeof(OrderMappingProfile));

builder.Services.AddDbContext<OrderDbContext>(opts => opts.UseNpgsql(connection));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IEventPublisher, RabbitMqPublisher>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
    db.Database.Migrate();
}

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

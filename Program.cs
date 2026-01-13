using Microsoft.EntityFrameworkCore;
using orders_api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NeondbContext>(config =>
    config.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

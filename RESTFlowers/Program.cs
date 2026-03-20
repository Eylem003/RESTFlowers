using Microsoft.EntityFrameworkCore;
// Entity Framework

using Microsoft.OpenApi;
// Swagger

using RESTflowers.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
// Aktiverer controllers

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});
// CORS → tillader frontend (fx Vue) at kalde API

builder.Services.AddEndpointsApiExplorer();
// Bruges til Swagger

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "My Super Flower API",
        Version = "v1"
    });
});
// Swagger UI (dokumentation)


// Repository
builder.Services.AddSingleton<FlowersRepositoryList>(new FlowersRepositoryList(true));
// Dependency Injection → bruger liste repository (med test data)

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSwagger();
// Aktiverer Swagger

app.UseSwaggerUI();
// UI til Swagger

app.UseCors("AllowAll");
// Aktiverer CORS

app.MapControllers();
// Mapper endpoints

app.Run();
// Starter appen
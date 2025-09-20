using Microsoft.EntityFrameworkCore;
using Rail.Api.Data;
using Rail.Api.Repositories.Interfaces;
using Rail.Api.Repositories;
using Rail.Api.Services.Interfaces;
using Rail.Api.Services;
using Rail.Indexing.Abstractions;
using Rail.Indexing.Services;
using System.Text.Json.Serialization;
using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Rail.Api.Background;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<RailDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ADD THESE: Register your Rail.Indexing services
builder.Services.AddScoped<ITrainIndexNormalizer, DefaultTrainIndexNormalizer>();
builder.Services.AddScoped<TrainIndexService>();

// Register Repositories
builder.Services.AddScoped<ITrainRepository, TrainRepository>();
builder.Services.AddScoped<IWagonRepository, WagonRepository>();

// Register Services
builder.Services.AddScoped<ITrainService, TrainService>();

// Memory Cache
builder.Services.AddMemoryCache();

// Background CSV processing queue and hosted service
builder.Services.AddSingleton<ICsvBackgroundQueue, CsvBackgroundQueue>();
builder.Services.AddHostedService<CsvBackgroundService>();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Rail.Api.Validators.TrainQueryParametersValidator>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

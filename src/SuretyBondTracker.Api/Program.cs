using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SuretyBondTracker.Api.Data;
using SuretyBondTracker.Api.Services;
using SuretyBondTracker.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("BondDb")
    ?? throw new InvalidOperationException("Connection string 'BondDb' is not configured.");
// Azure SQL pauses when idle, and the first connection fails while it wakes up. Retry instead of failing.
builder.Services.AddDbContext<BondDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));
builder.Services.AddScoped<BondService>();
builder.Services.AddScoped<PrincipalService>();
builder.Services.AddScoped<ReportService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // DbContext is scoped to a request. There is no request at startup, so create a scope by hand.
    await using var scope = app.Services.CreateAsyncScope();
    await DevelopmentDataSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<BondDbContext>());
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SuretyBondTracker.Data;

var builder = FunctionsApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("BondDb")
    ?? throw new InvalidOperationException("Connection string 'BondDb' is not configured.");
// Azure SQL pauses when idle, and the first connection fails while it wakes up. Retry instead of failing.
builder.Services.AddDbContext<BondDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));
builder.Services.AddScoped<BondStatusUpdater>();

builder.Build().Run();

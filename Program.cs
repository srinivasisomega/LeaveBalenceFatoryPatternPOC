
using LeaveBalenceFatoryPatternPOC.Data;
using LeaveBalenceFatoryPatternPOC.Factory;
using LeaveBalenceFatoryPatternPOC.Interfaces;
using LeaveBalenceFatoryPatternPOC.Repositories;
using LeaveBalenceFatoryPatternPOC.Services;
using LeaveBalenceFatoryPatternPOC.Strategies;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

// Required for HTTP + middleware
builder.ConfigureFunctionsWebApplication();

// ------------------------------------
// Observability
// ------------------------------------
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

// ------------------------------------
// Database (Leave DB)
// ------------------------------------
builder.Services.AddDbContext<LeaveDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("LeaveDb")));

// ------------------------------------
// Repositories (Repository Pattern)
// ------------------------------------
builder.Services.AddScoped<ILeaveRuleRepository, LeaveRuleRepository>();
builder.Services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();

// ------------------------------------
// Strategy + Factory
// ------------------------------------
builder.Services.AddScoped<InternLeaveStrategy>();
builder.Services.AddScoped<EngineerLeaveStrategy>();
builder.Services.AddScoped<ManagerLeaveStrategy>();
builder.Services.AddScoped<LeaveStrategyFactory>();

// ------------------------------------
// Domain Services
// ------------------------------------
builder.Services.AddScoped<LeaveAccrualService>();

// ------------------------------------
// HTTP Client – Employee API
// ------------------------------------
builder.Services.AddHttpClient<IEmployeeApiClient, EmployeeApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["EmployeeApi:BaseUrl"]!);
});

// ------------------------------------
// Build & Run
// ------------------------------------
builder.Build().Run();

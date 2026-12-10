using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Stripe.Payments.Platform.U20201B772.Merchants.Application.Internal.QueryServices;
using Stripe.Payments.Platform.U20201B772.Merchants.Application.QueryServices;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Repositories;
using Stripe.Payments.Platform.U20201B772.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Stripe.Payments.Platform.U20201B772.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Seeding;
using Stripe.Payments.Platform.U20201B772.Shared.Domain.Repositories;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Pipeline.Middleware.Components;

var builder = WebApplication.CreateBuilder(args);

// Controllers with lowercase, kebab-case routes
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));

// Exception handling with Problem Details
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Localization (i18n)
builder.Services.AddLocalization();

// OpenAPI
builder.Services.AddOpenApi();

// Database (MySQL) with domain events interceptor and data seeding
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                           ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    options.UseMySQL(connectionString)
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .UseSeeding((context, _) => MerchantsDataSeeder.Seed(context))
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
            await MerchantsDataSeeder.SeedAsync(context, cancellationToken));

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging().EnableDetailedErrors();
});

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Merchants Bounded Context
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountQueryService, AccountQueryService>();

// Cortex Mediator for event handling
builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

// Create the database and run the seeding (UseAsyncSeeding)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();

// Supported cultures: English (default) and Spanish
var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
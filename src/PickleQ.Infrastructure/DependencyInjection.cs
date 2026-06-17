using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.ReClub;
using PickleQ.Infrastructure.Persistence;
using PickleQ.Infrastructure.ReClub;

namespace PickleQ.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var provider = config["Database:Provider"] ?? "InMemory";

        services.AddDbContext<AppDbContext>(options =>
        {
            if (provider.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
            {
                options.UseNpgsql(config.GetConnectionString("Postgres")
                    ?? "Host=localhost;Database=pickleq;Username=postgres;Password=postgres");
            }
            else
            {
                // Zero-setup default so you can F5 immediately. Transactions are a no-op here.
                options.UseInMemoryDatabase("pickleq")
                       .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            }
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<IClock, SystemClock>();
        services.AddReClub(config);

        return services;
    }

    // Used by the mobile (MAUI) app: an on-device SQLite database.
    public static IServiceCollection AddInfrastructureSqlite(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IReClubGateway, StubReClubGateway>();
        return services;
    }

    private static void AddReClub(this IServiceCollection services, IConfiguration config)
    {
        //var mode = config["ReClub:Mode"] ?? "Stub";
        //if (mode.Equals("Http", StringComparison.OrdinalIgnoreCase))
        //    services.AddHttpClient<IReClubGateway, HttpReClubGateway>();
        //else
        //    services.AddSingleton<IReClubGateway, StubReClubGateway>();
    }
}

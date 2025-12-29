using Application.Core;
using Application.Core.Percistance.ReadServices;
using Application.Core.Percistance.Repositories;
using Infrastructure.Percistance;
using Infrastructure.Percistance.ReadServices;
using Infrastructure.Percistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    private const string CONNECTION_STRING_NAME = "LocalDbConnString";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DefaultDbContext>(options =>
        {
            string? connectionString = configuration.GetConnectionString(CONNECTION_STRING_NAME);

            if (connectionString != null)
                options.UseSqlite(connectionString);
            else
                throw new Exception("Отсутствует строка подключения");
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ITaskModelReadService, TaskModelReadService>();

        services.AddScoped<ITaskModelRepository, TaskModelRepository>();

        return services;
    }
}

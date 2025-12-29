using Application;
using Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WpfThickClient;

namespace Launcher;

internal class Program
{
    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                ConfigureServices(services, context);
            })
            .Build();

        await host.StartAsync();

        using var scope = host.Services.CreateScope();

        // ... TODO: Дописать код для открытия UI ...
    }

    static void ConfigureServices(IServiceCollection services, HostBuilderContext context)
    {
        services
            .AddApplication()
            .AddInfrastructure(context.Configuration)
            .AddWpfThickClient();
    }
}

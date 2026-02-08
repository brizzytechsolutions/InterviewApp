using System;
using System.Threading.Tasks;
using InterviewApp.Models;
using InterviewApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            using IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    services
                        .AddOptions<GreetingOptions>()
                        .Bind(context.Configuration.GetSection("Greeting"))
                        .Validate(o => !string.IsNullOrWhiteSpace(o.Message), "Greeting:Message must not be empty.")
                        .Validate(o => !string.IsNullOrWhiteSpace(o.Language), "Greeting:Language must not be empty.")
                        .ValidateOnStart();

                    services.AddSingleton(TimeProvider.System);
                    services.AddTransient<ITimeGreetingService, TimeGreetingService>();
                    services.AddTransient<IGreetingService, GreetingService>();

                })
                .Build();

            host.Services.GetRequiredService<IGreetingService>().Run();
            await host.StopAsync();
        }
        catch (OptionsValidationException ex)
        {
            Console.Error.WriteLine("Configuration validation failed:");
            foreach (var failure in ex.Failures)
                Console.Error.WriteLine($"- {failure}");

            Environment.ExitCode = 1;
        }
    }
}

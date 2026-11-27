using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.Driver;
using System.Linq;
using System.Text.Json.Serialization;

namespace CarRentalIntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private MongoDbRunner? _runner;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            _runner = MongoDbRunner.Start();

            var clientDescriptor = services.SingleOrDefault(s => s.ServiceType == typeof(IMongoClient));
            if (clientDescriptor != null)
                services.Remove(clientDescriptor);

            var dbDescriptor = services.SingleOrDefault(s => s.ServiceType == typeof(IMongoDatabase));
            if (dbDescriptor != null)
                services.Remove(dbDescriptor);

            services.AddSingleton<IMongoClient>(_ => new MongoClient(_runner.ConnectionString));
            services.AddScoped<IMongoDatabase>(sp =>
            {
                var client = sp.GetRequiredService<IMongoClient>();
                return client.GetDatabase("IntegrationTestCarRentalDb");
            });

            services.AddScoped<DatabaseSeeder>();
        });

        builder.ConfigureTestServices(services =>
        {
            // Налаштовуємо серіалізацію JSON для тестового контролера
            services.AddControllers()
                .AddJsonOptions(options =>
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "TestScheme";
                options.DefaultChallengeScheme = "TestScheme";
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestScheme", options => { });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _runner?.Dispose();
    }
}
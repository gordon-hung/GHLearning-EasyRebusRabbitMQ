using GHLearning.RebusRabbitMQSample.WebApi.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Rebus.ServiceProvider;

namespace GHLearning.RebusRabbitMQSample.WebApiTests;

/// <summary>
/// Hosts the real startup pipeline in memory. Addresses point at unresolvable hosts and everything that would leave
/// the process is replaced or removed.
/// </summary>
public sealed class IsolatedAppFactory(IBusRegistry busRegistry) : WebApplicationFactory<NotificationController>
{
	// The in-memory database lives as long as this connection stays open.
	private readonly SqliteConnection _database = new($"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared");

	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment("Development")
			.UseSetting("ConnectionStrings:Sqlite", _database.ConnectionString)
			.UseSetting("ConnectionStrings:RabbitMQ", "amqp://rabbitmq.invalid:5672")
			.ConfigureTestServices(services =>
			{
				// Background services that would open connections: the Rebus buses.
				foreach (var descriptor in services
					.Where(x => x.ServiceType == typeof(IHostedService) && (x.ImplementationType ?? x.ImplementationFactory?.Method.DeclaringType)?.Assembly.GetName().Name is { } name && (name.StartsWith("Rebus", StringComparison.Ordinal)))
					.ToArray())
				{
					services.Remove(descriptor);
				}

				services.AddSingleton(busRegistry);
			});

	protected override IHost CreateHost(IHostBuilder builder)
	{
		_database.Open();
		return base.CreateHost(builder);
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			_database.Dispose();
		}
	}
}

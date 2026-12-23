using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using GHLearning.RebusRabbitMQSample.Domain.Events;
using NSubstitute;
using Rebus.Bus;
using Rebus.ServiceProvider;

namespace GHLearning.RebusRabbitMQSample.WebApiTests;

/// <summary>
/// Calls the API over HTTP with an in-memory SQLite database and substitute Rebus buses.
/// </summary>
public sealed class NotificationApiTests : IDisposable
{
	private readonly IBusRegistry _busRegistry = Substitute.For<IBusRegistry>();
	private readonly IBus _notificationBus = Substitute.For<IBus>();
	private readonly IBus _urgentBus = Substitute.For<IBus>();
	private readonly IBus _serviceBus = Substitute.For<IBus>();
	private readonly IsolatedAppFactory _factory;
	private readonly HttpClient _client;

	public NotificationApiTests()
	{
		_busRegistry.GetBus("notification_bus").Returns(_notificationBus);
		_busRegistry.GetBus("urgent_notification_bus").Returns(_urgentBus);
		_busRegistry.GetBus("notification_service_bus").Returns(_serviceBus);
		_factory = new IsolatedAppFactory(_busRegistry);
		_client = _factory.CreateClient();
	}

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	private async Task<Guid> SendAsync(string path)
	{
		using var response = await _client.PostAsJsonAsync($"/api/notification/{path}", new { Title = "title", Message = "message" }).ConfigureAwait(true);
		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		return (await response.Content.ReadFromJsonAsync<JsonObject>().ConfigureAwait(true))!["notificationId"]!.GetValue<Guid>();
	}

	[Fact]
	public async Task Notification_IsStoredSentAndPublished()
	{
		var id = await SendAsync("notification");

		var stored = await _client.GetFromJsonAsync<JsonObject>($"/api/notification/{id}");
		Assert.Equal(id, stored!["id"]!.GetValue<Guid>());
		Assert.Equal("title", stored["title"]!.GetValue<string>());
		Assert.Equal("message", stored["message"]!.GetValue<string>());
		await _notificationBus.Advanced.Routing.Received(1).Send(
			"notification_queue",
			Arg.Is<object>(x => ((NotificationSentEvent)x).NotificationId == id),
			Arg.Any<IDictionary<string, string>>());
		await _serviceBus.Received(1).Publish(
			Arg.Is<object>(x => ((NotificationSentEvent)x).NotificationId == id),
			Arg.Any<IDictionary<string, string>>());
	}

	[Fact]
	public async Task UrgentNotification_IsSentToTheUrgentQueue()
	{
		var id = await SendAsync("urgent-notification");

		await _urgentBus.Advanced.Routing.Received(1).Send(
			"urgent_notification_queue",
			Arg.Is<object>(x => ((UrgentNotificationEvent)x).NotificationId == id),
			Arg.Any<IDictionary<string, string>>());
	}

	[Fact]
	public async Task UnknownNotification_IsNotFound()
	{
		using var response = await _client.GetAsync($"/api/notification/{Guid.NewGuid()}");

		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
	}

	[Fact]
	public async Task OpenApi_DescribesTheEndpoints()
		=> Assert.Contains("/api/Notification/urgent-notification", await _client.GetStringAsync("/openapi/v1.json"));
}

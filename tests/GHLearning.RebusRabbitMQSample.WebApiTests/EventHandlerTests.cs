using GHLearning.RebusRabbitMQSample.Domain.Events;
using GHLearning.RebusRabbitMQSample.Infrastructure.EventHandlers;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Rebus.Handlers;

namespace GHLearning.RebusRabbitMQSample.WebApiTests;

public class EventHandlerTests
{
	private static async Task AssertLogsTheIdAsync<TLogger, TEvent>(Func<ILogger<TLogger>, IHandleMessages<TEvent>> create, TEvent message, Guid id)
	{
		var logger = Substitute.For<ILogger<TLogger>>();

		await create(logger).Handle(message).ConfigureAwait(true);

		var call = Assert.Single(logger.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(ILogger.Log));
		Assert.Contains(id.ToString(), call.GetArguments()[2]!.ToString());
	}

	[Fact]
	public async Task Handlers_LogTheNotification()
	{
		var id = Guid.NewGuid();

		await AssertLogsTheIdAsync<NotificationSentHandler, NotificationSentEvent>(x => new NotificationSentEventHandler(x), new NotificationSentEvent(id, "title", "message"), id);
		await AssertLogsTheIdAsync<NotificationSentHandler, NotificationSentEvent>(x => new NotificationSentHandler(x), new NotificationSentEvent(id, "title", "message"), id);
		await AssertLogsTheIdAsync<UrgentNotificationEventHandler, UrgentNotificationEvent>(x => new UrgentNotificationEventHandler(x), new UrgentNotificationEvent(id, "title", "message"), id);
	}
}

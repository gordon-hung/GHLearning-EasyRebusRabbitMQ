using GHLearning.RebusRabbitMQSample.Application.Dtos;
using GHLearning.RebusRabbitMQSample.Domain.Entities;

namespace GHLearning.RebusRabbitMQSample.Application.Abstractions.Services;

public interface INotificationService
{
    Task<Guid> SendNotificationAsync(NotificationDto dto);
	Task<Guid> SendUrgentNotificationAsync(UrgentNotificationDto dto);
	Task<Notification?> GetNotificationAsync(Guid id);
}

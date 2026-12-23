using GHLearning.RebusRabbitMQSample.Domain.Entities;

namespace GHLearning.RebusRabbitMQSample.Domain.Repositories;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
    Task<Notification?> GetByIdAsync(Guid id);
}
using GHLearning.EasyRebusRabbitMQ.Domain.Entities;

namespace GHLearning.EasyRebusRabbitMQ.Domain.Repositories;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
    Task<Notification?> GetByIdAsync(Guid id);
}
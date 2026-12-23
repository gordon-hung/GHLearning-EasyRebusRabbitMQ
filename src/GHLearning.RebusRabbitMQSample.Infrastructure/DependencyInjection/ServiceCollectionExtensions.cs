using GHLearning.RebusRabbitMQSample.Domain.Repositories;
using GHLearning.RebusRabbitMQSample.Infrastructure.EventHandlers;
using GHLearning.RebusRabbitMQSample.Infrastructure.Persistence;
using GHLearning.RebusRabbitMQSample.Infrastructure.Repositories;
using GHLearning.RebusRabbitMQSample.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rebus.Config;

namespace GHLearning.RebusRabbitMQSample.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        Action<IServiceProvider, DbContextOptionsBuilder> dbContextOptions)
    {
        services.AddDbContext<NotificationDbContext>(dbContextOptions);
        services.AddScoped<IGuidGenerator, SequentialGuidGenerator>();
        services.AddScoped<ISqlUnitOfWork, SqlUnitOfWork>();
        services.AddScoped<IEventBus, RebusEventBus>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

		services.AutoRegisterHandlersFromAssemblyOf<NotificationSentEventHandler>();
		services.AutoRegisterHandlersFromAssemblyOf<UrgentNotificationEventHandler>();

		return services;
    }
}

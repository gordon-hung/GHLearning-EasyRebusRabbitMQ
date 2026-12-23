using GHLearning.RebusRabbitMQSample.Application.Abstractions.Services;
using GHLearning.RebusRabbitMQSample.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.RebusRabbitMQSample.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}

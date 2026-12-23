using GHLearning.RebusRabbitMQSample.SharedKernel;

namespace GHLearning.RebusRabbitMQSample.Infrastructure.Persistence;

internal sealed class SequentialGuidGenerator : IGuidGenerator
{
    public Guid NextGuid() => Guid.CreateVersion7(DateTimeOffset.UtcNow);
}

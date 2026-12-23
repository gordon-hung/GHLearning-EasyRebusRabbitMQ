namespace GHLearning.RebusRabbitMQSample.SharedKernel;

public interface ISqlUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

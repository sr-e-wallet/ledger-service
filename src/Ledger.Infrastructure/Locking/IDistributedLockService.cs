namespace Ledger.Infrastructure.Locking;

public interface IDistributedLockService
{
    Task<IDisposable?> AcquireLockAsync(string resource, TimeSpan expiryTime, CancellationToken cancellationToken = default);
}

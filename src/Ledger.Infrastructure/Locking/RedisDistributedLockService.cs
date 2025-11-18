using StackExchange.Redis;
using Microsoft.Extensions.Logging;

namespace Ledger.Infrastructure.Locking;

public class RedisDistributedLockService : IDistributedLockService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisDistributedLockService> _logger;

    public RedisDistributedLockService(
        IConnectionMultiplexer redis,
        ILogger<RedisDistributedLockService> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    public async Task<IDisposable?> AcquireLockAsync(string resource, TimeSpan expiryTime, CancellationToken cancellationToken = default)
    {
        var database = _redis.GetDatabase();
        var lockKey = $"lock:{resource}";
        var lockValue = Guid.NewGuid().ToString();

        var acquired = await database.StringSetAsync(
            lockKey,
            lockValue,
            expiryTime,
            When.NotExists
        );

        if (!acquired)
        {
            _logger.LogWarning("Failed to acquire lock for resource {Resource}", resource);
            return null;
        }

        _logger.LogInformation("Acquired lock for resource {Resource}", resource);

        return new RedisLock(database, lockKey, lockValue, _logger);
    }

    private class RedisLock : IDisposable
    {
        private readonly IDatabase _database;
        private readonly string _key;
        private readonly string _value;
        private readonly ILogger _logger;
        private bool _disposed;

        public RedisLock(IDatabase database, string key, string value, ILogger logger)
        {
            _database = database;
            _key = key;
            _value = value;
            _logger = logger;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            try
            {
                var script = @"
                    if redis.call('get', KEYS[1]) == ARGV[1] then
                        return redis.call('del', KEYS[1])
                    else
                        return 0
                    end";

                _database.ScriptEvaluate(script, new RedisKey[] { _key }, new RedisValue[] { _value });
                _logger.LogInformation("Released lock for key {Key}", _key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to release lock for key {Key}", _key);
            }
            finally
            {
                _disposed = true;
            }
        }
    }
}

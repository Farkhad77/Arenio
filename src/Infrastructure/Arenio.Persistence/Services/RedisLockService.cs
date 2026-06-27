using Arenio.Application.Abstracts.Services;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.Services
{
    public class RedisLockService : IRedisLockService
    {
        private readonly IDatabase _redis;

        public RedisLockService(IConnectionMultiplexer redis)
        {
            _redis = redis.GetDatabase();
        }

        public async Task<bool> AcquireLockAsync(string key, TimeSpan expiry)
        {
            return await _redis.StringSetAsync(key, "1", expiry, When.NotExists);
        }

        public async Task ReleaseLockAsync(string key)
        {
            await _redis.KeyDeleteAsync(key);
        }
    }
}

using System;

namespace RateLimiterTask.Core
{
    public interface IRateLimitRule
    {
        TimeSpan GetRequiredDelay();
                void RecordRequest();
    }
}
using System;

namespace RateLimiterTask.Core
{
    public interface IRateLimitRule
    {
        TimeSpan GetRequiredDelay(DateTime currentTime);
        void RecordRequest(DateTime currentTime);
    }
}
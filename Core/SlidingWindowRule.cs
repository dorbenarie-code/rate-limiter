using System;
using System.Collections.Generic;

namespace RateLimiterTask.Core
{
    public class SlidingWindowRule : IRateLimitRule
    {
        private readonly int _maxRequests;
        private readonly TimeSpan _timeWindow;
        private readonly Queue<DateTime> _requestTimestamps;

        public SlidingWindowRule(int maxRequests, TimeSpan timeWindow)
        {
            _maxRequests = maxRequests;
            _timeWindow = timeWindow;
            _requestTimestamps = new Queue<DateTime>();
        }

        public TimeSpan GetRequiredDelay()
        {
            var now = DateTime.UtcNow;

            while (_requestTimestamps.Count > 0 && now - _requestTimestamps.Peek() > _timeWindow)
            {
                _requestTimestamps.Dequeue();
            }

            if (_requestTimestamps.Count >= _maxRequests)
            {
                var oldestRequest = _requestTimestamps.Peek();
                var timeToWait = (oldestRequest + _timeWindow) - now;
                
                return timeToWait > TimeSpan.Zero ? timeToWait : TimeSpan.Zero;
            }

            return TimeSpan.Zero;
        }

        public void RecordRequest()
        {
            _requestTimestamps.Enqueue(DateTime.UtcNow);
        }
    }
}
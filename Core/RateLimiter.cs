using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace RateLimiterTask.Core
{
    public class RateLimiter<TArg>
    {
        private readonly Func<TArg, Task> _actionToPerform;
        private readonly IEnumerable<IRateLimitRule> _rules;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public RateLimiter(Func<TArg, Task> actionToPerform, IEnumerable<IRateLimitRule> rules)
        {
            _actionToPerform = actionToPerform;
            _rules = rules;
        }

        public async Task Perform(TArg argument)
{
    while (true) 
    {
        TimeSpan maxDelay = TimeSpan.Zero;

      
        await _semaphore.WaitAsync();
        try
        {
            foreach (var rule in _rules)
            {
                TimeSpan delay = rule.GetRequiredDelay();
                if (delay > maxDelay)
                {
                    maxDelay = delay;
                }
            }

            if (maxDelay == TimeSpan.Zero)
            {
                foreach (var rule in _rules)
                {
                    rule.RecordRequest();
                }
                break; 
            }
        }
        finally
        {
            _semaphore.Release(); 
        }

        if (maxDelay > TimeSpan.Zero)
        {
            await Task.Delay(maxDelay);
        }
    }

    
    await _actionToPerform(argument);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RateLimiterTask.Core;

namespace RateLimiterTask
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var rules = new List<IRateLimitRule>
            {
                new SlidingWindowRule(2, TimeSpan.FromSeconds(1)),
                new SlidingWindowRule(5, TimeSpan.FromSeconds(5))
            };

            Func<int, Task> myAction = async (taskId) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] Task {taskId:D2} executed.");
                await Task.CompletedTask;
            };

            var rateLimiter = new RateLimiter<int>(myAction, rules);

            Console.WriteLine("Starting 15 tasks simultaneously...");

            var tasks = new List<Task>();
            
            for (int i = 1; i <= 15; i++)
            {
                int currentTaskId = i;
                tasks.Add(Task.Run(() => rateLimiter.Perform(currentTaskId)));
            }

            await Task.WhenAll(tasks);

            Console.WriteLine("All tasks completed.");
        }
    }
}
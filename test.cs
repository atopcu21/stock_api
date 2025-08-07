using System;
using System.Threading;
using System.Threading.Tasks;

public class Example
{
    public static void MySyncFunction(CancellationToken cancellationToken)
    {
        for (int i = 0; i < 100; i++)
        {
            Console.WriteLine($"Working on step {i}");
            Thread.Sleep(100); // Simulate some work

            if (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("Stopping gracefully...");
                return;
            }
        }
        Console.WriteLine("Finished all steps.");
    }

    public static async Task Main(string[] args)
    {
        // Create a CancellationTokenSource
        CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;

        // Start the synchronous function in a new thread or task
        Task workerTask = Task.Run(() => MySyncFunction(token));

        // Let it run for a bit
        await Task.Delay(3000);
        Console.WriteLine("Requesting stop...");

        // Request cancellation through the CancellationTokenSource
        cts.Cancel();

        // Wait for the worker task to complete (gracefully or due to cancellation)
        await workerTask;

        Console.WriteLine("Worker task finished.");
    }
}
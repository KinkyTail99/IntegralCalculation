using System;
using System.Diagnostics;
using System.Threading;

namespace IntegralCalculationLib
{
    public class IntegrationResultEventArgs : EventArgs
    {
        public double Result { get; }
        public long ElapsedTicks { get; }
        public int ThreadId { get; }

        public IntegrationResultEventArgs(double result, long elapsedTicks, int threadId)
        {
            Result = result;
            ElapsedTicks = elapsedTicks;
            ThreadId = threadId;
        }
    }

    public class ProgressEventArgs : EventArgs
    {
        public int ThreadId { get; }
        public double Progress { get; }

        public ProgressEventArgs(int threadId, double progress)
        {
            ThreadId = threadId;
            Progress = progress;
        }
    }

    public class Integrator
    {
        public event EventHandler<IntegrationResultEventArgs> Completed;
        public event EventHandler<ProgressEventArgs> ProgressChanged;

        private const double Step = 0.00000001;
        private const int DelayOps = 10000;

        // Семафор для ограничения числа одновременно работающих потоков
        private static SemaphoreSlim semaphore;

        // Метод для инициализации семафора (например, в Program)
        public static void InitializeSemaphore(int maxThreads)
        {
            semaphore = new SemaphoreSlim(maxThreads, maxThreads);
        }

        public void Calculate()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;

            // Ждём разрешения от семафора
            semaphore.Wait();

            try
            {
                Stopwatch stopw = Stopwatch.StartNew();
                double sum = 0.0;
                long totalSteps = (long)(1.0 / Step);

                for (long i = 0; i < totalSteps; i++)
                {
                    double x = i * Step;
                    sum += Math.Sin(x) * Step;

                    // задержка
                    for (int j = 0; j < DelayOps; j++)
                    {
                        double tmp = 0.5 * 2;
                    }

                    if (i % (totalSteps / 100) == 0)
                    {
                        double progress = (double)i / totalSteps * 100.0;
                        ProgressChanged?.Invoke(this, new ProgressEventArgs(threadId, progress));
                    }
                }

                stopw.Stop();
                Completed?.Invoke(this, new IntegrationResultEventArgs(sum, stopw.ElapsedTicks, threadId));
            }
            finally
            {
                // Освобождаем слот семафора
                semaphore.Release();
            }
        }
    }
}

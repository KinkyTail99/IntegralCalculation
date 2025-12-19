using IntegralCalculationLib;
using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество одновременно работающих потоков (1–5): ");
        if (!int.TryParse(Console.ReadLine(), out int nThreads) || nThreads < 1 || nThreads > 5)
        {
            Console.WriteLine("Ошибка: введите число от 1 до 5.");
            return;
        }

        // Инициализация семафора с введённым количеством потоков
        Integrator.InitializeSemaphore(nThreads);

        Integrator integrator = new Integrator();
        integrator.ProgressChanged += ShowProgress;
        integrator.Completed += ShowResult;

        // Запускаем 5 потоков
        Thread[] threads = new Thread[5];
        for (int i = 0; i < 5; i++)
        {
            threads[i] = new Thread(integrator.Calculate);
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();

        Console.WriteLine("Все вычисления завершены.");
    }

    private static void ShowProgress(object sender, ProgressEventArgs e)
    {
        string bar = new string('=', (int)(e.Progress / 2)) + ">";
        Console.WriteLine($"Поток {e.ThreadId}: [{bar,-50}] {e.Progress:F2}%");
    }

    private static void ShowResult(object sender, IntegrationResultEventArgs e)
    {
        Console.WriteLine($"Поток {e.ThreadId}: Завершен с результатом {e.Result:F6}, время {e.ElapsedTicks} ticks");
    }
}


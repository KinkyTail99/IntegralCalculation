using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ShootingCompetitionLib; // Подключение библиотеки

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}: Начало работы.");

        // 1. Создаем 1000 стрелков
        var shooters = new List<Shooter>();
        var random = new Random();
        for (int i = 0; i < 1000; i++)
        {
            shooters.Add(new Shooter(i, $"Стрелок {i}", random.Next(50, 100)));
        }

        // 2. Инициализация сервиса и прогресса
        var streamService = new StreamService<Shooter>();
        var progress = new Progress<string>(msg => Console.WriteLine(msg));
        var stream = new MemoryStream();

        // 3. Запуск методов с задержкой
        var task1 = streamService.WriteToStreamAsync(stream, shooters, progress);
        Thread.Sleep(100);
        var task2 = streamService.CopyFromStreamAsync(stream, "shooters_data.json", progress);

        Console.WriteLine($"Поток {Thread.CurrentThread.ManagedThreadId}: Методы 1 и 2 запущены.");

        // 4. Ожидание завершения
        await Task.WhenAll(task1, task2);

        // 5. Получение статистики
        var count = await streamService.GetStatisticsAsync(
            "shooters_data.json",
            s => s.TotalScore > 80
        );
        Console.WriteLine($"Количество спортсменов с суммой баллов > 80: {count}");
    }
}
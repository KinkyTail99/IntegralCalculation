using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

public class StreamService<T>
{
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public async Task WriteToStreamAsync(Stream stream, IEnumerable<T> data, IProgress<string> progress)
    {
        await _semaphore.WaitAsync();
        try
        {
            progress?.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: Начало записи в поток.");

            var writer = new StreamWriter(stream);
            int count = 0;
            int total = 1000; // Всего объектов
            foreach (var item in data)
            {
                await writer.WriteLineAsync(System.Text.Json.JsonSerializer.Serialize(item));
                count++;
                await Task.Delay(3); // Задержка для имитации долгой записи
                progress?.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: {count * 100 / total}% записано.");
            }
            await writer.FlushAsync();
            progress?.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: Запись завершена.");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CopyFromStreamAsync(Stream stream, string fileName, IProgress<string> progress)
    {
        await _semaphore.WaitAsync();
        try
        {
            progress?.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: Начало копирования в файл {fileName}.");

            stream.Position = 0; // Сброс позиции потока для чтения
            using (var fileStream = File.Create(fileName))
            {
                await stream.CopyToAsync(fileStream);
            }
            progress?.Report($"Поток {Thread.CurrentThread.ManagedThreadId}: Копирование завершено.");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<int> GetStatisticsAsync(string fileName, Func<T, bool> filter)
    {
        var count = 0;
        using (var reader = new StreamReader(fileName))
        {
            string line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                var item = System.Text.Json.JsonSerializer.Deserialize<T>(line);
                if (filter(item)) count++;
            }
        }
        return count;
    }
}
using System;
using System.Collections.Generic;
using System.Security;
using System.Threading;

namespace VideoHosting;

// 1. Спільний інтерфейс
public interface IVideoService
{
    string GetVideo(int videoId);
}

// 2. Реальний сервіс (важкий ресурс)
public class RealVideoService : IVideoService
{
    public string GetVideo(int videoId)
    {
        Console.WriteLine($"[RealService] Завантаження відео {videoId} з сервера...");
        Thread.Sleep(2000); // Імітація затримки
        return $"Video Content #{videoId}";
    }
}

// 3. Проксі (Кешування)
public class CachedVideoService : IVideoService
{
    private RealVideoService _realService;
    private Dictionary<int, string> _cache = new();

    public CachedVideoService(RealVideoService realService)
    {
        _realService = realService;
    }

    public string GetVideo(int videoId)
    {
        if (_cache.ContainsKey(videoId))
            return _cache[videoId];
        else
        {
            string videoContent = _realService.GetVideo(videoId);
            _cache.Add(videoId, videoContent);
            return videoContent;
        }
    }
}

public class SecureVideoSerice : IVideoService
{
    private RealVideoService _realService;
    public string Password { get; set; }

    public SecureVideoSerice(RealVideoService realService)
    {
        _realService = realService;
    }

    private string GetInputPassword()
    {
        Console.WriteLine("Enter your password: ");
        return Console.ReadLine();
    }
    
    public string GetVideo(int videoId)
    {
        if (Password != GetInputPassword())
            throw new InvalidDataException("Invalid password");

        return _realService.GetVideo(videoId);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Клієнт працює через проксі
        IVideoService manager = new CachedVideoService(new RealVideoService());

        Console.WriteLine("Запит відео #10:");
        Console.WriteLine(manager.GetVideo(10));

        Console.WriteLine("\nЗапит відео #10 (повторно):");
        Console.WriteLine(manager.GetVideo(10)); // Має бути миттєво

        SecureVideoSerice protector = new SecureVideoSerice(new RealVideoService());
        protector.Password = "123";

        Console.WriteLine("--- Protected video request ---");
        protector.GetVideo(11);
    }
}
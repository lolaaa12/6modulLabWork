using System;
using System.Collections.Generic;



// 1️⃣ Интерфейс наблюдателя
public interface IObserver
{
    void Update(float temperature);
}

// 2️⃣ Интерфейс субъекта
public interface ISubject
{
    void RegisterObserver(IObserver observer);
    void RemoveObserver(IObserver observer);
    void NotifyObservers();
}

// 3️⃣ Класс субъекта (погодная станция)
public class WeatherStation : ISubject
{
    private List<IObserver> observers = new();
    private float temperature;

    public void RegisterObserver(IObserver observer)
    {
        if (!observers.Contains(observer))
            observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in observers)
        {
            observer.Update(temperature);
        }
    }

    public void SetTemperature(float newTemperature)
    {
        Console.WriteLine($"\n Температура изменилась: {newTemperature}°C");
        temperature = newTemperature;
        NotifyObservers();
    }
}

// 4️⃣ Класс наблюдателя
public class WeatherDisplay : IObserver
{
    private string _name;

    public WeatherDisplay(string name)
    {
        _name = name;
    }

    public void Update(float temperature)
    {
        Console.WriteLine($"{_name} показывает новую температуру: {temperature}°C");
    }
}

// 5️⃣ Клиентский код
public static class WeatherObserverDemo
{
    public static void Run()
    {
        var weatherStation = new WeatherStation();

        var mobileApp = new WeatherDisplay(" Мобильное приложение");
        var digitalBoard = new WeatherDisplay(" Электронное табло");
        var smartwatch = new WeatherDisplay(" Смарт-часы");

        weatherStation.RegisterObserver(mobileApp);
        weatherStation.RegisterObserver(digitalBoard);
        weatherStation.RegisterObserver(smartwatch);

        Console.WriteLine("= СИСТЕМА МОНИТОРИНГА ПОГОДЫ (Паттерн 'Наблюдатель') =");
        Console.WriteLine("Введите температуру (или 'exit' для выхода):");

        while (true)
        {
            Console.Write("\nВведите новое значение температуры: ");
            string input = Console.ReadLine();

            if (input?.ToLower() == "exit")
                break;

            if (float.TryParse(input, out float temp))
            {
                weatherStation.SetTemperature(temp);
            }
            else
            {
                Console.WriteLine("Некорректный ввод! Введите число или 'exit'.");
            }
        }

        Console.WriteLine("\n Завершено. Спасибо за использование системы!");
    }
}

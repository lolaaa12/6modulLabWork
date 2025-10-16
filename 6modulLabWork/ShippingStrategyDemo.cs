using System;


// 1️Интерфейс стратегии
public interface IShippingStrategy
{
    decimal CalculateShippingCost(decimal weight, decimal distance);
}

// 2️ Реализации стратегий

public class StandardShippingStrategy : IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return weight * 0.5m + distance * 0.1m;
    }
}

public class ExpressShippingStrategy : IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return (weight * 0.75m + distance * 0.2m) + 10; // надбавка за скорость
    }
}

public class InternationalShippingStrategy : IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return weight * 1.0m + distance * 0.5m + 15; // таможенные сборы
    }
}

// 3️Контекст
public class DeliveryContext
{
    private IShippingStrategy _shippingStrategy;

    public void SetShippingStrategy(IShippingStrategy strategy)
    {
        _shippingStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public decimal CalculateCost(decimal weight, decimal distance)
    {
        if (_shippingStrategy == null)
            throw new InvalidOperationException("Стратегия доставки не установлена.");

        return _shippingStrategy.CalculateShippingCost(weight, distance);
    }
}

// 4️ Клиентский код
public static class ShippingStrategyDemo
{
    public static void Run()
    {
        var deliveryContext = new DeliveryContext();

        Console.WriteLine("= СИСТЕМА РАСЧЁТА ДОСТАВКИ (Паттерн 'Стратегия') =");
        Console.WriteLine("Выберите тип доставки: 1 - Стандартная, 2 - Экспресс, 3 - Международная");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                deliveryContext.SetShippingStrategy(new StandardShippingStrategy());
                break;
            case "2":
                deliveryContext.SetShippingStrategy(new ExpressShippingStrategy());
                break;
            case "3":
                deliveryContext.SetShippingStrategy(new InternationalShippingStrategy());
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                return;
        }

        Console.Write("Введите вес посылки (кг): ");
        decimal weight = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Введите расстояние доставки (км): ");
        decimal distance = Convert.ToDecimal(Console.ReadLine());

        decimal cost = deliveryContext.CalculateCost(weight, distance);
        Console.WriteLine($"\nСтоимость доставки: {cost:C}");
    }
}

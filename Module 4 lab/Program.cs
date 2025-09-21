using System;

// База интерфейса
public interface ITransport
{
    void Move();
    void FuelUp();
}

// Классы
public class Car : ITransport
{
    public void Move() => Console.WriteLine("🚗 Машина едет по дороге.");
    public void FuelUp() => Console.WriteLine("⛽ Машина заправлена бензином.");
}

public class Motorcycle : ITransport
{
    public void Move() => Console.WriteLine("🏍️ Мотоцикл мчится по трассе.");
    public void FuelUp() => Console.WriteLine("⛽ Мотоцикл заправлен бензином.");
}

public class Plane : ITransport
{
    public void Move() => Console.WriteLine("✈️ Самолет летит в небе.");
    public void FuelUp() => Console.WriteLine("⛽ Самолет заправлен керосином.");
}

// Абстракт фабрика
public abstract class TransportFactory
{
    public abstract ITransport CreateTransport();
}

// Конкретные фабрики
public class CarFactory : TransportFactory
{
    public override ITransport CreateTransport() => new Car();
}

public class MotorcycleFactory : TransportFactory
{
    public override ITransport CreateTransport() => new Motorcycle();
}

public class PlaneFactory : TransportFactory
{
    public override ITransport CreateTransport() => new Plane();
}

// Тестирую 
class Program
{
    static void Main()
    {
        TransportFactory factory;

        Console.WriteLine("Выберите транспорт: car / moto / plane");
        string choice = Console.ReadLine()?.ToLower();

        factory = choice switch
        {
            "car" => new CarFactory(),
            "moto" => new MotorcycleFactory(),
            "plane" => new PlaneFactory(),
            _ => null
        };

        if (factory == null) { Console.WriteLine("❌ Неизвестный тип транспорта"); return; }

        ITransport transport = factory.CreateTransport();
        transport.Move();
        transport.FuelUp();
    }
}



// Вывод

// Все виды транспорта реализуюся через ITransport.

// Каждая фабрика знает, какой транспорт создать (но основная работа через абстракцию).

// В Main мы просто выбираем фабрику, а остальное делается автоматически.

// Если появится новый транспорт то можно просто добавить новый класс и фабрику


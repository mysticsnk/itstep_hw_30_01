using System;

namespace CoffeeShop;

// 1. Абстрактний компонент
public abstract class Beverage
{
    public virtual string Description { get; protected set; } = "Unknown Beverage";
    public abstract double Cost();
}

// 2. Конкретні компоненти (Напої)
public class Espresso : Beverage
{
    public Espresso()
    {
        Description = "Еспресо";
    }

    public override double Cost() => 60;
}

public class Tea : Beverage
{
    public Tea()
    {
        Description = "Чай";
    }

    public override double Cost() => 40;
}

// 3. Базовий декоратор
public abstract class CondimentDecorator(Beverage beverage) : Beverage
{
    protected Beverage _beverage = beverage;

    // Ми змушуємо декоратори перевизначити опис, щоб додати назву добавки
    public abstract override string Description { get; }
}

// 4. Конкретні декоратори (Добавки)
public class Milk(Beverage beverage) : CondimentDecorator(beverage)
{
    public override string Description
    {
        get => _beverage.Description + " + milk";
        protected set;
    }

    public override double Cost() => _beverage.Cost() + 15;
}

public class Sugar(Beverage beverage) : CondimentDecorator(beverage)
{
    public override string Description
    {
        get => _beverage.Description + " + sugar";
        protected set;
    }

    public override double Cost() => _beverage.Cost() + 5;
}

public class Chocolate(Beverage beverage) : CondimentDecorator(beverage)
{
    public override string Description
    {
        get => _beverage.Description + " + chocolate";
        protected set;
    }

    public override double Cost() => _beverage.Cost() + 20;
}

public abstract class EventDecorator(Beverage beverage) : Beverage
{
    protected Beverage _beverage = beverage;

    public abstract override string Description { get; }
}

public class HappyHour(Beverage beverage) : EventDecorator(beverage)
{
    public override string Description
    {
        get => _beverage.Description + " + 10% Discount!";
        protected set;
    }

    public override double Cost() => _beverage.Cost() - beverage.Cost() * 0.1;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- Regular time drink ---");
        Beverage drink = new Sugar(new Milk(new Espresso()));
        Console.WriteLine(drink.Description);
        Console.WriteLine(drink.Cost());
        
        Console.WriteLine("--- Happy hour drink ---");
        Beverage happyHourDrink = new HappyHour(drink);
        Console.WriteLine(happyHourDrink.Description);
        Console.WriteLine(happyHourDrink.Cost());
        // Вивести на екран Опис та Загальну суму

    }
}
using System;

public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product()
    {
        Name = "Неизвестно";
        Price = 0;
    }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Товар: {Name}, Цена: {Price} руб.");
    }
}

public class Bicycle : Product
{
    public int GearCount { get; set; }

    public Bicycle(string name, decimal price, int gearCount)
        : base(name, price)
    {
        GearCount = gearCount;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Велосипед: {Name}, Цена: {Price} руб., Количество передач: {GearCount}");
    }
}

public class MountainBicycle : Bicycle
{
    public bool HasSuspension { get; set; }

    public MountainBicycle(string name, decimal price, int gearCount, bool hasSuspension)
        : base(name, price, gearCount)
    {
        HasSuspension = hasSuspension;
    }

    public override void DisplayInfo()
    {
        string suspension = HasSuspension ? "есть" : "нет";
        Console.WriteLine($"Горный велосипед: {Name}, Цена: {Price} руб., Передач: {GearCount}, Амортизация: {suspension}");
    }
}

public class Scooter : Product
{
    public bool IsFolding { get; set; }

    public Scooter(string name, decimal price, bool isFolding)
        : base(name, price)
    {
        IsFolding = isFolding;
    }

    public override void DisplayInfo()
    {
        string folding = IsFolding ? "складной" : "нескладной";
        Console.WriteLine($"Самокат: {Name}, Цена: {Price} руб., Тип: {folding}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Product product = new Product("Общий товар", 1000);
        product.DisplayInfo();

        Bicycle bicycle = new Bicycle("Stels", 15000, 6);
        bicycle.DisplayInfo();

        MountainBicycle mountainBike = new MountainBicycle("GT", 30000, 21, true);
        mountainBike.DisplayInfo();

        Scooter scooter = new Scooter("Xiaomi", 8000, true);
        scooter.DisplayInfo();

        Console.ReadLine();
    }
}
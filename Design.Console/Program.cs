using System;
using Design.Console.AbstractFactory;
using Design.Console.Builder;
using Design.Console.Creational.FactoryMethod;
using Design.Console.Singleton;

while (true)
{
    Console.WriteLine("Choose a design pattern to demonstrate:");
    Console.WriteLine("1. Factory");
    Console.WriteLine("2. Abstract Factory");
    Console.WriteLine("3. Builder");
    Console.WriteLine("4. Singleton");
    Console.WriteLine("5. Exit");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            DemonstrateFactory();
            break;
        case "2":
            DemonstrateAbstractFactory();
            break;
        case "3":
            DemonstrateBuilder();
            break;
        case "4":
            DemonstrateSingleton();
            break;
        case "5":
            return;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }

    Console.WriteLine();
}

void DemonstrateFactory()
{
    Console.WriteLine("Enter vehicle type (car, motorcycle, truck):");
    string? vehicleType = Console.ReadLine();

    if (vehicleType != null)
    {
        IVehicle? vehicle = VehicleFactory.CreateVehicle(vehicleType);

        if (vehicle != null)
        {
            vehicle.Drive();
        }
        else
        {
            Console.WriteLine("Invalid vehicle type.");
        }
    }
    else
    {
        Console.WriteLine("Invalid vehicle type.");
    }
}

void DemonstrateAbstractFactory()
{
    Console.WriteLine("Enter OS (windows, mac):");
    string? os = Console.ReadLine();

    IGuiFactory? factory = os?.ToLower() switch
    {
        "windows" => new WinFactory(),
        "mac" => new MacFactory(),
        _ => null
    };

    if (factory != null)
    {
        IButton button = factory.CreateButton();
        ICheckbox checkbox = factory.CreateCheckbox();

        button.Paint();
        checkbox.Paint();
    }
    else
    {
        Console.WriteLine("Invalid OS.");
    }
}

void DemonstrateBuilder()
{
    var director = new ComputerDirector();
    var builder = new DesktopComputerBuilder();
    director.Construct(builder);
    Computer computer = builder.GetComputer();
    Console.WriteLine(computer);
}

void DemonstrateSingleton()
{
    Logger logger1 = Logger.Instance;
    Logger logger2 = Logger.Instance;

    Console.WriteLine($"Are logger1 and logger2 the same instance? {ReferenceEquals(logger1, logger2)}");

    logger1.Log("This is a test message.");
}
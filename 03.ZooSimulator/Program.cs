using _03.ZooSimulator;
using _03.ZooSimulator.Infrastructure;
using _03.ZooSimulator.Models;

var randomProvider = new RandomProvider();

Console.WriteLine("Zoo Simulator - Animal Management");
Console.WriteLine();
Console.WriteLine("Select test mode:");
Console.WriteLine("1. Normal Simulation");
Console.WriteLine("2. Starvation Test");
Console.WriteLine("3. Elephant Death Rule Test");
Console.WriteLine("4. Run All Unit Tests");
Console.WriteLine();
Console.Write("Enter choice (1-4): ");

var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        RunNormalSimulation(randomProvider);
        break;
    case "2":
        StressTest.RunStarvationTest(randomProvider);
        break;
    case "3":
        StressTest.RunElephantTest();
        break;
    case "4":
        TestRunner.RunAllTests();
        break;
    default:
        Console.WriteLine("Invalid choice. Running all tests...");
        TestRunner.RunAllTests();
        break;
}

static void RunNormalSimulation(IRandomProvider randomProvider)
{
    Console.WriteLine();

    var zoo = new Zoo(randomProvider);

    Console.WriteLine($"Zoo initialized with {zoo.GetAliveCount()} animals");
    Console.WriteLine();

    DisplayZooState(zoo, "Initial State");

    Console.WriteLine("\nStarting simulation...\n");

    for (int day = 1; day <= 10; day++)
    {
        Console.WriteLine($"Day {day}");

        Console.WriteLine("  Simulating hunger...");
        zoo.SimulateHunger();
        Console.WriteLine($"  Alive: {zoo.GetAliveCount()}");

        Console.WriteLine("  Simulating feeding...");
        zoo.SimulateFeeding();
        Console.WriteLine($"  Alive: {zoo.GetAliveCount()}");

        Console.WriteLine();

        if (zoo.GetAliveCount() == 0)
        {
            Console.WriteLine("All animals have died!");
            break;
        }
    }

    DisplayZooState(zoo, "Final State");

    Console.WriteLine($"\nSimulation complete. {zoo.GetAliveCount()} animals survived.");
}

static void DisplayZooState(Zoo zoo, string title)
{
    Console.WriteLine($"{title}:");

    var animals = zoo.GetAnimals();
    var monkeys = animals.OfType<Monkey>().ToList();
    var lions = animals.OfType<Lion>().ToList();
    var elephants = animals.OfType<Elephant>().ToList();

    DisplaySpecies("Monkeys", monkeys);
    DisplaySpecies("Lions", lions);
    DisplaySpecies("Elephants", elephants);

    Console.WriteLine();
}

static void DisplaySpecies<T>(string title, List<T> animals) where T : Animal
{
    var alive = animals.Count(a => a.IsAlive);
    var avgHealth = animals.Where(a => a.IsAlive).Any()
        ? animals.Where(a => a.IsAlive).Average(a => a.Health)
        : 0;

    Console.WriteLine($"  {title}: {alive}/5 alive, Avg HP: {avgHealth:F1}");
}
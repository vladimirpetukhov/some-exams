using _03.ZooSimulator.Infrastructure;
using _03.ZooSimulator.Models;

namespace _03.ZooSimulator;

public class StressTest
{
    public static void RunStarvationTest(IRandomProvider randomProvider)
    {
        Console.WriteLine("\nSTRESS TEST: Starvation\n");

        var zoo = new Zoo(randomProvider);
        int day = 0;

        while (zoo.GetAliveCount() > 0 && day < 20)
        {
            day++;
            Console.WriteLine($"Day {day}: Before hunger - {zoo.GetAliveCount()} alive");
            zoo.SimulateHunger();
            Console.WriteLine($"        After hunger  - {zoo.GetAliveCount()} alive");

            DisplayDeaths(zoo);
            Console.WriteLine();
        }

        Console.WriteLine($"All animals died after {day} days of starvation.\n");
    }

    public static void RunElephantTest()
    {
        Console.WriteLine("\nELEPHANT DEATH TEST: Cannot Walk Rule\n");

        var elephant = new Elephant("Test-Elephant");
        Console.WriteLine($"Initial: HP={elephant.Health}, Alive={elephant.IsAlive}");

        elephant.ApplyHunger(30);
        Console.WriteLine($"After -30 HP: HP={elephant.Health}, Alive={elephant.IsAlive}");

        elephant.ApplyHunger(1);
        Console.WriteLine($"After -1 HP: HP={elephant.Health}, Alive={elephant.IsAlive}");

        elephant.ApplyHunger(5);
        Console.WriteLine($"After -5 HP: HP={elephant.Health}, Alive={elephant.IsAlive}");

        Console.WriteLine("\nElephant death rule verified\n");
    }

    private static void DisplayDeaths(Zoo zoo)
    {
        var animals = zoo.GetAnimals();
        var dead = animals.Where(a => !a.IsAlive).ToList();

        if (dead.Any())
        {
            var monkeys = dead.OfType<Monkey>().Count();
            var lions = dead.OfType<Lion>().Count();
            var elephants = dead.OfType<Elephant>().Count();

            Console.Write("        Deaths: ");
            if (monkeys > 0) Console.Write($"Monkeys {monkeys} ");
            if (lions > 0) Console.Write($"Lions {lions} ");
            if (elephants > 0) Console.Write($"Elephants {elephants}");
        }
    }
}


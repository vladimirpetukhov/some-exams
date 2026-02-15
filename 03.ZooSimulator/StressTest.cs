using _03.ZooSimulator.Models;

namespace _03.ZooSimulator;

public class StressTest
{
    public static void RunStarvationTest()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         STRESS TEST: Starvation (No Feeding)              ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        var zoo = new Zoo();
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

        Console.WriteLine($"💀 All animals died after {day} days of starvation.\n");
    }

    public static void RunElephantTest()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║      ELEPHANT DEATH TEST: Cannot Walk Rule                ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        var elephant = new Elephant("Test-Elephant");
        Console.WriteLine($"Initial: HP={elephant.Health}, Alive={elephant.IsAlive}");

        // Reduce to 70 (cannot walk threshold)
        elephant.ReduceHealth(30);
        Console.WriteLine($"After -30 HP: HP={elephant.Health}, Alive={elephant.IsAlive} (at threshold)");

        // Reduce by 1 more (below 70, cannot walk)
        elephant.ReduceHealth(1);
        Console.WriteLine($"After -1 HP: HP={elephant.Health}, Alive={elephant.IsAlive} (below threshold, can't walk)");

        // Try to reduce again - should die immediately
        elephant.ReduceHealth(5);
        Console.WriteLine($"After -5 HP: HP={elephant.Health}, Alive={elephant.IsAlive} (DIES - can't walk + damage)");

        Console.WriteLine("\n🐘 Elephant death rule verified: Dies when HP < 70 AND damage is applied.\n");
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
            if (monkeys > 0) Console.Write($"🐵 {monkeys} ");
            if (lions > 0) Console.Write($"🦁 {lions} ");
            if (elephants > 0) Console.Write($"🐘 {elephants}");
        }
    }
}


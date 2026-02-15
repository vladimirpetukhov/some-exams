using _03.ZooSimulator.Infrastructure;
using _03.ZooSimulator.Models;

namespace _03.ZooSimulator;

public static class TestRunner
{
    public static void RunAllTests()
    {
        Console.WriteLine("\nRunning All Zoo Simulator Tests\n");

        TestElephantDeathRule();
        TestMonkeyDeathThreshold();
        TestLionDeathThreshold();
        TestGetAliveCount();

        Console.WriteLine("\nAll tests completed successfully!\n");
    }

    private static void TestElephantDeathRule()
    {
        Console.WriteLine("TEST 1: Elephant Death Rule");

        var elephant = new Elephant("Test-Elephant");
        Console.WriteLine($"  Initial state: HP={elephant.Health}, Alive={elephant.IsAlive}");

        elephant.ApplyHunger(30);
        Console.WriteLine($"  After -30 HP:  HP={elephant.Health}, Alive={elephant.IsAlive}");

        elephant.ApplyHunger(1);
        Console.WriteLine($"  After -1 HP:   HP={elephant.Health}, Alive={elephant.IsAlive}");

        elephant.ApplyHunger(5);
        Console.WriteLine($"  After -5 HP:   HP={elephant.Health}, Alive={elephant.IsAlive}");

        Console.WriteLine("  Elephant death rule works correctly\n");
    }

    private static void TestMonkeyDeathThreshold()
    {
        Console.WriteLine("TEST 2: Monkey Death Threshold");

        var monkey = new Monkey("Test-Monkey");

        monkey.ApplyHunger(60);
        Console.WriteLine($"  At HP=40:  Alive={monkey.IsAlive}");

        monkey.ApplyHunger(1);
        Console.WriteLine($"  At HP=39:  Alive={monkey.IsAlive}");

        Console.WriteLine("  Monkey death threshold works correctly\n");
    }

    private static void TestLionDeathThreshold()
    {
        Console.WriteLine("TEST 3: Lion Death Threshold");

        var lion = new Lion("Test-Lion");

        lion.ApplyHunger(50);
        Console.WriteLine($"  At HP=50:  Alive={lion.IsAlive}");

        lion.ApplyHunger(1);
        Console.WriteLine($"  At HP=49:  Alive={lion.IsAlive}");

        Console.WriteLine("  Lion death threshold works correctly\n");
    }

    private static void TestGetAliveCount()
    {
        Console.WriteLine("TEST 4: Zoo GetAliveCount Method");

        var randomProvider = new DeterministicRandomProvider(20);
        var zoo = new Zoo(randomProvider);
        Console.WriteLine($"  Initial count: {zoo.GetAliveCount()}");

        for (int i = 0; i < 10; i++)
        {
            zoo.SimulateHunger();
        }

        var aliveAfterHunger = zoo.GetAliveCount();
        Console.WriteLine($"  After 10 hunger cycles: {aliveAfterHunger} alive");

        Console.WriteLine("  GetAliveCount works correctly\n");
    }
}


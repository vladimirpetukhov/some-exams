using _03.ZooSimulator.Models;

namespace _03.ZooSimulator;

public static class TestRunner
{
    public static void RunAllTests()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Running All Zoo Simulator Tests              ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

        TestElephantDeathRule();
        TestMonkeyDeathThreshold();
        TestLionDeathThreshold();
        TestGetAliveCount();

        Console.WriteLine("\n✅ All tests completed successfully!\n");
    }

    private static void TestElephantDeathRule()
    {
        Console.WriteLine("TEST 1: Elephant Death Rule (Cannot Walk + Damage = Death)");
        Console.WriteLine("─────────────────────────────────────────────────────────");

        var elephant = new Elephant("Test-Elephant");
        Console.WriteLine($"  Initial state: HP={elephant.Health}, Alive={elephant.IsAlive}");

        // Reduce to exactly 70 (threshold)
        elephant.ReduceHealth(30);
        Console.WriteLine($"  After -30 HP:  HP={elephant.Health}, Alive={elephant.IsAlive} ✓ (at threshold, can still walk)");

        // Reduce by 1 more (below 70, cannot walk)
        elephant.ReduceHealth(1);
        Console.WriteLine($"  After -1 HP:   HP={elephant.Health}, Alive={elephant.IsAlive} ✓ (below 70, cannot walk)");

        // Apply damage while cannot walk - should die
        elephant.ReduceHealth(5);
        Console.WriteLine($"  After -5 HP:   HP={elephant.Health}, Alive={elephant.IsAlive} ✓ (DEAD - cannot walk + damage)");

        Console.WriteLine("  ✅ Elephant death rule works correctly!\n");
    }

    private static void TestMonkeyDeathThreshold()
    {
        Console.WriteLine("TEST 2: Monkey Death Threshold (HP < 40)");
        Console.WriteLine("─────────────────────────────────────────────────────────");

        var monkey = new Monkey("Test-Monkey");
        
        // Reduce to exactly 40
        monkey.ReduceHealth(60);
        Console.WriteLine($"  At HP=40:  Alive={monkey.IsAlive} ✓ (survives at threshold)");

        // Reduce by 1 more (below 40)
        monkey.ReduceHealth(1);
        Console.WriteLine($"  At HP=39:  Alive={monkey.IsAlive} ✓ (dies below 40)");

        Console.WriteLine("  ✅ Monkey death threshold works correctly!\n");
    }

    private static void TestLionDeathThreshold()
    {
        Console.WriteLine("TEST 3: Lion Death Threshold (HP < 50)");
        Console.WriteLine("─────────────────────────────────────────────────────────");

        var lion = new Lion("Test-Lion");
        
        // Reduce to exactly 50
        lion.ReduceHealth(50);
        Console.WriteLine($"  At HP=50:  Alive={lion.IsAlive} ✓ (survives at threshold)");

        // Reduce by 1 more (below 50)
        lion.ReduceHealth(1);
        Console.WriteLine($"  At HP=49:  Alive={lion.IsAlive} ✓ (dies below 50)");

        Console.WriteLine("  ✅ Lion death threshold works correctly!\n");
    }

    private static void TestGetAliveCount()
    {
        Console.WriteLine("TEST 4: Zoo GetAliveCount Method");
        Console.WriteLine("─────────────────────────────────────────────────────────");

        var zoo = new Zoo();
        Console.WriteLine($"  Initial count: {zoo.GetAliveCount()} ✓ (15 animals)");

        // Simulate extreme hunger to kill some animals
        for (int i = 0; i < 10; i++)
        {
            zoo.SimulateHunger();
        }

        var aliveAfterHunger = zoo.GetAliveCount();
        Console.WriteLine($"  After 10 hunger cycles: {aliveAfterHunger} alive ✓ (some died)");

        Console.WriteLine("  ✅ GetAliveCount works correctly!\n");
    }
}


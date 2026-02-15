using _03.ZooSimulator.Models;

namespace _03.ZooSimulator;

public class Zoo
{
    private readonly List<Animal> _animals = [];
    private readonly Random _random = new();

    public Zoo()
    {
        InitializeAnimals();
    }

    private void InitializeAnimals()
    {
        // 5 animals per species, all starting with 100 health
        for (int i = 1; i <= 5; i++)
        {
            _animals.Add(new Monkey($"Monkey-{i}"));
            _animals.Add(new Lion($"Lion-{i}"));
            _animals.Add(new Elephant($"Elephant-{i}"));
        }
    }

    public void SimulateHunger()
    {
        // Each animal gets individual random hunger damage (0-20)
        foreach (var animal in _animals)
        {
            if (!animal.IsAlive) continue;

            var hungerDamage = _random.Next(0, 21); // 0-20 inclusive
            animal.ReduceHealth(hungerDamage);
        }
    }

    public void SimulateFeeding()
    {
        // Each species gets ONE random feeding value (5-25)
        var monkeyFood = _random.Next(5, 26); // 5-25 inclusive
        var lionFood = _random.Next(5, 26);
        var elephantFood = _random.Next(5, 26);

        foreach (var animal in _animals)
        {
            if (!animal.IsAlive) continue;

            var foodAmount = animal switch
            {
                Monkey => monkeyFood,
                Lion => lionFood,
                Elephant => elephantFood,
                _ => 0
            };

            animal.IncreaseHealth(foodAmount);
        }
    }

    public int GetAliveCount() => _animals.Count(a => a.IsAlive);

    public IReadOnlyList<Animal> GetAnimals() => _animals.AsReadOnly();
}


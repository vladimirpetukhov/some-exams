using _03.ZooSimulator.Infrastructure;
using _03.ZooSimulator.Models;

namespace _03.ZooSimulator;

public sealed class Zoo
{
    private readonly List<Animal> _animals = [];
    private readonly List<Monkey> _monkeys = [];
    private readonly List<Lion> _lions = [];
    private readonly List<Elephant> _elephants = [];
    private readonly IRandomProvider _randomProvider;

    public Zoo(IRandomProvider randomProvider)
    {
        _randomProvider = randomProvider;
        InitializeAnimals();
    }

    private void InitializeAnimals()
    {
        for (int i = 1; i <= 5; i++)
        {
            var monkey = new Monkey($"Monkey-{i}");
            var lion = new Lion($"Lion-{i}");
            var elephant = new Elephant($"Elephant-{i}");

            _monkeys.Add(monkey);
            _lions.Add(lion);
            _elephants.Add(elephant);

            _animals.Add(monkey);
            _animals.Add(lion);
            _animals.Add(elephant);
        }
    }

    public void SimulateHunger()
    {
        foreach (var animal in _animals)
        {
            var hungerDamage = _randomProvider.Next(0, 21);
            animal.ApplyHunger(hungerDamage);
        }
    }

    public void SimulateFeeding()
    {
        var monkeyFood = _randomProvider.Next(5, 26);
        var lionFood = _randomProvider.Next(5, 26);
        var elephantFood = _randomProvider.Next(5, 26);

        foreach (var monkey in _monkeys)
        {
            monkey.ApplyFeeding(monkeyFood);
        }

        foreach (var lion in _lions)
        {
            lion.ApplyFeeding(lionFood);
        }

        foreach (var elephant in _elephants)
        {
            elephant.ApplyFeeding(elephantFood);
        }
    }

    public int GetAliveCount() => _animals.Count(a => a.IsAlive);

    public IReadOnlyList<Animal> GetAnimals() => _animals.AsReadOnly();
}


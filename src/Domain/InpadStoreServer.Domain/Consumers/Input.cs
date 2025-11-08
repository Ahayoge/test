
namespace InpadStoreServer.Domain;

public class Input
{
    public string Name { get; init; }

    public List<Consumer> Consumers { get; set; } = [];

    public double TotalInstalledCapacity => Consumers.Sum(x => x.InstalledCapacity);
    
    public double TotalRatedPower => Consumers.Sum(x => x.RatedPower);
    
    public Input(string name)
    {
        Name = name;
    }

    public void Add(Consumer consumer)
    {
        Consumers.Add(consumer);
    }

    public void AddRange(IEnumerable<Consumer> consumers)
    {
        Consumers.AddRange(consumers);
    }
    
    public void Remove(Consumer consumer)
    {
        Consumers.Remove(consumer);
    }

    public static Input Create(int number)
    {
        const string defaultName = "Ввод";
        return new($"{defaultName} {number}");
    }

    public static Input Create(int first, int second)
    {
        const string emergenceName = "Аварийный режим на {0}-{1} вводах";
        return new Input(string.Format(emergenceName, first, second));
    }
}
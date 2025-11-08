using System.Text.Json;
using InpadStoreServer.Domain.Enums;

namespace InpadStoreServer.Domain;

/// <summary>
/// Расчет коэффициента несовпадения максимумов по таблице 7.13
/// </summary>
public static class MaxMismatchFactorCalculator
{
    private static Dictionary<ConsumerGroup, Dictionary<ConsumerGroup, double>> _table = new();
    
    static MaxMismatchFactorCalculator()
    {
        const string filaPath = "Resources/MaxMismatchFactors.json";
        FillTable(filaPath);
    }

    private static void FillTable(string filePath)
    {
        using var stream = new StreamReader(filePath);
        var json = stream.ReadToEnd();
        var data = JsonSerializer.Deserialize<Dictionary<ConsumerGroup, Dictionary<ConsumerGroup, double>>>(json);
        _table = data ?? throw new Exception("The file is empty.");
    }
    
    public static void Calculate(Input input, Consumer consumer)
    {
        if (ContainsApartment(input))
        {
            consumer.MaxMismatchFactor = GetMaxMismatchFactorForResidentialBuilding(input, consumer);
            return;
        }

        consumer.MaxMismatchFactor = 1;
    }

    private static double GetMaxMismatchFactorForResidentialBuilding(Input input, Consumer consumer)
    {
        const double factorForMaxConsumer = 1;
        const double factorForConsumer = 0.9;
        
        var maxConsumer = input.Consumers.MaxBy(x => x.RatedPower);

        if (maxConsumer is null || maxConsumer.RatedPower <= consumer.RatedPower)
            return factorForMaxConsumer;

        if (consumer.ConsumerGroup is ConsumerGroup.Unknown)
            return factorForConsumer;

        if (_table.TryGetValue(maxConsumer.ConsumerGroup, out var factors) is false)
            return factorForConsumer;

        return factors.GetValueOrDefault(consumer.ConsumerGroup, factorForConsumer);
    }

    private static bool ContainsApartment(Input input) =>
        input.Consumers.Any(x => x.ConsumerType is ConsumerType.Apartment);
}
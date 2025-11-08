using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Consumers.Models;

namespace InpadStoreServer.UseCases.Factories;

public static class ConsumerFactory
{
    public static Consumer Create(CustomConsumerModel model)
    {
        return new Consumer(
            model.Name,
            string.Empty,
            model.Quantity,
            model.InstalledCapacityPerUnit,
            model.Cosj,
            model.MeasureUnit,
            model.ConsumerType,
            model.ConsumerGroup,
            model.ConsumerCategory);
    }
}
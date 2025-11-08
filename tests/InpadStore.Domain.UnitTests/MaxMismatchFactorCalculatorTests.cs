using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;

namespace InpadStore.Domain.UnitTests;

public class MaxMismatchFactorCalculatorTests
{
    [Fact]
    public void MaxMismatchFactor_Calculate_FactorForNonResidentialBuildings()
    {
        const double factorForMaxConsumer = 1;
        var consumer = new Fixture()
            .Build<Consumer>()
            .Without(x => x.Section)
            .Create();
        var input = new Input("test");
        
        MaxMismatchFactorCalculator.Calculate(input, consumer);

        consumer.MaxMismatchFactor.Should().Be(factorForMaxConsumer);
    }
    
    [Theory]
    [InlineData(ConsumerGroup.LivingHouseV2, 0.9)]
    [InlineData(ConsumerGroup.PublicCateringV1, 0.6)]
    [InlineData(ConsumerGroup.PublicCateringV2, 0.7)]
    [InlineData(ConsumerGroup.MiddleSchool, 0.6)]
    [InlineData(ConsumerGroup.GeneralSchool, 0.4)]
    [InlineData(ConsumerGroup.ManagementEstablishment, 0.6)]
    [InlineData(ConsumerGroup.TradingCompanyV1, 0.6)]
    [InlineData(ConsumerGroup.TradingCompanyV2, 0.8)]
    [InlineData(ConsumerGroup.Hostel, 0.7)]
    [InlineData(ConsumerGroup.Barbershop, 0.8)]
    [InlineData(ConsumerGroup.Kindergarten, 0.4)]
    [InlineData(ConsumerGroup.Hospital, 0.7)]
    [InlineData(ConsumerGroup.Atelier, 0.6)]
    [InlineData(ConsumerGroup.PublicUtilityCompany, 0.7)]
    [InlineData(ConsumerGroup.Cinema, 0.9)]
    public void MaxMismatchFactor_Calculate_FactorForResidentialBuildings(ConsumerGroup group, double exceptedFactor)
    {
        var apartment = new Fixture()
            .Build<Consumer>()
            .Without(x => x.Section)
            .With(x => x.ConsumerType, ConsumerType.Apartment)
            .With(x => x.ConsumerGroup, ConsumerGroup.LivingHouseV1)
            .With(x => x.RatedPower, int.MaxValue)
            .Create();
        var consumer = new Fixture()
            .Build<Consumer>()
            .Without(x => x.Section)
            .With(x => x.ConsumerGroup, group)
            .Create();
        var input = new Input("test");
        input.Consumers.Add(apartment);
        
        MaxMismatchFactorCalculator.Calculate(input, consumer);

        consumer.MaxMismatchFactor.Should().Be(exceptedFactor);
    }

}
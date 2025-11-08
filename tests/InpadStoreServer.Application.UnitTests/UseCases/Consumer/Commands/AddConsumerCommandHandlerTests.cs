using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.Mappings;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Commands.AddConsumer;
using InpadStoreServer.UseCases.Consumers.Models;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class AddConsumerCommandHandlerTests : UnitTestBase
{
    private static readonly CreateConsumerModel Model = Fixture.Create<CreateConsumerModel>();
    
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly AddConsumerCommandHandler _handler;

    public AddConsumerCommandHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper(typeof(ConsumerModelProfile), typeof(KnownConsumerProfile));
        _handler = new AddConsumerCommandHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSectionWasNotFound()
    {
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();

        var result = await _handler.Handle(new AddConsumerCommand(Model), CancellationToken.None);

        result.IsFailure.Should().Be(true);
        result.Errors.Should().Contain(SectionErrors.NotFound(Model.SectionId));
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenKnowConsumerWasNotFound()
    {
        var section = Fixture.Create<Section>();
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        _unitOfWorkMock.KnownConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new AddConsumerCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().Be(true);
        result.Errors.Should().Contain(ConsumerErrors.NotFound(Model.KnownConsumerId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResultAndCallSaveChanges()
    {
        var section = Fixture.Create<Section>();
        var knownConsumer = Fixture.Create<KnownConsumer>();
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        _unitOfWorkMock.KnownConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(knownConsumer);
        
        var result = await _handler.Handle(new AddConsumerCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        _unitOfWorkMock.Received().SectionRepository.Update(Arg.Any<Section>());
        await _unitOfWorkMock.Received().SaveChangesAsync();
    }
}
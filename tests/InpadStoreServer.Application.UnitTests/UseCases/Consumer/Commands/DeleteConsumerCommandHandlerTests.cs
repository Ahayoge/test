using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Commands.DeleteConsumer;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class DeleteConsumerCommandHandlerTests : UnitTestBase
{
    private static readonly Guid ConsumerId = Guid.NewGuid();

    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly DeleteConsumerCommandHandler _handler;

    public DeleteConsumerCommandHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        _handler = new DeleteConsumerCommandHandler(_unitOfWorkMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenConsumerWasNotFound()
    {
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new DeleteConsumerCommand(ConsumerId), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(ConsumerErrors.NotFound(ConsumerId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_WhenConsumerWasDeleted()
    {
        var consumer = Fixture.Create<Domain.Consumer>();
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(consumer);
        
        var result = await _handler.Handle(new DeleteConsumerCommand(ConsumerId), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        await _unitOfWorkMock.Received().ConsumerRepository.DeleteByIdAsync(Arg.Any<Guid>());
    }
}
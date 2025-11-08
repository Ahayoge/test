using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Models;
using InpadStoreServer.UseCases.Consumers.Queries.GetConsumerById;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Queries;

public class GetConsumerByIdQueryHandlerTests : UnitTestBase
{
    private static readonly Guid ConsumerId = Guid.NewGuid();
    
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly GetConsumerByIdQueryHandler _handler;

    public GetConsumerByIdQueryHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<ConsumerModelProfile>();
        _handler = new GetConsumerByIdQueryHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFountError_WhenConsumerWasNotFound()
    {
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new GetConsumerByIdQuery(ConsumerId), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(ConsumerErrors.NotFound(ConsumerId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult()
    {
        var consumer = Fixture
            .Build<Domain.Consumer>()
            .With(x => x.Uid, ConsumerId)
            .Create();
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(consumer);
        
        var result = await _handler.Handle(new GetConsumerByIdQuery(ConsumerId), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(ConsumerId);
    }
}
using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Commands.UpdateConsumer;
using InpadStoreServer.UseCases.Consumers.Models;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class UpdateConsumerCommandHandlerTests : UnitTestBase
{
    private static readonly UpdateConsumerModel Model = Fixture.Create<UpdateConsumerModel>();

    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly UpdateConsumerCommandHandler _handler;

    public UpdateConsumerCommandHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<ConsumerModelProfile>();
        _handler = new UpdateConsumerCommandHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenConsumerWasNotFound()
    {
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();

        var result = await _handler.Handle(new UpdateConsumerCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(ConsumerErrors.NotFound(Model.Id));
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSectionWasNotFound()
    {
        var consumer = Fixture.Create<Domain.Consumer>();
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(consumer);
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new UpdateConsumerCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SectionErrors.NotFound(Model.SectionId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResultAndCallSaveChanges()
    {
        var consumer = Fixture.Create<Domain.Consumer>();
        var section = Fixture.Create<Section>();
        
        _unitOfWorkMock.ConsumerRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(consumer);
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        
        var result = await _handler.Handle(new UpdateConsumerCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        _unitOfWorkMock.ConsumerRepository.Received().Update(Arg.Any<Domain.Consumer>());
        await _unitOfWorkMock.Received().SaveChangesAsync();
    }
}
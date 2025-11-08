using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Consumers.Commands.CopyConsumer;
using InpadStoreServer.UseCases.Consumers.Models;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class CopyConsumerCommandHandlerTests : UnitTestBase
{
    private static readonly CopyConsumerModel Model = Fixture.Create<CopyConsumerModel>();
    
    private readonly IUnitOfWork _unitOfWork;
    private readonly CopyConsumerCommandHandler _handler;

    public CopyConsumerCommandHandlerTests()
    {
        _unitOfWork = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper(typeof(ConsumerModelProfile));
        _handler = new CopyConsumerCommandHandler(_unitOfWork, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSectionWasNotFound()
    {
        _unitOfWork.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new CopyConsumerCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SectionErrors.NotFound(Model.SectionId));
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenConsumerWasNotFound()
    {
        var section = Fixture.Create<Section>();
        _unitOfWork.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        
        var result = await _handler.Handle(new CopyConsumerCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(ConsumerErrors.NotFound(Model.ConsumerId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_AndCallSaveChanges()
    {
        var consumer = Fixture.Build<Domain.Consumer>().With(x => x.Uid, Model.ConsumerId).Create();
        var section = Fixture.Build<Section>().With(x => x.Consumers, [consumer]).Create();
        
        _unitOfWork.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        
        var result = await _handler.Handle(new CopyConsumerCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        await _unitOfWork.Received().SaveChangesAsync();
    }
}
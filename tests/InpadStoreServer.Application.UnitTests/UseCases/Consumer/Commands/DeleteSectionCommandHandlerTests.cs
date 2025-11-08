using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Commands.DeleteSection;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class DeleteSectionCommandHandlerTests : UnitTestBase
{
    private static readonly Guid SectionId = Guid.NewGuid();
    
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly DeleteSectionCommandHandler _handler;

    public DeleteSectionCommandHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        _handler = new DeleteSectionCommandHandler(_unitOfWorkMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSectionWasNotFound()
    {
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new DeleteSectionCommand(SectionId), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SectionErrors.NotFound(SectionId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_WhenSectionWasDeleted()
    {
        var section = Fixture.Create<Section>();
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        
        var result = await _handler.Handle(new DeleteSectionCommand(SectionId), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        await _unitOfWorkMock.SectionRepository.Received().DeleteByIdAsync(Arg.Any<Guid>());
    }
}
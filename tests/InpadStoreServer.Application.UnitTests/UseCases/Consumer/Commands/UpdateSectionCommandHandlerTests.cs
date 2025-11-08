using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Commands.UpdateSection;
using InpadStoreServer.UseCases.Sections.Models;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class UpdateSectionCommandHandlerTests : UnitTestBase
{
    private static readonly UpdateSectionModel Model = Fixture.Create<UpdateSectionModel>();
    
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly UpdateSectionCommandHandler _handler;

    public UpdateSectionCommandHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<SectionModelProfile>();
        _handler = new UpdateSectionCommandHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSectionWasNotFound()
    {
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new UpdateSectionCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SectionErrors.NotFound(Model.Id));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResultAndCallSaveChanges()
    {
        var section = Fixture.Create<Section>();
        _unitOfWorkMock.SectionRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(section);
        
        var result = await _handler.Handle(new UpdateSectionCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        _unitOfWorkMock.SectionRepository.Received().Update(Arg.Any<Section>());
        await _unitOfWorkMock.Received().SaveChangesAsync();
    }
}
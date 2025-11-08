using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Commands.CreateSection;
using InpadStoreServer.UseCases.Sections.Models;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Commands;

public class CreateSectionCommandHandlerTests : UnitTestBase
{
    private static readonly CreateSectionModel Model = Fixture.Create<CreateSectionModel>();

    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly CreateSectionCommandHandler _handler;

    public CreateSectionCommandHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<SectionModelProfile>();
        _handler = new CreateSectionCommandHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSubjectWasNotFound()
    {
        _unitOfWorkMock.SubjectRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();
        
        var result = await _handler.Handle(new CreateSectionCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SubjectErrors.NotFound(Model.Section.SubjectId));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResultAndCallSaveChanges()
    {
        var subject = Fixture.Create<Subject>();
        _unitOfWorkMock.SubjectRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(subject);
        
        var result = await _handler.Handle(new CreateSectionCommand(Model), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _unitOfWorkMock.Received().SubjectRepository.Update(Arg.Any<Subject>());
        await _unitOfWorkMock.Received().SaveChangesAsync();
    }
}
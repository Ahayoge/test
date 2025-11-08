using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Models;
using InpadStoreServer.UseCases.Sections.Queries.GetSections;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Queries;

public class GetSectionsQueryHandlerTests : UnitTestBase
{
    private static readonly Guid SubjectId = Guid.NewGuid();
    
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly GetSectionsQueryHandler _handler;

    public GetSectionsQueryHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<SectionModelProfile>();
        _handler = new GetSectionsQueryHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSubjectWasNotFound()
    {
        _unitOfWorkMock.SubjectRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();

        var result = await _handler.Handle(new GetSectionsQuery(SubjectId), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SubjectErrors.NotFound(SubjectId));
    }

    [Fact]
    public async Task Handle_ShouldReturnNotEmptyResult_WhenSubjectWasFound()
    {
        var subject = Fixture.Create<Subject>();
        _unitOfWorkMock.SubjectRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(subject);
        
        var result = await _handler.Handle(new GetSectionsQuery(SubjectId), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        result.Value.Count().Should().BeGreaterThan(0);
    }
}
using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.UseCases.Sections.Models;
using InpadStoreServer.UseCases.Sections.Queries.GetSectionsInfo;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Queries;

public class GetSectionsInfoQueryHandlerTests : UnitTestBase
{
    private static readonly Guid SubjectId = Guid.NewGuid();
    
    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly GetSectionsInfoQueryHandler _handler;

    public GetSectionsInfoQueryHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<SectionInfoModelProfile>();
        _handler = new GetSectionsInfoQueryHandler(_unitOfWorkMock, mapper);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenSubjectWasNotFound()
    {
        _unitOfWorkMock.SubjectRepository.GetByIdAsync(Arg.Any<Guid>()).ReturnsNull();

        var result = await _handler.Handle(new GetSectionsInfoQuery(SubjectId), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(SubjectErrors.NotFound(SubjectId));
    }

    [Fact]
    public async Task Handle_ShouldReturnNotEmptySuccessResult_WhenSubjectWasFound()
    {
        var subject = Fixture.Create<Subject>();
        _unitOfWorkMock.SubjectRepository.GetByIdAsync(Arg.Any<Guid>()).Returns(subject);
        
        var result = await _handler.Handle(new GetSectionsInfoQuery(SubjectId), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        result.Value.Count().Should().BeGreaterThan(0);
    }
}
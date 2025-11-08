using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.Extensions;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Consumers.Models;
using InpadStoreServer.UseCases.Consumers.Queries.GetKnownConsumers;
using NSubstitute;

namespace InpadStoreServer.Application.UnitTests.UseCases.Consumer.Queries;

public class GetKnownConsumersQueryHandlerTests : UnitTestBase
{
    private const string KnownConsumers = "KnownConsumers";

    private static readonly QueryModel Model = Fixture
        .Build<QueryModel>()
        .With(x => x.Page, 0)
        .With(x => x.Name, KnownConsumers)
        .Create();

    private readonly IUnitOfWork _unitOfWorkMock;
    private readonly GetKnownConsumersQueryHandler _handler;

    public GetKnownConsumersQueryHandlerTests()
    {
        _unitOfWorkMock = Substitute.For<IUnitOfWork>();
        var mapper = MapperUtil.GetTypedMapper<KnownConsumerModelProfile>();
        var licenseServiceMock = Substitute.For<ILicenseService>();
        _handler = new GetKnownConsumersQueryHandler(_unitOfWorkMock, mapper, licenseServiceMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessEmptyResult()
    {
        var knownConsumer = Fixture.Create<KnownConsumer>();
        List<KnownConsumer> consumers = [knownConsumer];
        _unitOfWorkMock.KnownConsumerRepository.GetAll().Returns(consumers.AsAsyncQueryable());

        var result = await _handler.Handle(new GetKnownConsumersQuery(Guid.Empty, Model), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Count.Should().Be(0);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccessNotEmptyResult()
    {
        var subject = Fixture.Build<Subject>().With(x => x.Uid, Guid.Empty).Create();
        var knownConsumer = Fixture
            .Build<KnownConsumer>()
            .With(x => x.Name, KnownConsumers)
            .With(x => x.Subject, subject)
            .Create();
        List<KnownConsumer> consumers = [knownConsumer];
        _unitOfWorkMock.KnownConsumerRepository.GetAll().Returns(consumers.AsAsyncQueryable());

        var result = await _handler.Handle(new GetKnownConsumersQuery(Guid.Empty, Model), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Count.Should().BeGreaterThan(0);
    }
}
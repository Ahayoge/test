using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Providers;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.UseCases.Auth.Queries.Refresh;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Queries;

public class RefreshTokenQueryHandlerTests : UnitTestBase
{
    private static readonly string UserId = "test@main.com";
    private static readonly string RefreshToken = "test";
    private static readonly JwtSettings JwtSettings = Fixture
        .Build<JwtSettings>()
        .With(x => x.RefreshTokenExpiryDurationDays, 1)
        .Create();
    
    private readonly UserManager<User> _userManagerMock;
    private readonly IJwtProvider _jwtProviderMock;
    private readonly RefreshTokenQueryHandler _handler;
    
    public RefreshTokenQueryHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _jwtProviderMock = Substitute.For<IJwtProvider>();
        var mapper = MapperUtil.GetTypedMapper<UserAccountModelProfile>();
        _handler = new RefreshTokenQueryHandler(_userManagerMock, _jwtProviderMock, mapper, JwtSettings);
    }

    [Fact]
    public async Task Handler_ShouldReturnForbiddenError_WhenUserWasNotFound()
    {
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new RefreshTokenQuery(RefreshToken, UserId), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.RefreshError());
    }

    [Fact]
    public async Task Handler_ShouldReturnForbiddenError_WhenUserHasNoValidRefreshToken()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).Returns(user);
        
        var result = await _handler.Handle(new RefreshTokenQuery(RefreshToken, UserId), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.RefreshError());
    }

    [Fact]
    public async Task Handler_ShouldReturnSuccessResult()
    {
        var user = Fixture.Create<User>();
        user.UpdateRefreshToken(RefreshToken, DateTime.Now.AddHours(1));
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).Returns(user);
        _jwtProviderMock.GenerateRefreshToken().Returns(Guid.NewGuid().ToString());
        
        var result = await _handler.Handle(new RefreshTokenQuery(RefreshToken, UserId), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
    }
}
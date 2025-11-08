using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Auth.Commands.Logout;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Commands;

public class LogoutCommandHandlerTests : UnitTestBase
{
    private static readonly Guid UserId = Guid.NewGuid(); 
    private static readonly LogoutCommand Command = new(UserId.ToString());
    
    private readonly UserManager<User> _userManagerMock;
    private readonly LogoutCommandHandler _handler;
    
    public LogoutCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _handler = new LogoutCommandHandler(_userManagerMock);
    }

    [Fact]
    public async Task Handler_ShouldReturnNotFoundError_WhenUserNotFound()
    {
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(Command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.NotFound(UserId));
    }

    [Fact]
    public async Task Handler_ShouldResetRefreshTokenAndReturnSuccessResult()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).Returns(user);
        
        var result = await _handler.Handle(Command, CancellationToken.None);

        await _userManagerMock.Received(1).UpdateAsync(Arg.Any<User>());
        result.IsSuccess.Should().BeTrue();
        user.RefreshToken.Should().BeEmpty();
    }
}
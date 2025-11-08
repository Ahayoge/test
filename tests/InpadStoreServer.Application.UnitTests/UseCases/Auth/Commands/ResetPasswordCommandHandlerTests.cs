using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Auth.Commands.ResetPassword;
using InpadStoreServer.UseCases.Auth.Models;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Commands;

public class ResetPasswordCommandHandlerTests : UnitTestBase
{
    private static readonly ResetPasswordModel Model = Fixture.Create<ResetPasswordModel>();

    private readonly UserManager<User> _userManagerMock;
    private readonly ResetPasswordCommandHandler _handler;

    public ResetPasswordCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _handler = new ResetPasswordCommandHandler(_userManagerMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenUserNotFound()
    {
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new ResetPasswordCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.NotFoundByEmail(Model.Email));
    }

    [Fact]
    public async Task Handle_ShouldReturnFailureResult_WhenUpdatePasswordFails()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.ResetPasswordAsync(Arg.Any<User>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns(IdentityResult.Failed());
        
        var result = await _handler.Handle(new ResetPasswordCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_WhenResetPasswordSuccess()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.ResetPasswordAsync(Arg.Any<User>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns(IdentityResult.Success);
        
        var result = await _handler.Handle(new ResetPasswordCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
    }
}
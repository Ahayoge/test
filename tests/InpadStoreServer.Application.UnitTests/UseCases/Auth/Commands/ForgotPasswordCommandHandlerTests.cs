using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.UseCases.Auth.Commands.ForgotPassword;
using InpadStoreServer.UseCases.Auth.Models;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Commands;

public class ForgotPasswordCommandHandlerTests : UnitTestBase
{
    private static readonly ForgotPasswordModel Model = Fixture.Create<ForgotPasswordModel>();
    
    private readonly UserManager<User> _userManagerMock;
    private readonly IEmailManager _emailManagerMock;
    private readonly ForgotPasswordCommandHandler _handler;

    public ForgotPasswordCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _emailManagerMock = Substitute.For<IEmailManager>();
        _handler = new ForgotPasswordCommandHandler(_userManagerMock, _emailManagerMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenUserNotFound()
    {
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new ForgotPasswordCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.NotFoundByEmail(Model.Email));
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_AndSendEmail()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        
        var result = await _handler.Handle(new ForgotPasswordCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        await _emailManagerMock.Received().QueueResetPasswordMessage(Arg.Any<User>(), Arg.Any<string>());
    }
}
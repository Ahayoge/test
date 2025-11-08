using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.Domain.Enums;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.UseCases.Auth.Commands.VerifyEmail;
using InpadStoreServer.UseCases.Auth.Models;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Commands;

public class VerifyEmailCommandHandlerTests : UnitTestBase
{
    private static readonly VerifyEmailModel Model = Fixture.Create<VerifyEmailModel>(); 
    
    private readonly UserManager<User> _userManagerMock;
    private readonly IEmailManager _emailManagerMock;
    private readonly VerifyEmailCommandHandler _handler;

    public VerifyEmailCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _emailManagerMock = Substitute.For<IEmailManager>();
        _handler = new VerifyEmailCommandHandler(_userManagerMock, _emailManagerMock);
    }

    [Fact]
    public async Task Handler_ShouldReturnNotFoundError_WhenUserWasNotFound()
    {
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).ReturnsNull();

        var result = await _handler.Handle(new VerifyEmailCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.NotFoundByEmail(Model.Email));
    }

    [Fact]
    public async Task Handler_ShouldReturnConflictError_WhenConfirmationsWasFailed()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.ConfirmEmailAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(IdentityResult.Failed());
        
        var result = await _handler.Handle(new VerifyEmailCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors[0].ErrorType.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public async Task Handler_ShouldReturnErrorResult_WhenUpdateUserWasFailed()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.ConfirmEmailAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(IdentityResult.Success);
        _userManagerMock.UpdateAsync(Arg.Any<User>()).Returns(IdentityResult.Failed());
        
        var result = await _handler.Handle(new VerifyEmailCommand(Model), CancellationToken.None);
        result.IsSuccess.Should().BeFalse();
        result.Errors[0].ErrorType.Should().Be(ErrorType.Conflict);
    }
    
    [Fact]
    public async Task Handler_ShouldReturnSuccessResult_AndSendSuccessRegistrationMessage()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.ConfirmEmailAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(IdentityResult.Success);
        _userManagerMock.UpdateAsync(Arg.Any<User>()).Returns(IdentityResult.Success);
        
        var result = await _handler.Handle(new VerifyEmailCommand(Model), CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        await _emailManagerMock.Received(1).QueueSuccessRegistrationMessage(Arg.Any<User>());
    }
}
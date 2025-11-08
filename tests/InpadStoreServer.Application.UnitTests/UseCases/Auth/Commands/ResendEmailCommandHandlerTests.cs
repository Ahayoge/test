using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Email;
using InpadStoreServer.UseCases.Auth.Commands.ResendEmail;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Commands;

public class ResendEmailCommandHandlerTests : UnitTestBase
{
    private const string Email = "test@mail.com";

    private readonly UserManager<User> _userManagerMock;
    private readonly IEmailManager _emailManagerMock;
    private readonly ResendEmailCommandHandler _handler;

    public ResendEmailCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _emailManagerMock = Substitute.For<IEmailManager>();
        _handler = new ResendEmailCommandHandler(_userManagerMock, _emailManagerMock);
    }

    [Fact]
    public async Task Handler_ShouldReturnNotFoundError_WhenUserWasNotFound()
    {
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new ResendEmailCommand(Email), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.NotFoundByEmail(Email));
    }

    [Fact]
    public async Task Handler_ShouldReturnError_WhenEmailWasConfirmed()
    {
        var user = Fixture.Create<User>();
        user.EmailConfirmed = true;
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        
        var result = await _handler.Handle(new ResendEmailCommand(Email), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.EmailAlreadyConfirmed());
    }

    [Fact]
    public async Task Handler_ShouldGenerateAndSendConfirmationEmail()
    {
        var user = Fixture.Create<User>();
        user.EmailConfirmed = false;
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        
        var result = await _handler.Handle(new ResendEmailCommand(Email), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _userManagerMock.Received(1).GenerateEmailConfirmationTokenAsync(Arg.Any<User>());
        await _emailManagerMock.Received(1).QueueEmailVerificationMessage(Arg.Any<User>(), Arg.Any<string>());
    }
}
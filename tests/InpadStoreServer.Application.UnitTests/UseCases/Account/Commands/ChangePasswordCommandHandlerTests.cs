using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.UseCases.Account.Commands.ChangePassword;
using InpadStoreServer.UseCases.Account.Models;
using Microsoft.AspNetCore.Identity;
using Moq;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Account.Commands;

public class ChangePasswordCommandHandlerTests : UnitTestBase
{
    private static readonly ChangePasswordModel Model = Fixture.Create<ChangePasswordModel>();
    
    private readonly UserManager<User> _userManagerMock;
    private readonly ChangePasswordCommandHandler _handler;

    public ChangePasswordCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _handler = new ChangePasswordCommandHandler(_userManagerMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenUserIsNotFound()
    {
        _userManagerMock.FindByEmailAsync(It.IsAny<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new ChangePasswordCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.NotFoundByEmail(Model.Email));
    }

    [Fact]
    public async Task Handle_ShouldReturnValidationError_WhenOldPasswordIsInvalid()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.CheckPasswordAsync(It.IsAny<User>(), It.IsAny<string>()).Returns(false);
        
        var result = await _handler.Handle(new ChangePasswordCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.InvalidPassword());
    }

    [Fact]
    public async Task Handle_ShouldReturnConflictError_WhenUpdateWasUnsuccessful()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.CheckPasswordAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(true);
        _userManagerMock.UpdateAsync(Arg.Any<User>()).Returns(IdentityResult.Failed());
        
        var handle = await _handler.Handle(new ChangePasswordCommand(Model), CancellationToken.None);
        
        handle.IsFailure.Should().BeTrue();
        handle.Errors.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_WhenUpdateWasSuccessful()
    {
        var user = Fixture.Create<User>();
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.CheckPasswordAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(true);
        _userManagerMock.UpdateAsync(Arg.Any<User>()).Returns(IdentityResult.Success);
        
        var result = await _handler.Handle(new ChangePasswordCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
    }
}
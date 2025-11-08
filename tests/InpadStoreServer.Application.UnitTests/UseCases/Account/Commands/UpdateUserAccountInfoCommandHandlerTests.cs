using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.UseCases.Account.Commands.UpdateUserInfo;
using InpadStoreServer.UseCases.Account.Models;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Account.Commands;

public class UpdateUserAccountInfoCommandHandlerTests : UnitTestBase
{
    private static readonly UpdateUserAccountInfoModel Model = Fixture.Create<UpdateUserAccountInfoModel>();

    private readonly UserManager<User> _userManagerMock;
    private readonly IIdentityService _identityServiceMock;
    private readonly UpdateUserInfoCommandHandler _handler;

    public UpdateUserAccountInfoCommandHandlerTests()
    {
        _userManagerMock = UserManagerMock.GetMockObject();
        _identityServiceMock = Substitute.For<IIdentityService>();
        _handler = new UpdateUserInfoCommandHandler(_userManagerMock, _identityServiceMock);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFoundError_WhenUserNotFound()
    {
        _identityServiceMock.GetUserIdentity().Returns(Guid.NewGuid());
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new UpdateUserInfoCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_WhenUpdateWasSuccessful()
    {
        var user = Fixture.Create<User>();
        _identityServiceMock.GetUserIdentity().Returns(Guid.NewGuid());
        _userManagerMock.FindByIdAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.UpdateAsync(Arg.Any<User>()).Returns(IdentityResult.Success);
        
        var result = await _handler.Handle(new UpdateUserInfoCommand(Model), CancellationToken.None);
        
        result.IsSuccess.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }
}
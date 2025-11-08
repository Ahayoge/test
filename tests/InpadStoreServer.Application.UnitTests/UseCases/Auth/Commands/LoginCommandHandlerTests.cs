using AutoFixture;
using FluentAssertions;
using InpadStoreServer.Application.Shared;
using InpadStoreServer.Application.UnitTests.Base;
using InpadStoreServer.Application.UnitTests.MoqServices;
using InpadStoreServer.Application.UnitTests.Utils;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Providers;
using InpadStoreServer.Infrastructure.Abstraction.Services;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.UseCases.Auth.Commands.Login;
using InpadStoreServer.UseCases.Auth.Models;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace InpadStoreServer.Application.UnitTests.UseCases.Auth.Commands;

public class LoginCommandHandlerTests : UnitTestBase
{
    private static readonly LoginModel Model = Fixture.Create<LoginModel>();
    private static readonly JwtSettings JwtSettings = Fixture
        .Build<JwtSettings>()
        .With(x => x.RefreshTokenExpiryDurationDays, 1)
        .Create();

    private readonly UserManager<User> _userManagerMock;
    private readonly ILicenseService _licenseServiceMock;
    private readonly IJwtProvider _jwtProviderMock;
    private readonly LoginCommandHandler _handler;
    
    public LoginCommandHandlerTests()
    {
        var mapper = MapperUtil.GetTypedMapper<UserAccountModelProfile>();
        _jwtProviderMock = Substitute.For<IJwtProvider>();
        var userServiceMock = Substitute.For<IUserService>();
        _userManagerMock = UserManagerMock.GetMockObject();
        _licenseServiceMock = Substitute.For<ILicenseService>();
        _handler = new LoginCommandHandler(_userManagerMock, userServiceMock, _jwtProviderMock, mapper, JwtSettings, _licenseServiceMock);
    }
    
    [Fact]
    public async Task Handler_ShouldReturnNotFoundResult_WhenUserNotExists()
    {
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).ReturnsNull();
        
        var result = await _handler.Handle(new LoginCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.LoginError());
    }

    [Fact]
    public async Task Handler_ShouldReturnNotAuthorizedError_WhenEmailNotConfirmed()
    {
        var user = Fixture.Create<User>();
        user.EmailConfirmed = false;
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);

        var result = await _handler.Handle(new LoginCommand(Model), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.LoginError());
    }

    [Fact]
    public async Task Handler_ShouldReturnNotAuthorizedError_EmailConfirmed_WrongPassword()
    {
        var user = Fixture.Create<User>();
        user.EmailConfirmed = true;
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.CheckPasswordAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(false);
        
        var result = await _handler.Handle(new LoginCommand(Model), CancellationToken.None);
        
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().Contain(UserErrors.LoginError());
    }

    [Fact]
    public async Task Handler_ShouldReturnErrorResult_WhenUserLicenseIsInvalid()
    {
        var user = Fixture.Create<User>();
        user.EmailConfirmed = true;
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.CheckPasswordAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(true);
        _licenseServiceMock.HasValidLicense(Arg.Any<Guid>()).Returns(false);
        
        var result = await _handler.Handle(new LoginCommand(Model), CancellationToken.None);
        result.IsFailure.Should().BeTrue();
        result.Errors.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handler_ShouldReturnSuccessResult()
    {
        var user = Fixture.Create<User>();
        user.EmailConfirmed = true;
        _userManagerMock.FindByEmailAsync(Arg.Any<string>()).Returns(user);
        _userManagerMock.CheckPasswordAsync(Arg.Any<User>(), Arg.Any<string>()).Returns(true);
        _licenseServiceMock.HasValidLicense(Arg.Any<Guid>()).Returns(true);
        _jwtProviderMock.GenerateRefreshToken().Returns(Guid.NewGuid().ToString());
        
        var result = await _handler.Handle(new LoginCommand(Model), CancellationToken.None);

        await _userManagerMock.Received(1).UpdateAsync(Arg.Any<User>());
        result.IsSuccess.Should().BeTrue();
        result.Value.User.Id.Should().Be(user.Id);
    }
}
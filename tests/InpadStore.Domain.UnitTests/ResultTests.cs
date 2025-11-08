using FluentAssertions;
using InpadStoreServer.Domain.Common.Result;

namespace InpadStore.Domain.UnitTests;

public class ResultTests
{
    [Fact]
    public void Result_SuccessObjects_ShouldBeSame()
    {
        var firstResult = Result.Success();
        var secondResult = Result.Success();

        firstResult.Should().BeSameAs(secondResult);
    }

    [Fact]
    public void Result_SuccessAndErrorObjects_ShouldNotBeSame()
    {
        var successResult = Result.Success();
        var errorObjects = Result.Error(Error.None);

        successResult.Should().NotBeSameAs(errorObjects);
    }

[Fact]
    public void Result_Error_ShouldContainsErrorMessage()
    {
        var result = Result.Error(Error.None);
        result.IsFailure.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThanOrEqualTo(1);
    }
}
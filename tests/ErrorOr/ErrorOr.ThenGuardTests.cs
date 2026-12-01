using TylerSoftware.ErrorOr.Errors;
using TylerSoftware.ErrorOr.Results;

namespace TylerSoftware.ErrorOr.Tests.ErrorOr;

public class ThenGuardTests
{
    [Fact]
    public void ThenGuard_WhenGuardSucceeds_ShouldKeepOriginalValue()
    {
        ErrorOr<int> result = ((ErrorOr<int>)5).ThenGuard(_ => (ErrorOr<Success>)Result.Success);

        result.Value.ShouldBe(5);
    }

    [Fact]
    public void ThenGuard_WhenGuardFails_ShouldReturnGuardErrors()
    {
        ErrorOr<int> result = ((ErrorOr<int>)5).ThenGuard(_ => (ErrorOr<string>)Error.Validation());

        result.FirstError.ShouldBe(Error.Validation());
    }

    [Fact]
    public void ThenGuard_WhenAlreadyError_ShouldNotInvokeGuard()
    {
        ErrorOr<int> result = ((ErrorOr<int>)Error.NotFound()).ThenGuard<string>(_ => throw new InvalidOperationException());

        result.FirstError.ShouldBe(Error.NotFound());
    }

    [Fact]
    public async Task ThenGuardAsync_ShouldChainAfterTasks()
    {
        ErrorOr<string> result = await Task.FromResult<ErrorOr<int>>(5)
            .ThenGuard(_ => (ErrorOr<Success>)Result.Success)
            .ThenGuardAsync(_ => Task.FromResult<ErrorOr<Success>>(Result.Success))
            .Then(v => v.ToString());

        result.Value.ShouldBe("5");

        ErrorOr<int> failed = await Task.FromResult<ErrorOr<int>>(5)
            .ThenGuardAsync(_ => Task.FromResult<ErrorOr<Success>>(Error.Conflict()));

        failed.FirstError.ShouldBe(Error.Conflict());

        ErrorOr<int> alreadyFailed = await Task.FromResult<ErrorOr<int>>(Error.NotFound())
            .ThenGuardAsync<int, Success>(_ => throw new InvalidOperationException());

        alreadyFailed.FirstError.ShouldBe(Error.NotFound());
    }
}

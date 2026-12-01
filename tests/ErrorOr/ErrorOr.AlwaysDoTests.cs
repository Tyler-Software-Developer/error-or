using TylerSoftware.ErrorOr.Errors;

namespace TylerSoftware.ErrorOr.Tests.ErrorOr;

public class AlwaysDoTests
{
    [Fact]
    public void AlwaysDo_ShouldRunForValueAndErrorAndReturnOriginal()
    {
        var seen = new List<bool>();
        ErrorOr<int> value = 5;
        ErrorOr<int> error = Error.NotFound();

        value.AlwaysDo(r => seen.Add(r.IsError)).ShouldBe(value);
        error.AlwaysDo(r => seen.Add(r.IsError)).ShouldBe(error);

        seen.ShouldBe([false, true]);
    }

    [Fact]
    public async Task AlwaysDoAsync_ShouldChainAfterTasks()
    {
        var calls = 0;

        ErrorOr<int> result = await Task.FromResult<ErrorOr<int>>(Error.Conflict())
            .AlwaysDo(_ => calls++)
            .AlwaysDoAsync(_ => Task.FromResult(calls++))
            .Then(v => v + 1);

        calls.ShouldBe(2);
        result.FirstError.ShouldBe(Error.Conflict());
    }
}

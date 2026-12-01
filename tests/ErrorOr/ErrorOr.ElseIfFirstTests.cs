using TylerSoftware.ErrorOr.Errors;

namespace TylerSoftware.ErrorOr.Tests.ErrorOr;

public class ElseIfFirstTests
{
    [Fact]
    public void ElseIfFirst_WhenFirstErrorMatches_ShouldRecover()
    {
        ErrorOr<int> result = ((ErrorOr<int>)Error.NotFound()).ElseIfFirst(ErrorType.NotFound, _ => 42);

        result.Value.ShouldBe(42);
    }

    [Fact]
    public void ElseIfFirst_WhenFirstErrorDoesNotMatch_ShouldReturnOriginalErrors()
    {
        ErrorOr<int> original = new List<Error> { Error.Validation(), Error.NotFound() };

        ErrorOr<int> result = original.ElseIfFirst(e => e.Type == ErrorType.NotFound, _ => 42);

        result.Errors.ShouldBeSameAs(original.Errors);
    }

    [Fact]
    public void ElseIfFirst_WhenValue_ShouldNotInvokePredicateOrHandler()
    {
        ErrorOr<int> result = ((ErrorOr<int>)1).ElseIfFirst(_ => throw new InvalidOperationException(), _ => 42);

        result.Value.ShouldBe(1);
    }

    [Fact]
    public void ElseIfFirst_WhenRecoveryFails_ShouldReturnRecoveryErrors()
    {
        ErrorOr<int> result = ((ErrorOr<int>)Error.NotFound()).ElseIfFirst(ErrorType.NotFound, _ => Error.Conflict());

        result.FirstError.ShouldBe(Error.Conflict());
    }

    [Fact]
    public async Task ElseIfFirstAsync_ShouldChainAfterTasks()
    {
        ErrorOr<int> recovered = await Task.FromResult<ErrorOr<int>>(Error.NotFound())
            .ElseIfFirst(ErrorType.Conflict, _ => 1)
            .ElseIfFirstAsync(ErrorType.NotFound, _ => Task.FromResult<ErrorOr<int>>(2));

        recovered.Value.ShouldBe(2);

        ErrorOr<int> untouched = await Task.FromResult<ErrorOr<int>>(Error.Validation())
            .ElseIfFirst(e => e.Type == ErrorType.NotFound, _ => 1)
            .ElseIfFirstAsync(e => e.Type == ErrorType.NotFound, _ => Task.FromResult<ErrorOr<int>>(2));

        untouched.FirstError.ShouldBe(Error.Validation());
    }
}

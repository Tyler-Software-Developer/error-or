#if NET11_0_OR_GREATER
using TylerSoftware.ErrorOr.Errors;

namespace TylerSoftware.ErrorOr.Tests.ErrorOr;

public class UnionTests
{
    [Fact]
    public void Switch_WhenValue_ShouldMatchValueCase()
    {
        Describe(5).ShouldBe("Value: 5");
    }

    [Fact]
    public void Switch_WhenFirstErrorMatchesPropertyPattern_ShouldMatchThatArm()
    {
        Describe(Error.NotFound()).ShouldBe("Not found");
    }

    [Fact]
    public void Switch_WhenMultipleErrors_ShouldExposeAllErrors()
    {
        Describe(new List<Error> { Error.Validation(), Error.Conflict() }).ShouldBe("Errors: 2");
    }

    [Fact]
    public void Switch_WhenNullableReferenceValue_ShouldHandleNullArm()
    {
        ErrorOr<string> defaultResult = default;

        string description = defaultResult switch
        {
            string value => value,
            Failure => "errors",
            null => "null",
        };

        description.ShouldBe("null");
    }

    [Fact]
    public void Switch_WhenValueIsListOfErrors_ShouldStillDistinguishSuccessFromFailure()
    {
        ErrorOr<List<Error>> success = ErrorOrFactory.From(new List<Error> { Error.Unexpected() });
        ErrorOr<List<Error>> failure = Error.Unexpected();

        static string Kind(ErrorOr<List<Error>> r) => r switch
        {
            List<Error> => "value",
            Failure => "failure",
            null => "null",
        };

        Kind(success).ShouldBe("value");
        Kind(failure).ShouldBe("failure");
    }

    [Fact]
    public void Failure_ShouldShareTheResultsErrorList()
    {
        ErrorOr<int> result = new List<Error> { Error.Validation(), Error.Conflict() };

        var failure = result is Failure f ? f : throw new InvalidOperationException("Expected a Failure.");
        failure.All.ShouldBeSameAs(result.Errors);
        failure.First.ShouldBe(result.FirstError);
    }

    [Fact]
    public void DefaultFailure_ShouldHaveNoErrorsAndThrowOnFirst()
    {
        Failure failure = default;

        failure.All.ShouldBeEmpty();
        Should.Throw<InvalidOperationException>(() => failure.First);
        Should.Throw<ArgumentNullException>(() => ErrorOr<int>.IUnionMembers.Create(failure));
    }

    [Fact]
    public void Create_ShouldRoundTripBothCases()
    {
        ErrorOr<int> original = Error.Conflict();
        var failure = original is Failure f ? f : throw new InvalidOperationException("Expected a Failure.");

        ErrorOr<int>.IUnionMembers.Create(failure).FirstError.ShouldBe(Error.Conflict());
        ErrorOr<int>.IUnionMembers.Create(7).Value.ShouldBe(7);
    }

    [Fact]
    public void TryGetValue_WhenCasesOverlap_ShouldAgreeWithValue()
    {
        ErrorOr<object> error = Error.Conflict();
        ErrorOr<object>.IUnionMembers members = error;

        members.Value.ShouldBeOfType<Failure>();
        members.HasValue.ShouldBeTrue();
        members.TryGetValue(out object asObject).ShouldBeTrue();
        asObject.ShouldBeOfType<Failure>();
        members.TryGetValue(out Failure _).ShouldBeTrue();

        ErrorOr<object>.IUnionMembers storedFailure = ErrorOrFactory.From<object>(default(Failure));

        storedFailure.TryGetValue(out Failure _).ShouldBeTrue();
        storedFailure.TryGetValue(out object _).ShouldBeTrue();

        ErrorOr<object>.IUnionMembers success = ErrorOrFactory.From<object>("ok");

        success.Value.ShouldBe("ok");
        success.HasValue.ShouldBeTrue();
        success.TryGetValue(out Failure _).ShouldBeFalse();

        ErrorOr<int?>.IUnionMembers defaultNullable = default(ErrorOr<int?>);

        defaultNullable.HasValue.ShouldBeFalse();
        defaultNullable.TryGetValue(out int? _).ShouldBeFalse();
        defaultNullable.TryGetValue(out Failure _).ShouldBeFalse();
    }

    [Fact]
    public void ExistingPropertyPatterns_ShouldStillApplyToTheResult()
    {
        ErrorOr<int> result = Error.Conflict();

        // Guards against C# 15 union unwrapping changing the meaning of existing property patterns.
        (result is { IsError: true }).ShouldBeTrue();
        (result is { IsSuccess: false, FirstError.Type: ErrorType.Conflict }).ShouldBeTrue();
    }

    private static string Describe(ErrorOr<int> result) => result switch
    {
        int value => $"Value: {value}",
        Failure { First.Type: ErrorType.NotFound } => "Not found",
        Failure failure => $"Errors: {failure.All.Count}",
    };
}
#endif

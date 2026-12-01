#if NET11_0_OR_GREATER
namespace TylerSoftware.ErrorOr.Errors;

/// <summary>
/// The error case of an <see cref="ErrorOr{TValue}"/> when it is pattern matched as a C# 15 union.
/// </summary>
/// <remarks>
/// Named <c>Failure</c> rather than <c>Errors</c> because <c>TylerSoftware.ErrorOr.Errors</c> is already a namespace.
/// </remarks>
public readonly struct Failure
{
    private readonly List<Error>? _errors;

    internal Failure(List<Error> errors) => _errors = errors;

    /// <summary>
    /// Gets the first error.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when this is a default <see cref="Failure"/> with no errors.</exception>
    public Error First => _errors is { Count: > 0 }
        ? _errors[0]
        : throw new InvalidOperationException("A default Failure has no errors. Obtain a Failure by pattern matching an ErrorOr<TValue>.");

    /// <summary>
    /// Gets all errors. Empty only for a default <see cref="Failure"/>.
    /// </summary>
    public IReadOnlyList<Error> All => _errors ?? (IReadOnlyList<Error>)Array.Empty<Error>();

    internal List<Error>? ErrorList => _errors;
}
#endif

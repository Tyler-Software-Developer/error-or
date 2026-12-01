#if NET11_0_OR_GREATER
using System.Runtime.CompilerServices;
using TylerSoftware.ErrorOr.Errors;

namespace TylerSoftware.ErrorOr;

// C# 15 union support: result switch { TValue v => ..., Failure f => ... }.
[Union]
public readonly partial record struct ErrorOr<TValue> : ErrorOr<TValue>.IUnionMembers
{
    /// <summary>
    /// The C# 15 union member provider for <see cref="ErrorOr{TValue}"/>. Its cases are <typeparamref name="TValue"/> and <see cref="Failure"/>.
    /// </summary>
    /// <remarks>See https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union#union-member-providers.</remarks>
    public interface IUnionMembers
    {
        /// <summary>
        /// Gets the contained value: the <typeparamref name="TValue"/> on success, or a <see cref="Failure"/> on error.
        /// </summary>
        object? Value { get; }

        /// <summary>
        /// Gets a value indicating whether <see cref="Value"/> is not null.
        /// </summary>
        bool HasValue { get; }

        /// <summary>
        /// Creates a success result.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is null.</exception>
        static ErrorOr<TValue> Create(TValue value) => new(value);

        /// <summary>
        /// Creates an error result.
        /// </summary>
        /// <param name="failure">The errors.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="failure"/> is a default <see cref="Failure"/>.</exception>
        static ErrorOr<TValue> Create(Failure failure) => new(failure.ErrorList!);

        /// <summary>
        /// Gets the success value without boxing.
        /// </summary>
        /// <param name="value">The value, when this is a success.</param>
        /// <returns><see langword="true"/> when this is a success with a non-null value.</returns>
        bool TryGetValue(out TValue value);

        /// <summary>
        /// Gets the errors.
        /// </summary>
        /// <param name="failure">The errors, when this is an error.</param>
        /// <returns><see langword="true"/> when this is an error.</returns>
        bool TryGetValue(out Failure failure);
    }

    object? IUnionMembers.Value => IsError ? new Failure(_errors) : _value;

    bool IUnionMembers.HasValue => IsError || _value is not null;

    // Both accessors mirror a runtime type check on Value, as the union contract requires,
    // so overlapping cases (e.g. ErrorOr<object>) match the same arm either way.
    bool IUnionMembers.TryGetValue(out TValue value)
    {
        if (IsError)
        {
            if (new Failure(_errors) is TValue failureAsValue)
            {
                value = failureAsValue;
                return true;
            }
        }
        else if (_value is TValue storedValue)
        {
            value = storedValue;
            return true;
        }

        value = default!;
        return false;
    }

    bool IUnionMembers.TryGetValue(out Failure failure)
    {
        if (IsError)
        {
            failure = new Failure(_errors);
            return true;
        }

        if (_value is Failure storedFailure)
        {
            failure = storedFailure;
            return true;
        }

        failure = default;
        return false;
    }
}
#endif

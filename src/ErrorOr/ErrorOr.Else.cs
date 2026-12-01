using TylerSoftware.ErrorOr.Errors;

namespace TylerSoftware.ErrorOr;

public readonly partial record struct ErrorOr<TValue> : IErrorOr<TValue>
{
    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public ErrorOr<TValue> Else(Func<List<Error>, Error> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return onError(Errors);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public ErrorOr<TValue> Else(Func<List<Error>, List<Error>> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return onError(Errors);
    }

    /// <summary>
    /// If the state is error, the provided <paramref name="error"/> is returned.
    /// </summary>
    /// <param name="error">The error to return.</param>
    /// <returns>The given <paramref name="error"/>.</returns>
    public ErrorOr<TValue> Else(Error error)
    {
        if (!IsError)
        {
            return Value;
        }

        return error;
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public ErrorOr<TValue> Else(Func<List<Error>, TValue> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return onError(Errors);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public ErrorOr<TValue> Else(Func<List<Error>, ErrorOr<TValue>> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return onError(Errors);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="onError">The value to return if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public ErrorOr<TValue> Else(TValue onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return onError;
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public async Task<ErrorOr<TValue>> ElseAsync(Func<List<Error>, Task<TValue>> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return await onError(Errors).ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public async Task<ErrorOr<TValue>> ElseAsync(Func<List<Error>, Task<Error>> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return await onError(Errors).ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public async Task<ErrorOr<TValue>> ElseAsync(Func<List<Error>, Task<List<Error>>> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return await onError(Errors).ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public async Task<ErrorOr<TValue>> ElseAsync(Func<List<Error>, Task<ErrorOr<TValue>>> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return await onError(Errors).ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error, the provided <paramref name="error"/> is awaited and returned.
    /// </summary>
    /// <param name="error">The error to return if the state is error.</param>
    /// <returns>The result from awaiting the given <paramref name="error"/>.</returns>
    public async Task<ErrorOr<TValue>> ElseAsync(Task<Error> error)
    {
        if (!IsError)
        {
            return Value;
        }

        return await error.ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="onError">The function to execute if the state is error.</param>
    /// <returns>The result from calling <paramref name="onError"/> if state is error; otherwise the original <see cref="Value"/>.</returns>
    public async Task<ErrorOr<TValue>> ElseAsync(Task<TValue> onError)
    {
        if (!IsError)
        {
            return Value;
        }

        return await onError.ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error, the provided <paramref name="action"/> is invoked.
    /// </summary>
    /// <param name="action">The action to execute if the state is error.</param>
    /// <returns>The original <see cref="ErrorOr"/> instance.</returns>
    public ErrorOr<TValue> ElseDo(Action<List<Error>> action)
    {
        if (!IsError)
        {
            return this;
        }

        action(Errors);

        return this;
    }

    /// <summary>
    /// If the state is error, the provided <paramref name="action"/> is invoked asynchronously.
    /// </summary>
    /// <param name="action">The action to execute if the state is error.</param>
    /// <returns>The original <see cref="ErrorOr"/> instance.</returns>
    public async Task<ErrorOr<TValue>> ElseDoAsync(Func<List<Error>, Task> action)
    {
        if (!IsError)
        {
            return this;
        }

        await action(Errors).ConfigureAwait(false);

        return this;
    }

    /// <summary>
    /// If the state is error and the first error matches <paramref name="predicate"/>, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="predicate">The condition the first error must satisfy.</param>
    /// <param name="onError">The function to execute if the first error matches.</param>
    /// <returns>The result from calling <paramref name="onError"/> if the first error matches; otherwise the original <see cref="ErrorOr"/> instance.</returns>
    public ErrorOr<TValue> ElseIfFirst(Func<Error, bool> predicate, Func<List<Error>, ErrorOr<TValue>> onError)
    {
        if (!IsError || !predicate(FirstError))
        {
            return this;
        }

        return onError(Errors);
    }

    /// <summary>
    /// If the state is error and the first error is of type <paramref name="type"/>, the provided function <paramref name="onError"/> is executed and its result is returned.
    /// </summary>
    /// <param name="type">The type the first error must have.</param>
    /// <param name="onError">The function to execute if the first error matches.</param>
    /// <returns>The result from calling <paramref name="onError"/> if the first error matches; otherwise the original <see cref="ErrorOr"/> instance.</returns>
    public ErrorOr<TValue> ElseIfFirst(ErrorType type, Func<List<Error>, ErrorOr<TValue>> onError) =>
        ElseIfFirst(error => error.Type == type, onError);

    /// <summary>
    /// If the state is error and the first error matches <paramref name="predicate"/>, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="predicate">The condition the first error must satisfy.</param>
    /// <param name="onError">The function to execute if the first error matches.</param>
    /// <returns>The result from calling <paramref name="onError"/> if the first error matches; otherwise the original <see cref="ErrorOr"/> instance.</returns>
    public async Task<ErrorOr<TValue>> ElseIfFirstAsync(Func<Error, bool> predicate, Func<List<Error>, Task<ErrorOr<TValue>>> onError)
    {
        if (!IsError || !predicate(FirstError))
        {
            return this;
        }

        return await onError(Errors).ConfigureAwait(false);
    }

    /// <summary>
    /// If the state is error and the first error is of type <paramref name="type"/>, the provided function <paramref name="onError"/> is executed asynchronously and its result is returned.
    /// </summary>
    /// <param name="type">The type the first error must have.</param>
    /// <param name="onError">The function to execute if the first error matches.</param>
    /// <returns>The result from calling <paramref name="onError"/> if the first error matches; otherwise the original <see cref="ErrorOr"/> instance.</returns>
    public Task<ErrorOr<TValue>> ElseIfFirstAsync(ErrorType type, Func<List<Error>, Task<ErrorOr<TValue>>> onError) =>
        ElseIfFirstAsync(error => error.Type == type, onError);
}

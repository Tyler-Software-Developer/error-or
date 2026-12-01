namespace TylerSoftware.ErrorOr;

public readonly partial record struct ErrorOr<TValue> : IErrorOr<TValue>
{
    /// <summary>
    /// Invokes <paramref name="action"/> with this result, whether it is a value or errors.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    /// <returns>The original <see cref="ErrorOr"/> instance.</returns>
    public ErrorOr<TValue> AlwaysDo(Action<ErrorOr<TValue>> action)
    {
        action(this);

        return this;
    }

    /// <summary>
    /// Invokes <paramref name="action"/> asynchronously with this result, whether it is a value or errors.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    /// <returns>The original <see cref="ErrorOr"/> instance.</returns>
    public async Task<ErrorOr<TValue>> AlwaysDoAsync(Func<ErrorOr<TValue>, Task> action)
    {
        await action(this).ConfigureAwait(false);

        return this;
    }
}

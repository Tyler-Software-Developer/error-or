namespace TylerSoftware.ErrorOr;

public static partial class ErrorOrExtensions
{
    /// <summary>
    /// Invokes <paramref name="action"/> with the awaited result, whether it is a value or errors.
    /// </summary>
    /// <typeparam name="TValue">The type of the underlying value in the <paramref name="errorOr"/>.</typeparam>
    /// <param name="errorOr">The <see cref="ErrorOr"/> instance.</param>
    /// <param name="action">The action to execute.</param>
    /// <returns>The original <paramref name="errorOr"/>.</returns>
    public static async Task<ErrorOr<TValue>> AlwaysDo<TValue>(this Task<ErrorOr<TValue>> errorOr, Action<ErrorOr<TValue>> action)
    {
        var result = await errorOr.ConfigureAwait(false);

        return result.AlwaysDo(action);
    }

    /// <summary>
    /// Invokes <paramref name="action"/> asynchronously with the awaited result, whether it is a value or errors.
    /// </summary>
    /// <typeparam name="TValue">The type of the underlying value in the <paramref name="errorOr"/>.</typeparam>
    /// <param name="errorOr">The <see cref="ErrorOr"/> instance.</param>
    /// <param name="action">The action to execute.</param>
    /// <returns>The original <paramref name="errorOr"/>.</returns>
    public static async Task<ErrorOr<TValue>> AlwaysDoAsync<TValue>(this Task<ErrorOr<TValue>> errorOr, Func<ErrorOr<TValue>, Task> action)
    {
        var result = await errorOr.ConfigureAwait(false);

        return await result.AlwaysDoAsync(action).ConfigureAwait(false);
    }
}

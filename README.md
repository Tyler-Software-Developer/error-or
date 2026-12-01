<div align="center">

<img src="assets/icon.png" alt="drawing" width="700px"/></br>

[![NuGet](https://img.shields.io/nuget/v/TylerSoftware.ErrorOr.svg)](https://www.nuget.org/packages/TylerSoftware.ErrorOr)

[![codecov](https://codecov.io/github/Tyler-Software-Developer/error-or/graph/badge.svg)](https://codecov.io/github/Tyler-Software-Developer/error-or)

[![GitHub Stars](https://img.shields.io/github/stars/Tyler-Software-Developer/error-or.svg)](https://github.com/Tyler-Software-Developer/error-or/stargazers) [![GitHub license](https://img.shields.io/github/license/Tyler-Software-Developer/error-or)](https://github.com/Tyler-Software-Developer/error-or/blob/main/LICENSE)

---

### A simple, fluent discriminated union of an error or a result.

`dotnet add package TylerSoftware.ErrorOr`

</div>

## Compatibility

| Target Framework  | Supported |
|-------------------|-----------|
| .NET Standard 2.0 (incl. .NET Framework 4.6.2+) | Yes |
| .NET 10.0         | Yes       |
| .NET 11.0         | Yes (adds [C# 15 union pattern matching](#c-15-union-pattern-matching)) |

> **.NET 8 support was dropped in v6.0.0** (and .NET 9 in v5.0.0); both are out of support. Projects still targeting .NET 8 or 9 keep working through the .NET Standard 2.0 assembly, but lose the `params ReadOnlySpan<T>` overloads of `Combine`, `CombineAll` and `AppendErrors` and collection-expression construction (`ErrorOr<int> r = [e1, e2];`). See the 6.0.0 entry in the CHANGELOG.

**Features:**
- Full AOT (Ahead-of-Time) compilation support
- Trimming compatible
- Source Link enabled for debugging
- Symbol packages available

- [Give it a star ⭐!](#give-it-a-star-)
- [Getting Started 🏃](#getting-started-)
  - [Replace throwing exceptions with `ErrorOr<T>`](#replace-throwing-exceptions-with-errorort)
  - [Support For Multiple Errors](#support-for-multiple-errors)
  - [Various Functional Methods and Extension Methods](#various-functional-methods-and-extension-methods)
    - [Real world example](#real-world-example)
    - [Simple Example with intermediate steps](#simple-example-with-intermediate-steps)
      - [No Failure](#no-failure)
      - [Failure](#failure)
- [Creating an `ErrorOr` instance](#creating-an-erroror-instance)
  - [Using implicit conversion](#using-implicit-conversion)
  - [Using The `ErrorOrFactory`](#using-the-errororfactory)
  - [Using The `ToErrorOr` Extension Method](#using-the-toerroror-extension-method)
  - [Using The `ToErrorOrAsync` Extension Method](#using-the-toerrororasync-extension-method)
- [C# 15 union pattern matching](#c-15-union-pattern-matching)
- [Properties](#properties)
  - [`IsError`](#iserror)
  - [`IsSuccess`](#issuccess)
  - [`Value`](#value)
  - [`Errors`](#errors)
  - [`FirstError`](#firsterror)
  - [`ErrorsOrEmptyList`](#errorsoremptylist)
  - [`ValueObject`](#valueobject)
- [Methods](#methods)
  - [`Match`](#match)
    - [`Match`](#match-1)
    - [`MatchAsync`](#matchasync)
    - [`MatchFirst`](#matchfirst)
    - [`MatchFirstAsync`](#matchfirstasync)
  - [`Switch`](#switch)
    - [`Switch`](#switch-1)
    - [`SwitchAsync`](#switchasync)
    - [`SwitchFirst`](#switchfirst)
    - [`SwitchFirstAsync`](#switchfirstasync)
  - [`Then`](#then)
    - [`Then`](#then-1)
    - [`ThenAsync`](#thenasync)
    - [`ThenDo` and `ThenDoAsync`](#thendo-and-thendoasync)
    - [`ThenEnsure` and `ThenEnsureAsync`](#thenensure-and-thenensureasync)
    - [`ThenGuard` and `ThenGuardAsync`](#thenguard-and-thenguardasync)
    - [Mixing `Then`, `ThenDo`, `ThenAsync`, `ThenDoAsync`](#mixing-then-thendo-thenasync-thendoasync)
  - [`FailIf`](#failif)
  - [`Else`](#else)
    - [`Else`](#else-1)
    - [`ElseAsync`](#elseasync)
    - [`ElseDo` and `ElseDoAsync`](#elsedo-and-elsedoasync)
    - [`ElseIfFirst` and `ElseIfFirstAsync`](#elseiffirst-and-elseiffirstasync)
  - [`AlwaysDo` and `AlwaysDoAsync`](#alwaysdo-and-alwaysdoasync)
- [Mixing Features (`Then`, `FailIf`, `Else`, `Switch`, `Match`)](#mixing-features-then-failif-else-switch-match)
- [Error Aggregation](#error-aggregation)
  - [`Combine` and `CombineAll`](#combine-and-combineall)
  - [`AppendErrors`](#appenderrors)
- [Recording (`GetRecording`)](#recording-getrecording)
- [Error Types](#error-types)
  - [Built in error types](#built-in-error-types)
  - [Custom error types](#custom-error-types)
- [Built in result types (`Result.Success`, ..)](#built-in-result-types-resultsuccess-)
- [Organizing Errors](#organizing-errors)
- [Mediator + FluentValidation + `ErrorOr` 🤝](#mediator--fluentvalidation--erroror-)
- [Contribution 🤲](#contribution-)
- [Credits 🙏](#credits-)
- [License 🪪](#license-)

# Give it a star ⭐!

Loving it? Show your support by giving this project a star!

# Getting Started 🏃

## Replace throwing exceptions with `ErrorOr<T>`

This 👇

```cs
public float Divide(int a, int b)
{
    if (b == 0)
    {
        throw new Exception("Cannot divide by zero");
    }

    return a / b;
}

try
{
    var result = Divide(4, 2);
    Console.WriteLine(result * 2); // 4
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
    return;
}
```

Turns into this 👇

```cs
public ErrorOr<float> Divide(int a, int b)
{
    if (b == 0)
    {
        return Error.Unexpected(description: "Cannot divide by zero");
    }

    return a / b;
}

var result = Divide(4, 2);

if (result.IsError)
{
    Console.WriteLine(result.FirstError.Description);
    return;
}

Console.WriteLine(result.Value * 2); // 4
```

Or, using [Then](#then--thenasync)/[Else](#else--elseasync) and [Switch](#switch--switchasync)/[Match](#match--matchasync), you can do this 👇

```cs

Divide(4, 2)
    .Then(val => val * 2)
    .SwitchFirst(
        onValue: Console.WriteLine, // 4
        onFirstError: error => Console.WriteLine(error.Description));
```

## Support For Multiple Errors

Internally, the `ErrorOr` object has a list of `Error`s, so if you have multiple errors, you don't need to compromise and have only the first one.

```cs
public class User(string _name)
{
    public static ErrorOr<User> Create(string name)
    {
        List<Error> errors = [];

        if (name.Length < 2)
        {
            errors.Add(Error.Validation(description: "Name is too short"));
        }

        if (name.Length > 100)
        {
            errors.Add(Error.Validation(description: "Name is too long"));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add(Error.Validation(description: "Name cannot be empty or whitespace only"));
        }

        if (errors.Count > 0)
        {
            return errors;
        }

        return new User(name);
    }
}
```

## Various Functional Methods and Extension Methods

The `ErrorOr` object has a variety of methods that allow you to work with it in a functional way.

This allows you to chain methods together, and handle the result in a clean and concise way.

### Real world example

```cs
return await _userRepository.GetByIdAsync(id)
    .Then(user => user.IncrementAge()
        .Then(success => user)
        .Else(errors => Error.Unexpected("Not expected to fail")))
    .FailIf(user => !user.IsOverAge(18), UserErrors.UnderAge)
    .ThenDo(user => _logger.LogInformation($"User {user.Id} incremented age to {user.Age}"))
    .ThenAsync(user => _userRepository.UpdateAsync(user))
    .Match(
        _ => NoContent(),
        errors => errors.ToActionResult());
```

### Simple Example with intermediate steps

#### No Failure

```cs
ErrorOr<string> foo = await "2".ToErrorOr()
    .Then(int.Parse) // 2
    .FailIf(val => val > 2, Error.Validation(description: $"{val} is too big") // 2
    .ThenDoAsync(Task.Delay) // Sleep for 2 milliseconds
    .ThenDo(val => Console.WriteLine($"Finished waiting {val} milliseconds.")) // Finished waiting 2 milliseconds.
    .ThenAsync(val => Task.FromResult(val * 2)) // 4
    .Then(val => $"The result is {val}") // "The result is 4"
    .Else(errors => Error.Unexpected(description: "Yikes")) // "The result is 4"
    .MatchFirst(
        value => value, // "The result is 4"
        firstError => $"An error occurred: {firstError.Description}");
```

#### Failure

```cs
ErrorOr<string> foo = await "5".ToErrorOr()
    .Then(int.Parse) // 5
    .FailIf(val => val > 2, Error.Validation(description: $"{val} is too big") // Error.Validation()
    .ThenDoAsync(Task.Delay) // Error.Validation()
    .ThenDo(val => Console.WriteLine($"Finished waiting {val} milliseconds.")) // Error.Validation()
    .ThenAsync(val => Task.FromResult(val * 2)) // Error.Validation()
    .Then(val => $"The result is {val}") // Error.Validation()
    .Else(errors => Error.Unexpected(description: "Yikes")) // Error.Unexpected()
    .MatchFirst(
        value => value,
        firstError => $"An error occurred: {firstError.Description}"); // An error occurred: Yikes
```


# Creating an `ErrorOr` instance

## Using implicit conversion

There are implicit converters from `TResult`, `Error`, `List<Error>` to `ErrorOr<TResult>`

```cs
ErrorOr<int> result = 5;
ErrorOr<int> result = Error.Unexpected();
ErrorOr<int> result = [Error.Validation(), Error.Validation()];
```

```cs
public ErrorOr<int> IntToErrorOr()
{
    return 5;
}
```

```cs
public ErrorOr<int> SingleErrorToErrorOr()
{
    return Error.Unexpected();
}
```

```cs
public ErrorOr<int> MultipleErrorsToErrorOr()
{
    return [
        Error.Validation(description: "Invalid Name"),
        Error.Validation(description: "Invalid Last Name")
    ];
}
```

## Using The `ErrorOrFactory`

```cs
ErrorOr<int> result = ErrorOrFactory.From(5);
ErrorOr<int> result = ErrorOrFactory.From<int>(Error.Unexpected());
ErrorOr<int> result = ErrorOrFactory.From<int>([Error.Validation(), Error.Validation()]);
```

```cs
public ErrorOr<int> GetValue()
{
    return ErrorOrFactory.From(5);
}
```

```cs
public ErrorOr<int> SingleErrorToErrorOr()
{
    return ErrorOrFactory.From<int>(Error.Unexpected());
}
```

```cs
public ErrorOr<int> MultipleErrorsToErrorOr()
{
    return ErrorOrFactory.From([
        Error.Validation(description: "Invalid Name"),
        Error.Validation(description: "Invalid Last Name")
    ]);
}
```

## Using The `ToErrorOr` Extension Method

```cs
ErrorOr<int> result = 5.ToErrorOr();
ErrorOr<int> result = Error.Unexpected().ToErrorOr<int>();
ErrorOr<int> result = new[] { Error.Validation(), Error.Validation() }.ToErrorOr<int>();
```

## Using The `ToErrorOrAsync` Extension Method

`ToErrorOrAsync` converts an asynchronous operation directly to `Task<ErrorOr<T>>`, enabling fluent chaining with async database calls, API requests, and other async operations.

```cs
// Convert async result to ErrorOr and chain operations
ErrorOr<User> result = await userRepository.GetByIdAsync(id)
    .ToErrorOrAsync()
    .FailIf(user => user is null, UserErrors.NotFound)
    .Then(user => user!);
```

```cs
// Chain multiple async operations fluently
ErrorOr<OrderResult> result = await orderService.GetOrderAsync(orderId)
    .ToErrorOrAsync()
    .FailIf(order => order.Status == "Cancelled", OrderErrors.AlreadyCancelled)
    .ThenAsync(order => paymentService.ProcessAsync(order));
```

# C# 15 union pattern matching

On `net11.0`, `ErrorOr<TValue>` is a C# 15 [custom union](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union#union-member-providers) with two cases: `TValue` and `Failure` (in `TylerSoftware.ErrorOr.Errors`). The compiler checks that a `switch` handles both.

```cs
IResult response = result switch
{
    User user => Results.Ok(user),
    Failure { First.Type: ErrorType.NotFound } => Results.NotFound(),
    Failure failure => Results.BadRequest(failure.All),
};
```

- `Failure.First` is the first error; `Failure.All` is every error, as an `IReadOnlyList<Error>`.
- Add a `null` arm when `TValue` is a reference type or a nullable value type (`int?`) and a `default(ErrorOr<TValue>)` can reach the switch. A default `ErrorOr<int>` holds `0` and matches the `int` arm.
- Existing property patterns such as `result is { IsError: true }` still apply to the `ErrorOr` itself.
- If `TValue` can itself hold a `Failure` (for example, `object`), use `IsError` to tell the states apart.
- `Match`, `Switch` and the fluent methods are unchanged and remain available on every target.

# Properties

## `IsError`

```cs
ErrorOr<int> result = User.Create();

if (result.IsError)
{
    // the result contains one or more errors
}
```

## `IsSuccess`

`IsSuccess` is the inverse of `IsError`. It is available on both `ErrorOr<T>` and the `IErrorOr` interface.

```cs
ErrorOr<int> result = User.Create();

if (result.IsSuccess)
{
    Console.WriteLine(result.Value);
}
```

## `Value`

```cs
ErrorOr<int> result = User.Create();

if (!result.IsError) // the result contains a value
{
    Console.WriteLine(result.Value);
}
```

## `Errors`

```cs
ErrorOr<int> result = User.Create();

if (result.IsError)
{
    result.Errors // contains the list of errors that occurred
        .ForEach(error => Console.WriteLine(error.Description));
}
```

## `FirstError`

```cs
ErrorOr<int> result = User.Create();

if (result.IsError)
{
    var firstError = result.FirstError; // only the first error that occurred
    Console.WriteLine(firstError == result.Errors[0]); // true
}
```

## `ErrorsOrEmptyList`

```cs
ErrorOr<int> result = User.Create();

if (result.IsError)
{
    result.ErrorsOrEmptyList // List<Error> { /* one or more errors */  }
    return;
}

result.ErrorsOrEmptyList // List<Error> { }
```

## `ValueObject`

The `ValueObject` property is available on the `IErrorOr` interface and provides access to the underlying value as an `object`. This is useful for logging, serialization, or other scenarios where you need to access the value without knowing the generic type at compile time.

```cs
IErrorOr result = GetSomeResult();

if (!result.IsError)
{
    logger.Log(result.ValueObject); // Access value without knowing the generic type
}
```

```cs
// Useful in generic logging or serialization scenarios
void LogResult(IErrorOr result)
{
    if (result.IsError)
    {
        logger.LogError("Operation failed with {ErrorCount} errors", result.Errors!.Count);
    }
    else
    {
        logger.LogInformation("Operation succeeded with value: {Value}", result.ValueObject);
    }
}
```

# Methods

## `Match`

The `Match` method receives two functions, `onValue` and `onError`, `onValue` will be invoked if the result is success, and `onError` is invoked if the result is an error.

### `Match`

```cs
string foo = result.Match(
    value => value,
    errors => $"{errors.Count} errors occurred.");
```

### `MatchAsync`

```cs
string foo = await result.MatchAsync(
    value => Task.FromResult(value),
    errors => Task.FromResult($"{errors.Count} errors occurred."));
```

### `MatchFirst`

The `MatchFirst` method receives two functions, `onValue` and `onError`, `onValue` will be invoked if the result is success, and `onError` is invoked if the result is an error.

Unlike `Match`, if the state is error, `MatchFirst`'s `onError` function receives only the first error that occurred, not the entire list of errors.


```cs
string foo = result.MatchFirst(
    value => value,
    firstError => firstError.Description);
```

### `MatchFirstAsync`

```cs
string foo = await result.MatchFirstAsync(
    value => Task.FromResult(value),
    firstError => Task.FromResult(firstError.Description));
```

## `Switch`

The `Switch` method receives two actions, `onValue` and `onError`, `onValue` will be invoked if the result is success, and `onError` is invoked if the result is an error.

### `Switch`

```cs
result.Switch(
    value => Console.WriteLine(value),
    errors => Console.WriteLine($"{errors.Count} errors occurred."));
```

### `SwitchAsync`

```cs
await result.SwitchAsync(
    value => { Console.WriteLine(value); return Task.CompletedTask; },
    errors => { Console.WriteLine($"{errors.Count} errors occurred."); return Task.CompletedTask; });
```

### `SwitchFirst`

The `SwitchFirst` method receives two actions, `onValue` and `onError`, `onValue` will be invoked if the result is success, and `onError` is invoked if the result is an error.

Unlike `Switch`, if the state is error, `SwitchFirst`'s `onError` function receives only the first error that occurred, not the entire list of errors.

```cs
result.SwitchFirst(
    value => Console.WriteLine(value),
    firstError => Console.WriteLine(firstError.Description));
```

###  `SwitchFirstAsync`

```cs
await result.SwitchFirstAsync(
    value => { Console.WriteLine(value); return Task.CompletedTask; },
    firstError => { Console.WriteLine(firstError.Description); return Task.CompletedTask; });
```

## `Then`

### `Then`

`Then` receives a function, and invokes it only if the result is not an error.

```cs
ErrorOr<int> foo = result
    .Then(val => val * 2);
```

Multiple `Then` methods can be chained together.

```cs
ErrorOr<string> foo = result
    .Then(val => val * 2)
    .Then(val => $"The result is {val}");
```

If any of the methods return an error, the chain will break and the errors will be returned.

```cs
ErrorOr<int> Foo() => Error.Unexpected();

ErrorOr<string> foo = result
    .Then(val => val * 2)
    .Then(_ => GetAnError())
    .Then(val => $"The result is {val}") // this function will not be invoked
    .Then(val => $"The result is {val}"); // this function will not be invoked
```

### `ThenAsync`

`ThenAsync` receives an asynchronous function, and invokes it only if the result is not an error.

```cs
ErrorOr<string> foo = await result
    .ThenAsync(val => DoSomethingAsync(val))
    .ThenAsync(val => DoSomethingElseAsync($"The result is {val}"));
```

### `ThenDo` and `ThenDoAsync`

`ThenDo` and `ThenDoAsync` are similar to `Then` and `ThenAsync`, but instead of invoking a function that returns a value, they invoke an action.

```cs
ErrorOr<string> foo = result
    .ThenDo(val => Console.WriteLine(val))
    .ThenDo(val => Console.WriteLine($"The result is {val}"));
```

```cs
ErrorOr<string> foo = await result
    .ThenDoAsync(val => Task.Delay(val))
    .ThenDo(val => Console.WriteLine($"Finsihed waiting {val} seconds."))
    .ThenDoAsync(val => Task.FromResult(val * 2))
    .ThenDo(val => $"The result is {val}");
```

### `ThenEnsure` and `ThenEnsureAsync`

`ThenEnsure` runs a validation function that returns an `ErrorOr<T>`. If the function returns errors, the chain fails with those errors; otherwise the **original** value is preserved (unlike `Then`, which replaces the value with the function's result).

```cs
ErrorOr<User> result = user
    .ThenEnsure(u => u.Age >= 18 ? u : Error.Validation("User.UnderAge", "User must be 18 or older"))
    .ThenEnsure(u => u.HasEmail ? u : Error.Validation("User.NoEmail", "User must have an email"));
// On success, result.Value is still the original user.
```

`ThenEnsureAsync` is the asynchronous variant, and `Task<ErrorOr<T>>` extension overloads are provided for chaining.

```cs
ErrorOr<User> result = await user
    .ThenEnsureAsync(u => _repository.IsUniqueAsync(u.Email)
        .ToErrorOrAsync()
        .Then(isUnique => isUnique ? u : Error.Conflict("User.DuplicateEmail", "Email already in use")));
```

### `ThenGuard` and `ThenGuardAsync`

Like `ThenEnsure`, but the function may return a **different** value type, which is discarded. Use it for side-effecting steps that can fail, such as writing to a cache.

```cs
// cache.Set returns ErrorOr<Success>
ErrorOr<User> user = repository.GetById(id)
    .ThenGuard(cache.Set);

ErrorOr<string> name = await repository.GetByIdAsync(id)
    .ThenGuardAsync(cache.SetAsync)
    .Then(u => u.Name);
```

### Mixing `Then`, `ThenDo`, `ThenAsync`, `ThenDoAsync`

You can mix and match `Then`, `ThenDo`, `ThenAsync`, `ThenDoAsync` methods.

```cs
ErrorOr<string> foo = await result
    .ThenDoAsync(val => Task.Delay(val))
    .Then(val => val * 2)
    .ThenAsync(val => DoSomethingAsync(val))
    .ThenDo(val => Console.WriteLine($"Finsihed waiting {val} seconds."))
    .ThenAsync(val => Task.FromResult(val * 2))
    .Then(val => $"The result is {val}");
```

## `FailIf`

`FailIf` receives a predicate and an error. If the predicate is true, `FailIf` will return the error. Otherwise, it will return the value of the result.

```cs
ErrorOr<int> foo = result
    .FailIf(val => val > 2, Error.Validation(description: $"{val} is too big"));
```

Once an error is returned, the chain will break and the error will be returned.

```cs
var result = "2".ToErrorOr()
    .Then(int.Parse) // 2
    .FailIf(val => val > 1, Error.Validation(description: $"{val} is too big") // validation error
    .Then(num => num * 2) // this function will not be invoked
    .Then(num => num * 2) // this function will not be invoked
```

## `Else`

`Else` receives a value or a function. If the result is an error, `Else` will return the value or invoke the function. Otherwise, it will return the value of the result.

### `Else`

```cs
ErrorOr<string> foo = result
    .Else("fallback value");
```

```cs
ErrorOr<string> foo = result
    .Else(errors => $"{errors.Count} errors occurred.");
```

### `ElseAsync`

```cs
ErrorOr<string> foo = await result
    .ElseAsync(Task.FromResult("fallback value"));
```

```cs
ErrorOr<string> foo = await result
    .ElseAsync(errors => Task.FromResult($"{errors.Count} errors occurred."));
```

### `ElseDo` and `ElseDoAsync`

`ElseDo` and `ElseDoAsync` are similar to `Else` and `ElseAsync`, but instead of transforming the error to a value, they execute a side effect and return the original `ErrorOr`. This is useful for logging, metrics, or other side effects when an error occurs.

```cs
ErrorOr<int> result = GetResult()
    .ThenDo(val => Console.WriteLine($"Success: {val}"))
    .ElseDo(errors => Console.WriteLine($"Failed with {errors.Count} errors"));
```

```cs
// Log errors without recovering
ErrorOr<User> user = await GetUserAsync()
    .ElseDo(errors => _logger.LogWarning("Failed to get user: {Errors}", errors))
    .ElseDoAsync(errors => _metrics.RecordFailureAsync("GetUser", errors.Count));
```

```cs
// Chain with other methods
ErrorOr<int> result = await GetValueAsync()
    .ThenDo(val => Console.WriteLine($"Got value: {val}"))
    .ElseDo(errors => Console.WriteLine($"Error occurred"))
    .Then(val => val * 2)
    .ElseDoAsync(errors => LogErrorsAsync(errors));
```

### `ElseIfFirst` and `ElseIfFirstAsync`

Recover only when the **first** error matches, by type or predicate. Any other error passes through unchanged.

```cs
ErrorOr<User> user = await users.GetByIdAsync(id)
    .ElseIfFirstAsync(ErrorType.NotFound, _ => users.CreateAsync(id));

ErrorOr<int> value = result
    .ElseIfFirst(e => e.Code == "Cache.Miss", _ => LoadFromDatabase());
```

## `AlwaysDo` and `AlwaysDoAsync`

Run a side effect on both success and error without breaking the chain, for example logging or metrics. The result is returned unchanged.

```cs
ErrorOr<Order> order = await orders.PlaceAsync(request)
    .AlwaysDo(r => metrics.Record("orders.place", r.IsError));
```

# Mixing Features (`Then`, `FailIf`, `Else`, `Switch`, `Match`)

You can mix `Then`, `FailIf`, `Else`, `Switch` and `Match` methods together.

```cs
ErrorOr<string> foo = await result
    .ThenDoAsync(val => Task.Delay(val))
    .FailIf(val => val > 2, Error.Validation(description: $"{val} is too big"))
    .ThenDo(val => Console.WriteLine($"Finished waiting {val} seconds."))
    .ThenAsync(val => Task.FromResult(val * 2))
    .Then(val => $"The result is {val}")
    .Else(errors => Error.Unexpected())
    .MatchFirst(
        value => value,
        firstError => $"An error occurred: {firstError.Description}");
```

# Error Aggregation

When working with multiple `ErrorOr` instances, you may need to combine them or aggregate errors from multiple operations.

## `Combine` and `CombineAll`

`Combine` takes multiple `ErrorOr<T>` instances and returns either the first success value or all errors combined.

```cs
ErrorOr<int> result1 = 1;
ErrorOr<int> result2 = Error.Validation("Error 1");
ErrorOr<int> result3 = Error.Validation("Error 2");

// Returns first success value, or all errors if all fail
ErrorOr<int> combined = ErrorOrExtensions.Combine(result1, result2, result3);
// combined.Value == 1
```

```cs
ErrorOr<int> result1 = Error.Validation("Error 1");
ErrorOr<int> result2 = Error.Validation("Error 2");

ErrorOr<int> combined = ErrorOrExtensions.Combine(result1, result2);
// combined.Errors contains both errors
```

`CombineAll` returns all values as a list if all succeed, or all errors if any fail.

```cs
ErrorOr<int> result1 = 1;
ErrorOr<int> result2 = 2;
ErrorOr<int> result3 = 3;

ErrorOr<List<int>> combined = ErrorOrExtensions.CombineAll(result1, result2, result3);
// combined.Value == [1, 2, 3]
```

```cs
ErrorOr<int> result1 = 1;
ErrorOr<int> result2 = Error.Validation("Error 1");
ErrorOr<int> result3 = Error.Validation("Error 2");

ErrorOr<List<int>> combined = ErrorOrExtensions.CombineAll(result1, result2, result3);
// combined.Errors contains both errors (not result1's value)
```

## `AppendErrors`

`AppendErrors` adds additional errors to an existing `ErrorOr` instance.

```cs
ErrorOr<int> result = Error.Validation("First error");

ErrorOr<int> withMoreErrors = result.AppendErrors(
    Error.Validation("Second error"),
    Error.Validation("Third error"));
// withMoreErrors.Errors contains all three errors
```

```cs
// If the result is a success, AppendErrors converts it to an error state
ErrorOr<int> result = 42;

ErrorOr<int> withErrors = result.AppendErrors(Error.Validation("Oops"));
// withErrors.IsError == true
// withErrors.Errors contains the validation error
```

# Recording (`GetRecording`)

`GetRecording` produces a loggable/serializable representation of an `ErrorOr` without the caller needing to know the underlying value type. You provide an `IRecordingSerializer<TOutput>` that knows how to serialize either the value or the list of errors, and `GetRecording` invokes the correct one based on state.

This is available on `ErrorOr<T>` and via the `IRecordable` interface (which `IErrorOr` implements), making it convenient for cross-cutting concerns like logging and auditing.

```cs
public sealed class JsonRecordingSerializer : IRecordingSerializer<string>
{
    public string SerializeValue<TValue>(TValue value) =>
        JsonSerializer.Serialize(value);

    public string SerializeErrors(List<Error> errors) =>
        JsonSerializer.Serialize(errors.ConvertAll(e => new { e.Code, e.Description }));
}
```

```cs
ErrorOr<User> result = await GetUserAsync();

// Serializes the value when successful, or the errors when not.
string recording = result.GetRecording(new JsonRecordingSerializer());

// Works through the type-less interface too:
IRecordable recordable = result;
string sameRecording = recordable.GetRecording(new JsonRecordingSerializer());
```

# Error Types

Each `Error` instance has a `Type` property, which is an enum value that represents the type of the error.

## Built in error types

The following error types are built in:

```cs
public enum ErrorType
{
    Failure,
    Unexpected,
    Validation,
    Conflict,
    NotFound,
    Unauthorized,
    Forbidden,
}
```

Each error type has a static method that creates an error of that type. For example:

```cs
var error = Error.NotFound();
```

optionally, you can pass a code, description and metadata to the error:

```cs
var error = Error.Unexpected(
    code: "User.ShouldNeverHappen",
    description: "A user error that should never happen",
    metadata: new Dictionary<string, object>
    {
        { "user", user },
    });
```
The `ErrorType` enum is a good way to categorize errors.

## Custom error types

You can create your own error types if you would like to categorize your errors differently.

A custom error type can be created with the `Custom` static method

```cs
public static class MyErrorTypes
{
    public const int ShouldNeverHappen = 12;
}

var error = Error.Custom(
    type: MyErrorTypes.ShouldNeverHappen,
    code: "User.ShouldNeverHappen",
    description: "A user error that should never happen");
```

You can use the `Error.NumericType` method to retrieve the numeric type of the error.

```cs
var errorMessage = Error.NumericType switch
{
    MyErrorType.ShouldNeverHappen => "Consider replacing dev team",
    _ => "An unknown error occurred.",
};
```

# Built in result types (`Result.Success`, ..)

There are a few built in result types:

```cs
ErrorOr<Success> result = Result.Success;
ErrorOr<Created> result = Result.Created;
ErrorOr<Updated> result = Result.Updated;
ErrorOr<Deleted> result = Result.Deleted;
```

Which can be used as following

```cs
ErrorOr<Deleted> DeleteUser(Guid id)
{
    var user = await _userRepository.GetByIdAsync(id);
    if (user is null)
    {
        return Error.NotFound(description: "User not found.");
    }

    await _userRepository.DeleteAsync(user);
    return Result.Deleted;
}
```

# Organizing Errors

A nice approach, is creating a static class with the expected errors. For example:

```cs
public static partial class DivisionErrors
{
    public static Error CannotDivideByZero = Error.Unexpected(
        code: "Division.CannotDivideByZero",
        description: "Cannot divide by zero.");
}
```

Which can later be used as following 👇

```cs
public ErrorOr<float> Divide(int a, int b)
{
    if (b == 0)
    {
        return DivisionErrors.CannotDivideByZero;
    }

    return a / b;
}
```

# [Mediator](https://github.com/jbogard/MediatR) + [FluentValidation](https://github.com/FluentValidation/FluentValidation) + `ErrorOr` 🤝

A common approach when using `MediatR` is to use `FluentValidation` to validate the request before it reaches the handler.

Usually, the validation is done using a `Behavior` that throws an exception if the request is invalid.

Using `ErrorOr`, we can create a `Behavior` that returns an error instead of throwing an exception.

This plays nicely when the project uses `ErrorOr`, as the layer invoking the `Mediator`, similar to other components in the project, simply receives an `ErrorOr` and can handle it accordingly.

Here is an example of a `Behavior` that validates the request and returns an error if it's invalid 👇

```cs
public class ValidationBehavior<TRequest, TResponse>(IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
        where TResponse : IErrorOr
{
    private readonly IValidator<TRequest>? _validator = validator;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validator is null)
        {
            return await next();
        }

        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (validationResult.IsValid)
        {
            return await next();
        }

        var errors = validationResult.Errors
            .ConvertAll(error => Error.Validation(
                code: error.PropertyName,
                description: error.ErrorMessage));

        return (dynamic)errors;
    }
}
```

# Contribution 🤲

If you have any questions, comments, or suggestions, please open an issue or create a pull request 🙂

# Credits 🙏

- [OneOf](https://github.com/mcintyre321/OneOf/tree/master/OneOf) - An awesome library which provides F# style discriminated unions behavior for C#

# License 🪪

This project is licensed under the terms of the [MIT](https://github.com/Tyler-Software-Developer/error-or/blob/main/LICENSE) license.

---

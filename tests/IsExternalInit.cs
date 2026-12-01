#if NETFRAMEWORK
#pragma warning disable SA1649 // File name should match first type name
namespace System.Runtime.CompilerServices;

// Polyfill so the tests' records compile on .NET Framework.
internal static class IsExternalInit;
#endif

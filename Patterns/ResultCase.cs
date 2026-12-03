#if NET11_0_OR_GREATER
namespace MonadicSharp;

/// <summary>A closed view of a result for exhaustive C# 15 pattern matching.</summary>
public closed class ResultCase<T>
{
    private ResultCase() { }

    /// <summary>A successful result with its value.</summary>
    public sealed class Success(T value) : ResultCase<T>
    {
        public T Value { get; } = value;
    }

    /// <summary>A failed result. The error can be null for a default-initialized result.</summary>
    public sealed class Failure(Error? error) : ResultCase<T>
    {
        public Error? Error { get; } = error;
    }
}
#endif

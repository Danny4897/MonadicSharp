#if NET11_0_OR_GREATER
namespace MonadicSharp;

/// <summary>A native union view for exhaustive C# 15 matching of an optional value.</summary>
public union OptionCase<T>(OptionCase<T>.Some, OptionCase<T>.None)
{
    public sealed record Some(T Value);

    public sealed class None
    {
        internal static None Instance { get; } = new();
        private None() { }
    }
}
#endif

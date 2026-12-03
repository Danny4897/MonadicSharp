#if NET11_0_OR_GREATER
namespace MonadicSharp;

/// <summary>A native C# 15 union view. The wrappers keep both sides distinct even when their types match.</summary>
public union EitherCase<TLeft, TRight>(EitherCase<TLeft, TRight>.Left, EitherCase<TLeft, TRight>.Right)
{
    public sealed record Left(TLeft Value);
    public sealed record Right(TRight Value);
}
#endif

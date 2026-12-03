#if NET11_0_OR_GREATER
#pragma warning error CS8509
#pragma warning error CS8655
namespace MonadicSharp.Tests;

public class CSharp15Tests
{
    [Fact]
    public void Result_CasesExposeValueOrOriginalError()
    {
        var error = Error.Create("Not found");
        Assert.Equal(42, Unwrap(Result.Success(42).ToCases()));
        Assert.Same(error, Unwrap(Result.Failure<int>(error).ToCases()));
        Assert.Null(Unwrap(default(Result<int>).ToCases()));

        static object? Unwrap(ResultCase<int> result) => result switch
        {
            ResultCase<int>.Success success => success.Value,
            ResultCase<int>.Failure failure => failure.Error
        };
    }

    [Fact]
    public void Option_CasesDistinguishNoneFromDefaultPayload()
    {
        Assert.Equal("some:0", Describe(Option.Some(0).ToCases()));
        Assert.Equal("none", Describe(Option<int>.None.ToCases()));
        Assert.Equal("none", Describe(default(Option<int>).ToCases()));

        static string Describe(OptionCase<int> value) => value switch
        {
            OptionCase<int>.Some some => $"some:{some.Value}",
            OptionCase<int>.None => "none",
            null => "uninitialized"
        };
    }

    [Fact]
    public void Either_CasesDistinguishBothSidesOfTheSameType()
    {
        Assert.Equal("L:42", Describe(Either<int, int>.FromLeft(42).ToCases()));
        Assert.Equal("R:42", Describe(Either<int, int>.FromRight(42).ToCases()));
        Assert.Equal("R:0", Describe(default(Either<int, int>).ToCases()));
        Assert.Equal("uninitialized", Describe(default));

        static string Describe(EitherCase<int, int> value) => value switch
        {
            EitherCase<int, int>.Left left => $"L:{left.Value}",
            EitherCase<int, int>.Right right => $"R:{right.Value}",
            null => "uninitialized"
        };
    }
}
#endif

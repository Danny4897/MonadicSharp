using FluentAssertions;
using MonadicSharp;

namespace MonadicSharp.Tests;

public class TryTests
{
    [Fact]
    public void Execute_returns_success_when_no_exception()
    {
        var result = Try.Execute(() => int.Parse("10"));
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(10);
    }

    [Fact]
    public void Execute_returns_failure_when_exception_thrown()
    {
        var result = Try.Execute(() => int.Parse("not-a-number"));
        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Exception);
    }

    [Fact]
    public async Task ExecuteAsync_returns_success_for_successful_task()
    {
        var result = await Try.ExecuteAsync(async () =>
        {
            await Task.Delay(1);
            return 42;
        });
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public async Task ExecuteAsync_returns_failure_when_task_throws()
    {
        var result = await Try.ExecuteAsync<int>(async () =>
        {
            await Task.Delay(1);
            throw new InvalidOperationException("async error");
        });
        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Be("async error");
    }

    [Fact]
    public void Execute_with_input_returns_success()
    {
        var result = Try.Execute("123", input => int.Parse(input));
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(123);
    }

    [Fact]
    public void Execute_with_input_returns_failure_on_exception()
    {
        var result = Try.Execute("abc", input => int.Parse(input));
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_with_input_returns_success()
    {
        var result = await Try.ExecuteAsync("5", async input =>
        {
            await Task.Delay(1);
            return int.Parse(input) * 2;
        });
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(10);
    }

    [Fact]
    public async Task ExecuteAsync_with_input_returns_failure_on_exception()
    {
        var result = await Try.ExecuteAsync<string, int>("bad", async input =>
        {
            await Task.Delay(1);
            return int.Parse(input);
        });
        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_with_token_forwards_the_callers_token()
    {
        using var source = new CancellationTokenSource();
        var result = await Try.ExecuteAsync(token =>
        {
            token.Should().Be(source.Token);
            return Task.FromResult(42);
        }, source.Token);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public async Task ExecuteAsync_with_token_does_not_start_if_already_canceled()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var started = false;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Try.ExecuteAsync(_ =>
            {
                started = true;
                return Task.FromResult(42);
            }, source.Token));

        started.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteAsync_with_token_preserves_cooperative_cancellation()
    {
        using var source = new CancellationTokenSource();
        var pending = Try.ExecuteAsync(async token =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return 42;
        }, source.Token);

        source.Cancel();

        var exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        exception.CancellationToken.Should().Be(source.Token);
        pending.IsCanceled.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_with_token_keeps_unrelated_cancellation_in_the_result()
    {
        using var source = new CancellationTokenSource();
        using var internalSource = new CancellationTokenSource();
        internalSource.Cancel();

        var result = await Try.ExecuteAsync(_ => Task.FromCanceled<int>(internalSource.Token), source.Token);

        result.IsFailure.Should().BeTrue();
        result.Error.Type.Should().Be(ErrorType.Exception);
    }

    [Fact]
    public async Task ExecuteAsync_with_token_keeps_regular_exceptions_in_the_result()
    {
        var result = await Try.ExecuteAsync(
            _ => Task.FromException<int>(new InvalidOperationException("operation failed")),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Message.Should().Be("operation failed");
    }

    [Fact]
    public async Task Existing_ExecuteAsync_keeps_its_cancellation_behavior()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        var result = await Try.ExecuteAsync(() => Task.FromCanceled<int>(source.Token));

        result.IsFailure.Should().BeTrue();
    }
}

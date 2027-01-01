using System.Reflection;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using xKsef.Api.Controllers;

namespace xKsef.Tests.Integration;

public sealed class SellerProfileIngressTests
{
    private static ResourceExecutingContext Context(Stream stream)
    {
        var http = new DefaultHttpContext(); http.Request.Method = "PUT"; http.Request.Protocol = "HTTP/1.1"; http.Request.Headers.TransferEncoding = "chunked"; http.Request.Body = stream;
        return new(new ActionContext(http, new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>(), new List<IValueProviderFactory>());
    }
    private static IOException ParserOverflow(int digit, int prefix)
    {
        var parser = typeof(KestrelServerOptions).Assembly.GetType("Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.Http1ChunkedEncodingMessageBody", throwOnError: true)!;
        var method = parser.GetMethod("CalculateChunkSize", BindingFlags.NonPublic | BindingFlags.Static)!;
        var invocation = Assert.Throws<TargetInvocationException>(() => method.Invoke(null, new object[] { digit, prefix }));
        var error = Assert.IsType<IOException>(invocation.InnerException); Assert.IsType<OverflowException>(error.InnerException); return error;
    }
    [Theory]
    [InlineData(408)] [InlineData(431)]
    public async Task KnownBodyTimeoutAndTrailerLimitKeepTheirPlatformStatus(int status)
    {
        var context = Context(new FailureBody(new Microsoft.AspNetCore.Http.BadHttpRequestException("Private platform detail", status)));
        await new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => throw new Exception("Binding must not run"));
        var result = Assert.IsType<ObjectResult>(context.Result); Assert.Equal(status, result.StatusCode); var problem = Assert.IsType<ProblemDetails>(result.Value);
        Assert.Equal(status, problem.Status); Assert.Equal("InvalidRequest", problem.Extensions["code"]); Assert.DoesNotContain("Private", problem.Title); await context.HttpContext.Request.Body.DisposeAsync();
    }
    [Theory]
    [InlineData('0', 134217728)] [InlineData('f', 134217728)] [InlineData('F', 268435455)] [InlineData('0', 268435456)]
    public async Task ActualPlatformChunkSizeOverflowIsAClientRejectionBeforeBinding(int digit, int prefix)
    {
        var error = ParserOverflow(digit, prefix); var context = Context(new FailureBody(error)); var next = false;
        await new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => { next = true; throw new Exception(); });
        Assert.False(next); var result = Assert.IsType<ObjectResult>(context.Result); Assert.Equal(400, result.StatusCode);
        var problem = Assert.IsType<ProblemDetails>(result.Value); Assert.Equal("InvalidRequest", problem.Extensions["code"]); Assert.DoesNotContain("chunk", problem.Title); Assert.Contains("application/problem+json", result.ContentTypes);
        await context.HttpContext.Request.Body.DisposeAsync();
    }
    [Theory]
    [InlineData("same-message")] [InlineData("same-message-inner")] [InlineData("reset")] [InlineData("aborted")] [InlineData("overflow")]
    public async Task LookalikeAndTransportExceptionsKeepTheirIdentity(string kind)
    {
        Exception error = kind switch { "same-message" => new IOException("Bad chunk size data."), "same-message-inner" => new IOException("Bad chunk size data.", new OverflowException()), "reset" => new ConnectionResetException("Synthetic reset"), "aborted" => new ConnectionAbortedException("Synthetic abort"), _ => new OverflowException("Application arithmetic failure") };
        var context = Context(new FailureBody(error)); var actual = await Record.ExceptionAsync(() => new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => throw new Exception()));
        Assert.Same(error, actual); Assert.Null(context.Result); await context.HttpContext.Request.Body.DisposeAsync();
    }
    [Fact]
    public async Task ActualParserExceptionFromDownstreamIsNotConvertedToIngressRejection()
    {
        var error = ParserOverflow('0', 134217728); var context = Context(new MemoryStream());
        Assert.Same(error, await Record.ExceptionAsync(() => new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => Task.FromException<ResourceExecutedContext>(error)))); Assert.Null(context.Result);
    }
    [Theory]
    [InlineData("canceled")] [InlineData("started")] [InlineData("http2")]
    public async Task ParserOriginDoesNotOverrideCancellationStartedResponseOrAnotherProtocol(string state)
    {
        var error = ParserOverflow('0', 134217728); var context = Context(new FailureBody(error));
        if (state == "canceled") context.HttpContext.RequestAborted = new CancellationToken(true);
        if (state == "started") context.HttpContext.Features.Set<IHttpResponseFeature>(new StartedResponse());
        if (state == "http2") context.HttpContext.Request.Protocol = "HTTP/2";
        Assert.Same(error, await Record.ExceptionAsync(() => new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => throw new Exception()))); Assert.Null(context.Result);
        await context.HttpContext.Request.Body.DisposeAsync();
    }
    [Fact]
    public async Task RequestAbortReachesThePendingBodyReadWithoutBecomingBadRequest()
    {
        using var cancel = new CancellationTokenSource(); var stream = new PendingBody(); var context = Context(stream); context.HttpContext.RequestAborted = cancel.Token;
        var run = new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => throw new Exception("Binding must not run"));
        await stream.Started.Task; cancel.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
        Assert.Equal(cancel.Token, stream.Observed); Assert.Null(context.Result); await context.HttpContext.Request.Body.DisposeAsync();
    }
    private sealed class FailureBody(Exception error) : MemoryStream
    {
        public override bool CanSeek => false;
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => ValueTask.FromException<int>(error);
    }
    private sealed class PendingBody : MemoryStream
    {
        public readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public CancellationToken Observed;
        public override bool CanSeek => false;
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) { Observed = cancellationToken; Started.SetResult(); await Task.Delay(Timeout.Infinite, cancellationToken); return 0; }
    }
    private sealed class StartedResponse : HttpResponseFeature { public override bool HasStarted => true; }
}

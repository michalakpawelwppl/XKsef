using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using xKsef.Api.Controllers;

namespace xKsef.Tests.Integration;

public sealed class SellerProfileFramingTests
{
    private static ResourceExecutingContext Context(Stream body)
    {
        var http = new DefaultHttpContext(); http.Request.Method = "PUT"; http.Request.Body = body;
        return new(new ActionContext(http, new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>(), new List<IValueProviderFactory>());
    }
    [Theory]
    [InlineData(400, "InvalidRequest")]
    [InlineData(413, "PayloadTooLarge")]
    public async Task KnownIngressFailureIsSanitizedBeforeBinding(int status, string code)
    {
        var context = Context(new FaultBody(new BadHttpRequestException("Internal parser detail must not escape", status)));
        var called = false;
        await new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => { called = true; throw new InvalidOperationException(); });
        Assert.False(called); var result = Assert.IsType<ObjectResult>(context.Result); Assert.Equal(status, result.StatusCode);
        var problem = Assert.IsType<ProblemDetails>(result.Value); Assert.Equal(code, problem.Extensions["code"]);
        Assert.DoesNotContain("Internal", problem.Title); Assert.Contains("application/problem+json", result.ContentTypes);
    }
    [Theory]
    [InlineData("io")]
    [InlineData("server")]
    [InlineData("cancel")]
    [InlineData("other")]
    public async Task UnknownIngressFailuresAreNotDisguisedAsClientRejections(string kind)
    {
        Exception error = kind switch { "io" => new IOException("Storage failure"), "server" => new BadHttpRequestException("Unexpected server failure", 500), "cancel" => new OperationCanceledException(), _ => new InvalidOperationException() };
        var context = Context(new FaultBody(error));
        Assert.Same(error, await Record.ExceptionAsync(() => new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => throw new Exception())));
        Assert.Null(context.Result);
    }
    [Fact]
    public async Task DownstreamBadRequestExceptionIsNotCaughtByTheIngressBoundary()
    {
        var context = Context(new MemoryStream()); var error = new BadHttpRequestException("Downstream error", 400);
        Assert.Same(error, await Record.ExceptionAsync(() => new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => throw error)));
        Assert.Null(context.Result);
    }
    private sealed class FaultBody(Exception error) : MemoryStream
    {
        public override bool CanSeek => false;
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => throw error;
    }
}

using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Api.Controllers;
using xKsef.Api.ExceptionHandlers;
using xKsef.Application.SalesInvoices.Operations;

namespace xKsef.Tests.Integration;

public sealed class SellerProfileRemediationTests
{
    [Theory]
    [InlineData("/api/tenant/seller-profile")]
    [InlineData("/api/tenant/seller-profile/")]
    public async Task KnownAuthorizationLockTimeoutIsAProfileConflict(string path)
    {
        using var services = new ServiceCollection().AddLogging().AddOptions().BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services }; context.Request.Path = path; context.Response.Body = new MemoryStream();
        Assert.True(await new SellerProfileExceptionHandler().TryHandleAsync(context, new SalesInvoiceOperationConflictException("ConcurrencyConflict"), default));
        Assert.Equal(409, context.Response.StatusCode); context.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal("SellerProfileLockUnavailable", json.RootElement.GetProperty("code").GetString());
        Assert.Equal("application/problem+json", context.Response.ContentType!.Split(';')[0]);
    }
    [Theory]
    [InlineData("UnexpectedOperationCode")]
    [InlineData("ResponseLostAfterCommit")]
    public async Task UnrecognizedFailuresAreNotConvertedToConfirmedRejections(string code)
    {
        using var services = new ServiceCollection().AddLogging().AddOptions().BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services }; context.Request.Path = "/api/tenant/seller-profile"; context.Response.Body = new MemoryStream();
        Exception exception = code == "ResponseLostAfterCommit" ? new IOException("Synthetic post-COMMIT response loss") : new SalesInvoiceOperationConflictException(code);
        await new SellerProfileExceptionHandler().TryHandleAsync(context, exception, default);
        Assert.Equal(500, context.Response.StatusCode); context.Response.Body.Position = 0;
        using var json = await JsonDocument.ParseAsync(context.Response.Body); Assert.Equal("UnexpectedError", json.RootElement.GetProperty("code").GetString());
        Assert.DoesNotContain("Synthetic", json.RootElement.ToString());
    }
    [Theory]
    [InlineData("/api/products")]
    [InlineData("/api/sales-invoices")]
    [InlineData("/api/tenant/seller-profile-other")]
    public async Task ProfileHandlerDoesNotChangeOtherEndpoints(string path)
    {
        var context = new DefaultHttpContext(); context.Request.Path = path;
        Assert.False(await new SellerProfileExceptionHandler().TryHandleAsync(context, new SalesInvoiceOperationConflictException("ConcurrencyConflict"), default));
        Assert.Equal(200, context.Response.StatusCode);
    }
    [Theory]
    [InlineData(31999, true)] [InlineData(32000, true)] [InlineData(32001, true)]
    [InlineData(31999, false)] [InlineData(32000, false)] [InlineData(32001, false)]
    [InlineData(1000000000, false)] [InlineData(1000000000, true)]
    public async Task LogicalEnvelopeLimitReadsAtMostOneExcessByteWithoutBufferingTheRemainder(int length, bool contentLength)
    {
        var source = new VirtualBody(length); var http = new DefaultHttpContext(); http.Request.Method = "PUT"; http.Request.Body = source;
        if (contentLength) http.Request.ContentLength = length;
        var action = new ActionContext(http, new RouteData(), new ActionDescriptor());
        var context = new ResourceExecutingContext(action, new List<IFilterMetadata>(), new List<IValueProviderFactory>());
        var called = false;
        try
        {
            await new SellerProfileBodyLimitAttribute().OnResourceExecutionAsync(context, () => { called = true; return Task.FromResult(new ResourceExecutedContext(action, new List<IFilterMetadata>())); });
            Assert.Equal(length <= 32000, called);
            Assert.Equal(contentLength && length > 32000 ? 0 : Math.Min(length, 32001), source.Provided);
            Assert.InRange(source.LargestRead, 0, 4096);
            if (length > 32000) Assert.Equal(413, Assert.IsType<ObjectResult>(context.Result).StatusCode);
            else { Assert.Null(context.Result); Assert.True(http.Request.Body.CanSeek); Assert.Equal(0, http.Request.Body.Position); }
            if (http.Request.Body.CanSeek) Assert.InRange(http.Request.Body.Length, 0, 32001);
        }
        finally { await http.Request.Body.DisposeAsync(); }
    }
    private sealed class VirtualBody(int length) : Stream
    {
        public int Provided { get; private set; }
        public int LargestRead { get; private set; }
        public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException(); public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count) => ReadInto(buffer.AsSpan(offset, count));
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) { cancellationToken.ThrowIfCancellationRequested(); return ValueTask.FromResult(ReadInto(buffer.Span)); }
        private int ReadInto(Span<byte> buffer) { LargestRead = Math.Max(LargestRead, buffer.Length); var count = Math.Min(buffer.Length, length - Provided); buffer[..count].Fill((byte)' '); Provided += count; return count; }
        public override void Flush() => throw new NotSupportedException(); public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException(); public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}

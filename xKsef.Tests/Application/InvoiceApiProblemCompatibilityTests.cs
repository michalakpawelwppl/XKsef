using System.Net;
using System.Text;
using xKsef.Contracts.Invoices;
using xKsef.Wpf.Http;
using xKsef.Wpf.Services;

namespace xKsef.Tests.Application;

public sealed class InvoiceApiProblemCompatibilityTests
{
    [Theory]
    [InlineData(400, "InvalidTenantHeader")]
    [InlineData(409, "ConcurrencyConflict")]
    public async Task ExistingWpfClientRetainsStatusWithoutDependingOnLegacyText(int status, string code)
    {
        using var client = new HttpClient(new ProblemResponse(status, code)) { BaseAddress = new Uri("https://local.test/") };
        var api = new InvoiceApiClient(client); var context = new ApiRequestContext(1, 1, Guid.NewGuid(), "synthetic-access", default, ApiRequestScope.TenantHeader);
        var error = await Assert.ThrowsAsync<HttpRequestException>(() => api.GetInvoicesAsync(context, new(2026, 1, 1), new(2026, 1, 31), InvoiceDirection.Sales));
        Assert.Equal((HttpStatusCode)status, error.StatusCode); Assert.DoesNotContain("SYNTHETIC_DETAIL", error.Message);
    }
    private sealed class ProblemResponse(int status, string code) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent($"{{\"status\":{status},\"title\":\"Request failed\",\"code\":\"{code}\",\"traceId\":\"test\",\"detail\":\"SYNTHETIC_DETAIL\"}}", Encoding.UTF8, "application/problem+json") });
    }
}

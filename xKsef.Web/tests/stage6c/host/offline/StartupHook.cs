using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

[assembly: HostingStartup(typeof(IsolatedApiHttpGuard))]

public static class StartupHook
{
    public static void Initialize() => DiagnosticListener.AllListeners.Subscribe(new HostEvents());
    private sealed class HostEvents : IObserver<DiagnosticListener>, IObserver<KeyValuePair<string,object?>>
    {
        public void OnNext(DiagnosticListener listener){if(listener.Name=="Microsoft.Extensions.Hosting")listener.Subscribe(this);}
        public void OnNext(KeyValuePair<string,object?> item)
        {
            if(item.Key!="HostBuilding"||item.Value is not IHostBuilder builder)return;
            builder.ConfigureServices((_,services)=>
            {
                // SDK hosted services use factories. All other framework/application hosted services remain registered.
                var removed=services.Where(s=>s.ServiceType==typeof(IHostedService)&&((s.ImplementationType?.FullName?.StartsWith("KSeF.Client",StringComparison.Ordinal)??false)||(s.ImplementationFactory?.Method.DeclaringType?.FullName?.StartsWith("KSeF.Client",StringComparison.Ordinal)??false))).ToArray();
                foreach(var service in removed)services.Remove(service);
                var audit=Environment.GetEnvironmentVariable("XKSEF_TEST_HTTP_AUDIT")!;
                File.AppendAllText(audit,JsonSerializer.Serialize(new{at=DateTimeOffset.UtcNow,outcome="isolated-host-only-background-disabled",removed=removed.Select(s=>s.ImplementationType?.FullName??s.ImplementationFactory?.Method.DeclaringType?.FullName??"instance").ToArray()})+Environment.NewLine);
            });
        }
        public void OnCompleted() { }public void OnError(Exception error)=>throw error;
    }
}
public sealed class IsolatedApiHttpGuard : IHostingStartup
{
    public void Configure(IWebHostBuilder builder) => builder.ConfigureServices(services => services.PostConfigureAll<HttpClientFactoryOptions>(options => options.HttpMessageHandlerBuilderActions.Add(handler => handler.AdditionalHandlers.Insert(0,new OfflineHandler()))));
    private sealed class OfflineHandler : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            var uri=request.RequestUri!;var certificates=request.Method==HttpMethod.Get&&uri.Host=="api-test.ksef.mf.gov.pl"&&uri.AbsolutePath=="/v2/security/public-key-certificates";
            var audit=Environment.GetEnvironmentVariable("XKSEF_TEST_HTTP_AUDIT")??throw new InvalidOperationException("Missing offline audit path");
            lock(typeof(IsolatedApiHttpGuard))File.AppendAllText(audit,JsonSerializer.Serialize(new{at=DateTimeOffset.UtcNow,request.Method.Method,uri.Host,uri.AbsolutePath,outcome=certificates?"synthetic-empty-certificates-no-network":"blocked-no-network"})+Environment.NewLine);
            if(certificates)return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){RequestMessage=request,Content=new StringContent("[]",Encoding.UTF8,"application/json")});
            throw new InvalidOperationException("External HTTP is disabled in this isolated browser-test host.");
        }
    }
}

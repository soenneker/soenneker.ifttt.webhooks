using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.Ifttt.Webhooks.Tests;

public sealed class WebhookRequestTests
{
    [Test]
    public async Task Empty_payload_preserves_json_and_headers(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();
        var handler = new LocalWebhookHandler();
        await cache.Get(nameof(IftttWebhookUtil), () => new HttpClientOptions { DelegatingHandlerFactories = [() => handler] }, cancellationToken);
        var util = new IftttWebhookUtil(cache);
        await util.Trigger("example", "demo", cancellationToken: cancellationToken);
        if (handler.Body != """{"value1":null,"value2":null,"value3":null}""" || handler.ContentType != "application/json; charset=utf-8")
            throw new InvalidOperationException("Unexpected empty payload.");

        await util.Trigger("example", "demo", "one", cancellationToken: cancellationToken);
        if (handler.Body != """{"value1":"one","value2":null,"value3":null}""")
            throw new InvalidOperationException("Stale empty payload.");
    }
}

using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Ifttt.Webhooks.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Ifttt.Webhooks;

/// <inheritdoc cref="IIftttWebhookUtil" />
public sealed class IftttWebhookUtil : IIftttWebhookUtil
{
    private static readonly byte[] _emptyPayload = JsonSerializer.SerializeToUtf8Bytes(
        new IftttWebhookPayload(null, null, null), IftttJsonContext.Default.IftttWebhookPayload);
    private const string _clientId = nameof(IftttWebhookUtil);
    private const string _baseAddress = "https://maker.ifttt.com/";

    private readonly IHttpClientCache _httpClientCache;

    public IftttWebhookUtil(IHttpClientCache httpClientCache)
    {
        _httpClientCache = httpClientCache;
    }

    public async ValueTask<string> Trigger(string eventName, string key, string? value1 = null, string? value2 = null, string? value3 = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        HttpClient client = await _httpClientCache.Get(_clientId, cancellationToken);

        string encodedEventName = Uri.EscapeDataString(eventName);
        string encodedKey = Uri.EscapeDataString(key);
        string requestUri = $"{_baseAddress}trigger/{encodedEventName}/with/key/{encodedKey}";

        using HttpContent content = value1 is null && value2 is null && value3 is null
            ? CreateEmptyContent()
            : JsonContent.Create(new IftttWebhookPayload(value1, value2, value3), IftttJsonContext.Default.IftttWebhookPayload);

        using HttpResponseMessage response = await client.PostAsync(requestUri, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    private static HttpContent CreateEmptyContent()
    {
        var content = new ByteArrayContent(_emptyPayload);
        content.Headers.TryAddWithoutValidation("Content-Type", "application/json; charset=utf-8");
        return content;
    }
}

using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Sohbet mantığını kapsülleyen servis sınıfı:
/// <list type="bullet">
/// <item>Konuşma geçmişini <see cref="List{ChatMessage}"/> içinde tutar (bağlam yönetimi).</item>
/// <item>Geçmişi System.Text.Json ile JSON'a çevirip HttpClient ile Ollama'ya POST eder.</item>
/// <item>Yanıtı JSON'dan çözümler, geçmişe ekler ve arayüze döndürür.</item>
/// <item>Ağ / zaman aşımı / JSON hatalarını anlaşılır <see cref="ChatServiceException"/>'a dönüştürür.</item>
/// </list>
/// </summary>
public sealed class ChatServisi : IChatService
{
    private const string ChatEndpoint = "api/chat";
    private const string TagsEndpoint = "api/tags";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly ChatServiceOptions _options;
    private readonly List<ChatMessage> _history = [];

    private string _model;
    private int _busyFlag;
    private bool _disposed;

    /// <summary>Uygulamada kullanılan kurucu: kendi HttpClient'ını oluşturur ve yönetir.</summary>
    public ChatServisi(ChatServiceOptions? options = null)
        : this(CreateDefaultHttpClient(options ?? new ChatServiceOptions()), options, ownsHttpClient: true)
    {
    }

    /// <summary>Dışarıdan HttpClient verilebilen kurucu (ör. birim testlerinde sahte handler ile).</summary>
    public ChatServisi(HttpClient httpClient, ChatServiceOptions? options = null)
        : this(httpClient, options, ownsHttpClient: false)
    {
    }

    private ChatServisi(HttpClient httpClient, ChatServiceOptions? options, bool ownsHttpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? new ChatServiceOptions();
        _ownsHttpClient = ownsHttpClient;
        _httpClient.BaseAddress ??= _options.BaseAddress;

        _model = _options.DefaultModel;
        SystemPrompt = _options.DefaultSystemPrompt;
    }

    public string Model
    {
        get => _model;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Model adı boş olamaz.", nameof(value));
            _model = value.Trim();
        }
    }

    public string SystemPrompt { get; set; }

    public IReadOnlyList<ChatMessage> History => _history.AsReadOnly();

    public bool IsBusy => Volatile.Read(ref _busyFlag) == 1;

    public Uri ServiceAddress => _httpClient.BaseAddress ?? _options.BaseAddress;

    public async Task<ChatReply> SendMessageAsync(string userText, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (string.IsNullOrWhiteSpace(userText))
            throw new ArgumentException("Boş mesaj gönderilemez.", nameof(userText));

        // Aynı anda iki istek gönderilmesini engelle (geçmişin sırası bozulmasın).
        if (Interlocked.Exchange(ref _busyFlag, 1) == 1)
            throw new InvalidOperationException("Önceki mesajın yanıtı bekleniyor.");

        var userMessage = ChatMessage.FromUser(userText.Trim());
        _history.Add(userMessage);

        try
        {
            var requestBody = new OllamaChatRequest
            {
                Model = Model,
                Messages = BuildContextMessages(),
                Stream = false
            };

            var stopwatch = Stopwatch.StartNew();
            using var request = new HttpRequestMessage(HttpMethod.Post, ChatEndpoint)
            {
                Content = CreateJsonContent(requestBody)
            };

            var response = await SendAndDeserializeAsync<OllamaChatResponse>(
                request, _options.RequestTimeout, cancellationToken).ConfigureAwait(true);
            stopwatch.Stop();

            var content = response.Message?.Content?.Trim();
            if (string.IsNullOrEmpty(content))
                throw ChatServiceException.InvalidResponse();

            var assistantMessage = ChatMessage.FromAssistant(content);
            _history.Add(assistantMessage);

            return new ChatReply(assistantMessage, response.Model ?? Model, stopwatch.Elapsed, response.EvalCount);
        }
        catch
        {
            // Yanıt alınamadıysa kullanıcı mesajını geçmişten geri al:
            // böylece bir sonraki istekte yanıtsız mesaj bağlamı bozmaz.
            RemoveLastIfSame(userMessage);
            throw;
        }
        finally
        {
            Volatile.Write(ref _busyFlag, 0);
        }
    }

    public async Task<IReadOnlyList<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        using var request = new HttpRequestMessage(HttpMethod.Get, TagsEndpoint);
        var tags = await SendAndDeserializeAsync<OllamaTagsResponse>(
            request, _options.ConnectionCheckTimeout, cancellationToken).ConfigureAwait(true);

        return tags.Models
            .Select(m => m.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public void ClearHistory()
    {
        EnsureNotBusy();
        _history.Clear();
    }

    public void LoadHistory(IEnumerable<ChatMessage> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        EnsureNotBusy();

        var list = messages.ToList();
        if (list.Any(m => m is null || !ChatRoles.IsHistoryRole(m.Role)))
            throw new ArgumentException("Geçmiş yalnızca 'user' ve 'assistant' rollerinde mesaj içerebilir.", nameof(messages));

        _history.Clear();
        _history.AddRange(list);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_ownsHttpClient)
            _httpClient.Dispose();
    }

    /// <summary>System talimatı + son N geçmiş mesajı (yeni kullanıcı mesajı dahil).</summary>
    private List<ChatMessage> BuildContextMessages()
    {
        var messages = new List<ChatMessage>();
        if (!string.IsNullOrWhiteSpace(SystemPrompt))
            messages.Add(ChatMessage.FromSystem(SystemPrompt.Trim()));

        var skip = Math.Max(0, _history.Count - _options.MaxContextMessages);
        messages.AddRange(_history.Skip(skip));
        return messages;
    }

    /// <summary>Nesneyi System.Text.Json ile serileştirip "application/json" gövdesi hazırlar.</summary>
    private static StringContent CreateJsonContent<T>(T body)
    {
        var json = JsonSerializer.Serialize(body, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        return content;
    }

    /// <summary>
    /// İsteği gönderir, HTTP durumunu kontrol eder ve gövdeyi T türüne çözümler.
    /// Tüm alt seviye hatalar burada tek noktada ChatServiceException'a çevrilir.
    /// </summary>
    private async Task<T> SendAndDeserializeAsync<T>(
        HttpRequestMessage request, TimeSpan timeout, CancellationToken cancellationToken) where T : class
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(timeout);

        try
        {
            using var response = await _httpClient.SendAsync(request, timeoutCts.Token).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(timeoutCts.Token).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                throw CreateHttpError(response.StatusCode, body);

            return JsonSerializer.Deserialize<T>(body, JsonOptions) ?? throw ChatServiceException.InvalidResponse();
        }
        catch (ChatServiceException)
        {
            throw;
        }
        catch (OperationCanceledException ex) when (cancellationToken.IsCancellationRequested)
        {
            throw ChatServiceException.Cancelled(ex);
        }
        catch (OperationCanceledException ex)
        {
            // Kullanıcı iptal etmediyse iptalin sebebi zaman aşımıdır.
            throw ChatServiceException.Timeout(timeout, ex);
        }
        catch (HttpRequestException ex)
        {
            throw ChatServiceException.ServiceUnavailable(ServiceAddress.ToString(), ex);
        }
        catch (JsonException ex)
        {
            throw ChatServiceException.InvalidResponse(ex);
        }
        catch (ArgumentException ex)
        {
            // ChatMessage kurucusu geçersiz rol/içerik için ArgumentException fırlatır.
            throw ChatServiceException.InvalidResponse(ex);
        }
    }

    private ChatServiceException CreateHttpError(HttpStatusCode statusCode, string body)
    {
        var detail = TryReadErrorMessage(body);

        if (statusCode == HttpStatusCode.NotFound &&
            detail is not null &&
            detail.Contains("model", StringComparison.OrdinalIgnoreCase))
        {
            return ChatServiceException.ModelNotFound(Model);
        }

        return ChatServiceException.ServerError((int)statusCode, detail);
    }

    private static string? TryReadErrorMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return null;
        try
        {
            return JsonSerializer.Deserialize<OllamaErrorResponse>(body, JsonOptions)?.Error;
        }
        catch (JsonException)
        {
            // Gövde JSON değilse kısaltılmış ham metni göster.
            return body.Length > 200 ? body[..200] + "…" : body;
        }
    }

    private void RemoveLastIfSame(ChatMessage message)
    {
        if (_history.Count > 0 && ReferenceEquals(_history[^1], message))
            _history.RemoveAt(_history.Count - 1);
    }

    private void EnsureNotBusy()
    {
        if (IsBusy)
            throw new InvalidOperationException("Yanıt beklenirken geçmiş değiştirilemez.");
    }

    private static HttpClient CreateDefaultHttpClient(ChatServiceOptions options) =>
        new()
        {
            BaseAddress = options.BaseAddress,
            // Zaman aşımı her istek için CancellationToken ile ayrı ayrı yönetilir.
            Timeout = Timeout.InfiniteTimeSpan
        };
}

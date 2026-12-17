namespace Chatbot.Services;

/// <summary>Sohbet servisinde oluşabilecek hata türleri. Arayüz bu türe göre farklı geri bildirim verebilir.</summary>
public enum ChatErrorKind
{
    /// <summary>Ollama servisine bağlanılamadı (kapalı, kurulu değil, yanlış adres).</summary>
    ServiceUnavailable,

    /// <summary>Servis belirlenen süre içinde yanıt vermedi.</summary>
    Timeout,

    /// <summary>Seçilen model Ollama'da yüklü değil.</summary>
    ModelNotFound,

    /// <summary>Servis hata kodu döndürdü (4xx / 5xx).</summary>
    ServerError,

    /// <summary>Yanıt beklenen JSON biçiminde değil veya boş.</summary>
    InvalidResponse,

    /// <summary>İstek kullanıcı tarafından iptal edildi.</summary>
    Cancelled
}

/// <summary>
/// ChatServisi'nin fırlattığı tek özel istisna türü.
/// Alt seviyedeki HttpRequestException, TaskCanceledException, JsonException gibi hatalar
/// bu sınıfa dönüştürülür; böylece arayüz yalnızca bu türü yakalar ve kullanıcıya anlaşılır
/// (Türkçe) bir mesaj gösterir. Orijinal hata InnerException içinde saklanır.
/// </summary>
public sealed class ChatServiceException : Exception
{
    public ChatServiceException(ChatErrorKind kind, string userMessage, Exception? innerException = null)
        : base(userMessage, innerException)
    {
        Kind = kind;
    }

    public ChatErrorKind Kind { get; }

    /// <summary>Kullanıcıya gösterilecek açıklama (Message ile aynıdır, okunabilirlik için ayrı ad).</summary>
    public string UserMessage => Message;

    internal static ChatServiceException ServiceUnavailable(string address, Exception inner) =>
        new(ChatErrorKind.ServiceUnavailable,
            $"Ollama servisine ulaşılamadı ({address}).\n" +
            "Ollama'nın kurulu ve çalışır durumda olduğundan emin olun " +
            "(Başlat menüsünden Ollama'yı açın veya komut satırında 'ollama serve' çalıştırın).",
            inner);

    internal static ChatServiceException Timeout(TimeSpan timeout, Exception inner) =>
        new(ChatErrorKind.Timeout,
            $"Servis {timeout.TotalSeconds:0} saniye içinde yanıt vermedi. " +
            "Model ilk kez yükleniyorsa biraz bekleyip tekrar deneyin veya daha küçük bir model seçin.",
            inner);

    internal static ChatServiceException ModelNotFound(string model) =>
        new(ChatErrorKind.ModelNotFound,
            $"'{model}' modeli Ollama'da yüklü değil.\n" +
            $"Komut satırında 'ollama pull {model}' çalıştırın veya listeden başka bir model seçin.");

    internal static ChatServiceException ServerError(int statusCode, string? detail) =>
        new(ChatErrorKind.ServerError,
            $"Ollama servisi hata döndürdü (HTTP {statusCode})." +
            (string.IsNullOrWhiteSpace(detail) ? string.Empty : $"\nAyrıntı: {detail}"));

    internal static ChatServiceException InvalidResponse(Exception? inner = null) =>
        new(ChatErrorKind.InvalidResponse,
            "Servisten gelen yanıt anlaşılamadı (beklenmeyen veya boş JSON).",
            inner);

    internal static ChatServiceException Cancelled(Exception inner) =>
        new(ChatErrorKind.Cancelled, "İstek kullanıcı tarafından iptal edildi.", inner);
}

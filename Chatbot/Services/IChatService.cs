using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Sohbet mantığının sözleşmesi. Arayüz (Form) yalnızca bu arayüze bağımlıdır;
/// HTTP, JSON ve geçmiş yönetimi ayrıntılarını bilmez.
/// </summary>
public interface IChatService : IDisposable
{
    /// <summary>İsteklerde kullanılacak model adı (ör. "qwen2.5:3b").</summary>
    string Model { get; set; }

    /// <summary>Botun rolünü belirleyen sistem talimatı. Boşsa gönderilmez.</summary>
    string SystemPrompt { get; set; }

    /// <summary>Konuşma geçmişi (yalnızca okunabilir görünüm).</summary>
    IReadOnlyList<ChatMessage> History { get; }

    /// <summary>Şu anda yanıt bekleniyor mu?</summary>
    bool IsBusy { get; }

    /// <summary>Servisin adresi (hata mesajları ve durum çubuğu için).</summary>
    Uri ServiceAddress { get; }

    /// <summary>Kullanıcı mesajını geçmişle birlikte modele gönderir ve yanıtı döndürür.</summary>
    /// <exception cref="ChatServiceException">Servis hatalarında.</exception>
    Task<ChatReply> SendMessageAsync(string userText, CancellationToken cancellationToken = default);

    /// <summary>Ollama'da yüklü modellerin adlarını döndürür. Bağlantı kontrolü olarak da kullanılır.</summary>
    /// <exception cref="ChatServiceException">Servis hatalarında.</exception>
    Task<IReadOnlyList<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default);

    /// <summary>Konuşma geçmişini temizler.</summary>
    void ClearHistory();

    /// <summary>Geçmişi verilen mesajlarla değiştirir (dosyadan yükleme için).</summary>
    void LoadHistory(IEnumerable<ChatMessage> messages);
}

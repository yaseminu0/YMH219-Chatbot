namespace Chatbot.Models;

/// <summary>
/// ChatServisi'nin arayüze döndürdüğü sonuç: botun mesajı + istatistik bilgileri.
/// </summary>
/// <param name="Message">Botun yanıt mesajı (geçmişe eklenmiş hâli).</param>
/// <param name="Model">Yanıtı üreten model.</param>
/// <param name="Elapsed">İsteğin gönderilmesinden yanıtın alınmasına kadar geçen süre.</param>
/// <param name="TokenCount">Modelin ürettiği token sayısı (Ollama bildirmezse 0).</param>
public sealed record ChatReply(ChatMessage Message, string Model, TimeSpan Elapsed, int TokenCount);

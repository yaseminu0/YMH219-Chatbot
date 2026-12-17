using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>
/// POST /api/chat isteğinin JSON gövdesi.
/// Örnek: <c>{ "model": "qwen2.5:3b", "messages": [ ... ], "stream": false }</c>
/// </summary>
public sealed class OllamaChatRequest
{
    [JsonPropertyName("model")]
    public required string Model { get; init; }

    /// <summary>System talimatı + konuşma geçmişi + yeni kullanıcı mesajı.</summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<ChatMessage> Messages { get; init; }

    /// <summary>false: yanıt parça parça değil, tek bir JSON nesnesi olarak gelir.</summary>
    [JsonPropertyName("stream")]
    public bool Stream { get; init; }
}

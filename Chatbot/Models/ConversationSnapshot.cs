using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>
/// Diske kaydedilen / diskten okunan sohbet dosyasının içeriği (*.chat.json).
/// </summary>
public sealed class ConversationSnapshot
{
    public const int CurrentFormatVersion = 1;

    [JsonPropertyName("formatVersion")]
    public int FormatVersion { get; init; } = CurrentFormatVersion;

    [JsonPropertyName("savedAt")]
    public DateTimeOffset SavedAt { get; init; } = DateTimeOffset.Now;

    [JsonPropertyName("model")]
    public string Model { get; init; } = string.Empty;

    [JsonPropertyName("systemPrompt")]
    public string SystemPrompt { get; init; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<ChatMessage> Messages { get; init; } = [];
}

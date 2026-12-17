using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>
/// Sohbetteki tek bir mesaj. JSON biçimi Ollama /api/chat isteğindeki "messages" dizisinin öğeleriyle aynıdır:
/// <c>{ "role": "user", "content": "Merhaba" }</c>.
/// Nesne oluşturulduktan sonra değiştirilemez (immutable); böylece geçmiş dışarıdan bozulamaz.
/// </summary>
public sealed class ChatMessage
{
    [JsonConstructor]
    public ChatMessage(string role, string content)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Mesaj rolü boş olamaz.", nameof(role));

        Role = role;
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }

    [JsonPropertyName("role")]
    public string Role { get; }

    [JsonPropertyName("content")]
    public string Content { get; }

    [JsonIgnore]
    public bool IsFromUser => Role == ChatRoles.User;

    public static ChatMessage FromUser(string content) => new(ChatRoles.User, content);

    public static ChatMessage FromAssistant(string content) => new(ChatRoles.Assistant, content);

    public static ChatMessage FromSystem(string content) => new(ChatRoles.System, content);

    public override string ToString() => $"{Role}: {Content}";
}

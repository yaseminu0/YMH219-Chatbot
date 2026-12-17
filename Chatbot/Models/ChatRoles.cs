namespace Chatbot.Models;

/// <summary>
/// Ollama /api/chat uç noktasının kabul ettiği mesaj rolleri.
/// Sabit string'leri tek yerde toplamak, kodun farklı yerlerinde yazım hatası yapılmasını önler.
/// </summary>
public static class ChatRoles
{
    public const string System = "system";
    public const string User = "user";
    public const string Assistant = "assistant";

    /// <summary>Konuşma geçmişinde saklanabilecek roller (system mesajı geçmişte tutulmaz, her istekte eklenir).</summary>
    public static bool IsHistoryRole(string? role) => role is User or Assistant;
}

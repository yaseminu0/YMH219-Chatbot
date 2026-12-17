using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>POST /api/chat yanıtı (stream=false iken tek nesne).</summary>
public sealed class OllamaChatResponse
{
    [JsonPropertyName("model")]
    public string? Model { get; init; }

    [JsonPropertyName("message")]
    public ChatMessage? Message { get; init; }

    [JsonPropertyName("done")]
    public bool Done { get; init; }

    /// <summary>Toplam süre (nanosaniye).</summary>
    [JsonPropertyName("total_duration")]
    public long TotalDuration { get; init; }

    /// <summary>Üretilen token sayısı.</summary>
    [JsonPropertyName("eval_count")]
    public int EvalCount { get; init; }
}

/// <summary>Ollama'nın hata durumunda döndürdüğü gövde: <c>{ "error": "..." }</c>.</summary>
public sealed class OllamaErrorResponse
{
    [JsonPropertyName("error")]
    public string? Error { get; init; }
}

/// <summary>GET /api/tags yanıtı: yerelde yüklü modellerin listesi.</summary>
public sealed class OllamaTagsResponse
{
    [JsonPropertyName("models")]
    public List<OllamaModelInfo> Models { get; init; } = [];
}

public sealed class OllamaModelInfo
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; init; }
}

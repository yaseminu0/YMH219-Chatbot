namespace Chatbot.Services;

/// <summary>
/// ChatServisi yapılandırması. Varsayılan değerler yerel Ollama kurulumu içindir.
/// Not: Ollama yerel çalıştığı için API anahtarı gerekmez; kaynak kodda gizli bilgi yoktur.
/// </summary>
public sealed class ChatServiceOptions
{
    public const string DefaultSystemPromptText =
        "Senin adın \"Ders Asistanı\". Görevin, YMH219 Nesne Tabanlı Programlama dersini alan öğrencilere yardım etmek. " +
        "Kullanıcının sohbette daha önce verdiği bilgileri (ör. adı) hatırla ve gerektiğinde kullan. " +
        "Kullanıcı hangi dilde yazarsa o dilde, kısa, açık ve doğru yanıtlar ver. " +
        "C#, .NET ve nesne tabanlı programlama konularında gerektiğinde küçük kod örnekleriyle açıklama yap. " +
        "Emin olmadığın konularda bunu açıkça belirt.";

    /// <summary>Ollama REST API adresi.</summary>
    public Uri BaseAddress { get; init; } = new("http://localhost:11434/");

    /// <summary>Uygulama açıldığında seçilecek model.</summary>
    public string DefaultModel { get; init; } = "qwen2.5:3b";

    /// <summary>Botun rolünü belirleyen varsayılan sistem talimatı.</summary>
    public string DefaultSystemPrompt { get; init; } = DefaultSystemPromptText;

    /// <summary>Sohbet isteği için zaman aşımı (model ilk yüklemede yavaş olabilir).</summary>
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromMinutes(3);

    /// <summary>Model listesi / bağlantı kontrolü için kısa zaman aşımı.</summary>
    public TimeSpan ConnectionCheckTimeout { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Modele gönderilecek en fazla geçmiş mesaj sayısı (bağlam penceresini taşırmamak için).
    /// Daha eski mesajlar geçmişte kalır ama isteğe eklenmez.
    /// </summary>
    public int MaxContextMessages { get; init; } = 40;
}

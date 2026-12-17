using System.Text.Encodings.Web;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>Sohbet dosyası okunamadığında / yazılamadığında fırlatılır. Mesajı kullanıcıya gösterilebilir.</summary>
public sealed class ConversationFileException(string message, Exception? innerException = null)
    : Exception(message, innerException);

/// <summary>
/// Sohbet geçmişini JSON dosyasına kaydeder ve dosyadan okur.
/// Dosya işlemleri sohbet servisinden ayrı tutulmuştur (Single Responsibility).
/// </summary>
public sealed class ConversationRepository
{
    public const string FileExtension = ".chat.json";
    public const string FileDialogFilter = "Sohbet dosyası (*.chat.json)|*.chat.json|JSON dosyası (*.json)|*.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Türkçe karakterler dosyada ş yerine okunabilir "ş" olarak yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public async Task SaveAsync(string path, ConversationSnapshot snapshot, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(snapshot);

        try
        {
            await using var stream = File.Create(path);
            await JsonSerializer.SerializeAsync(stream, snapshot, JsonOptions, cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ConversationFileException($"Sohbet dosyaya kaydedilemedi:\n{ex.Message}", ex);
        }
    }

    public async Task<ConversationSnapshot> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        ConversationSnapshot? snapshot;
        try
        {
            await using var stream = File.OpenRead(path);
            snapshot = await JsonSerializer.DeserializeAsync<ConversationSnapshot>(stream, JsonOptions, cancellationToken);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ConversationFileException($"Dosya okunamadı:\n{ex.Message}", ex);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new ConversationFileException("Dosya geçerli bir sohbet dosyası değil (JSON biçimi hatalı).", ex);
        }

        Validate(snapshot);
        return snapshot!;
    }

    private static void Validate(ConversationSnapshot? snapshot)
    {
        if (snapshot is null)
            throw new ConversationFileException("Dosya boş veya geçerli bir sohbet içermiyor.");

        if (snapshot.FormatVersion > ConversationSnapshot.CurrentFormatVersion)
            throw new ConversationFileException(
                $"Dosya daha yeni bir sürümle oluşturulmuş (sürüm {snapshot.FormatVersion}).");

        if (snapshot.Messages is null || snapshot.Messages.Any(m => m is null || !ChatRoles.IsHistoryRole(m.Role)))
            throw new ConversationFileException(
                "Dosyadaki mesajlardan biri geçersiz (rol yalnızca 'user' veya 'assistant' olabilir).");
    }
}

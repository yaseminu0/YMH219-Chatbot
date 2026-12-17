using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot.Tests;

public sealed class ConversationRepositoryTests : IDisposable
{
    private readonly string _tempDir = Directory.CreateTempSubdirectory("chatbot-tests-").FullName;
    private readonly ConversationRepository _repository = new();

    public void Dispose() => Directory.Delete(_tempDir, recursive: true);

    private string PathFor(string name) => Path.Combine(_tempDir, name);

    [Fact]
    public async Task SaveThenLoad_RoundTripsConversation()
    {
        var path = PathFor("test.chat.json");
        var snapshot = new ConversationSnapshot
        {
            Model = "qwen2.5:3b",
            SystemPrompt = "Ders asistanı",
            Messages = [ChatMessage.FromUser("Çalışma şekli nedir?"), ChatMessage.FromAssistant("Şöyle çalışır.")]
        };

        await _repository.SaveAsync(path, snapshot);
        var loaded = await _repository.LoadAsync(path);

        Assert.Equal("qwen2.5:3b", loaded.Model);
        Assert.Equal("Ders asistanı", loaded.SystemPrompt);
        Assert.Equal(2, loaded.Messages.Count);
        Assert.True(loaded.Messages[0].IsFromUser);
        Assert.Equal("Şöyle çalışır.", loaded.Messages[1].Content);
        // Türkçe karakterler kaçış dizisi olmadan, okunabilir yazılmalı.
        Assert.Contains("Çalışma şekli", await File.ReadAllTextAsync(path));
    }

    [Theory]
    [InlineData("bozuk { json")]
    [InlineData("""{"messages":[{"role":"system","content":"x"}]}""")]
    [InlineData("""{"messages":[{"role":"","content":"x"}]}""")]
    [InlineData("""{"messages":null}""")]
    [InlineData("null")]
    [InlineData("""{"formatVersion":99,"messages":[]}""")]
    public async Task Load_InvalidFile_ThrowsConversationFileException(string content)
    {
        var path = PathFor("bad.chat.json");
        await File.WriteAllTextAsync(path, content);

        await Assert.ThrowsAsync<ConversationFileException>(() => _repository.LoadAsync(path));
    }

    [Fact]
    public async Task Load_MissingFile_ThrowsConversationFileException()
    {
        await Assert.ThrowsAsync<ConversationFileException>(() => _repository.LoadAsync(PathFor("yok.chat.json")));
    }

    [Fact]
    public async Task Save_ToMissingDirectory_ThrowsConversationFileException()
    {
        var path = Path.Combine(_tempDir, "olmayan-klasor", "x.chat.json");
        await Assert.ThrowsAsync<ConversationFileException>(
            () => _repository.SaveAsync(path, new ConversationSnapshot()));
    }
}

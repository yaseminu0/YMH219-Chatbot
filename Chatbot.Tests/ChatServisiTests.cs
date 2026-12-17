using System.Net;
using System.Text.Json;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot.Tests;

public class ChatServisiTests
{
    private const string ReplyJson =
        """{"model":"qwen2.5:3b","message":{"role":"assistant","content":"  Merhaba!  "},"done":true,"eval_count":7}""";

    private static ChatServisi CreateService(FakeHttpMessageHandler handler, ChatServiceOptions? options = null) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:11434/") }, options);

    [Fact]
    public async Task SendMessage_PostsJsonBody_AndReturnsTrimmedReply()
    {
        var handler = FakeHttpMessageHandler.Json(ReplyJson);
        using var service = CreateService(handler);
        service.SystemPrompt = "Sen bir ders asistanısın.";

        var reply = await service.SendMessageAsync("  Selam  ");

        Assert.Equal("Merhaba!", reply.Message.Content);
        Assert.Equal(7, reply.TokenCount);

        var (method, path, body) = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, method);
        Assert.Equal("/api/chat", path);

        using var doc = JsonDocument.Parse(body!);
        var root = doc.RootElement;
        Assert.Equal("qwen2.5:3b", root.GetProperty("model").GetString());
        Assert.False(root.GetProperty("stream").GetBoolean());
        var messages = root.GetProperty("messages");
        Assert.Equal(2, messages.GetArrayLength());
        Assert.Equal("system", messages[0].GetProperty("role").GetString());
        Assert.Equal("user", messages[1].GetProperty("role").GetString());
        Assert.Equal("Selam", messages[1].GetProperty("content").GetString());
    }

    [Fact]
    public async Task SendMessage_KeepsConversationContext_BetweenRequests()
    {
        var handler = FakeHttpMessageHandler.Json(ReplyJson);
        using var service = CreateService(handler);
        service.SystemPrompt = "";

        await service.SendMessageAsync("Benim adım Ali.");
        await service.SendMessageAsync("Adım neydi?");

        Assert.Equal(4, service.History.Count);
        using var doc = JsonDocument.Parse(handler.Requests[1].Body!);
        var messages = doc.RootElement.GetProperty("messages");
        // Boş system prompt gönderilmez; önceki soru + yanıt + yeni soru gider.
        Assert.Equal(3, messages.GetArrayLength());
        Assert.Equal("Benim adım Ali.", messages[0].GetProperty("content").GetString());
        Assert.Equal("assistant", messages[1].GetProperty("role").GetString());
        Assert.Equal("Adım neydi?", messages[2].GetProperty("content").GetString());
    }

    [Fact]
    public async Task SendMessage_UsesSelectedModel()
    {
        var handler = FakeHttpMessageHandler.Json(ReplyJson);
        using var service = CreateService(handler);
        service.Model = "llama3.2:1b";

        await service.SendMessageAsync("Test");

        using var doc = JsonDocument.Parse(handler.Requests[0].Body!);
        Assert.Equal("llama3.2:1b", doc.RootElement.GetProperty("model").GetString());
    }

    [Fact]
    public async Task SendMessage_TrimsContext_ToMaxContextMessages()
    {
        var handler = FakeHttpMessageHandler.Json(ReplyJson);
        using var service = CreateService(handler, new ChatServiceOptions { MaxContextMessages = 3, DefaultSystemPrompt = "S" });
        service.LoadHistory(Enumerable.Range(0, 3).SelectMany(i => new[]
        {
            ChatMessage.FromUser($"soru {i}"), ChatMessage.FromAssistant($"yanıt {i}")
        }));

        await service.SendMessageAsync("son soru");

        using var doc = JsonDocument.Parse(handler.Requests[0].Body!);
        var messages = doc.RootElement.GetProperty("messages");
        Assert.Equal(4, messages.GetArrayLength()); // system + son 3 mesaj
        Assert.Equal("system", messages[0].GetProperty("role").GetString());
        Assert.Equal("son soru", messages[3].GetProperty("content").GetString());
    }

    [Fact]
    public async Task SendMessage_WhenServiceUnreachable_ThrowsServiceUnavailable_AndRollsBackHistory()
    {
        var handler = new FakeHttpMessageHandler((_, _) => throw new HttpRequestException("Connection refused"));
        using var service = CreateService(handler);

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba"));

        Assert.Equal(ChatErrorKind.ServiceUnavailable, ex.Kind);
        Assert.Contains("Ollama", ex.UserMessage);
        Assert.Empty(service.History);
        Assert.False(service.IsBusy);
    }

    [Fact]
    public async Task SendMessage_RealClosedPort_ThrowsServiceUnavailable()
    {
        // Gerçek HttpClient ile kapalı bir porta bağlanma denemesi.
        using var service = new ChatServisi(new ChatServiceOptions { BaseAddress = new Uri("http://127.0.0.1:1/") });

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba"));

        Assert.Equal(ChatErrorKind.ServiceUnavailable, ex.Kind);
    }

    [Fact]
    public async Task SendMessage_WhenModelMissing_ThrowsModelNotFound()
    {
        var handler = FakeHttpMessageHandler.Json(
            """{"error":"model \"yok:1b\" not found, try pulling it first"}""", HttpStatusCode.NotFound);
        using var service = CreateService(handler);
        service.Model = "yok:1b";

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba"));

        Assert.Equal(ChatErrorKind.ModelNotFound, ex.Kind);
        Assert.Contains("ollama pull yok:1b", ex.UserMessage);
        Assert.Empty(service.History);
    }

    [Fact]
    public async Task SendMessage_WhenServerFails_ThrowsServerErrorWithDetail()
    {
        var handler = FakeHttpMessageHandler.Json("""{"error":"out of memory"}""", HttpStatusCode.InternalServerError);
        using var service = CreateService(handler);

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba"));

        Assert.Equal(ChatErrorKind.ServerError, ex.Kind);
        Assert.Contains("500", ex.UserMessage);
        Assert.Contains("out of memory", ex.UserMessage);
    }

    [Theory]
    [InlineData("bu json değil")]
    [InlineData("""{"model":"x","done":true}""")]
    [InlineData("""{"message":{"role":"assistant","content":"   "}}""")]
    public async Task SendMessage_WhenResponseInvalid_ThrowsInvalidResponse(string json)
    {
        using var service = CreateService(FakeHttpMessageHandler.Json(json));

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba"));

        Assert.Equal(ChatErrorKind.InvalidResponse, ex.Kind);
        Assert.Empty(service.History);
    }

    [Fact]
    public async Task SendMessage_WhenTooSlow_ThrowsTimeout()
    {
        var handler = new FakeHttpMessageHandler(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
            return FakeHttpMessageHandler.CreateResponse(ReplyJson);
        });
        using var service = CreateService(handler, new ChatServiceOptions { RequestTimeout = TimeSpan.FromMilliseconds(100) });

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba"));

        Assert.Equal(ChatErrorKind.Timeout, ex.Kind);
    }

    [Fact]
    public async Task SendMessage_WhenUserCancels_ThrowsCancelled()
    {
        var handler = new FakeHttpMessageHandler(async (_, ct) =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
            return FakeHttpMessageHandler.CreateResponse(ReplyJson);
        });
        using var service = CreateService(handler);
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        var ex = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendMessageAsync("Merhaba", cts.Token));

        Assert.Equal(ChatErrorKind.Cancelled, ex.Kind);
        Assert.Empty(service.History);
    }

    [Fact]
    public async Task SendMessage_WhileBusy_IsRejected()
    {
        var release = new TaskCompletionSource();
        var handler = new FakeHttpMessageHandler(async (_, _) =>
        {
            await release.Task;
            return FakeHttpMessageHandler.CreateResponse(ReplyJson);
        });
        using var service = CreateService(handler);

        var first = service.SendMessageAsync("bir");
        Assert.True(service.IsBusy);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendMessageAsync("iki"));
        Assert.Throws<InvalidOperationException>(service.ClearHistory);

        release.SetResult();
        await first;
        Assert.Equal(2, service.History.Count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SendMessage_RejectsEmptyText(string text)
    {
        using var service = CreateService(FakeHttpMessageHandler.Json(ReplyJson));
        await Assert.ThrowsAsync<ArgumentException>(() => service.SendMessageAsync(text));
    }

    [Fact]
    public async Task GetAvailableModels_ParsesTagsResponse()
    {
        var handler = FakeHttpMessageHandler.Json(
            """{"models":[{"name":"qwen2.5:3b","size":1},{"name":"llama3.2:1b","size":2}]}""");
        using var service = CreateService(handler);

        var models = await service.GetAvailableModelsAsync();

        Assert.Equal(["llama3.2:1b", "qwen2.5:3b"], models);
        Assert.Equal("/api/tags", handler.Requests[0].Path);
    }

    [Fact]
    public async Task ClearHistory_RemovesAllMessages()
    {
        using var service = CreateService(FakeHttpMessageHandler.Json(ReplyJson));
        await service.SendMessageAsync("Merhaba");

        service.ClearHistory();

        Assert.Empty(service.History);
    }

    [Fact]
    public void LoadHistory_RejectsSystemRole()
    {
        using var service = CreateService(FakeHttpMessageHandler.Json(ReplyJson));
        Assert.Throws<ArgumentException>(() => service.LoadHistory([ChatMessage.FromSystem("x")]));
    }

    [Fact]
    public void Model_RejectsEmptyName()
    {
        using var service = CreateService(FakeHttpMessageHandler.Json(ReplyJson));
        Assert.Throws<ArgumentException>(() => service.Model = " ");
    }
}

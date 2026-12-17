using System.Net;
using System.Text;

namespace Chatbot.Tests;

/// <summary>
/// Gerçek ağa çıkmadan HttpClient davranışını test etmek için sahte handler.
/// Gönderilen istekleri (ve JSON gövdelerini) kaydeder, önceden tanımlanmış yanıtı döndürür.
/// </summary>
internal sealed class FakeHttpMessageHandler(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
{
    public List<(HttpMethod Method, string Path, string? Body)> Requests { get; } = [];

    public static FakeHttpMessageHandler Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new((_, _) => Task.FromResult(CreateResponse(json, status)));

    public static HttpResponseMessage CreateResponse(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add((request.Method, request.RequestUri!.AbsolutePath, body));
        return await responder(request, cancellationToken);
    }
}

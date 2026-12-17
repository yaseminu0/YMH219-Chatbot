using Chatbot.Forms;
using Chatbot.Services;

namespace Chatbot;

internal static class Program
{
    /// <summary>Uygulamanın giriş noktası: bağımlılıkları oluşturur ve ana pencereyi açar.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Son güvenlik ağı: öngörülmeyen bir hata uygulamayı sessizce kapatmasın.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);

        using var chatService = new ChatServisi();
        Application.Run(new MainForm(chatService, new ConversationRepository()));
    }

    private static void ShowUnexpectedError(Exception exception) =>
        MessageBox.Show(
            $"Beklenmeyen bir hata oluştu:\n{exception.Message}",
            "YMH219 Sohbet Botu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
}

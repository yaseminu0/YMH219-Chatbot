namespace Chatbot.Controls;

/// <summary>Uygulama genelinde kullanılan renk paleti (tek yerden değiştirilebilir).</summary>
internal static class UiTheme
{
    public static readonly Color HeaderBack = Color.FromArgb(30, 41, 59);
    public static readonly Color HeaderText = Color.White;
    public static readonly Color HeaderSubtleText = Color.FromArgb(148, 163, 184);

    public static readonly Color ChatBack = Color.FromArgb(238, 241, 245);
    public static readonly Color PanelBack = Color.White;
    public static readonly Color SubtlePanelBack = Color.FromArgb(248, 250, 252);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);

    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color AccentHover = Color.FromArgb(29, 78, 216);
    public static readonly Color TextPrimary = Color.FromArgb(17, 24, 39);
    public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);

    public static readonly Color UserBubbleBack = Accent;
    public static readonly Color UserBubbleText = Color.White;
    public static readonly Color UserBubbleHeader = Color.FromArgb(219, 234, 254);

    public static readonly Color BotBubbleBack = Color.White;
    public static readonly Color BotBubbleText = TextPrimary;
    public static readonly Color BotBubbleBorder = Border;

    public static readonly Color ErrorBubbleBack = Color.FromArgb(254, 242, 242);
    public static readonly Color ErrorBubbleText = Color.FromArgb(153, 27, 27);
    public static readonly Color ErrorBubbleBorder = Color.FromArgb(252, 165, 165);

    public static readonly Color InfoBubbleBack = Color.FromArgb(226, 232, 240);
    public static readonly Color InfoBubbleText = Color.FromArgb(51, 65, 85);

    public static readonly Color StatusConnected = Color.FromArgb(74, 222, 128);
    public static readonly Color StatusChecking = Color.FromArgb(250, 204, 21);
    public static readonly Color StatusDisconnected = Color.FromArgb(248, 113, 113);
}

namespace Chatbot.Controls;

/// <summary>
/// Sohbet balonlarını alt alta dizen, otomatik kaydırmalı liste.
/// Pencere boyutu değiştiğinde balonların genişliğini günceller ve yeni mesajda en alta kayar.
/// </summary>
public sealed class ChatMessageList : FlowLayoutPanel
{
    public ChatMessageList()
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        DoubleBuffered = true;
        BackColor = UiTheme.ChatBack;
        // Padding verilmez: FlowLayoutPanel alt boşluğu kaydırma alanına katmadığı için son balon kesiliyordu.
        Padding = Padding.Empty;
    }

    /// <summary>Balonların genişliği (dikey kaydırma çubuğu için yer bırakılır; yatay çubuk oluşmaz).</summary>
    private int BubbleWidth =>
        Math.Max(100, ClientSize.Width - Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);

    public ChatBubble AddBubble(ChatBubble bubble)
    {
        ArgumentNullException.ThrowIfNull(bubble);
        bubble.Width = BubbleWidth;
        Controls.Add(bubble);
        ScrollToBottom();
        return bubble;
    }

    /// <summary>Balonu listeden kaldırır (zaten kaldırılmışsa bir şey yapmaz).</summary>
    public void RemoveBubble(ChatBubble? bubble)
    {
        if (bubble is null || !Controls.Contains(bubble)) return;
        Controls.Remove(bubble);
        bubble.Dispose();
    }

    public void ClearBubbles()
    {
        SuspendLayout();
        try
        {
            var bubbles = Controls.OfType<ChatBubble>().ToList();
            Controls.Clear();
            foreach (var bubble in bubbles)
                bubble.Dispose();
        }
        finally
        {
            ResumeLayout();
        }
    }

    public void ScrollToBottom()
    {
        if (Controls.Count == 0) return;
        PerformLayout();
        var last = Controls[Controls.Count - 1];
        // Son balon görünür alandan uzunsa başından itibaren okunabilsin diye başına kaydır.
        if (last.Height > ClientSize.Height)
            ScrollControlIntoView(last);
        else
            AutoScrollPosition = new Point(0, DisplayRectangle.Height);
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        if (Controls.Count == 0) return;

        var width = BubbleWidth;
        SuspendLayout();
        foreach (Control control in Controls)
        {
            if (control.Width != width)
                control.Width = width;
        }
        ResumeLayout();
    }
}

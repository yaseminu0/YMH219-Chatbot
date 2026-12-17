using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Chatbot.Controls;

public enum BubbleKind
{
    User,
    Assistant,
    Error,
    Info,
    Typing
}

/// <summary>
/// Tek bir sohbet balonu. Satırın tamamını kaplar; balonu kendisi çizer
/// (kullanıcı: sağda mavi, bot: solda beyaz, hata: kırmızı, bilgi: ortada gri).
/// Yükseklik, metnin kelime kaydırmalı ölçümüne göre otomatik hesaplanır.
/// </summary>
[ToolboxItem(false)]
public sealed class ChatBubble : Control
{
    private const TextFormatFlags HeaderFlags =
        TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;

    private const TextRenderingHint TextHint = TextRenderingHint.AntiAlias;

    private const float MaxWidthRatio = 0.75f;
    private const int OuterHorizontal = 14;
    private const int OuterVertical = 5;
    private const int InnerHorizontal = 14;
    private const int InnerVertical = 9;
    private const int HeaderGap = 3;
    private const int CornerRadius = 14;

    private readonly Font _headerFont;
    private readonly System.Windows.Forms.Timer? _typingTimer;
    private string _messageText;
    private string _headerText;
    private readonly StringFormat _textFormat;
    private int _typingStep;
    private Rectangle _bubbleBounds;
    private Rectangle _headerBounds;
    private Rectangle _textBounds;

    public ChatBubble(BubbleKind kind, string messageText, string headerText = "")
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);

        Kind = kind;
        _messageText = messageText ?? string.Empty;
        _headerText = headerText ?? string.Empty;
        BackColor = UiTheme.ChatBack;
        Margin = Padding.Empty;
        Font = kind is BubbleKind.Info or BubbleKind.Typing
            ? new Font("Segoe UI", 9f, kind == BubbleKind.Typing ? FontStyle.Italic : FontStyle.Regular)
            : new Font("Segoe UI", 10.5f);
        _headerFont = new Font("Segoe UI", 8f, FontStyle.Bold);
        _textFormat = new StringFormat(StringFormat.GenericTypographic)
        {
            FormatFlags = StringFormatFlags.NoClip | StringFormatFlags.MeasureTrailingSpaces,
            Alignment = kind == BubbleKind.Info ? StringAlignment.Center : StringAlignment.Near
        };

        if (kind == BubbleKind.Typing)
        {
            _typingTimer = new System.Windows.Forms.Timer { Interval = 400 };
            _typingTimer.Tick += (_, _) => AdvanceTypingAnimation();
            _typingTimer.Start();
            UpdateTypingText();
        }
        else
        {
            ContextMenuStrip = CreateContextMenu();
        }

        AccessibleRole = AccessibleRole.StaticText;
        UpdateAccessibleText();
        RecalculateLayout();
    }

    public BubbleKind Kind { get; }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string HeaderText
    {
        get => _headerText;
        set
        {
            _headerText = value ?? string.Empty;
            UpdateAccessibleText();
            RecalculateLayout();
            Invalidate();
        }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        RecalculateLayout();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var (back, fore, header, border) = GetColors();
        using (var path = CreateRoundedRectangle(_bubbleBounds, LogicalToDeviceUnits(CornerRadius)))
        {
            using var brush = new SolidBrush(back);
            g.FillPath(brush, path);
            if (border is { } borderColor)
            {
                using var pen = new Pen(borderColor);
                g.DrawPath(pen, path);
            }
        }

        if (_headerText.Length > 0)
            TextRenderer.DrawText(g, _headerText, _headerFont, _headerBounds, header,
                HeaderFlags | TextFormatFlags.EndEllipsis);

        g.TextRenderingHint = TextHint;
        using var textBrush = new SolidBrush(fore);
        g.DrawString(_messageText, Font, textBrush, _textBounds, _textFormat);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _typingTimer?.Dispose();
            _headerFont.Dispose();
            _textFormat.Dispose();
            Font.Dispose();
            ContextMenuStrip?.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>Balonun konumunu ve satır yüksekliğini metin ölçümüne göre hesaplar.</summary>
    private void RecalculateLayout()
    {
        if (Width <= 0) return;

        var outerH = LogicalToDeviceUnits(OuterHorizontal);
        var outerV = LogicalToDeviceUnits(OuterVertical);
        var innerH = LogicalToDeviceUnits(InnerHorizontal);
        var innerV = LogicalToDeviceUnits(InnerVertical);
        var gap = LogicalToDeviceUnits(HeaderGap);

        var maxBubbleWidth = Kind == BubbleKind.Info
            ? Width - 2 * outerH
            : (int)(Width * MaxWidthRatio);
        var maxTextWidth = Math.Max(40, maxBubbleWidth - 2 * innerH);

        var textSize = MeasureMessage(maxTextWidth);
        textSize.Width = Math.Min(textSize.Width + 2, maxTextWidth);

        var headerSize = _headerText.Length == 0
            ? Size.Empty
            : TextRenderer.MeasureText(_headerText, _headerFont, new Size(maxTextWidth, int.MaxValue),
                HeaderFlags);
        headerSize.Width = Math.Min(headerSize.Width, maxTextWidth);

        var contentWidth = Math.Max(textSize.Width, headerSize.Width);
        var headerHeight = headerSize.Height == 0 ? 0 : headerSize.Height + gap;
        var bubbleWidth = contentWidth + 2 * innerH;
        var bubbleHeight = headerHeight + textSize.Height + 2 * innerV;

        var x = Kind switch
        {
            BubbleKind.User => Width - outerH - bubbleWidth,
            BubbleKind.Info => (Width - bubbleWidth) / 2,
            _ => outerH
        };

        _bubbleBounds = new Rectangle(x, outerV, bubbleWidth, bubbleHeight);
        _headerBounds = new Rectangle(x + innerH, outerV + innerV, contentWidth, headerSize.Height);
        _textBounds = new Rectangle(x + innerH, outerV + innerV + headerHeight, contentWidth, textSize.Height);

        var newHeight = bubbleHeight + 2 * outerV + 1;
        if (Height != newHeight)
            Height = newHeight;
    }

    /// <summary>
    /// Metni çizimde kullanılan ayarlarla ölçer. TextRenderer (GDI) yerine Graphics (GDI+) kullanılır,
    /// çünkü GDI satır sonunda Türkçe harf içeren kelimeleri ortadan bölüyor.
    /// </summary>
    private Size MeasureMessage(int maxWidth)
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        g.TextRenderingHint = TextHint;
        return Size.Ceiling(g.MeasureString(_messageText, Font, new SizeF(maxWidth, float.MaxValue), _textFormat));
    }

    private (Color Back, Color Fore, Color Header, Color? Border) GetColors() => Kind switch
    {
        BubbleKind.User => (UiTheme.UserBubbleBack, UiTheme.UserBubbleText, UiTheme.UserBubbleHeader, null),
        BubbleKind.Error => (UiTheme.ErrorBubbleBack, UiTheme.ErrorBubbleText, UiTheme.ErrorBubbleText, UiTheme.ErrorBubbleBorder),
        BubbleKind.Info => (UiTheme.InfoBubbleBack, UiTheme.InfoBubbleText, UiTheme.InfoBubbleText, null),
        BubbleKind.Typing => (UiTheme.BotBubbleBack, UiTheme.TextSecondary, UiTheme.TextSecondary, UiTheme.BotBubbleBorder),
        _ => (UiTheme.BotBubbleBack, UiTheme.BotBubbleText, UiTheme.Accent, UiTheme.BotBubbleBorder)
    };

    /// <summary>Balon kendi çizildiği için metni ekran okuyuculara ayrıca bildirir.</summary>
    private void UpdateAccessibleText()
    {
        AccessibleName = _headerText.Length == 0 ? _messageText : $"{_headerText}: {_messageText}";
        Text = AccessibleName;
    }

    private void AdvanceTypingAnimation()
    {
        _typingStep = (_typingStep + 1) % 4;
        UpdateTypingText();
    }

    private void UpdateTypingText()
    {
        // Genişlik sabit kalsın diye noktalar boşlukla tamamlanır.
        _messageText = "Yanıt hazırlanıyor" + new string('.', _typingStep) + new string(' ', 3 - _typingStep);
        Invalidate();
    }

    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Metni kopyala", null, (_, _) =>
        {
            if (_messageText.Length > 0)
                Clipboard.SetText(_messageText);
        });
        return menu;
    }

    private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
    {
        var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }
}

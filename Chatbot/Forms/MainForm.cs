using Chatbot.Controls;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot.Forms;

/// <summary>
/// Ana pencere. Yalnızca kullanıcı etkileşiminden sorumludur:
/// HTTP, JSON ve geçmiş yönetimi <see cref="IChatService"/> içinde,
/// dosya işlemleri <see cref="ConversationRepository"/> içindedir.
/// </summary>
public partial class MainForm : Form
{
    private enum ConnectionState
    {
        Checking,
        Connected,
        Disconnected
    }

    private readonly IChatService _chatService;
    private readonly ConversationRepository _repository;
    private readonly string _defaultSystemPrompt;

    private CancellationTokenSource? _sendCts;
    private ConnectionState _connectionState = ConnectionState.Checking;
    private bool _isCheckingConnection;
    private bool _isBusy;

    public MainForm(IChatService chatService, ConversationRepository repository)
    {
        _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _defaultSystemPrompt = chatService.SystemPrompt;

        InitializeComponent();
        ApplyTheme();

        cmbModel.Text = _chatService.Model;
        txtSystemPrompt.Text = _defaultSystemPrompt;
        lblServerAddress.Text = _chatService.ServiceAddress.ToString().TrimEnd('/');
        UpdateControls();
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        AddInfo("Merhaba! Mesajınızı aşağıya yazıp Enter'a basarak sohbete başlayabilirsiniz.");
        txtInput.Focus();
        await RefreshModelsAsync();
        connectionTimer.Start();
    }

    // ---------------------------------------------------------------- Mesaj gönderme

    private async void btnSend_Click(object? sender, EventArgs e) => await SendCurrentMessageAsync();

    private async void txtInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift) return;

        e.SuppressKeyPress = true; // Enter yeni satır eklemesin.
        await SendCurrentMessageAsync();
    }

    private void txtInput_TextChanged(object? sender, EventArgs e) => UpdateControls();

    private async Task SendCurrentMessageAsync()
    {
        if (_isBusy) return;

        var text = txtInput.Text.Trim();
        if (text.Length == 0) return;

        if (text.Equals("/temizle", StringComparison.OrdinalIgnoreCase))
        {
            txtInput.Clear();
            ClearConversation();
            return;
        }

        ApplySelectedModel();
        txtInput.Clear();

        var userBubble = messageList.AddBubble(new ChatBubble(BubbleKind.User, text, $"Siz · {DateTime.Now:HH:mm}"));
        var typingBubble = messageList.AddBubble(new ChatBubble(BubbleKind.Typing, string.Empty));

        using var cts = new CancellationTokenSource();
        _sendCts = cts;
        SetBusy(true);
        SetStatus("Yanıt bekleniyor...");

        try
        {
            var reply = await _chatService.SendMessageAsync(text, cts.Token);
            if (IsDisposed) return;

            messageList.RemoveBubble(typingBubble);
            messageList.AddBubble(new ChatBubble(
                BubbleKind.Assistant, reply.Message.Content, $"Asistan · {reply.Model} · {DateTime.Now:HH:mm}"));
            lblLastResponse.Text = $"Son yanıt: {reply.Elapsed.TotalSeconds:0.0} sn · {reply.TokenCount} token";
            SetConnectionState(ConnectionState.Connected);
            SetStatus("Yanıt alındı.");
        }
        catch (ChatServiceException ex)
        {
            if (IsDisposed) return;

            messageList.RemoveBubble(typingBubble);
            userBubble.HeaderText = "Siz · gönderilemedi";
            ShowSendFailure(ex);
            RestoreUnsentText(text);
        }
        finally
        {
            _sendCts = null;
            if (!IsDisposed)
            {
                messageList.RemoveBubble(typingBubble);
                SetBusy(false);
                txtInput.Focus();
            }
        }
    }

    private void ShowSendFailure(ChatServiceException ex)
    {
        if (ex.Kind == ChatErrorKind.Cancelled)
        {
            AddInfo("Yanıt durduruldu. Bu mesaj sohbet geçmişine eklenmedi.");
            SetStatus("İstek iptal edildi.");
            return;
        }

        if (ex.Kind == ChatErrorKind.ServiceUnavailable)
            SetConnectionState(ConnectionState.Disconnected);

        AddError(ex.UserMessage);
        SetStatus("Mesaj gönderilemedi.");
    }

    /// <summary>Gönderilemeyen metni giriş kutusuna geri koyar (kullanıcı bu sırada yeni metin yazmadıysa).</summary>
    private void RestoreUnsentText(string text)
    {
        if (txtInput.TextLength > 0) return;
        txtInput.Text = text;
        txtInput.SelectionStart = txtInput.TextLength;
    }

    private void btnStop_Click(object? sender, EventArgs e) => _sendCts?.Cancel();

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && _isBusy)
        {
            e.SuppressKeyPress = true;
            _sendCts?.Cancel();
        }
    }

    // ---------------------------------------------------------------- Bağlantı ve model seçimi

    private async void btnRefreshModels_Click(object? sender, EventArgs e) => await RefreshModelsAsync();

    /// <summary>Modelleri Ollama'dan okuyup listeler; başarısızsa hatayı sohbet alanında gösterir.</summary>
    private async Task RefreshModelsAsync()
    {
        if (_isCheckingConnection) return;

        SetConnectionState(ConnectionState.Checking);
        var error = await TryLoadModelsAsync();
        if (IsDisposed) return;

        if (error is not null)
        {
            AddError(error.UserMessage);
            SetStatus("Ollama servisine bağlanılamadı.");
            return;
        }

        SetStatus($"{cmbModel.Items.Count} model bulundu.");
        if (cmbModel.Items.Count == 0)
            AddInfo($"Ollama'da yüklü model yok. Komut satırında 'ollama pull {_chatService.Model}' çalıştırın.");
        else if (!IsInstalled(_chatService.Model))
            AddInfo($"'{_chatService.Model}' modeli yüklü değil. Listeden yüklü bir model seçin.");
    }

    /// <summary>Bağlantı durumunu belirli aralıklarla sessizce yeniler.</summary>
    private async void connectionTimer_Tick(object? sender, EventArgs e)
    {
        if (_isBusy || _isCheckingConnection || cmbModel.Focused || cmbModel.DroppedDown) return;

        var previousState = _connectionState;
        await TryLoadModelsAsync();
        if (IsDisposed || _connectionState == previousState) return;

        SetStatus(_connectionState == ConnectionState.Connected
            ? "Ollama bağlantısı yeniden kuruldu."
            : "Ollama bağlantısı kesildi.");
    }

    private async Task<ChatServiceException?> TryLoadModelsAsync()
    {
        _isCheckingConnection = true;
        UpdateControls();
        try
        {
            var models = await _chatService.GetAvailableModelsAsync();
            if (IsDisposed) return null;

            if (!cmbModel.Items.Cast<string>().SequenceEqual(models))
            {
                cmbModel.Items.Clear();
                cmbModel.Items.AddRange([.. models]);
                cmbModel.Text = _chatService.Model;
            }
            SetConnectionState(ConnectionState.Connected);
            return null;
        }
        catch (ChatServiceException ex)
        {
            if (!IsDisposed) SetConnectionState(ConnectionState.Disconnected);
            return ex;
        }
        finally
        {
            _isCheckingConnection = false;
            if (!IsDisposed) UpdateControls();
        }
    }

    private bool IsInstalled(string model) =>
        cmbModel.Items.Cast<string>().Contains(model, StringComparer.OrdinalIgnoreCase);

    private void cmbModel_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        // Bu olayda Text henüz güncellenmemiş olabilir; seçilen öğe kullanılır.
        if (cmbModel.SelectedItem is string model)
            ChangeModel(model);
    }

    private void cmbModel_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        ApplySelectedModel();
        txtInput.Focus();
    }

    private void cmbModel_Leave(object? sender, EventArgs e) => ApplySelectedModel();

    private void ApplySelectedModel()
    {
        if (string.IsNullOrWhiteSpace(cmbModel.Text))
            cmbModel.Text = _chatService.Model;
        else
            ChangeModel(cmbModel.Text.Trim());
    }

    private void ChangeModel(string model)
    {
        if (model == _chatService.Model) return;

        _chatService.Model = model;
        AddInfo($"Model değiştirildi: {model}. Sohbet geçmişi korunuyor.");
        SetStatus($"Seçili model: {model}");
    }

    // ---------------------------------------------------------------- Sistem talimatı

    private void txtSystemPrompt_TextChanged(object? sender, EventArgs e) =>
        _chatService.SystemPrompt = txtSystemPrompt.Text;

    private void btnResetSystemPrompt_Click(object? sender, EventArgs e)
    {
        txtSystemPrompt.Text = _defaultSystemPrompt;
        SetStatus("Varsayılan sistem talimatı geri yüklendi.");
    }

    private void btnToggleSystemPrompt_Click(object? sender, EventArgs e)
    {
        pnlSystemPrompt.Visible = !pnlSystemPrompt.Visible;
        btnToggleSystemPrompt.Text = pnlSystemPrompt.Visible ? "Sistem talimatı ▲" : "Sistem talimatı ▼";
    }

    // ---------------------------------------------------------------- Temizleme, kaydetme, yükleme

    private void btnClear_Click(object? sender, EventArgs e)
    {
        if (_chatService.History.Count > 0 && !Confirm("Sohbet geçmişi silinecek. Devam edilsin mi?"))
            return;
        ClearConversation();
    }

    private void ClearConversation()
    {
        _chatService.ClearHistory();
        messageList.ClearBubbles();
        lblLastResponse.Text = "Son yanıt: -";
        AddInfo("Sohbet temizlendi. Bot önceki mesajları artık hatırlamıyor.");
        SetStatus("Sohbet geçmişi temizlendi.");
        UpdateControls();
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Sohbeti kaydet",
            Filter = ConversationRepository.FileDialogFilter,
            FileName = $"sohbet-{DateTime.Now:yyyyMMdd-HHmm}{ConversationRepository.FileExtension}",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var snapshot = new ConversationSnapshot
        {
            Model = _chatService.Model,
            SystemPrompt = _chatService.SystemPrompt,
            Messages = [.. _chatService.History]
        };

        try
        {
            await _repository.SaveAsync(dialog.FileName, snapshot);
            SetStatus($"Sohbet kaydedildi: {dialog.FileName}");
        }
        catch (ConversationFileException ex)
        {
            ShowFileError(ex);
        }
    }

    private async void btnLoad_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sohbet yükle",
            Filter = ConversationRepository.FileDialogFilter,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (_chatService.History.Count > 0 &&
            !Confirm("Mevcut sohbetin yerine dosyadaki sohbet yüklenecek. Devam edilsin mi?"))
            return;

        // Dosya okunurken yeni mesaj gönderilmesin; geçmiş iki işlem arasında karışmasın.
        SetBusy(true);
        try
        {
            var snapshot = await _repository.LoadAsync(dialog.FileName);
            if (IsDisposed) return;
            ShowLoadedConversation(snapshot, Path.GetFileName(dialog.FileName));
        }
        catch (ConversationFileException ex)
        {
            ShowFileError(ex);
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void ShowLoadedConversation(ConversationSnapshot snapshot, string fileName)
    {
        _chatService.LoadHistory(snapshot.Messages);
        txtSystemPrompt.Text = snapshot.SystemPrompt;
        if (!string.IsNullOrWhiteSpace(snapshot.Model))
        {
            _chatService.Model = snapshot.Model;
            cmbModel.Text = _chatService.Model;
        }

        messageList.ClearBubbles();
        lblLastResponse.Text = "Son yanıt: -";
        foreach (var message in _chatService.History)
        {
            messageList.AddBubble(message.IsFromUser
                ? new ChatBubble(BubbleKind.User, message.Content, "Siz")
                : new ChatBubble(BubbleKind.Assistant, message.Content, "Asistan"));
        }
        AddInfo($"'{fileName}' yüklendi ({snapshot.Messages.Count} mesaj). Sohbete kaldığınız yerden devam edebilirsiniz.");
        SetStatus("Sohbet dosyadan yüklendi.");
    }

    // ---------------------------------------------------------------- Arayüz yardımcıları

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        UpdateControls();
    }

    /// <summary>Düğmelerin etkinliğini tek yerden, mevcut duruma göre belirler.</summary>
    private void UpdateControls()
    {
        var historyCount = _chatService.History.Count;
        btnSend.Enabled = !_isBusy && !string.IsNullOrWhiteSpace(txtInput.Text);
        btnSend.BackColor = btnSend.Enabled ? UiTheme.Accent : UiTheme.Border;
        btnStop.Enabled = _sendCts is not null && _isBusy;
        btnClear.Enabled = !_isBusy;
        btnLoad.Enabled = !_isBusy;
        btnSave.Enabled = !_isBusy && historyCount > 0;
        cmbModel.Enabled = !_isBusy;
        btnRefreshModels.Enabled = !_isBusy && !_isCheckingConnection;
        txtSystemPrompt.ReadOnly = _isBusy;
        btnResetSystemPrompt.Enabled = !_isBusy;
        lblMessageCount.Text = $"Geçmiş: {historyCount} mesaj";
    }

    private void SetConnectionState(ConnectionState state)
    {
        _connectionState = state;
        (lblConnection.Text, lblConnection.ForeColor) = _connectionState switch
        {
            ConnectionState.Connected => ("● Ollama bağlı", UiTheme.StatusConnected),
            ConnectionState.Disconnected => ("● Ollama bağlantısı yok", UiTheme.StatusDisconnected),
            _ => ("● Bağlantı kontrol ediliyor...", UiTheme.StatusChecking)
        };
    }

    private void SetStatus(string text) => lblStatus.Text = text;

    private void AddInfo(string text) => messageList.AddBubble(new ChatBubble(BubbleKind.Info, text));

    private void AddError(string text) => messageList.AddBubble(new ChatBubble(BubbleKind.Error, text, "Hata"));

    private bool Confirm(string question) =>
        MessageBox.Show(this, question, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void ShowFileError(ConversationFileException ex)
    {
        SetStatus("Dosya işlemi başarısız.");
        MessageBox.Show(this, ex.Message, "Dosya hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void ApplyTheme()
    {
        foreach (var button in new[]
                 {
                     btnRefreshModels, btnToggleSystemPrompt, btnSave, btnLoad, btnClear, btnResetSystemPrompt, btnStop
                 })
        {
            StyleButton(button, UiTheme.PanelBack, UiTheme.TextPrimary, UiTheme.SubtlePanelBack);
            button.FlatAppearance.BorderColor = UiTheme.Border;
        }

        StyleButton(btnSend, UiTheme.Accent, Color.White, UiTheme.AccentHover);
        btnSend.FlatAppearance.BorderSize = 0;

        toolTip.SetToolTip(cmbModel, "Listeden seçin veya model adını yazıp Enter'a basın.");
        toolTip.SetToolTip(btnStop, "Yanıtı beklemeyi bırak (Esc)");
        toolTip.SetToolTip(btnClear, "Sohbet geçmişini sil (/temizle)");
        toolTip.SetToolTip(btnSave, "Sohbeti JSON dosyasına kaydet");
        toolTip.SetToolTip(btnLoad, "Kaydedilmiş sohbeti aç");
    }

    private static void StyleButton(Button button, Color back, Color fore, Color hover)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = back;
        button.ForeColor = fore;
        button.FlatAppearance.MouseOverBackColor = hover;
        button.Cursor = Cursors.Hand;
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        connectionTimer.Stop();
        _sendCts?.Cancel();
    }
}

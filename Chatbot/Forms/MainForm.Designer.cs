namespace Chatbot.Forms;

partial class MainForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _sendCts?.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlHeader = new Panel();
        lblServerAddress = new Label();
        lblConnection = new Label();
        lblSubtitle = new Label();
        lblTitle = new Label();
        pnlToolbar = new Panel();
        btnClear = new Button();
        btnLoad = new Button();
        btnSave = new Button();
        btnToggleSystemPrompt = new Button();
        btnRefreshModels = new Button();
        cmbModel = new ComboBox();
        lblModel = new Label();
        pnlSystemPrompt = new Panel();
        btnResetSystemPrompt = new Button();
        txtSystemPrompt = new TextBox();
        lblSystemPrompt = new Label();
        messageList = new Chatbot.Controls.ChatMessageList();
        pnlInput = new Panel();
        btnStop = new Button();
        btnSend = new Button();
        txtInput = new TextBox();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        lblMessageCount = new ToolStripStatusLabel();
        lblLastResponse = new ToolStripStatusLabel();
        toolTip = new ToolTip(components);
        connectionTimer = new System.Windows.Forms.Timer(components);
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        pnlSystemPrompt.SuspendLayout();
        pnlInput.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlHeader
        //
        pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
        pnlHeader.Controls.Add(lblServerAddress);
        pnlHeader.Controls.Add(lblConnection);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1000, 66);
        pnlHeader.TabIndex = 0;
        //
        // lblServerAddress
        //
        lblServerAddress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblServerAddress.Font = new Font("Segoe UI", 8.5F);
        lblServerAddress.ForeColor = Color.FromArgb(148, 163, 184);
        lblServerAddress.Location = new Point(584, 36);
        lblServerAddress.Name = "lblServerAddress";
        lblServerAddress.Size = new Size(400, 20);
        lblServerAddress.TabIndex = 3;
        lblServerAddress.Text = "http://localhost:11434";
        lblServerAddress.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblConnection
        //
        lblConnection.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblConnection.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblConnection.ForeColor = Color.FromArgb(250, 204, 21);
        lblConnection.Location = new Point(584, 10);
        lblConnection.Name = "lblConnection";
        lblConnection.Size = new Size(400, 24);
        lblConnection.TabIndex = 2;
        lblConnection.Text = "● Bağlantı kontrol ediliyor...";
        lblConnection.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
        lblSubtitle.Location = new Point(20, 40);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Ollama ile yerel büyük dil modeli (LLM) sohbet uygulaması";
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(16, 8);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "YMH219 Sohbet Botu";
        //
        // pnlToolbar
        //
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Controls.Add(btnClear);
        pnlToolbar.Controls.Add(btnLoad);
        pnlToolbar.Controls.Add(btnSave);
        pnlToolbar.Controls.Add(btnToggleSystemPrompt);
        pnlToolbar.Controls.Add(btnRefreshModels);
        pnlToolbar.Controls.Add(cmbModel);
        pnlToolbar.Controls.Add(lblModel);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 66);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1000, 50);
        pnlToolbar.TabIndex = 1;
        //
        // btnClear
        //
        btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClear.Location = new Point(894, 11);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(90, 29);
        btnClear.TabIndex = 6;
        btnClear.Text = "Temizle";
        btnClear.Click += btnClear_Click;
        //
        // btnLoad
        //
        btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLoad.Location = new Point(796, 11);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(90, 29);
        btnLoad.TabIndex = 5;
        btnLoad.Text = "Yükle";
        btnLoad.Click += btnLoad_Click;
        //
        // btnSave
        //
        btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSave.Location = new Point(698, 11);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(90, 29);
        btnSave.TabIndex = 4;
        btnSave.Text = "Kaydet";
        btnSave.Click += btnSave_Click;
        //
        // btnToggleSystemPrompt
        //
        btnToggleSystemPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnToggleSystemPrompt.Location = new Point(560, 11);
        btnToggleSystemPrompt.Name = "btnToggleSystemPrompt";
        btnToggleSystemPrompt.Size = new Size(130, 29);
        btnToggleSystemPrompt.TabIndex = 3;
        btnToggleSystemPrompt.Text = "Sistem talimatı ▲";
        btnToggleSystemPrompt.Click += btnToggleSystemPrompt_Click;
        //
        // btnRefreshModels
        //
        btnRefreshModels.Location = new Point(300, 11);
        btnRefreshModels.Name = "btnRefreshModels";
        btnRefreshModels.Size = new Size(130, 29);
        btnRefreshModels.TabIndex = 2;
        btnRefreshModels.Text = "Modelleri yenile";
        btnRefreshModels.Click += btnRefreshModels_Click;
        //
        // cmbModel
        //
        cmbModel.Font = new Font("Segoe UI", 10F);
        cmbModel.Location = new Point(72, 12);
        cmbModel.Name = "cmbModel";
        cmbModel.Size = new Size(220, 25);
        cmbModel.TabIndex = 1;
        cmbModel.SelectionChangeCommitted += cmbModel_SelectionChangeCommitted;
        cmbModel.KeyDown += cmbModel_KeyDown;
        cmbModel.Leave += cmbModel_Leave;
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblModel.ForeColor = Color.FromArgb(51, 65, 85);
        lblModel.Location = new Point(16, 16);
        lblModel.Name = "lblModel";
        lblModel.TabIndex = 0;
        lblModel.Text = "Model:";
        //
        // pnlSystemPrompt
        //
        pnlSystemPrompt.BackColor = Color.FromArgb(248, 250, 252);
        pnlSystemPrompt.Controls.Add(btnResetSystemPrompt);
        pnlSystemPrompt.Controls.Add(txtSystemPrompt);
        pnlSystemPrompt.Controls.Add(lblSystemPrompt);
        pnlSystemPrompt.Dock = DockStyle.Top;
        pnlSystemPrompt.Location = new Point(0, 116);
        pnlSystemPrompt.Name = "pnlSystemPrompt";
        pnlSystemPrompt.Size = new Size(1000, 94);
        pnlSystemPrompt.TabIndex = 2;
        //
        // btnResetSystemPrompt
        //
        btnResetSystemPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnResetSystemPrompt.Location = new Point(854, 30);
        btnResetSystemPrompt.Name = "btnResetSystemPrompt";
        btnResetSystemPrompt.Size = new Size(130, 29);
        btnResetSystemPrompt.TabIndex = 2;
        btnResetSystemPrompt.Text = "Varsayılana dön";
        btnResetSystemPrompt.Click += btnResetSystemPrompt_Click;
        //
        // txtSystemPrompt
        //
        txtSystemPrompt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSystemPrompt.BorderStyle = BorderStyle.FixedSingle;
        txtSystemPrompt.Font = new Font("Segoe UI", 9.5F);
        txtSystemPrompt.Location = new Point(16, 30);
        txtSystemPrompt.Multiline = true;
        txtSystemPrompt.Name = "txtSystemPrompt";
        txtSystemPrompt.PlaceholderText = "Örn: Sen bir C# ders asistanısın. Kısa ve örnekli yanıt ver.";
        txtSystemPrompt.ScrollBars = ScrollBars.Vertical;
        txtSystemPrompt.Size = new Size(828, 54);
        txtSystemPrompt.TabIndex = 1;
        txtSystemPrompt.TextChanged += txtSystemPrompt_TextChanged;
        //
        // lblSystemPrompt
        //
        lblSystemPrompt.AutoSize = true;
        lblSystemPrompt.Font = new Font("Segoe UI", 9F);
        lblSystemPrompt.ForeColor = Color.FromArgb(100, 116, 139);
        lblSystemPrompt.Location = new Point(14, 8);
        lblSystemPrompt.Name = "lblSystemPrompt";
        lblSystemPrompt.TabIndex = 0;
        lblSystemPrompt.Text = "Sistem talimatı (botun rolü) — her istekte modele ilk mesaj olarak gönderilir:";
        //
        // messageList
        //
        messageList.Dock = DockStyle.Fill;
        messageList.Location = new Point(0, 210);
        messageList.Name = "messageList";
        messageList.Size = new Size(1000, 390);
        messageList.TabIndex = 3;
        //
        // pnlInput
        //
        pnlInput.BackColor = Color.White;
        pnlInput.Controls.Add(btnStop);
        pnlInput.Controls.Add(btnSend);
        pnlInput.Controls.Add(txtInput);
        pnlInput.Dock = DockStyle.Bottom;
        pnlInput.Location = new Point(0, 600);
        pnlInput.Name = "pnlInput";
        pnlInput.Size = new Size(1000, 96);
        pnlInput.TabIndex = 4;
        //
        // btnStop
        //
        btnStop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnStop.Enabled = false;
        btnStop.Location = new Point(874, 56);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(110, 29);
        btnStop.TabIndex = 2;
        btnStop.Text = "Durdur";
        btnStop.Click += btnStop_Click;
        //
        // btnSend
        //
        btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSend.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnSend.Location = new Point(874, 12);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(110, 38);
        btnSend.TabIndex = 1;
        btnSend.Text = "Gönder";
        btnSend.Click += btnSend_Click;
        //
        // txtInput
        //
        txtInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtInput.BorderStyle = BorderStyle.FixedSingle;
        txtInput.Font = new Font("Segoe UI", 10.5F);
        txtInput.Location = new Point(16, 12);
        txtInput.Multiline = true;
        txtInput.Name = "txtInput";
        txtInput.PlaceholderText = "Mesajınızı yazın...  (Enter: gönder · Shift+Enter: yeni satır · /temizle: geçmişi sil)";
        txtInput.ScrollBars = ScrollBars.Vertical;
        txtInput.Size = new Size(848, 73);
        txtInput.TabIndex = 0;
        txtInput.TextChanged += txtInput_TextChanged;
        txtInput.KeyDown += txtInput_KeyDown;
        //
        // statusStrip
        //
        statusStrip.BackColor = Color.FromArgb(248, 250, 252);
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblMessageCount, lblLastResponse });
        statusStrip.Location = new Point(0, 696);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1000, 24);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 5;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblMessageCount
        //
        lblMessageCount.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblMessageCount.Name = "lblMessageCount";
        lblMessageCount.Text = "Geçmiş: 0 mesaj";
        //
        // lblLastResponse
        //
        lblLastResponse.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblLastResponse.Name = "lblLastResponse";
        lblLastResponse.Text = "Son yanıt: -";
        //
        // connectionTimer
        //
        connectionTimer.Interval = 15000;
        connectionTimer.Tick += connectionTimer_Tick;
        //
        // MainForm
        //
        AcceptButton = null;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1000, 720);
        Controls.Add(messageList);
        Controls.Add(pnlSystemPrompt);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Controls.Add(pnlInput);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MinimumSize = new Size(900, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Sohbet Botu";
        FormClosing += MainForm_FormClosing;
        KeyDown += MainForm_KeyDown;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        pnlSystemPrompt.ResumeLayout(false);
        pnlSystemPrompt.PerformLayout();
        pnlInput.ResumeLayout(false);
        pnlInput.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblConnection;
    private Label lblServerAddress;
    private Panel pnlToolbar;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnRefreshModels;
    private Button btnToggleSystemPrompt;
    private Button btnSave;
    private Button btnLoad;
    private Button btnClear;
    private Panel pnlSystemPrompt;
    private Label lblSystemPrompt;
    private TextBox txtSystemPrompt;
    private Button btnResetSystemPrompt;
    private Chatbot.Controls.ChatMessageList messageList;
    private Panel pnlInput;
    private TextBox txtInput;
    private Button btnSend;
    private Button btnStop;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private ToolStripStatusLabel lblMessageCount;
    private ToolStripStatusLabel lblLastResponse;
    private ToolTip toolTip;
    private System.Windows.Forms.Timer connectionTimer;
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChatApp
{
    public class ChatForm : Form
    {
        private RichTextBox rtbMessages;
        private TextBox txtInput;
        private Button btnSend;
        private Label lblStatus;

        private readonly string _username;
        private readonly string _host;
        private readonly int _port;
        private readonly bool _isHost;

        private ChatServer _server;
        private ChatClient _client;

        // ── Renkler ──
        private static readonly Color ColBg       = Color.FromArgb(14,  14,  16);
        private static readonly Color ColSurface  = Color.FromArgb(24,  24,  28);
        private static readonly Color ColAccent   = Color.FromArgb(232, 201, 122);
        private static readonly Color ColText     = Color.FromArgb(232, 228, 220);
        private static readonly Color ColMuted    = Color.FromArgb(107, 107, 114);
        private static readonly Color ColGreen    = Color.FromArgb(160, 210, 160);
        private static readonly Color ColRed      = Color.FromArgb(220,  80,  80);

        public ChatForm(string username, string host, int port, bool isHost)
        {
            _username = username;
            _host     = host;
            _port     = port;
            _isHost   = isHost;

            BuildUI();
            // UI tamamen hazır olduktan sonra bağlan
            Load += (s, e) => StartConnection();
        }

        // ────────────────────────────────────────────
        //  UI
        // ────────────────────────────────────────────
        private void BuildUI()
        {
            Text            = $"Sohbet — {_username}";
            Size            = new Size(700, 560);
            MinimumSize     = new Size(500, 400);
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = ColBg;
            ForeColor       = ColText;
            Font            = new Font("Consolas", 10f);

            // Header
            var header = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 54,
                BackColor = ColSurface
            };
            var lblTitle = new Label
            {
                Text      = "💬  Sohbet Odası",
                Font      = new Font("Georgia", 14f, FontStyle.Italic),
                ForeColor = ColAccent,
                AutoSize  = true,
                Location  = new Point(16, 14)
            };
            lblStatus = new Label
            {
                Text      = "Bağlanıyor…",
                Font      = new Font("Consolas", 8f),
                ForeColor = ColMuted,
                AutoSize  = true,
                Location  = new Point(300, 20)
            };
            header.Controls.AddRange(new Control[] { lblTitle, lblStatus });

            // Mesaj kutusu
            rtbMessages = new RichTextBox
            {
                Dock        = DockStyle.Fill,
                ReadOnly    = true,
                BackColor   = ColBg,
                ForeColor   = ColText,
                Font        = new Font("Consolas", 10f),
                BorderStyle = BorderStyle.None,
                Padding     = new Padding(12),
                ScrollBars  = RichTextBoxScrollBars.Vertical,
                WordWrap    = true
            };

            // Giriş paneli
            var inputPanel = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 56,
                BackColor = ColSurface,
                Padding   = new Padding(10, 8, 10, 8)
            };
            txtInput = new TextBox
            {
                Dock        = DockStyle.Fill,
                BackColor   = ColBg,
                ForeColor   = ColText,
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Consolas", 10.5f)
            };
            txtInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SendMessage();
                }
            };
            btnSend = new Button
            {
                Text      = "→",
                Dock      = DockStyle.Right,
                Width     = 54,
                BackColor = ColAccent,
                ForeColor = ColBg,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Consolas", 14f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) => SendMessage();

            inputPanel.Controls.Add(txtInput);
            inputPanel.Controls.Add(btnSend);

            // Ince çizgi
            var line = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(42, 42, 48) };

            Controls.Add(rtbMessages);
            Controls.Add(line);
            Controls.Add(inputPanel);
            Controls.Add(header);

            FormClosing += OnClosing;
        }

        // ────────────────────────────────────────────
        //  Bağlantı
        // ────────────────────────────────────────────
        private void StartConnection()
        {
            if (_isHost)
            {
                _server = new ChatServer();
                try { _server.Start(_port); }
                catch (Exception ex)
                {
                    Print($"[HATA] Sunucu başlatılamadı: {ex.Message}", ColRed);
                    return;
                }
            }

            string host = _isHost ? "127.0.0.1" : _host;
            _client = new ChatClient();
            _client.MessageReceived += OnMessage;
            _client.Disconnected    += OnDisconnected;

            // Sunucunun dinlemeye başlaması için en fazla 2 sn bekle
            bool ok = false;
            for (int i = 0; i < 10 && !ok; i++)
            {
                System.Threading.Thread.Sleep(200);
                ok = _client.Connect(host, _port, _username);
            }

            if (ok)
                SafeUI(() => lblStatus.Text = _isHost
                    ? $"Sunucu — port {_port}  ✓"
                    : $"Bağlandı → {host}:{_port}  ✓");
            else
                Print($"[HATA] Sunucuya bağlanılamadı → {host}:{_port}", ColRed);
        }

        // ────────────────────────────────────────────
        //  Olaylar
        // ────────────────────────────────────────────
        private void OnMessage(string line)
        {
            SafeUI(() => Print(line));
        }

        private void OnDisconnected()
        {
            SafeUI(() =>
            {
                lblStatus.Text = "Bağlantı kesildi ✗";
                Print("[Sunucu bağlantısı kesildi]", ColMuted);
            });
        }

        private void SendMessage()
        {
            string text = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(text)) return;
            _client?.Send(text);
            txtInput.Clear();
        }

        private void OnClosing(object sender, FormClosingEventArgs e)
        {
            try { _client?.Disconnect(); } catch { }
            try { _server?.Stop();      } catch { }
        }

        // ────────────────────────────────────────────
        //  Yardımcılar
        // ────────────────────────────────────────────

        // Mesajı renkli yazdır
        private void Print(string text, Color? col = null)
        {
            Color c = col ?? ColorFor(text);
            rtbMessages.SelectionStart  = rtbMessages.TextLength;
            rtbMessages.SelectionLength = 0;
            rtbMessages.SelectionColor  = c;
            rtbMessages.AppendText(text + "\n");
            rtbMessages.ScrollToCaret();
        }

        private Color ColorFor(string text)
        {
            if (text.Contains("***"))            return ColMuted;   // sistem
            if (text.Contains($"] {_username}:")) return ColAccent;  // ben
            return ColGreen;                                         // diğerleri
        }

        // Thread-safe UI güncellemesi için güvenli sarmalayıcı
        private void SafeUI(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired) Invoke(action);
                else action();
            }
            catch (ObjectDisposedException) { }
        }
    }
}

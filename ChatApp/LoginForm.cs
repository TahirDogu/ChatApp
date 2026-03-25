using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChatApp
{
    public class LoginForm : Form
    {
        private RadioButton rbHost, rbJoin;
        private TextBox txtUsername, txtHost, txtPort;
        private Button btnStart;

        public LoginForm()
        {
            Build();
        }

        private void Build()
        {
            Text = "Sohbet — Başlangıç";
            Size = new Size(420, 430);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(14, 14, 16);
            ForeColor = Color.FromArgb(232, 228, 220);
            Font = new Font("Consolas", 10f);

            // Başlık
            var lblTitle = new Label
            {
                Text = "💬 Sohbet",
                Font = new Font("Georgia", 22f, FontStyle.Italic),
                ForeColor = Color.FromArgb(232, 201, 122),
                AutoSize = true,
                Location = new Point(30, 28)
            };
            var lblSub = new Label
            {
                Text = "Yerel ağ sohbet uygulaması",
                Font = new Font("Consolas", 8.5f),
                ForeColor = Color.FromArgb(107, 107, 114),
                AutoSize = true,
                Location = new Point(32, 68)
            };

            // Mod seçimi
            rbHost = new RadioButton
            {
                Text = "Sunucu Başlat",
                Location = new Point(30, 108),
                Checked = true,
                AutoSize = true,
                ForeColor = Color.FromArgb(232, 228, 220)
            };
            rbJoin = new RadioButton
            {
                Text = "Sunucuya Bağlan",
                Location = new Point(190, 108),
                AutoSize = true,
                ForeColor = Color.FromArgb(232, 228, 220)
            };
            rbJoin.CheckedChanged += (s, e) => txtHost.Enabled = rbJoin.Checked;

            // Alanlar
            MakeLabel("Kullanıcı Adı", 148);
            txtUsername = MakeTextBox(168);
            txtUsername.Text = "Kullanıcı1";

            MakeLabel("Sunucu Adresi", 218);
            txtHost = MakeTextBox(238);
            txtHost.Text = "127.0.0.1";
            txtHost.Enabled = false;

            MakeLabel("Port", 288);
            txtPort = MakeTextBox(308);
            txtPort.Text = "5000";

            // Başlat butonu
            btnStart = new Button
            {
                Text = "BAŞLAT  →",
                Location = new Point(30, 358),
                Size = new Size(342, 44),
                BackColor = Color.FromArgb(232, 201, 122),
                ForeColor = Color.FromArgb(14, 14, 16),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += BtnStart_Click;

            Controls.AddRange(new Control[] {
                lblTitle, lblSub, rbHost, rbJoin,
                txtUsername, txtHost, txtPort, btnStart
            });
        }

        private void MakeLabel(string text, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(30, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(107, 107, 114),
                Font = new Font("Consolas", 8f)
            });
        }

        private TextBox MakeTextBox(int y)
        {
            var tb = new TextBox
            {
                Location = new Point(30, y),
                Size = new Size(342, 26),
                BackColor = Color.FromArgb(24, 24, 28),
                ForeColor = Color.FromArgb(232, 228, 220),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 10f)
            };
            Controls.Add(tb);
            return tb;
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(user))
            { MessageBox.Show("Kullanıcı adı boş olamaz."); return; }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            { MessageBox.Show("Geçersiz port numarası."); return; }

            bool isHost = rbHost.Checked;
            string host = txtHost.Text.Trim();

            var form = new ChatForm(user, host, port, isHost);
            form.FormClosed += (s2, e2) => Show();
            Hide();
            form.Show();
        }
    }
}

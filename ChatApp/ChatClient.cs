using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

namespace ChatApp
{
    public class ChatClient
    {
        private TcpClient _tcp;
        private StreamReader _reader;
        private StreamWriter _writer;
        private bool _closing;

        public string Username { get; private set; }

        public event Action<string> MessageReceived;
        public event Action Disconnected;

        public bool Connect(string host, int port, string username)
        {
            try
            {
                Username = username;
                _tcp = new TcpClient();
                _tcp.NoDelay = true;
                _tcp.Connect(host, port);

                var stream = _tcp.GetStream();
                _reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                _writer = new StreamWriter(stream, System.Text.Encoding.UTF8) { AutoFlush = true };

                // İlk satır olarak kullanıcı adını gönder
                _writer.WriteLine(username);

                Thread t = new Thread(ReadLoop) { IsBackground = true };
                t.Start();
                return true;
            }
            catch { return false; }
        }

        private void ReadLoop()
        {
            try
            {
                string line;
                while ((line = _reader.ReadLine()) != null)
                    MessageReceived?.Invoke(line);
            }
            catch { }
            finally
            {
                if (!_closing)
                    Disconnected?.Invoke();
            }
        }

        public void Send(string message)
        {
            try { _writer?.WriteLine(message); } catch { }
        }

        public void Disconnect()
        {
            _closing = true;
            try { _writer?.WriteLine("/quit"); } catch { }
            try { _tcp?.Close(); } catch { }
        }
    }
}

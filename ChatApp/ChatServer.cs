using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace ChatApp
{
    public class ChatServer
    {
        private TcpListener _listener;
        private readonly List<ClientHandler> _clients = new List<ClientHandler>();
        private readonly object _lock = new object();
        private bool _running;

        public void Start(int port)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _running = true;

            Thread t = new Thread(AcceptLoop) { IsBackground = true };
            t.Start();
        }

        public void Stop()
        {
            _running = false;
            lock (_lock)
            {
                foreach (var c in _clients)
                    c.Close();
                _clients.Clear();
            }
            try { _listener.Stop(); } catch { }
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    TcpClient tcp = _listener.AcceptTcpClient();
                    tcp.NoDelay = true;
                    var handler = new ClientHandler(tcp, this);
                    lock (_lock) _clients.Add(handler);
                    handler.Start();
                }
                catch { if (!_running) break; }
            }
        }

        // Bir mesajı tüm bağlı istemcilere gönder (exclude hariç)
        public void Broadcast(string message, ClientHandler exclude = null)
        {
            lock (_lock)
            {
                var toRemove = new List<ClientHandler>();
                foreach (var c in _clients)
                {
                    if (c == exclude) continue;
                    if (!c.WriteLine(message))
                        toRemove.Add(c);
                }
                foreach (var c in toRemove)
                    _clients.Remove(c);
            }
        }

        public void RemoveClient(ClientHandler c)
        {
            lock (_lock) _clients.Remove(c);
        }
    }

    public class ClientHandler
    {
        private readonly TcpClient _tcp;
        private readonly ChatServer _server;
        private StreamReader _reader;
        private StreamWriter _writer;
        public string Username { get; private set; } = "?";

        public ClientHandler(TcpClient tcp, ChatServer server)
        {
            _tcp = tcp;
            _server = server;
        }

        public void Start()
        {
            var stream = _tcp.GetStream();
            _reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            _writer = new StreamWriter(stream, System.Text.Encoding.UTF8) { AutoFlush = true };

            Thread t = new Thread(ReadLoop) { IsBackground = true };
            t.Start();
        }

        private void ReadLoop()
        {
            try
            {
                // İlk satır her zaman kullanıcı adıdır
                Username = (_reader.ReadLine() ?? "Anonim").Trim();
                _server.Broadcast($"[{Now}] *** {Username} odaya katıldı ***");

                string line;
                while ((line = _reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.Length == 0) continue;
                    if (line == "/quit") break;

                    string msg = $"[{Now}] {Username}: {line}";
                    WriteLine(msg);                 // echo'yu gönderene yaz
                    _server.Broadcast(msg, this);  // diğerlerine yayınla
                }
            }
            catch { }
            finally
            {
                _server.Broadcast($"[{Now}] *** {Username} odadan ayrıldı ***");
                _server.RemoveClient(this);
                try { _tcp.Close(); } catch { }
            }
        }

        public bool WriteLine(string line)
        {
            try { _writer.WriteLine(line); return true; }
            catch { return false; }
        }

        public void Close()
        {
            try { _tcp.Close(); } catch { }
        }

        private static string Now => DateTime.Now.ToString("HH:mm");
    }
}

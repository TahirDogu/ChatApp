# 💬 ChatApp — C# WinForms Yerel Sohbet

## Gereksinim
- .NET 6 SDK (Windows)  
  https://dotnet.microsoft.com/download/dotnet/6.0

## Çalıştır
```bash
cd ChatApp
dotnet run
```

## Kullanım

### Tek bilgisayarda test (2 pencere)
1. `dotnet run` → **Sunucu Başlat** → BAŞLAT
2. `dotnet run` → **Sunucuya Bağlan** → Host: `127.0.0.1` → BAŞLAT

### Yerel ağda (farklı bilgisayarlar)
1. Sunucu bilgisayar: **Sunucu Başlat** → BAŞLAT  
2. Diğerleri: **Sunucuya Bağlan** → sunucunun IP'si → BAŞLAT

## Dosyalar
| Dosya | Görev |
|---|---|
| Program.cs | Giriş noktası |
| LoginForm.cs | Başlangıç ekranı |
| ChatForm.cs | Sohbet penceresi |
| ChatServer.cs | TCP sunucu |
| ChatClient.cs | TCP istemci |

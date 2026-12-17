# YMH219-Chatbot — LLM ile Sohbet Botu

Yerel bir büyük dil modeline (LLM) **Ollama** üzerinden bağlanan, konuşma geçmişini hatırlayan Windows Forms sohbet uygulaması.

| | |
|---|---|
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Öğrenci adı-soyadı** | YASEMİN UBEYD |
| **Öğrenci numarası** | 250541603 |

## Projenin amacı

Kullanıcının mesajını bir LLM servisine `HttpClient` ile göndermek, yanıtı arayüzde göstermek ve önceki mesajları her istekte modele ileterek sohbetin bağlamını korumak. Sohbet mantığı arayüzden ayrı bir servis sınıfında (`ChatServisi`) kapsüllenmiştir.

**Model tercihi:** Bulut API'si yerine yerel çalışan Ollama kullanıldı. Ücretsizdir, API anahtarı gerektirmez ve mesajlar bilgisayardan dışarı çıkmaz. Varsayılan model `qwen2.5:3b`'dir.

## Ekran görüntüleri

**Bağlamı koruyan sohbet**

![Sohbet ekranı](docs/screenshots/01-sohbet.png)

**Yanıt beklenirken** (Gönder düğmesi devre dışı, Durdur etkin)

![Yanıt bekleniyor](docs/screenshots/02-yanit-bekleniyor.png)

**Ollama kapalıyken** (uygulama çökmez, ne yapılacağını açıklar)

![Bağlantı hatası](docs/screenshots/03-baglanti-hatasi.png)

## Temel özellikler

- Enter veya **Gönder** ile mesaj gönderme; Shift+Enter ile yeni satır
- Konuşma geçmişi (`List<ChatMessage>`) ile bağlamın korunması
- Yanıt beklerken animasyonlu gösterge; **Durdur** veya Esc ile iptal
- Ollama bağlantı durumunun başlıkta canlı gösterimi
- Düzenlenebilir sistem talimatı (botun rolü; varsayılan: ders asistanı)
- Yüklü modeller arasından seçim yapma veya model adını elle yazma
- Sohbeti JSON dosyasına kaydetme ve dosyadan yükleyip devam etme
- **Temizle** düğmesi ve `/temizle` komutu ile geçmişi silme
- Servis kapalı, zaman aşımı, model bulunamadı, sunucu hatası ve bozuk yanıt için ayrı Türkçe hata mesajları
- Gönderilemeyen mesaj geçmişe eklenmez; metin giriş kutusuna geri konur

## Kullanılan teknolojiler

- C# / .NET 10 (LTS), Windows Forms
- `HttpClient`, `async/await`, `System.Text.Json`
- Ollama REST API: `POST /api/chat`, `GET /api/tags`

### NuGet paketleri

Ana uygulama **harici NuGet paketi kullanmaz**; gerekli her şey .NET ile birlikte gelir. Aşağıdaki paketler yalnızca test projesindedir:

| Paket | Sürüm | Amaç |
|---|---|---|
| xunit | 2.9.3 | Birim testleri |
| xunit.runner.visualstudio | 3.1.4 | Testleri Visual Studio'da çalıştırma |
| Microsoft.NET.Test.Sdk | 17.14.1 | Test altyapısı |
| coverlet.collector | 6.0.4 | Kod kapsamı |

## Kurulum ve çalıştırma

### 1. Gereksinimler

- Windows 10/11
- .NET 10 SDK (veya .NET 10 hedefini derleyebilen daha yeni bir SDK ile .NET 10 Desktop Runtime)
- Visual Studio kullanılacaksa: Visual Studio 2026 ve **.NET masaüstü geliştirme** iş yükü

### 2. Ollama kurulumu

1. <https://ollama.com/download> adresinden Ollama'yı indirip kurun.
2. Modeli indirin (yaklaşık 1,9 GB):

   ```
   ollama pull qwen2.5:3b
   ```

3. Ollama'nın çalıştığını kontrol edin. Kurulu modeller listelenmelidir:

   ```
   ollama list
   ```

### 3. Uygulamayı çalıştırma

**Visual Studio:** `YMH219-Chatbot.sln` dosyasını açın, `Chatbot` projesini başlangıç projesi yapın ve F5'e basın.

**Komut satırı** (depo klasöründe):

```
dotnet run --project Chatbot
```

**Testler** (Ollama gerekmez):

```
dotnet test
```

## Mimari

```
YMH219-Chatbot.sln
├── Chatbot/
│   ├── Program.cs                   Nesneleri oluşturur, pencereyi açar
│   ├── Forms/MainForm               Yalnızca kullanıcı etkileşimi
│   ├── Controls/                    Sohbet balonu, mesaj listesi, renkler
│   ├── Services/
│   │   ├── IChatService             Arayüzün bağlı olduğu sözleşme
│   │   ├── ChatServisi              HTTP, JSON, geçmiş, hata dönüşümü
│   │   ├── ChatServiceOptions       Adres, model, zaman aşımı ayarları
│   │   ├── ChatServiceException     Türü belli, kullanıcıya gösterilebilir hata
│   │   └── ConversationRepository   Dosyaya kaydetme / okuma
│   └── Models/                      Mesaj, istek, yanıt ve dosya modelleri
├── Chatbot.Tests/                   Birim testleri (sahte HTTP handler ile)
└── docs/screenshots/
```

Bir mesajın izlediği yol:

1. `MainForm`, metni `IChatService.SendMessageAsync` metoduna verir.
2. `ChatServisi` mesajı geçmişe ekler; sistem talimatı ve geçmişle birlikte JSON gövdesini hazırlar.
3. Gövde `POST /api/chat` ile Ollama'ya gönderilir.
4. Yanıt çözümlenir, geçmişe eklenir ve forma döndürülür.
5. Hata olursa kullanıcı mesajı geçmişten geri alınır ve `ChatServiceException` fırlatılır.

## Bilinen sınırlamalar

- `qwen2.5:3b` küçük bir modeldir; hatalı bilgi verebilir veya Türkçede yazım ve anlam hataları yapabilir. Daha büyük bir model daha iyi sonuç verir.
- İlk yanıt, model belleğe yüklendiği için daha yavaştır. Süre donanıma bağlıdır; istek 3 dakikada zaman aşımına uğrar.
- Yanıt parça parça (streaming) değil, tamamlandığında tek seferde gösterilir.
- Modele en fazla son 40 mesaj gönderilir; daha eski mesajlar ekranda kalır ama bağlama dahil edilmez.
- Markdown ve kod blokları biçimlendirilmeden, düz metin olarak gösterilir.
- Sohbet otomatik kaydedilmez; pencere kapanmadan önce **Kaydet** kullanılmalıdır.

## Geliştirme notları

- Sistem talimatı geçmişte saklanmaz, her isteğin başına eklenir. Böylece sohbet sırasında değiştirilebilir.
- `HttpClient` dışarıdan verilebildiği için servis, gerçek ağa çıkmadan test edilebilir.
- Balon metni GDI+ ile çizilir; GDI (`TextRenderer`) satır sonunda Türkçe harf içeren kelimeleri ortadan bölüyordu.
- Depoda API anahtarı veya gizli bilgi yoktur. `.gitignore`; `bin/`, `obj/`, `.vs/`, gizli ayar dosyaları ve kaydedilen sohbetleri hariç tutar.
- Olası geliştirmeler: streaming yanıt, Markdown gösterimi, otomatik kayıt.

Uygulama eğitim amaçlıdır; zararlı veya yasa dışı içerik üretmek için kullanılmamalıdır.

# 🤖 LOCAL AI CHATBOT

<p align="center">
  <strong>Ollama ile yerel yapay zekâ destekli masaüstü sohbet uygulaması</strong><br>
  C# • .NET 10 • Windows Forms • Ollama • Qwen 2.5
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Language-C%23-68217A?logo=csharp&logoColor=white" alt="C sharp">
  <img src="https://img.shields.io/badge/Framework-.NET%2010-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/UI-Windows%20Forms-0078D7" alt="Windows Forms">
  <img src="https://img.shields.io/badge/AI-Ollama-black" alt="Ollama">
  <img src="https://img.shields.io/badge/Model-Qwen%202.5%203B-00A6A6" alt="Qwen 2.5 3B">
  <img src="https://img.shields.io/badge/Status-Student%20Project-6C63FF" alt="Student project">
</p>

---

## 📌 Proje Hakkında

**YMH219-Chatbot**, Fırat Üniversitesi Yazılım Mühendisliği bölümü **YMH219 – Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms kullanılarak geliştirilen yapay zekâ destekli bir masaüstü sohbet uygulamasıdır.

Uygulama, kullanıcının yazdığı mesajları **Ollama** üzerinden yerel olarak çalışan bir büyük dil modeline (LLM) gönderir ve modelin yanıtlarını sohbet arayüzünde gösterir. Önceki mesajlar konuşma geçmişinde tutulur ve sonraki isteklere eklenerek konuşmanın bağlamının korunması sağlanır.

Proje, bulut tabanlı bir AI API'si yerine bilgisayarda çalışan Ollama modelini kullanır. Böylece uygulama için harici bir API anahtarı gerekmez. Varsayılan model **`qwen2.5:3b`** olarak ayarlanmıştır.

## 🖼️ Uygulama Görselleri

| Bağlamı Koruyan Sohbet | Yanıt Beklenirken |
|:---:|:---:|
| ![Sohbet ekranı](docs/screenshots/01-sohbet.png) | ![Yanıt bekleniyor](docs/screenshots/02-yanit-bekleniyor.png) |

| Ollama Bağlantı Hatası |
|:---:|
| ![Bağlantı hatası](docs/screenshots/03-baglanti-hatasi.png) |

## ✨ Temel Özellikler

### 💬 Sohbet ve konuşma geçmişi
- Enter veya **Gönder** düğmesi ile mesaj gönderme.
- Shift+Enter ile mesaj alanında yeni satır oluşturma.
- Kullanıcı ve asistan mesajlarını konuşma geçmişinde tutma.
- Önceki mesajları modele göndererek konuşma bağlamını koruma.
- Ekrandaki sohbet geçmişini temizleme; **`/temizle`** komutunu destekleme.

### 🧠 Yerel yapay zekâ bağlantısı
- Ollama REST API üzerinden yerel modele bağlanma.
- Varsayılan olarak **`qwen2.5:3b`** modelini kullanma.
- Ollama üzerinde yüklü modelleri listeleme ve model seçme.
- Modelin davranışını belirlemek için düzenlenebilir sistem talimatı kullanma.

### ⚙️ Kullanıcı deneyimi ve hata yönetimi
- Yanıt hazırlanırken animasyonlu bekleme göstergesi.
- Yanıt beklenirken **Durdur** düğmesi veya Esc ile isteği iptal etme.
- Ollama bağlantı durumunu arayüzde gösterme.
- Bağlantı hatası, zaman aşımı, bulunamayan model ve sunucu hataları için ayrı Türkçe hata mesajları.
- Gönderilemeyen mesajı giriş alanına geri koyma.

### 💾 Konuşmaları kaydetme
- Sohbet geçmişini JSON dosyasına kaydetme.
- Daha önce kaydedilmiş JSON dosyasını açma ve konuşmaya devam etme.

## 🧩 Kullanılan Teknolojiler

| Teknoloji | Projedeki kullanım |
|---|---|
| **C#** | Uygulama mantığı ve nesne yönelimli programlama |
| **.NET 10** | Uygulamanın hedef platformu |
| **Windows Forms** | Masaüstü arayüzü ve kullanıcı etkileşimi |
| **Ollama** | Yerel yapay zekâ modelini çalıştırma |
| **Qwen 2.5 3B** | Sohbet yanıtlarını üreten dil modeli |
| **HttpClient** | Ollama REST API ile HTTP iletişimi |
| **System.Text.Json** | JSON verilerini serileştirme ve ayrıştırma |
| **async / await** | Ağ isteklerini arayüzü gereksiz yere bloke etmeden yürütme |
| **xUnit** | Birim testleri |
| **Git & GitHub** | Kaynak kod yönetimi ve sürüm kontrolü |
| **Visual Studio** | Geliştirme, derleme ve hata ayıklama |

### NuGet paketleri

Ana uygulama harici NuGet paketi kullanmaz. Test projesinde kullanılan paketler:

| Paket | Sürüm | Amaç |
|---|---:|---|
| `xunit` | 2.9.3 | Birim testleri |
| `xunit.runner.visualstudio` | 3.1.4 | Testleri Visual Studio'da çalıştırma |
| `Microsoft.NET.Test.Sdk` | 17.14.1 | Test altyapısı |
| `coverlet.collector` | 6.0.4 | Kod kapsamı |

## 🏗️ Teknik Yapı ve Sınıflar

Proje, kullanıcı arayüzü, sohbet servisi, veri modelleri ve dosya işlemlerini birbirinden ayıran katmanlı bir yapıda düzenlenmiştir.

| Dosya / Sınıf | Görevi |
|---|---|
| `Program.cs` | Uygulamanın başlangıç noktasıdır; gerekli nesneleri oluşturur ve ana formu başlatır. |
| `MainForm` | Kullanıcı etkileşimlerini, mesaj gönderme işlemini ve sohbet arayüzünü yönetir. |
| `IChatService` | Sohbet servisinin sunması gereken işlemleri tanımlayan arayüzdür (Interface). |
| `ChatServisi` | Ollama ile HTTP iletişimini, JSON istek/yanıt işlemlerini, konuşma geçmişini ve servis hatalarını yönetir. |
| `ChatServiceOptions` | Servis adresi, model ve zaman aşımı gibi ayarları tutar. |
| `ChatServiceException` | Sohbet servisine ait hataları anlamlı türlerle temsil eder. |
| `ConversationRepository` | Konuşmaları JSON dosyasına kaydeder ve dosyadan yükler. |
| `Models` | Mesaj, istek, yanıt ve kayıt verilerine ait modelleri içerir. |
| `Controls` | Sohbet balonları ve mesaj listesi gibi özel arayüz bileşenlerini içerir. |

### Nesneler arasındaki temel ilişki

- `Program`, servis ve repository nesnelerini oluşturup `MainForm` sınıfına verir.
- `MainForm`, sohbet işlemleri için `IChatService` arayüzünü kullanır.
- `ChatServisi`, `IChatService` arayüzünü uygular ve Ollama API'sine istek gönderir.
- `ConversationRepository`, konuşmaların dosyaya kaydedilmesi ve tekrar okunmasından sorumludur.

Bu ayrım, arayüz kodunun AI iletişim kodundan bağımsız tutulmasına ve servis işlemlerinin test edilebilmesine yardımcı olur.

## 🔄 Bir Mesajın İzlediği Yol

1. Kullanıcı mesajını yazar ve **Gönder** düğmesine basar.
2. `MainForm`, mesaj metnini `IChatService.SendMessageAsync` metoduna iletir.
3. `ChatServisi`, sistem talimatını ve konuşma geçmişini içeren JSON isteğini hazırlar.
4. İstek, Ollama'nın **`POST /api/chat`** uç noktasına gönderilir.
5. Ollama, seçilen modeli kullanarak yanıt üretir.
6. Servis yanıtı ayrıştırır, konuşma geçmişini günceller ve sonucu forma döndürür.
7. `MainForm`, asistanın yanıtını sohbet ekranında gösterir.

## 🧪 Testler

Proje için ayrı bir **`Chatbot.Tests`** test projesi oluşturulmuştur. Servis testlerinde sahte HTTP handler kullanılarak gerçek Ollama bağlantısına ihtiyaç duymadan HTTP istek ve yanıt davranışları kontrol edilebilir.

Testleri çalıştırmak için depo klasöründe:

```powershell
dotnet test
```

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 veya Windows 11.
- .NET 10 SDK.
- Visual Studio 2026 kullanılacaksa **.NET masaüstü geliştirme** iş yükü.
- Ollama.

### 1. Depoyu klonlama

```powershell
git clone https://github.com/yaseminu0/YMH219-Chatbot.git
cd YMH219-Chatbot
```

### 2. Ollama kurulumu ve model indirme

1. [Ollama'nın resmî indirme sayfasından](https://ollama.com/download) Ollama'yı indirip kurun.
2. PowerShell veya Terminal'i açın ve varsayılan modeli indirin:

```powershell
ollama pull qwen2.5:3b
```

3. Modelin yüklendiğini kontrol edin:

```powershell
ollama list
```

Ollama'nın çalışır durumda olduğundan emin olun.

### 3. Uygulamayı çalıştırma

**Visual Studio ile:**
1. `YMH219-Chatbot.sln` dosyasını açın.
2. `Chatbot` projesini başlangıç projesi olarak seçin.
3. **F5** tuşuna basarak uygulamayı başlatın.

**Terminal ile:**

```powershell
dotnet run --project Chatbot
```

### 4. Testleri çalıştırma

```powershell
dotnet test
```

## 📁 Proje Dosya Yapısı

```text
YMH219-Chatbot/
├── Chatbot/
│   ├── Program.cs
│   ├── Forms/
│   │   └── MainForm
│   ├── Controls/
│   ├── Services/
│   │   ├── IChatService
│   │   ├── ChatServisi
│   │   ├── ChatServiceOptions
│   │   ├── ChatServiceException
│   │   └── ConversationRepository
│   └── Models/
├── Chatbot.Tests/
├── docs/
│   └── screenshots/
│       ├── 01-sohbet.png
│       ├── 02-yanit-bekleniyor.png
│       └── 03-baglanti-hatasi.png
├── YMH219-Chatbot.sln
├── .gitignore
└── README.md
```

## ⚠️ Bilinen Sınırlamalar

- Varsayılan `qwen2.5:3b` modeli küçük bir model olduğundan yanlış veya eksik yanıtlar üretebilir.
- İlk yanıt, modelin belleğe yüklenmesi nedeniyle daha uzun sürebilir.
- Yanıtlar streaming şeklinde değil, tamamlandıktan sonra tek seferde gösterilir.
- Modele en fazla son 40 mesaj gönderilir; daha eski mesajlar ekranda görünmeye devam etse de modelin bağlamına eklenmez.
- Markdown ve kod blokları özel biçimlendirme olmadan düz metin olarak gösterilir.
- Konuşmalar otomatik kaydedilmez; uygulama kapatılmadan önce **Kaydet** işlemi yapılmalıdır.

---

<p align="center">
  <strong>Fırat Üniversitesi</strong><br>
  Yazılım Mühendisliği • YMH219 – Nesne Tabanlı Programlama
</p>

## 👩‍💻 Geliştirici

**Yasemin Ubeyd**  
Öğrenci Numarası: **250541603**  
GitHub: [@yaseminu0](https://github.com/yaseminu0)  
Repository: [YMH219-Chatbot](https://github.com/yaseminu0/YMH219-Chatbot)

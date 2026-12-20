# Aktar Otomasyonu

Baharat, bitki çayı, doğal yağ, kuruyemiş ve özel karışım satan bir aktar dükkânının ürün, stok, müşteri, satış ve raporlama süreçlerini yöneten **DevExpress WinForms** masaüstü uygulaması.

> **Dönem Projesi — Nesne Tabanlı Programlama**
> **Muhammed Fatih Gülcü — 220541125**
> Fırat Üniversitesi · Yazılım Mühendisliği

---

## 1. Kısa açıklama

Uygulama; kategoriler, tedarikçiler, ürünler, müşteriler, stok hareketleri, satış fişleri, ödemeler ve karışım reçetelerini yönetir. Katmanlı mimari (`Core → Data → Business → Win`) üzerine kuruludur. Satış ekranında gramajlı satış, iskonto, müşteri sadakat puanı ve **ML.NET tabanlı “birlikte satın alınır” önerisi** bulunur. Dashboard ve raporlama ekranları DevExpress `GridControl`, `ChartControl` ve `PrintingSystem` bileşenlerini kullanır.

**Öne çıkan özellikler**

- Personel girişi (PBKDF2 ile tuzlanmış parola; düz parola saklanmaz)
- Kategori / tedarikçi / ürün / müşteri CRUD + pasifleştirme (soft delete)
- Gram, kilogram, mililitre ve adet birimleriyle satış
- Stok giriş/çıkış hareketleri, minimum stok uyarısı
- Karışım reçetesi: malzemelerden otomatik fiyat, satışta malzeme stoğu düşümü
- Sepet, iskonto, nakit/kart ödeme, müşteri sadakat puanı
- **ML.NET** ile günlük ciro tahmini ve geçmiş sepetlerden ürün önerisi
- **Opsiyonel bulut LLM** asistanı (anahtar yoksa uygulama çalışmaya devam eder)
- Dashboard grafikleri, günlük satış ve en çok satan raporları, PDF/Excel dışa aktarma
- 19 otomatik test (domain, servis, veritabanı seed entegrasyonu)

---

## 2. Kullanılan teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Dil / çatı | C# 12, .NET 8 (`net8.0-windows`) |
| Arayüz | **DevExpress WinForms 25.1.5** (GridControl, ChartControl, RibbonControl, PrintingSystem, XtraForm) |
| Veritabanı | **SQLite** (`Microsoft.EntityFrameworkCore.Sqlite` 8.0.11) |
| ORM | EF Core 8 Code First + Migration |
| Yapay zekâ | **ML.NET 3.0.1** (`OnlineGradientDescent` regresyon) + opsiyonel OpenAI uyumlu LLM (`HttpClient`) |
| Bağımlılık enjeksiyonu | `Microsoft.Extensions.DependencyInjection` 8.0.1 |
| Test | xUnit 2.9, SQLite in-memory |
| Sürüm kontrolü | Git + GitHub |

### NuGet kaynakları

DevExpress paketleri nuget.org üzerinde yayınlanmadığı için `NuGet.config` içinde yerel DevExpress beslemesi tanımlıdır:

```xml
<add key="devexpress-local"
     value="C:\Program Files\DevExpress 25.1\Components\System\Components\packages" />
```

DevExpress kurulumu farklı bir konumdaysa bu yolu kendi makinenize göre güncelleyin.

---

## 3. Kurulum ve çalıştırma

### Gereksinimler

- **.NET 8 SDK** (`dotnet --list-sdks` çıktısında `8.0.x` görünmeli)
- **Visual Studio 2026** (“.NET desktop development” iş yükü) veya VS Code
- **DevExpress WinForms 25.1.5** (NuGet beslemesi için kurulu olmalı)
- Windows 10/11

### Adımlar

```powershell
git clone https://github.com/crowroser/YMH219-AktarOtomasyonu.git
cd YMH219-AktarOtomasyonu

dotnet restore YMH219.AktarOtomasyonu.sln
dotnet build  YMH219.AktarOtomasyonu.sln -c Debug

# Uygulamayı çalıştır
dotnet run --project src/Aktar.Win/Aktar.Win.csproj
```

Visual Studio ile açmak için `YMH219.AktarOtomasyonu.sln` dosyasını çift tıklayın; `Aktar.Win` projesini başlangıç projesi yapıp **F5**'e basın.

### Veritabanı

- İlk çalıştırmada migration otomatik uygulanır ve örnek veri yüklenir.
- Veritabanı dosyası: `%LOCALAPPDATA%\AktarOtomasyonu\aktar.db`
- Sıfırdan başlatmak için bu dosyayı (ve varsa `-wal` / `-shm` dosyalarını) silin.
- Migration üretmek: `dotnet ef migrations add <Ad> --project src/Aktar.Data --startup-project src/Aktar.Data`

### Varsayılan giriş bilgileri

| Kullanıcı | Kullanıcı adı | Parola | Rol |
| --- | --- | --- | --- |
| Muhammed Fatih Gülcü | `admin` | `1234` | Yönetici |
| Dükkân Kasiyeri | `kasiyer` | `1234` | Kasiyer |

### Testler

```powershell
dotnet test tests/Aktar.Tests/Aktar.Tests.csproj
```

Beklenen sonuç: **19 test başarılı**.

---

## 4. Mimari ve veritabanı

```text
Aktar.Core      → entity'ler, enum'lar, DTO'lar, arayüzler, istisnalar
Aktar.Data      → EF Core DbContext, Repository<T>, UnitOfWork, seed, migration
Aktar.Business  → iş kuralları, doğrulama, rapor, ML.NET, LLM istemcisi
Aktar.Win       → DevExpress WinForms arayüzü (formlar yalnızca servis çağırır)
```

Bağımlılık yönü tek yönlüdür: `Win → Business → Data → Core`.

### İlişkiler (ER)

```mermaid
erDiagram
    Categories ||--o{ Products : içerir
    Suppliers  ||--o{ Products : tedarik
    Products   ||--o{ StockMovements : hareket
    Products   ||--o{ SaleItems : satılır
    Products   ||--o{ RecipeItems : "karışım malzemesi"
    People     ||--o{ Sales : "Customer / Employee (TPH)"
    Sales      ||--o{ SaleItems : kalem
    Sales      ||--o{ Payments : ödeme
```

Tam şema ve sınıf diyagramı için: [`docs/MIMARI.md`](docs/MIMARI.md)

### OOP kavramlarının yeri

| Kavram | Uygulama |
| --- | --- |
| Kapsülleme | `private set` özellikler; `Sale.AddItem`, `Product.AdjustStock`, `Customer.AddPoints` |
| Kalıtım | `BaseEntity` → tüm entity'ler; `Person` → `Customer`, `Employee` (EF TPH) |
| Çok biçimlilik | `IRepository<T>` ve servis arayüzleri; farklı ürün türlerine göre satış davranışı |
| Arayüz | `ISaleService`, `IProductService`, `IStockService`, `IAiAdvisor`, `IRecommendationService` |
| Generic | `Repository<T> where T : BaseEntity` |
| Koleksiyon | `List<SaleItem>` sepet, `Dictionary<int, Product>` hızlı arama |
| İstisna | `DomainException`, `ValidationException`, `InsufficientStockException`, `AuthenticationException` |

---

## 5. Yapay zekâ

### ML.NET — yerel ve anahtarsız

1. **Satış tahmini:** son 30 günün tamamlanmış fişlerinden günlük ciro serisi çıkarılır; gün indeksi ve ciro [0, 1] aralığına ölçeklenip `OnlineGradientDescent` regresyonu (5.000 iterasyon) ile ertesi gün tahmini üretilir. En az 7 günlük veri gerekir; yetersiz veride “en az 7 günlük satış gerekir” uyarısı verilir.
2. **Ürün önerisi:** son 90 günün fişlerinde birlikte geçen ürünleri sayan market-basket analizi. Satış ekranında “Bununla birlikte satın alınır” listesi olarak gösterilir.

### Bulut LLM — opsiyonel

Doğal dilde soru-cevap için OpenAI uyumlu bir uç nokta kullanılır. Anahtar **repoya yazılmaz**; ortam değişkeninden okunur:

```powershell
# OpenAI
$env:AI_API_KEY="sk-..."
$env:AI_MODEL="gpt-4o-mini"

# veya Gemini / uyumlu bir sağlayıcı
$env:AI_BASE_URL="https://generativelanguage.googleapis.com/v1beta/openai"
$env:AI_API_KEY="..."
```

Anahtar tanımlı değilse **Yapay Zekâ** ekranı “API anahtarı tanımlı değil” uyarısı gösterir; ML.NET tahmini ve öneriler çalışmaya devam eder.

> Bu uygulama tıbbi tavsiye vermez. Bitki/ürün önerileri yalnızca satış verisi analizine dayanır; sağlık sorularında uzmana danışılmalıdır.

### AI kullanım beyanı

Proje geliştirilirken kod üretimi ve dokümantasyon desteği için yapay zekâ araçlarından yararlanılmıştır. Tüm mimari kararlar, iş kuralları ve testler proje sahibi tarafından gözden geçirilmiştir.

---

## 6. Ekranlar

| Ekran | İşlev |
| --- | --- |
| Giriş | Personel doğrulama |
| Panel | Günlük ciro, satış sayısı, kritik stok, 7 günlük grafik, en çok satanlar |
| Ürünler | Arama, ekleme, düzenleme, pasifleştirme |
| Kategoriler / Tedarikçiler / Müşteriler | CRUD |
| Stok Hareketleri | Giriş/çıkış, iade/fire/düzeltme, hareket geçmişi |
| Karışımlar | Reçete düzenleme ve otomatik fiyat |
| Yeni Satış | Gramajlı sepet, iskonto, ödeme, AI önerisi |
| Satış Geçmişi | Tarih filtresi, fiş kalemleri |
| Raporlar | Günlük satış / en çok satanlar, PDF ve Excel dışa aktarma |
| Yapay Zekâ | LLM soru-cevap ve ML.NET satış tahmini |

Ekran görüntüleri: [`docs/screenshots/`](docs/screenshots/)
Sunum dosyası: [`docs/Aktar-Sunum.pptx`](docs/Aktar-Sunum.pptx) · [`PDF`](docs/Aktar-Sunum.pdf)
Rapor: [`docs/RAPOR.pdf`](docs/RAPOR.pdf) · [`DOCX`](docs/RAPOR.docx) · [`Markdown`](docs/RAPOR.md)

### Giriş ekranı

![Giriş ekranı](docs/screenshots/login.png)

### Yönetim paneli

![Yönetim paneli](docs/screenshots/main.png)

---

## 7. Bilinen sınırlamalar

- Ödeme terminali, e-fatura ve muhasebe entegrasyonu yoktur; ödeme yalnızca nakit/kart olarak kaydedilir.
- Bulut LLM özelliği internet ve geçerli API anahtarı gerektirir.
- SQLite tek kullanıcılı masaüstü kullanım için uygundur; çok şubeli senkronizasyon desteklenmez.
- DevExpress lisansı yoksa bileşenler deneme modunda çalışır ve filigran gösterebilir.
- Müşteri sadakat puanı şu an kazanım amaçlıdır; satış sırasında otomatik puan harcama ekranı yoktur.
- Rol bilgisi veritabanında saklanır (Yönetici / Kasiyer) ancak menü ve ekran bazlı yetkilendirme henüz uygulanmadı.
- Kurulum paketi (.exe) henüz üretilmedi; uygulama kaynaktan `dotnet run` ile çalıştırılır (plan: self-contained publish + kurulum sihirbazı).

---

## 8. Proje yapısı

```text
YMH219-AktarOtomasyonu/
  YMH219.AktarOtomasyonu.sln
  NuGet.config
  README.md
  docs/
    MIMARI.md
    RAPOR.md            rapor kaynağı (Markdown)
    RAPOR.docx          teslim edilebilir Word raporu
    RAPOR.pdf           teslim edilebilir PDF raporu
    SUNUM.md
    Aktar-Sunum.pptx
    Aktar-Sunum.pdf
    diagrams/           Gantt, Use-Case, Class, Sequence, Activity, ER (PNG)
    screenshots/        14 formun tamamı (DevExpress deneme lisansı filigranlı olabilir)
    outputs/            örnek PDF / Excel rapor çıktıları
  src/
    Aktar.Core/       entities, enums, dtos, interfaces, exceptions
    Aktar.Data/       DbContext, repository, unit of work, seed, migrations
    Aktar.Business/   services, ML.NET, LLM client
    Aktar.Win/        DevExpress WinForms forms
  tests/
    Aktar.Tests/      xUnit tests (domain + service + integration)
```

---

## 9. Kaynaklar

- [.NET 8 documentation](https://learn.microsoft.com/dotnet/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [DevExpress WinForms](https://docs.devexpress.com/WindowsForms/)
- [ML.NET](https://learn.microsoft.com/dotnet/machine-learning/)
- Ders föyü: `Donem_Projesi_Foyu.pdf`

**GitHub:** <https://github.com/crowroser/YMH219-AktarOtomasyonu>

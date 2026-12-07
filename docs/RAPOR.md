# Aktar Otomasyonu — Dönem Projesi Raporu

---

## Kapak

| | |
| --- | --- |
| **Ders** | Nesne Tabanlı Programlama |
| **Proje Adı** | Aktar Otomasyonu (Baharat ve Bitki Dükkânı Yönetim Sistemi) |
| **Öğrenci** | Muhammed Fatih Gülcü |
| **Numara** | 220541125 |
| **Üniversite / Bölüm** | Fırat Üniversitesi — Yazılım Mühendisliği |
| **Teslim Tarihi** | Aralık 2026 |
| **GitHub** | https://github.com/crowroser/YMH219-AktarOtomasyonu |

---

## 1. Özet ve amaç

Bu projede, baharat, bitki çayı, doğal yağ, kuruyemiş ve özel karışım satan bir aktar dükkânının günlük operasyonlarını tek bir masaüstü uygulamasından yönetmesini sağlayan **Aktar Otomasyonu** geliştirilmiştir. Uygulama; ürün ve kategori yönetimi, tedarikçi ve müşteri kayıtları, stok hareketleri, gramajlı satış, karışım reçeteleri, ödeme kaydı, ciro raporları ve yapay zekâ destekli satış tahmini/önerisi gibi işlevleri içerir.

Amaç yalnızca çalışan bir CRUD uygulaması üretmek değil; **nesne tabanlı programlamanın kapsülleme, kalıtım, çok biçimlilik, arayüz, generic koleksiyon ve istisna yönetimi** ilkelerini gerçek bir iş senaryosu üzerinde uygulamalı olarak göstermektir. Bu nedenle proje, görev sorumlulukları ayrılmış dört katmanlı bir mimari üzerine kurulmuştur.

Hedeflenen kullanıcı deneyimi: tezgâhtaki personelin birkaç tıkla satış yapabilmesi, stok ve kritik seviyeyi anlık görebilmesi, gün sonunda rapor alabilmesi ve yapay zekâdan satış tahmini isteyebilmesidir.

---

## 2. Kullanılan teknolojiler

| Bileşen | Tercih | Gerekçe |
| --- | --- | --- |
| Dil | C# 12 | Dersin zorunlu dili; modern dil özellikleri |
| Çatı | .NET 8 (`net8.0-windows`) | LTS, DevExpress 25.1 ile uyumlu |
| Arayüz | DevExpress WinForms 25.1.5 | Föyde zorunlu; Grid, Chart, Ribbon, rapor ve dışa aktarma |
| Veritabanı | SQLite | Access değil; kurulum gerektirmez, taşınabilir |
| ORM | EF Core 8 Code First + Migration | Tür güvenli sorgu, migration, seed |
| Yapay zekâ | ML.NET 3.0.1 + opsiyonel bulut LLM | Anahtarsız yerel çalışma + doğal dil esnekliği |
| DI | Microsoft.Extensions.DependencyInjection | Servislerin gevşek bağlı çözümlenmesi |
| Test | xUnit + SQLite in-memory | Hızlı ve izole birim/entegrasyon testleri |
| Sürüm kontrolü | Git + GitHub | Anlamlı commit geçmişi ve README |

Proje Visual Studio 2026 ile uyumludur; `dotnet` CLI ile de derlenip çalıştırılabilir.

---

## 3. Veritabanı tasarımı

### 3.1 Varlık-ilişki modeli

Sistemde 9 uygulama tablosu bulunur: `Categories`, `Suppliers`, `Products`, `StockMovements`, `People` (Customer + Employee, TPH), `Sales`, `SaleItems`, `Payments`, `RecipeItems`.

```mermaid
erDiagram
    Categories ||--o{ Products : içerir
    Suppliers  ||--o{ Products : tedarik
    Products   ||--o{ StockMovements : hareket
    Products   ||--o{ SaleItems : satılır
    Products   ||--o{ RecipeItems : malzeme
    People     ||--o{ Sales : "müşteri/personel"
    Sales      ||--o{ SaleItems : kalem
    Sales      ||--o| Payments : ödeme
```

İlişkilerin kardinalite ve iş anlamı:

| İlişki | Tür | Açıklama |
| --- | --- | --- |
| `Categories` → `Products` | 1-N | Her ürün bir kategoriye bağlıdır; kategori pasifleştirilse de geçmiş ürünler korunur. |
| `Suppliers` → `Products` | 1-N | Ürünün tedarikçisi; pasif tedarikçi yeni ürün kaydında seçilemez. |
| `Products` → `StockMovements` | 1-N | Manuel stok giriş/çıkışı ve satış kaynaklı hareketler aynı tabloda izlenir. |
| `Products` → `SaleItems` | 1-N | Satış kalemi, ürünü ve satış anındaki birim fiyatı taşır. |
| `Products` → `RecipeItems` | 1-N | Karışım ürününün malzeme reçetesi; satırda karışım ve malzeme ürünü birlikte tutulur. |
| `People` → `Sales` | 1-N | Satıştaki müşteri ve personel; TPH nedeniyle tek `People` tablosundan gelir. |
| `Sales` → `SaleItems` | 1-N | Fiş kalemleri; `(SaleId, ProductId)` çifti tekildir. |
| `Sales` → `Payments` | 1-1 | Fiş başına tek ödeme kaydı; yöntem ve tutar saklanır. |

### 3.2 Tasarım kararları

1. **Soft delete:** Ürün, kategori, tedarikçi ve müşteri fiziksel olarak silinmez; `IsActive = false` yapılır. Böylece geçmiş satış fişleri bozulmaz.
2. **Satış anındaki fiyat:** `SaleItem.UnitPrice`, ürünün o anki fiyatını saklar. Ürün fiyatı sonradan değişse bile eski fişler doğru kalır.
3. **Hesaplanan alanlar:** `Sale.SubTotal` ve `Sale.Total` veritabanına yazılmaz; kalemlerden ve indirimden hesaplanır. `SaleItem.LineTotal` de aynı şekilde türetilir.
4. **TPH kalıtım:** `Customer` ve `Employee` sınıfları `Person` tabanından türer; EF Core tek `People` tablosunda `PersonType` ayırt edici alanıyla saklar.
5. **Decimal dönüşümü:** SQLite `decimal` alanlarını metin olarak tuttuğu için tüm decimal alanlar `double`'a dönüştürülür; böylece toplama ve sıralama sorguları çalışır.
6. **Birim tutarlılığı:** Stok miktarı ve birim fiyat aynı `SaleUnit` (gram/kg/ml/adet) üzerinden tutulur; yuvarlama `Numbers` sınıfında merkezîleştirilir.

### 3.3 Örnek veri

İlk çalıştırmada 5 kategori, 3 tedarikçi, 22 ürün, 2 karışım, 6 müşteri, 2 personel ve son 30 güne yayılmış 100'den fazla satış üretilir. Bu veri; dashboard grafiklerinin, raporların ve ML.NET tahmininin anahtarsız çalışabilmesi için gereklidir.

---

## 4. Sınıf yapısı, mimari ve OOP ilkeleri

### 4.1 Katmanlı mimari

```text
Aktar.Win  →  Aktar.Business  →  Aktar.Data  →  Aktar.Core
```

- **Aktar.Core:** Entity'ler, enum'lar, DTO'lar, servis arayüzleri, özel istisnalar, parola hash'i ve yuvarlama yardımcıları. Hiçbir katmana bağımlı değildir.
- **Aktar.Data:** `AktarDbContext`, `Repository<T>`, `UnitOfWork`, `DbSeeder`, migration.
- **Aktar.Business:** İş kuralları ve doğrulama; servisler, ML.NET tahmini, LLM istemcisi.
- **Aktar.Win:** DevExpress formları; yalnızca servis çağırır, iş kuralı içermez.

### 4.2 OOP kavramlarının uygulanışı

| Kavram | Nerede ve nasıl |
| --- | --- |
| **Sınıf / nesne** | `Product`, `Sale`, `SaleItem`, `Customer`, `Employee`, `RecipeItem` gerçek dünya varlıklarını modeller. |
| **Kapsülleme** | Tüm entity özellikleri `private set`; değişiklik yalnızca `AddItem`, `ApplyDiscount`, `AdjustStock`, `SetPassword` gibi doğrulamalı metotlarla yapılır. Örneğin stok negatife düşemez. |
| **Kalıtım** | `BaseEntity` → tüm entity'ler; `Person` → `Customer`, `Employee`. Ortak `Id`, `CreatedAt`, `FullName` alanları tek yerde. |
| **Çok biçimlilik** | Servisler arayüz üzerinden tüketilir (`ISaleService`, `IProductService`). Farklı ürün türleri (`ProductKind.Mixture` / normal) satışta farklı stok davranışı gösterir. |
| **Arayüz** | `IRepository<T>`, `IUnitOfWork`, `IAuthService`, `ISaleService`, `IStockService`, `IMixtureService`, `IDashboardService`, `IRecommendationService`, `ISalesForecastService`, `IAiAdvisor`, `IReportService`. |
| **Generic** | `Repository<T> where T : BaseEntity` ile tüm tablolar için tek CRUD implementasyonu. |
| **Koleksiyon** | `Sale` içinde `List<SaleItem>` sepet; `SaleForm` içinde `Dictionary<int, Product>` hızlı ürün arama. |
| **İstisna yönetimi** | `DomainException` tabanlı `ValidationException`, `NotFoundException`, `InsufficientStockException`, `AuthenticationException`; formlarda tek noktadan Türkçe `XtraMessageBox`. Boş `catch` yok. |
| **LINQ** | Dashboard, rapor ve öneri sorgularında gruplama, toplama, sıralama. |
| **Bağımlılık enjeksiyonu** | `Program.cs` içinde tüm servis ve formlar DI konteynerine kayıtlı; formlar bağımlılıklarını constructor'dan alır. |

### 4.3 Örnek: satış toplamının kapsüllenmesi

```csharp
public decimal SubTotal => _items.Sum(i => i.LineTotal);
public decimal Total => Numbers.RoundMoney(SubTotal - DiscountAmount);

public void ApplyDiscount(decimal amount)
{
    EnsureOpen();
    if (amount < 0)
        throw new ValidationException("İndirim negatif olamaz.");
    if (amount > SubTotal)
        throw new ValidationException("İndirim, ara toplamdan büyük olamaz.");
    DiscountAmount = Numbers.RoundMoney(amount);
}
```

Toplam hiçbir zaman formdan doğrudan yazılmaz; her zaman kalemlerden hesaplanır. Bu, tutarlılığı garanti eder.

---

## 5. Uygulama tanıtımı (ekranlar)

> Ekran görüntüleri `docs/screenshots/` klasörüne, 12 slaytlık anlatım `docs/Aktar-Sunum.pptx` dosyasına eklenmiştir. Uygulama çalışırken alınan görüntülerde DevExpress deneme filigranı bulunabilir.

| Ekran | Açıklama |
| --- | --- |
| **Giriş** | Kullanıcı adı/parola ile personel doğrulama. Hatalı girişte Türkçe uyarı. |
| **Panel** | Bugünkü ciro, satış sayısı, kritik stok, aktif ürün sayısı; son 7 günün ciro grafiği ve en çok satan 5 ürün. |
| **Ürünler** | Arama, ekleme, düzenleme, pasifleştirme; kategori/tedarikçi seçimi, birim ve fiyat. |
| **Kategoriler / Tedarikçiler / Müşteriler** | Form + grid ile CRUD. |
| **Stok Hareketleri** | Ürün seçip giriş/çıkış yapma, iade/fire/düzeltme nedeni, son hareketler. |
| **Karışımlar** | Reçeteye malzeme ekleme/çıkarma; kaydedince fiyat otomatik hesaplanır. |
| **Yeni Satış** | Ürün seçimi, gramaj, sepet, iskonto, müşteri, nakit/kart, AI önerisi. |
| **Satış Geçmişi** | Tarih aralığı filtresi, fiş listesi ve seçili fişin kalemleri. |
| **Raporlar** | Günlük satış ve en çok satanlar; PDF/Excel dışa aktarma. |
| **Yapay Zekâ** | LLM soru-cevap (anahtar varsa) ve ML.NET satış tahmini. |

### 5.1 Ekran görüntüleri

![Yönetim paneli — DevExpress Ribbon, günlük ciro kartları, GridControl ve ChartControl](screenshots/main.png)

---

## 6. Yapay zekâ entegrasyonu

### 6.1 ML.NET (birincil, yerel)

- **Satış tahmini:** Son 30 günün günlük ciroları `(gün indeksi, ciro)` çiftlerine dönüştürülür. `Concatenate` + `Sdca` regresyon hattı eğitilir; ertesi gün için ciro tahmini üretilir.
- **Ürün önerisi:** Son 90 günün fişlerinde aynı sepette geçen ürünler sayılır. Seçilen ürünle en sık birlikte alınan 5 ürün “Bununla birlikte satın alınır” olarak gösterilir. Yeterli veri yoksa en çok satanlara düşer.
- **Yetersiz veri yönetimi:** 7 günden az satış verisi varsa model çalıştırılmaz; kullanıcıya “en az 7 günlük satış gerekir” mesajı gösterilir. Uygulama çökmez.

### 6.2 Bulut LLM (ikincil, opsiyonel)

- OpenAI uyumlu `/chat/completions` uç noktasına `HttpClient` ile istek atılır.
- Sistem istemi asistanı satış/stok/rapor konularıyla sınırlar; sağlık sorusunda “tıbbi tavsiye değildir” uyarısı ister.
- API anahtarı **repoya yazılmaz**; `AI_API_KEY`, `OPENAI_API_KEY` veya `GEMINI_API_KEY` ortam değişkeninden okunur.
- Anahtar yoksa özellik pasif görünür ve kullanıcıya bilgilendirme yapılır; ML.NET tarafı çalışmaya devam eder.

### 6.3 Etik ve akademik dürüstlük

Uygulama tıbbi tavsiye vermez. Bitki/ürün önerileri yalnızca geçmiş satış verisine dayanır. Proje geliştirilirken kod ve dokümantasyon desteği için yapay zekâ araçlarından yararlanılmış; tüm mimari ve iş kararları gözden geçirilmiştir.

---

## 7. Karşılaşılan zorluklar ve çözümler

| Zorluk | Çözüm |
| --- | --- |
| .NET SDK'nın makinede bulunmaması | .NET 8 SDK kuruldu; derleme `dotnet` CLI ile doğrulandı. |
| DevExpress paketlerinin nuget.org'da olmaması | `NuGet.config` içine yerel DevExpress beslemesi eklendi. |
| SQLite'ın `decimal` alanlarını metin tutması | Tüm decimal alanlar `double`'a dönüştürüldü; para yuvarlaması `Numbers` ile merkezîleştirildi. |
| Seed sırasında stokun negatife düşmesi | Satış miktarı mevcut stokla sınırlandı; stoğu biten ürün satış listesinden atlandı. |
| DI'de her repository'nin ayrı `DbContext` alması | `DbContext` scoped kaydedildi; servisler aynı context üzerinden çalıştı. |
| `Ui` yardımcı sınıfı ile `Aktar.Win.Ui` ad alanının çakışması | Yardımcı sınıf `UiHelper` olarak yeniden adlandırıldı. |
| SQLite dosyasının repoya girmesi riski | `.gitignore` ile `*.db`, `bin/`, `obj/`, `.vs/` hariç tutuldu. |
| DevExpress deneme süresi | Arayüz ve raporlar deneme süresi dolmadan tamamlandı; ekran görüntüleri erken alındı. |

---

## 8. Sonuç, GitHub ve kaynaklar

Proje sonunda; katmanlı mimariye sahip, DevExpress arayüzlü, SQLite veritabanlı, ML.NET destekli ve test edilmiş bir aktar otomasyonu ortaya çıkmıştır. Uygulama, ders kapsamında istenen CRUD, ilişkili tablolar, girdi doğrulama, anlamlı Türkçe hata mesajları ve yapay zekâ entegrasyonu koşullarını karşılar.

**Kazanımlar**

- Gerçek bir iş senaryosunda kapsülleme ve doğrulamalı domain modeli tasarlama.
- EF Core Code First, migration ve seed süreçlerini yönetme.
- DevExpress Grid/Chart/Ribbon/Printing bileşenleriyle profesyonel arayüz geliştirme.
- ML.NET ile regresyon modeli eğitme ve yetersiz veri durumunu yönetme.
- Bağımlılık enjeksiyonu ve katmanlı mimari ile sürdürülebilir kod yazma.
- xUnit ile domain, servis ve entegrasyon testleri yazma.

**Gelecek çalışmalar:** Ödeme terminali entegrasyonu, e-fatura, çok şubeli senkronizasyon, parti/batch bazlı son kullanma takibi ve sadakat puanının satışta otomatik harcanması.

**GitHub:** https://github.com/crowroser/YMH219-AktarOtomasyonu

**Kaynaklar**

- Microsoft .NET 8 ve EF Core dokümantasyonu
- DevExpress WinForms dokümantasyonu
- ML.NET dokümantasyonu
- Ders föyü: `Donem_Projesi_Foyu.pdf`

---

**Ek: AI kullanım beyanı.** Kod üretimi, hata ayıklama ve dokümantasyon desteği için yapay zekâ araçlarından yararlanılmıştır. Mimari, iş kuralları, güvenlik (parola hash'i, sır yönetimi) ve testler proje sahibi tarafından doğrulanmıştır; uygulama tıbbi tavsiye üretmez.

# Aktar Otomasyonu — Dönem Projesi Raporu

| | |
| --- | --- |
| **Ders** | YMH219 — Nesne Tabanlı Programlama |
| **Proje** | Aktar Otomasyonu (Baharat ve Bitki Dükkânı Yönetim Sistemi) |
| **Öğrenci** | Muhammed Fatih Gülcü |
| **Numara** | 220541125 |
| **Üniversite / Bölüm** | Fırat Üniversitesi — Yazılım Mühendisliği |
| **Dönem / Tarih** | Güz 2026–2027 · Aralık 2026 |
| **GitHub** | https://github.com/crowroser/YMH219-AktarOtomasyonu |
| **Sunum** | docs/Aktar-Sunum.pptx · 26 slayt (23.12.2026) |

> Bu rapor, öğretmenin `NTP-Rapor Dosyası.docx` şablonundaki bölüm sırasını izler:
> Giriş → Proje Planı → Proje Gerçekleştirilmesi → Projede Öngörülen Eksiklikler → Proje Teslim → Sonuç → Kaynaklar.

## İçindekiler

- **1. GİRİŞ**
  - 1.1 Projenin tanıtılması
  - 1.2 Projenin amacı
  - 1.3 Projenin kapsamı
  - 1.4 Kullanılacak teknolojiler
- **2. PROJE PLANI**
  - 2.1 Sistemin kullanıcıları
  - 2.2 Gantt iş akış diyagramı
  - 2.3 İşlevsel ihtiyaçlar (olmazsa olmazlar)
  - 2.4 İşlevsel olmayan ihtiyaçlar (ilave özellikler)
  - 2.5 UML diyagramları
- **3. PROJE GERÇEKLEŞTİRİLMESİ**
  - 3.1 Katmanlı mimari
  - 3.2 Nesne tabanlı programlama ilkelerinin uygulanışı
  - 3.3 Modüllerin ve tüm formların tasarımı
  - 3.4 Veritabanı tasarımı (ER diyagramı)
  - 3.5 Çıktılar ve raporlar (PDF / Excel)
  - 3.6 Yapay zekâ entegrasyonu
  - 3.7 Test ve kalite
- **4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER**
  - 4.1 Eksik kalan modüller
  - 4.2 İçeriği zenginleştirecek modüller
- **5. PROJE TESLİMİ**
  - 5.1 Teslim paketi
  - 5.2 Kurulum adımları (kaynaktan çalıştırma)
  - 5.3 Kurulum paketi (.exe) durumu ve planı
- **6. SONUÇ**
  - 6.1 Projenin genel değerlendirmesi
  - 6.2 Projenin geliştirme süresi boyunca katkısı
- **7. KAYNAKLAR**


## 1. GİRİŞ


### 1.1 Projenin tanıtılması

Bu projede, baharat, bitki çayı, doğal yağ, kuruyemiş ve özel karışım satan bir aktar dükkânının günlük operasyonlarını tek bir masaüstü uygulamasından yönetmesini sağlayan **Aktar Otomasyonu** geliştirilmiştir. Uygulama; ürün ve kategori yönetimi, tedarikçi ve müşteri kayıtları, stok hareketleri, gramajlı satış, karışım reçeteleri, ödeme kaydı, ciro raporları ve yapay zekâ destekli satış tahmini/önerisi gibi işlevleri içerir.

Aktar dükkânında satış, gramaj ve reçete birbirine bağlıdır: müşteri 100 gram karabiber ister, fiyat ürünün gram birim fiyatından hesaplanır; özel karışım satıldığında ise karışımı oluşturan her malzemenin stoğundan oranı kadar düşülür. Bu üç işi defter ve Excel ile aynı anda yürütmek stok, fiyat ve rapor tutarsızlığına yol açar. Aktar Otomasyonu bu dört sorunu — stok belirsizliği, gramajlı satışta hesap hatası, reçete maliyeti ve gün sonu raporu — tek ekranda, doğrulanmış iş kurallarıyla çözer.

Uygulama Türkçe arayüzlüdür; kaynak koddaki sınıf, metot ve değişken adları İngilizce, kullanıcıya dönük tüm mesajlar Türkçedir. DevExpress WinForms bileşenleriyle geliştirilmiş 14 form, dört katmanlı bir mimari üzerinde çalışır ve 19 otomatik test ile doğrulanır.


### 1.2 Projenin amacı

Amaç yalnızca çalışan bir CRUD uygulaması üretmek değil; **nesne tabanlı programlamanın kapsülleme, kalıtım, çok biçimlilik, soyutlama, arayüz, generic koleksiyon ve istisna yönetimi** ilkelerini gerçek bir iş senaryosu üzerinde uygulamalı olarak göstermektir. Bu nedenle proje, görev sorumlulukları ayrılmış katmanlı bir mimari üzerine kurulmuştur.

- Dükkânın ürün, stok, müşteri, satış ve raporlama süreçlerini tek masaüstü uygulamasında toplamak.
- Gramajlı satışta fiyatı, iskontoyu ve toplamı otomatik ve tutarlı hesaplamak; stok negatife düşmeden satışı engellemek.
- Karışım reçetesinden birim maliyeti ve %25 kâr marjıyla satış fiyatını üretmek; satışta malzeme stoğunu oransal düşmek.
- Gün sonunda günlük satış ve en çok satanlar raporlarını PDF ve Excel çıktısı olarak alabilmek.
- OOP ilkelerini ve yapay zekâ entegrasyonunu (ML.NET + opsiyonel bulut LLM) ders kapsamında göstermek.
- Kurulum gerektirmeyen, taşınabilir, dosya tabanlı SQLite veritabanı ve public GitHub deposu ile sürdürülebilir bir teslim sunmak.

Hedeflenen kullanıcı deneyimi: tezgâhtaki personelin birkaç tıkla satış yapabilmesi, stok ve kritik seviyeyi anlık görebilmesi, gün sonunda rapor alabilmesi ve yapay zekâdan satış tahmini isteyebilmesidir.


### 1.3 Projenin kapsamı

Projenin işlevsel kapsamı dükkânın tezgâh ve arka ofis işlerini kapsar: temel kayıtlar, stok, satış, reçete, rapor ve yapay zekâ. Aşağıda kapsama dahil olan ve bilinçli olarak kapsam dışı bırakılan konular listelenmiştir.

| Kapsam | Konular |
| --- | --- |
| **Dahil** | Ürün, kategori, tedarikçi ve müşteri yönetimi (pasifleştirmeli soft delete)<br>Stok giriş / çıkış hareketleri, kritik stok seviyesi<br>Gramajlı satış (gram, kilogram, mililitre, adet), sepet, indirim, nakit/kart ödeme, müşteri puanı<br>Karışım reçetesi, malzeme maliyetinden fiyat hesabı, satışta oransal stok düşümü<br>Satış geçmişi, günlük satış ve en çok satanlar raporları; PDF / Excel çıktısı<br>ML.NET ile ciro tahmini ve ürün önerisi; opsiyonel OpenAI uyumlu bulut LLM asistanı<br>Personel girişi (Yönetici / Kasiyer rolleri), PBKDF2 + salt ile parola doğrulama |
| **Kapsam dışı** | Çok şubeli senkronizasyon ve bulut veritabanı<br>Gerçek ödeme terminali (POS) veya e-fatura / muhasebe entegrasyonu<br>İnternetten sipariş, kargo ve e-ticaret<br>Tıbbi tavsiye veya bitkisel tedavi önerisi (uygulama yalnızca satış verisini işler)<br>Rol bazlı ekran yetkilendirmesi (rol veritabanında saklanır, denetim henüz eklenmedi) |

> **Sınır hakkında dürüst not:** Rol alanı (Yönetici / Kasiyer) veritabanında tutulur ve girişten sonra aktif kullanıcı olarak arayüzde gösterilir; ancak menü ve ekran bazlı yetki denetimi henüz uygulanmamıştır. Bu eksik bölüm 4.1'de listelenmiştir.


### 1.4 Kullanılacak teknolojiler

Teknoloji seçimleri dersin şartlarına (C#, DevExpress, Access hariç veritabanı, GitHub, yapay zekâ, OOP) uyacak ve gerçek bir masaüstü uygulamasının ihtiyaçlarını karşılayacak şekilde yapılmıştır.

| Bileşen | Tercih | Gerekçe |
| --- | --- | --- |
| Dil | C# 12 | Dersin zorunlu dili; modern dil özellikleri (kayıt türleri, desen eşleştirme, null denetimi). |
| Çatı | .NET 8 (`net8.0-windows`) | LTS sürüm; DevExpress 25.1 ve Visual Studio 2026 ile uyumlu. |
| Arayüz | DevExpress WinForms 25.1.5 | Föyde zorunlu; GridControl, ChartControl, RibbonControl, PrintingSystem, LookUpEdit. |
| Veritabanı | SQLite | Access değil; dosya tabanlı, kurulum gerektirmez, taşınabilir. |
| ORM | EF Core 8 Code First + Migration | Tür güvenli sorgu, migration, TPH kalıtım, seed. |
| Yapay zekâ | ML.NET 3.0.1 + opsiyonel bulut LLM | Anahtarsız ve çevrimdışı yerel çalışma (tahmin, öneri) + doğal dil esnekliği. |
| DI | Microsoft.Extensions.DependencyInjection | Servis ve formların gevşek bağlı çözümlenmesi; `Program.cs` tek kompozisyon kökü. |
| Test | xUnit 2.9 + SQLite in-memory | Hızlı ve izole birim / entegrasyon testleri (her test kendi bellekteki veritabanı). |
| Sürüm kontrolü | Git + GitHub (public depo) | Anlamlı commit geçmişi, Türkçe README, `.gitignore` ile gizli dosyalar dışarıda. |

Çözüm dört sınıf kütüphanesi ve bir test projesinden oluşur: `Aktar.Core`, `Aktar.Data`, `Aktar.Business`, `Aktar.Win` ve `tests/Aktar.Tests`. DevExpress paketleri nuget.org'da yayınlanmadığı için `NuGet.config` yerel DevExpress beslemesini tanımlar. Derleme `dotnet build YMH219.AktarOtomasyonu.sln -c Release` komutuyla 0 hata ile tamamlanır (tek uyarı, DevExpress deneme lisansı bildirimi olan DX1000'dir).


## 2. PROJE PLANI


### 2.1 Sistemin kullanıcıları

Sistemin iki kullanıcı rolü vardır. Her iki rol de aynı giriş ekranından giriş yapar; giriş yapan personelin adı ve rolü durum çubuğunda görünür. Demo hesaplar örnek veri yüklenirken oluşturulur.

| Kullanıcı / Rol | Amacı ve yaptığı işler | Giriş bilgisi (demo) |
| --- | --- | --- |
| **Yönetici**<br>(`UserRole.Admin`) | Dükkân sahibi veya müdür. Ürün, kategori, tedarikçi ve müşteri kayıtlarını yönetir; stok giriş/çıkışı yapar; karışım reçetelerini tanımlar; satış geçmişini, raporları ve yapay zekâ ekranını kullanır. | `admin` / `1234` |
| **Kasiyer**<br>(`UserRole.Cashier`) | Tezgâhta satış yapan personel. Yeni satış açar, satışı tamamlar, satış geçmişine ve panele bakar; yapay zekâ önerilerini ve satış tahminini kullanır. | `kasiyer` / `1234` |

Parolalar veritabanında düz metin olarak saklanmaz: PBKDF2 (SHA-256, 100.000 iterasyon, 16 baytlık rastgele tuz) ile hash'lenir. Kullanıcı adı en az 3, parola en az 4 karakter olmalıdır; kısa parola `ValidationException` ile reddedilir.


### 2.2 Gantt iş akış diyagramı

Projenin takvimi aşağıdaki Gantt şemasında planlanan (açık renk) ve gerçekleşen (kırmızı) çubuklarla gösterilmiştir. Çekirdek kodlama planın ilk haftasında tamamlanmış; kalan süre doğrulama, dokümantasyon ve sunuma ayrılmıştır.

![Şekil 1 — Gantt iş akış diyagramı: planlanan ve gerçekleşen takvim](diagrams/gantt.png)

*Şekil 1 — Gantt iş akış diyagramı: planlanan ve gerçekleşen takvim*

| Aşama | Planlanan | Gerçekleşen / durum |
| --- | --- | --- |
| Gereksinim ve tasarım (kapsam, sınıflar, ER) | 05–06.12.2026 | Tamamlandı (05–06.12.2026) |
| Çekirdek kodlama (Core → Data → Business → Win) | 05–07.12.2026 | Tamamlandı (05–07.12.2026) |
| Test, hata düzeltme ve doğrulama | 07–20.12.2026 | Sürüyor: 19/19 test, ML.NET düzeltmesi (20.12.2026) |
| Rapor, sunum ve belgeler | 07–22.12.2026 | Rapor ve 26 slaytlık sunum hazır (20.12.2026) |
| Sunum | 23.12.2026 | Planlandı |
| Kurulum paketi (.exe) ve teslim | 04.01.2027 | Planlandı (paket henüz üretilmedi) |


### 2.3 İşlevsel ihtiyaçlar (olmazsa olmazlar)

Aşağıdaki on madde, projenin çalışan bir aktar otomasyonu sayılabilmesi için zorunlu olan işlevlerdir. Her ihtiyaç kaynak kodda ilgili servis veya domain sınıfı tarafından karşılanır; iş kuralları formda değil serviste ve domain nesnesinde doğrulanır.

| No | İşlevsel ihtiyaç | Açıklama ve doğrulama |
| --- | --- | --- |
| İF-01 | Personel girişi | Kullanıcı adı + parola ile giriş; PBKDF2 + salt doğrulama; Admin ve Kasiyer rolleri. Yanlış girişte tek, nötr Türkçe mesaj. |
| İF-02 | Temel kayıtlar | Kategori, tedarikçi, ürün, müşteri için listeleme, ekleme, güncelleme; kategori ve tedarikçi adı tekildir. |
| İF-03 | Soft delete | Silme yerine pasifleştirme (`IsActive = false`); eski fişler ve stok geçmişi bozulmaz. |
| İF-04 | Stok yönetimi | Stok girişi / çıkışı, neden ve not; her hareket `StockMovements` tablosuna yazılır; negatif stok engellenir. |
| İF-05 | Gramajlı satış | Gram, kilogram, mililitre ve adet; adette tam sayı zorunlu; satır tutarı ve ara toplam otomatik hesaplanır. |
| İF-06 | Sepet ve ödeme | Ürün ekle/çıkar (aynı ürün birleşir), indirim (0 ≤ indirim ≤ ara toplam), nakit/kart; müşteriye 10 TL = 1 puan. |
| İF-07 | Karışım reçetesi | Malzeme miktarından birim maliyet × 1,25 fiyat; satışta her malzemenin stoğu reçete oranıyla düşer. |
| İF-08 | Satış geçmişi | Tarih aralığı filtresi; fiş listesi (müşteri, personel, kalem, toplam, durum, ödeme) ve seçili fişin kalemleri. |
| İF-09 | Raporlar ve çıktılar | Günlük satış ve en çok satanlar; yalnızca tamamlanmış fişler; PDF ve Excel dışa aktarma. |
| İF-10 | Yapay zekâ | ML.NET ile ertesi gün ciro tahmini ve market-basket ürün önerisi; opsiyonel bulut LLM asistanı. |

Doğrulamanın merkezî olduğu örnekler: stok yetmezse `EnsureStockAsync` veya `Product.AdjustStock` `InsufficientStockException` fırlatır ve satış hiç yazılmaz; miktar 0 veya negatifse, iskonto ara toplamı aşarsa `ValidationException` fırlatılır; boş fiş `Sale.Complete()` ile tamamlanamaz. İstisnalar `DomainException` tabanından türer ve arayüzde tek noktadan Türkçe `XtraMessageBox` ile gösterilir.


### 2.4 İşlevsel olmayan ihtiyaçlar (ilave özellikler)

İşlevsel olmayan ihtiyaçlar, uygulamanın nasıl çalıştığını ve ne kadar güvenilir, sürdürülebilir ve güvenli olduğunu tanımlar.

| No | Başlık | Gereksinim ve uygulama |
| --- | --- | --- |
| İO-01 | Sürdürülebilir mimari | Dört katman, tek yönlü bağımlılık (`Win → Business → Data → Core`); DI ile gevşek bağlılık; formda iş kuralı yok. |
| İO-02 | Güvenlik | PBKDF2 + salt parola; API anahtarı yalnızca ortam değişkeninde; `.gitignore` ile `*.db`, `bin/`, `obj/`, `.vs/` dışarıda. |
| İO-03 | Veri tutarlılığı | Açık fiş ayrı, kapanış ikinci `SaveChangesAsync`'te tek işlemde yazılır; satış anındaki birim fiyat satırda saklanır. |
| İO-04 | Türkçe hata yönetimi | `DomainException` ailesi (`ValidationException`, `NotFoundException`, `InsufficientStockException`, `AuthenticationException`); boş `catch` yok. |
| İO-05 | Test edilebilirlik | 19 xUnit testi: 9 domain, 2 entegrasyon, 8 servis; her test kendi bellekteki SQLite bağlantısını açar. |
| İO-06 | Zarif düşüş | ML.NET anahtarsız çalışır; bulut LLM anahtarı yoksa kullanıcı bilgilendirilir, uygulama çalışmaya devam eder. |
| İO-07 | Raporlama | DevExpress `ChartControl`, `GridControl` ve `PrintingSystem`; PDF ve Excel çıktısı. |
| İO-08 | Kullanılabilirlik | Türkçe arayüz, tek kabuk (Ribbon), modal formlar, LookUpEdit alanlarında “Seçiniz” ipucu, örnek veriyle açılışa hazır SQLite. |

**İlave özellikler (projenin ayırt edici yanları):**

- Public GitHub deposu, anlamlı commit mesajları ve Türkçe README.
- Arayüzden bağımsız kurulabilen bağımlılık enjeksiyonu ve 13 servis arayüzü.
- Ortam değişkenleriyle yapılandırma (`AI_API_KEY`, `AI_MODEL`, `AI_BASE_URL`); sırlar repoda tutulmaz.
- Müşteri sadakat puanı (10 TL = 1 puan), kritik stok ve son kullanma tarihi alanları.
- Açık fiş / tamamlanmış fiş ayrımı sayesinde yarım kalan satışların ciroya karışmaması.
- 26 slaytlık sunum (`docs/Aktar-Sunum.pptx`) ve konuşmacı notları.


### 2.5 UML diyagramları

Şablonda istenen beş diyagram da proje için çizilmiştir: Class, Activity, Use-Case, Sequence ve Interaction. Sequence diyagramı aynı zamanda Interaction (etkileşim) diyagramı olarak kullanılmıştır; satışın iki aşamalı kaydını nesneler arası mesajlarla gösterir. Diyagramlar kodun son hâlinden üretilmiş PNG görüntüleridir (`docs/diagrams/`).


#### 2.5.1 Use-Case diyagramı

![Şekil 2 — Use-Case diyagramı: iki aktör, sistem sınırı, «include» ve «extend» ilişkileri](diagrams/usecase.png)

*Şekil 2 — Use-Case diyagramı: iki aktör, sistem sınırı, «include» ve «extend» ilişkileri*

Diyagramda iki aktör vardır: **Yönetici** ve **Kasiyer**. Sistem sınırı içinde her iki aktörün erişebildiği ortak işlevler (satış yap, satış geçmişi, panel, yapay zekâ) ve yalnızca yöneticinin kullandığı yönetim işlevleri (ürün, kategori, tedarikçi, stok, reçete, müşteri, raporlar) yer alır.

- **«include»:** Satış yap, Stok düş ve Fiş oluştur işlevlerini her seferinde içerir.
- **«extend»:** Ürün önerisi gör, Satış yap işlevini isteğe bağlı genişletir (sepet doluysa öneri listelenir).
- Rol modeli diyagramda ayrılmış olsa da ekran bazlı yetki denetimi henüz kodda uygulanmamıştır; bu bir eksik olarak 4.1'de yer alır.


#### 2.5.2 Class diyagramı

![Şekil 3 — Class diyagramı: 10 somut + 2 soyut sınıf, 8 kalıtım bağı](diagrams/class.png)

*Şekil 3 — Class diyagramı: 10 somut + 2 soyut sınıf, 8 kalıtım bağı*

Sınıf diyagramında **BaseEntity** ve **Person** soyut taban sınıflardır. `Customer` ve `Employee` `Person`'dan, diğer sekiz sınıf `BaseEntity`'den kalıtıyor. Üyeler okunabilirlik için kısaltılmıştır; tam liste `docs/MIMARI.md` ve kaynak kodda bulunur.

- `Product` ile `RecipeItem` arasında iki yabancı anahtar vardır: `MixtureProductId` (karışım) ve `IngredientProductId` (malzeme).
- `Sale`, `SaleItem` ve `Payment` satış kümesini oluşturur; `Sale` içindeki kalem listesi dışarıya `IReadOnlyCollection` olarak açılır.
- `Employee.Sales` ve `Customer.Sales` ters gezinme koleksiyonlarıdır; `Customer.LoyaltyPoints` yalnızca `AddPoints` ile artar.
- Entity özellikleri `private set` / `protected set` ile kapsüllenir; durum değişikliği yalnızca doğrulamalı metotlarla olur.


#### 2.5.3 Sequence (Interaction) diyagramı

![Şekil 4 — Sequence / Interaction diyagramı: satışın iki aşamalı kaydı](diagrams/sequence.png)

*Şekil 4 — Sequence / Interaction diyagramı: satışın iki aşamalı kaydı*

Diyagram, Kasiyer → `SaleForm` → `SaleService` → `Repository` → SQLite akışında satışın nasıl iki aşamada kaydedildiğini gösterir:

1. `CreateSaleAsync` ön kontrolleri yapar (personel ve müşteri aktif mi, miktar > 0 mı, ürün aktif mi, stok ve reçete yeterli mi).
2. `sale.AddItem` ve `ApplyDiscount` domain metotları sepeti ve iskontoyu doğrular; ardından ilk `SaveChangesAsync` açık fişi (`Status = Open`) ve kalemlerini yazar.
3. `CompleteSaleAsync` fişi kalemleri ve müşterisiyle yükler; yalnızca `Status == Open` ise devam eder.
4. Her satır için stok düşülür (karışımda reçete oranıyla malzemeler), `StockMovement` ve `Payment` eklenir; `sale.Complete()` ve `Customer.AddPoints(total)` çağrılır.
5. İkinci `SaveChangesAsync` stok, ödeme, puan ve `Completed` durumunu tek işlemde yazar. Bu noktaya kadar hata olursa hiçbir değişiklik kalıcı olmaz.

> **Not:** Açık fiş (`Status = Open`) ciroya, panele, rapora ve satış tahminine girmez. Bu ayrım sayesinde yarım kalan satışlar raporları kirletmez; satış tamamlanınca tek işlemde görünür hâle gelir.


#### 2.5.4 Activity diyagramı

![Şekil 5 — Activity diyagramı: sepetten kapanan fişe üç kulvar](diagrams/activity.png)

*Şekil 5 — Activity diyagramı: sepetten kapanan fişe üç kulvar*

Activity diyagramı üç kulvar kullanır: **Kasiyer / Satış formu**, **İş mantığı servisi** ve **Veritabanı**. Kasiyer ürün seçip sepete ekler; satışı tamamlamadığı sürece döngü devam eder. Tamamladığında servis stok ve reçeteyi doğrular. Stok yetmezse `InsufficientStockException` oluşur ve hiçbir satış ya da ödeme yazılmaz; yeterliyse ödeme, stok hareketi, puan ve fiş durumu tek kayıt noktasında güncellenir.


## 3. PROJE GERÇEKLEŞTİRİLMESİ


### 3.1 Katmanlı mimari

Uygulama, bağımlılık yönü tek taraflı olan dört katmandan oluşur. Üst katman alt katmanı bilir; alt katman üst katmanı hiç bilmez. Bu sayede iş kuralları arayüzden, veri erişimi de iş kurallarından bağımsız geliştirilebilir.

```text
Aktar.Win  →  Aktar.Business  →  Aktar.Data  →  Aktar.Core
```


- **Aktar.Core:** Entity'ler, enum'lar (`SaleStatus`, `SaleUnit`, `ProductKind`, `UserRole`), DTO'lar, 13 servis arayüzü, özel istisnalar, parola hash'i (`PasswordHasher`) ve yuvarlama yardımcıları (`Numbers`). Hiçbir katmana bağımlı değildir.
- **Aktar.Data:** `AktarDbContext` (EF Core 8), generic `Repository<T>`, `UnitOfWork`, `DbSeeder`, migration'lar ve `DatabaseInitializer` (migration varsa `MigrateAsync`, yoksa `EnsureCreatedAsync`, ardından örnek veri).
- **Aktar.Business:** 13 servis sınıfı ve doğrulama; satış, stok, reçete, rapor, ML.NET tahmini (`SalesForecastService`), ürün önerisi (`RecommendationService`) ve bulut LLM istemcisi (`AiAdvisor`).
- **Aktar.Win:** 14 DevExpress formu, `Program.cs` kompozisyon kökü ve `UiHelper`. Formlar yalnızca servis arayüzlerini çağırır; `DbContext`'i görmez ve iş kuralı içermez.

Bağımlılıklar `Program.cs` içinde `ServiceCollection` üzerinden kaydedilir: `AddDbContext<AktarDbContext>` scoped olarak eklenir, generic `IRepository<>` → `Repository<>` ve `IUnitOfWork` → `UnitOfWork` eşlenir; 12 iş servisi `AddTransient` ile, `IAiAdvisor` → `AiAdvisor` ise `AddHttpClient` ile kaydedilir. 13 form DI konteynerinden çözülür; `ProductEditForm` ise `ProductsForm` içinden parametreleriyle `new` ile oluşturulur. Veritabanı dosyası `%LOCALAPPDATA%\AktarOtomasyonu\aktar.db` yolunda tutulur ve ilk açılışta otomatik oluşturulur.

| Ölçü | Değer |
| --- | --- |
| Proje sayısı | 4 sınıf kütüphanesi + 1 test projesi (`Aktar.Core`, `Aktar.Data`, `Aktar.Business`, `Aktar.Win`, `Aktar.Tests`) |
| Servis | 13 arayüz ve 13 sınıf (12 iş servisi + `IAiAdvisor`/`AiAdvisor`) |
| Form | 14 DevExpress formu (13'ü DI'den çözülür, `ProductEditForm` modal olarak `new` ile açılır) |
| Veritabanı tablosu | 9 uygulama tablosu (EF Core migration geçmişi dâhil) |
| Otomatik test | 19 xUnit testi (9 domain, 2 entegrasyon, 8 servis) |
| Harici paket | DevExpress WinForms 25.1.5, EF Core Sqlite 8, ML.NET 3.0.1, xUnit 2.9 |


### 3.2 Nesne tabanlı programlama ilkelerinin uygulanışı

Dersin nesne tabanlı programlama kazanımları projenin her katmanında somut karşılık bulur:

| Kavram | Nerede ve nasıl |
| --- | --- |
| **Sınıf / nesne** | `Product`, `Sale`, `SaleItem`, `Customer`, `Employee`, `Payment`, `StockMovement`, `RecipeItem`, `Category`, `Supplier`, `Person` gerçek dünya varlıklarını modeller. |
| **Kapsülleme** | Entity özellikleri `private set` / `protected set`; değişiklik yalnızca `AddItem`, `ApplyDiscount`, `AdjustStock`, `SetPassword`, `AddPoints`, `Complete` gibi doğrulamalı metotlarla yapılır. Örneğin stok negatife düşemez, toplam formdan yazılamaz. |
| **Kalıtım** | `BaseEntity` → tüm varlıklar (ortak `Id`, `CreatedAt`, `Touch()`); `Person` → `Customer`, `Employee` (ortak ad, telefon, e-posta; EF Core'da TPH ile tek `People` tablosu). |
| **Soyutlama** | `BaseEntity` ve `Person` soyut sınıflar doğrudan örneklenemez. Formlar 13 servis arayüzü ve `IRepository<T>` sözleşmelerine bağımlıdır. |
| **Çok biçimlilik** | Formlar `ISaleService`, `IProductService` gibi arayüzleri tüketir; DI somut sınıfı enjekte eder. Aynı satış akışında normal ürün `AdjustStock` ile, karışım `ConsumeMixtureAsync` ile reçete üzerinden stok düşer. |
| **Generic** | `Repository<T> where T : BaseEntity` tüm tablolar için tek CRUD implementasyonu sağlar; `IRepository<T>` ile sözleşme paylaşılır. |
| **Koleksiyon** | `Sale` içinde `List<SaleItem>` sepet; `SaleForm` içinde `Dictionary<int, Product>` hızlı ürün arama; `IReadOnlyCollection` ile salt okunur dışa açma. |
| **İstisna yönetimi** | `DomainException` tabanlı `ValidationException`, `NotFoundException`, `InsufficientStockException`, `AuthenticationException`; formlarda tek noktadan Türkçe `XtraMessageBox`. Boş `catch` yoktur. |
| **LINQ** | Panel, rapor ve öneri sorgularında gruplama (`GroupBy`), toplama (`Sum`), süzme (`Where`) ve sıralama (`OrderByDescending`). |
| **Bağımlılık enjeksiyonu** | `Program.cs` içinde servisler ve formlar DI konteynerine kayıtlı; formlar bağımlılıklarını constructor'dan alır. |
| **Enum** | `SaleStatus` (Open / Completed / Cancelled), `SaleUnit` (Gram, Kilogram, Milliliter, Piece), `ProductKind`, `UserRole`; sihirli sayı ve metin yerine tip güvenli değerler. |

Aşağıdaki iki gerçek kod parçası kapsüllemenin nasıl uygulandığını gösterir. Satış toplamı hiçbir zaman formdan doğrudan yazılmaz; her zaman kalemlerden ve iskontodan hesaplanır. Stok ise negatife düşmek istenirse domain katmanında engellenir:

```text
// Aktar.Core/Entities/Sale.cs — hesaplanan toplam ve doğrulamalı iskonto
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

// Aktar.Core/Entities/Product.cs — stok negatife düşemez
public void AdjustStock(decimal delta)
{
    var next = StockQuantity + delta;
    if (next < 0)
        throw new InsufficientStockException(
            $"'{Name}' için yeterli stok yok. Mevcut: {StockQuantity:0.###} {UnitLabel}, istenen: ...");

    StockQuantity = Numbers.RoundQuantity(next);
    Touch();
}
```



### 3.3 Modüllerin ve tüm formların tasarımı

Uygulamada 14 DevExpress formu vardır: 13'ü DI konteynerinden çözülür, `ProductEditForm` ise `ProductsForm` içinden modal olarak açılır. Tüm formlar DevExpress `XtraForm` tabanlıdır ve `Office 2019 Colorful` skin'i ile çalışır. Aşağıda her form ayrı bir alt başlıkta, çalışan uygulamadan alınmış ekran görüntüsü ve tasarım açıklamasıyla verilmiştir. Ekran görüntüleri DevExpress deneme lisansı nedeniyle alt bantta “For evaluation purposes only” filigranı taşıyabilir; bu, uygulamanın değil bileşen lisansının bir sonucudur.

| # | Form | Modül / görev |
| --- | --- | --- |
| 1 | `LoginForm` | Personel girişi (PBKDF2 + salt doğrulama) |
| 2 | `MainForm` | Ribbon kabuk; tüm modülleri açar, durum çubuğu ve gömülü panel |
| 3 | `DashboardForm` | Bugünkü ciro, satış, kritik stok, 7 günlük grafik, en çok satanlar |
| 4 | `ProductsForm` | Ürün listesi, arama, ekle / düzenle / pasifleştir |
| 5 | `ProductEditForm` | Ürün ekleme / düzenleme (modal) |
| 6 | `CategoriesForm` | Kategori yönetimi |
| 7 | `SuppliersForm` | Tedarikçi yönetimi |
| 8 | `CustomersForm` | Müşteri yönetimi ve sadakat puanı |
| 9 | `StockForm` | Stok girişi / çıkışı ve hareket geçmişi |
| 10 | `MixtureForm` | Karışım reçetesi ve otomatik fiyat hesabı |
| 11 | `SaleForm` | Yeni satış: sepet, iskonto, müşteri, ödeme, AI önerisi |
| 12 | `SalesForm` | Satış geçmişi ve seçili fişin kalemleri |
| 13 | `ReportsForm` | Günlük satış / en çok satanlar; PDF ve Excel |
| 14 | `AiForm` | Satış tahmini, ML.NET önerileri ve LLM soru-cevap |


#### 3.3.1 Giriş ekranı — LoginForm

![Şekil 6 — LoginForm: kullanıcı adı, parola ve giriş düğmesi (demo hesaplar bileşen altında)](screenshots/login.png)

*Şekil 6 — LoginForm: kullanıcı adı, parola ve giriş düğmesi (demo hesaplar bileşen altında)*

Uygulamanın tek giriş noktasıdır. Kullanıcı adı ve parola `AuthService.LoginAsync` ile doğrulanır; servis personeli kullanıcı adına göre bulur, pasif personeli reddeder ve `PasswordHasher.Verify` ile PBKDF2 hash'ini karşılaştırır. Başarılı girişte aktif `Employee` döner ve `MainForm` açılır. Hatalı kullanıcı adı veya parolada kullanıcıya hangi alanın yanlış olduğunu sızdırmayan tek, nötr Türkçe mesaj gösterilir.

- Demo hesaplar: `admin / 1234` (Yönetici) ve `kasiyer / 1234` (Kasiyer); örnek veriyle birlikte oluşturulur ve form altındaki ipucunda yazar.
- Parola alanı maskelenir; parola alanında Enter tuşuna basmak da girişi başlatır. **Çıkış** düğmesi uygulamayı kapatır.
- Rol bilgisi oturum boyunca taşınır ve `MainForm` durum çubuğunda “Ad Soyad (Rol)” olarak gösterilir.


#### 3.3.2 Ana form (kabuk) — MainForm

![Şekil 7 — MainForm: DevExpress Ribbon (“Ana Menü”), gömülü panel ve durum çubuğu](screenshots/main.png)

*Şekil 7 — MainForm: DevExpress Ribbon (“Ana Menü”), gömülü panel ve durum çubuğu*

`MainForm` uygulamanın kabuğudur. Üstteki DevExpress `RibbonControl` “Ana Menü” sekmesinde dört grup bulunur: **Satış** (Yeni Satış, Satış Geçmişi), **Ürün ve Stok** (Ürünler, Kategoriler, Tedarikçiler, Müşteriler, Stok Hareketleri, Karışımlar), **Analiz** (Panel, Raporlar, Yapay Zekâ) ve **Sistem** (Hakkında, Çıkış). Her düğme ilgili formu MDI alt penceresi olarak açar; pencere zaten açıksa yeniden oluşturmak yerine öne getirir.

- Durum çubuğu solda giriş yapan kullanıcıyı ve rolünü (“Kullanıcı: Ad Soyad (Rol)”), sağda tarih-saati gösterir.
- Alt formlar DI konteynerinden çözülür; kabuk yalnızca gezinme ve pencere yönetimini üstlenir.
- Açılışta `DashboardForm` otomatik açılır; **Hakkında** iletişim ve sürüm bilgisini gösterir, **Çıkış** uygulamayı kapatır.


#### 3.3.3 Yönetim paneli — DashboardForm

![Şekil 8 — DashboardForm: gösterge kartları, 7 günlük ciro grafiği ve en çok satanlar](screenshots/dashboard.png)

*Şekil 8 — DashboardForm: gösterge kartları, 7 günlük ciro grafiği ve en çok satanlar*

Panel, `DashboardService` üzerinden tamamlanmış fişleri (yalnızca `Status == Completed`) özetler. Üstteki dört kart **bugünkü ciro**, **bugünkü satış sayısı**, **kritik stoktaki ürün sayısı** ve **aktif ürün sayısını** gösterir. Ortada DevExpress `ChartControl` ile son 7 günün günlük cirosu sergilenir; altta son 30 günün en çok satan ilk 5 ürünü listelenir.

- Kritik stok: `StockQuantity <= MinStockLevel` olan aktif ürünlerdir; kart bu sayıyı vurgular.
- Bugünkü ciro yalnızca bugün tamamlanmış fişlerin toplamıdır; açık fişler hariçtir.
- Panel, `MainForm` içine MDI alt penceresi olarak gömülü açılır ve `IDashboardService` verisini kullanır; `DashboardService_ReportsTodayRevenue` testi bugünkü ciro hesabını doğrular.


#### 3.3.4 Ürünler — ProductsForm

![Şekil 9 — ProductsForm: arama, 22 ürünlük GridControl ve Yeni / Düzenle / Sil (Pasifleştir) / Yenile](screenshots/products.png)

*Şekil 9 — ProductsForm: arama, 22 ürünlük GridControl ve Yeni / Düzenle / Sil (Pasifleştir) / Yenile*

Ürün yönetiminin ana ekranıdır. Üstteki arama kutusuna yazılan metin ürün adında veya kategori adında (büyük/küçük harf duyarsız) süzme yapar. Filtre değeri `EditValue` üzerinden okunur; çünkü DevExpress `TextEdit` boşken `Text` özelliği “Ürün adı ara…” yer tutucusunu döndürür ve bu hata bu hafta düzeltilmiştir. `GridControl` ürünü adı, kategorisi, türü, birimi, fiyatı, stoğu, minimum stoğu ve aktiflik durumuyla listeler.

- **Yeni:** `ProductEditForm`'u boş hâlde modal açar.
- **Düzenle** (veya satıra çift tıklama): seçili ürünü `ProductEditForm` ile modal açar; **Sil (Pasifleştir)** onaydan sonra kaydı pasifleştirir (soft delete), fiziksel silme yapmaz.
- **Yenile:** tüm ürünleri (pasifler dâhil) veritabanından tekrar yükler. Örnek veride 22 ürün bulunur.
- Pasif ürünler yeni satışta seçilemez; geçmiş fişlerde ve stok hareketlerinde adıyla görünmeye devam eder.


#### 3.3.5 Ürün düzenle — ProductEditForm

![Şekil 10 — ProductEditForm: Karabiber kaydı düzenlenirken tüm alanlar](screenshots/productedit.png)

*Şekil 10 — ProductEditForm: Karabiber kaydı düzenlenirken tüm alanlar*

Ürün ekleme ve düzenleme için kullanılan modal formdur. Ürün adı, kategori, tedarikçi, tür (Baharat, Bitki Çayı, Doğal Yağ, Kuruyemiş, Karışım, Diğer) ve satış birimi (Gram, Kilogram, Mililitre, Adet) alanlarından; kategori ve tedarikçi `LookUpEdit` ile aktif kayıtlardan seçilir ve boş seçim için “Seçiniz” ipucu gösterilir. Birim fiyat, minimum stok, açılış stoğu, “Son kullanma tarihi var” onay kutusu ve tarih alanı ile açıklama doğrulanarak `ProductService` üzerinden kaydedilir.

- Yeni üründe açılış stoğu sıfırdan büyükse `ProductService` bunu `Purchase` nedenli ve “Açılış stoğu” notlu bir `StockMovement` olarak da yazar.
- **Vazgeç** değişiklikleri atar ve pencereyi `Cancel` ile kapatır; **Kaydet** doğrulamadan sonra kaydedip `OK` döner.
- Özellikler `private set` olduğu için fiyat, stok ve diğer alanlar yalnızca `ChangePrice`, `SetMinStock`, `AdjustStock` gibi metotlarla değişir.


#### 3.3.6 Kategoriler — CategoriesForm

![Şekil 11 — CategoriesForm: kategori listesi ve ekle / güncelle / pasifleştir](screenshots/categories.png)

*Şekil 11 — CategoriesForm: kategori listesi ve ekle / güncelle / pasifleştir*

Kategoriler ürünlerin sınıflandırıldığı kayıtlardır (örnek veride 5 kategori; listede Baharatlar ilk sıradadır). Formda ad ve açıklama girilerek kategori eklenir veya güncellenir. `CategoryService`, baştaki ve sondaki boşluklar atıldıktan sonra aynı ada sahip ikinci bir kategoriyi `ValidationException` ile reddeder; bu kural `CategoryService_RejectsDuplicateNames` testiyle doğrulanır.

**Sil (Pasifleştir)** kaydı silmez, `IsActive = false` yapar; böylece pasif kategoriye bağlı ürünlerin eski fişleri bozulmaz, ancak yeni ürün kaydında listede görünmez.


#### 3.3.7 Tedarikçiler — SuppliersForm

![Şekil 12 — SuppliersForm: tedarikçi listesi ve Ekle / Güncelle / Sil (Pasifleştir) / Yenile](screenshots/suppliers.png)

*Şekil 12 — SuppliersForm: tedarikçi listesi ve Ekle / Güncelle / Sil (Pasifleştir) / Yenile*

Tedarikçiler ürünlerin nereden alındığını tutan kayıtlardır (örnek veride Anadolu Baharat, Doğa Yağ ve Ege Bitki). Formun üst kısmında **Ad, Telefon, E-posta, Adres ve Vergi no** alanları, alt kısmında tedarikçi ızgarası ve **Ekle / Güncelle / Sil (Pasifleştir) / Yenile** düğmeleri yer alır. Güncelleme ve pasifleştirme seçili satır üzerinde çalışır; e-posta adresi geçersizse `Person.SetContact` doğrulaması `ValidationException` fırlatır.

Pasif tedarikçi yeni ürün kaydında seçilemez; ancak ona bağlı eski ürünlerin adı geçmiş fişlerde korunur.


#### 3.3.8 Müşteriler — CustomersForm

![Şekil 13 — CustomersForm: 6 müşteri, iletişim bilgileri ve sadakat puanı sütunu](screenshots/customers.png)

*Şekil 13 — CustomersForm: 6 müşteri, iletişim bilgileri ve sadakat puanı sütunu*

Müşteri kayıtları **Ad soyad, Telefon ve E-posta** alanlarıyla eklenir ve güncellenir; ızgarada her müşterinin sadakat puanı da (`LoyaltyPoints`) görünür. Örnek veride 6 müşteri bulunur. Puan kuralı domain katmanındadır: `Customer.AddPoints(saleTotal)` her 10 TL için 1 puan ekler (`LoyaltyPoints += (int)Math.Floor(saleTotal / 10m)`); bu kural `Customer_AddPoints_OnePerTenLiras` testiyle doğrulanır.

Satışta müşteri seçmek zorunlu değildir; seçilmezse fiş “Misafir” adına kaydedilir ve puan birikmez. Puanın satış sırasında harcanması henüz uygulanmamıştır ve 4.2'deki sadakat kampanyaları modülüne bırakılmıştır.


#### 3.3.9 Stok hareketleri — StockForm

![Şekil 14 — StockForm: ürün seçimi, miktar, not, çıkış nedeni ve hareket geçmişi](screenshots/stock.png)

*Şekil 14 — StockForm: ürün seçimi, miktar, not, çıkış nedeni ve hareket geçmişi*

Stok giriş ve çıkışları bu ekrandan yapılır. **Ürün** `LookUpEdit` ile aktif ürünlerden seçilir (boşken “Seçiniz” ipucu görünür), **Miktar** ve **Not** girilir; çıkışta ayrıca **Çıkış nedeni** (Düzeltme, İade, Fire) seçilir. **Stok Girişi** `StockService.AddStockAsync`, **Stok Çıkışı** ise `RemoveStockAsync` çağırır; her ikisi de `Product.AdjustStock` üzerinden stoğu günceller ve bir `StockMovement` kaydı oluşturur.

- Çıkış miktarı mevcut stoktan fazlaysa `InsufficientStockException` fırlatılır; stok hiçbir zaman negatife düşmez.
- Alt ızgara son 200 hareketi (`GetRecentAsync(200)`) tarih, ürün, tür/neden, miktar ve notla listeler.
- **Yenile** hem ürün listesini hem hareket geçmişini günceller.


#### 3.3.10 Karışımlar — MixtureForm

![Şekil 15 — MixtureForm: Enerji Karışımı reçetesi ve “Karışım fiyatı: 0,92 TL / birim”](screenshots/mixtures.png)

*Şekil 15 — MixtureForm: Enerji Karışımı reçetesi ve “Karışım fiyatı: 0,92 TL / birim”*

Özel karışımların reçetesi bu ekranda tanımlanır. Üstteki listelerden **karışım** ve **malzeme** seçilip miktar girilerek **Malzeme Ekle** ile taslak reçeteye satır eklenir; **Malzemeyi Çıkar** seçili satırı çıkarır. **Reçeteyi Kaydet** `MixtureService.SetRecipeAsync` çağrısıyla reçeteyi veritabanına yazar ve karışımın birim fiyatını günceller.

Fiyat formülü domain'de tek yerde tanımlıdır: her malzemenin `BirimFiyat × Miktar` toplamı, malzeme miktarları toplamına bölünür ve **1,25 kâr marjıyla** (`MixtureService.Markup`) çarpılıp `Numbers.RoundMoney` ile yuvarlanır. Örnekte Badem 300 gr, Ceviz İçi 400 gr ve Kuru Üzüm 300 gr’dan oluşan Enerji Karışımı’nın fiyatı ekranda yeşil yazıyla **0,92 TL / birim** olarak görünür. Aynı malzemenin reçeteye iki kez eklenmesi `ValidationException` ile reddedilir (`MixtureService_RejectsDuplicateIngredient` testi). Karışım satıldığında her malzemenin stoğu reçete oranıyla düşer (bkz. 3.3.11).


#### 3.3.11 Yeni satış — SaleForm

![Şekil 16 — SaleForm: sepet, ara toplam / toplam, ödeme seçimi ve solda AI önerileri](screenshots/sale.png)

*Şekil 16 — SaleForm: sepet, ara toplam / toplam, ödeme seçimi ve solda AI önerileri*

Uygulamanın ana tezgâh ekranıdır ve dört bölgeden oluşur: **Ürün seç** (ürün + miktar, Sepete Ekle, Sepeti Temizle), **Bununla birlikte satın alınır (AI önerisi)** (Öneriyi Ekle, Önerileri Yenile), **Sepet** (Sepetten Çıkar) ve **Özet ve ödeme** (müşteri, indirim, ara toplam, toplam, Nakit/Kart, Satışı Tamamla). Ürün seçildiğinde soldaki öneri listesi `IRecommendationService.GetForProductAsync(ürünId, 5)` ile yenilenir.

- Miktar ürünün satış biriminde girilir (örnekte Karabiber 100 gr × 0,85 TL = 85,00 TL); adetle satılan üründe ondalıklı miktar reddedilir.
- Aynı ürün sepete ikinci kez eklenirse yeni satır açılmaz, mevcut satırın miktarı artar (`Sale_AddItem_MergesSameProduct` testi).
- Ara toplam ve toplam her tuş vuruşunda kalemlerden hesaplanır; indirim 0 ile ara toplam arasında olmalıdır.
- **Satışı Tamamla** önce `CreateSaleAsync` ile açık fişi kaydeder, ardından `CompleteSaleAsync` ile stok, ödeme, puan ve durumu ikinci işlemde tamamlar; stok yetmezse satış ve ödeme hiç yazılmaz.
- Tamamlama sonrası ürün listesi yenilenir; böylece azalan stok anında görünür. Örnek ekranda sepet toplamı 250,00 TL’dir.


#### 3.3.12 Satış geçmişi — SalesForm

![Şekil 17 — SalesForm: tarih filtresi, satışlar ve seçili fişin kalemleri](screenshots/sales.png)

*Şekil 17 — SalesForm: tarih filtresi, satışlar ve seçili fişin kalemleri*

Geçmiş fişlerin incelendiği ekrandır. **Başlangıç** ve **Bitiş** tarihleri arasında **Filtrele** ile süzme yapılır; üstteki **Satışlar** ızgarası tarih, müşteri (yoksa “Misafir”), personel, kalem sayısı, toplam, durum (Tamamlandı / Açık / İptal) ve ödeme yöntemi (Nakit / Kart / —) sütunlarını gösterir. Alttaki **Satış kalemleri** ızgarası seçili fişin ürün, miktar, birim, birim fiyat ve tutar satırlarını listeler.

Ekran `GetRecentAsync(500)` ile son 500 fişi yükler ve tarih aralığına göre süzer; seçili fiş değiştikçe kalemler anında yenilenir. Açık fişler listede “Açık” durumuyla görünür, ancak ciroya ve raporlara girmez.


#### 3.3.13 Raporlar — ReportsForm

![Şekil 18 — ReportsForm: 20.11–05.12.2026 arası 16 günlük günlük satış raporu](screenshots/reports.png)

*Şekil 18 — ReportsForm: 20.11–05.12.2026 arası 16 günlük günlük satış raporu*

Rapor ekranı tarih aralığı seçilen iki raporu ve iki dışa aktarma düğmesini sunar: **Günlük Satış**, **En Çok Satanlar**, **PDF** ve **Excel**. Günlük satış raporu gün başına satış sayısını ve ciro toplamını; en çok satanlar raporu ürün başına miktarı ve ciro toplamını ciroya göre azalan sırada listeler. Izgara `GridControl` ile gösterilir ve ekran açıldığında günlük satış raporu yüklenir.

**PDF** ve **Excel** düğmeleri `SaveFileDialog` ile hedef dosyayı sorar (varsayılan adlar `aktar-rapor.pdf` ve `aktar-rapor.xlsx`), ardından DevExpress `PrintingSystem` ve `PrintableComponentLink` ile ızgaranın o anki hâlini dışa aktarır. Raporların içeriği ve örnek çıktı 3.5’te ayrıntılı olarak anlatılmıştır.


#### 3.3.14 Yapay zekâ — AiForm

![Şekil 19 — AiForm: “Satış Tahmini” sonucu (06.12.2026 → 967,92 TL) ve anahtarsız bilgilendirme](screenshots/ai.png)

*Şekil 19 — AiForm: “Satış Tahmini” sonucu (06.12.2026 → 967,92 TL) ve anahtarsız bilgilendirme*

Yapay zekâ ekranında **Sorunuz** alanı (örnek soru: “Bu ay en çok satan üç ürün hangisi?”), **Yanıt** alanı, durum etiketi ve iki düğme vardır: **Sor** ve **Satış Tahmini**. Durum etiketi anahtarın tanımlı olup olmadığını yazar; anahtar yoksa “API anahtarı tanımlı değil (AI_API_KEY). ML.NET tahmini yine çalışır.” görünür. **Sor** düğmesi `IAiAdvisor.AskAsync` ile bulut LLM’e (yapılandırılmışsa) doğal dil sorusu gönderir; anahtar yoksa kullanıcıya `setx AI_API_KEY "..."` öneren bilgilendirme penceresi gösterir. **Satış Tahmini** ise anahtar gerektirmeyen ML.NET modelini çalıştırır; ekran görüntüsünde 16 günlük örnek veriden 06.12.2026 için **967,92 TL** tahmini ve model açıklaması görülmektedir.

Ürün önerileri bu ekranda değil, Yeni Satış ekranının sol panelinde gösterilir (bkz. 3.3.11). Algoritmaların ayrıntıları 3.6’da verilmiştir.


### 3.4 Veritabanı tasarımı (ER diyagramı)

Veritabanı, EF Core 8 Code First yaklaşımıyla C# sınıflarından üretilir ve SQLite dosyasında saklanır. Sistemde **9 uygulama tablosu** bulunur: `Categories`, `Suppliers`, `Products`, `StockMovements`, `People` (Customer + Employee, TPH), `Sales`, `SaleItems`, `Payments` ve `RecipeItems`.

![Şekil 20 — ER diyagramı: dokuz tablo, TPH ile tek People tablosu ve iki yabancı anahtarlı RecipeItems](diagrams/er.png)

*Şekil 20 — ER diyagramı: dokuz tablo, TPH ile tek People tablosu ve iki yabancı anahtarlı RecipeItems*

| Tablo | Temel alanlar | Görevi |
| --- | --- | --- |
| `Categories` | Id, Name, Description, IsActive | Ürün kategorileri (Baharatlar, Bitki Çayları…). |
| `Suppliers` | Id, Name, Phone, Email, Address, TaxNumber, IsActive | Tedarikçi kayıtları. |
| `Products` | Id, Name, CategoryId, SupplierId, Kind, SaleUnit, UnitPrice, StockQuantity, MinStockLevel, HasExpiry, ExpiryDate, IsActive | Ürün ve karışım kartları; stok ve fiyat burada tutulur. |
| `StockMovements` | Id, ProductId, Quantity (işaretli), Reason, Note, SaleId?, CreatedAt | Manuel stok giriş/çıkışı ve satış kaynaklı hareketler. |
| `People` | Id, PersonType, FullName, Phone, Email, UserName, PasswordHash, Salt, Role, LoyaltyPoints, IsActive | Müşteri ve personel; `PersonType` ayırt edici alan (TPH). |
| `Sales` | Id, EmployeeId, CustomerId?, SoldAt, Status, DiscountAmount, Note | Satış fişi başlığı; `Open / Completed / Cancelled`. |
| `SaleItems` | Id, SaleId, ProductId, Quantity, UnitPrice | Fiş kalemleri; `(SaleId, ProductId)` tekil, `UnitPrice` satış anındaki fiyat. |
| `Payments` | Id, SaleId (tekil), Method, Amount, PaidAt | Fiş başına tek ödeme kaydı (Nakit / Kart). |
| `RecipeItems` | Id, MixtureProductId, IngredientProductId, Quantity | Karışım reçetesi; iki yabancı anahtar `Products` tablosuna bakar. |

**İlişkiler ve kardinalite:**

| İlişki | Tür | İş anlamı |
| --- | --- | --- |
| `Categories` → `Products` | 1-N | Her ürün bir kategoriye bağlıdır; kategori pasifleştirilse de geçmiş ürünler korunur. |
| `Suppliers` → `Products` | 1-N | Ürünün tedarikçisi; pasif tedarikçi yeni ürün kaydında seçilemez. |
| `Products` → `StockMovements` | 1-N | Stok hareketleri; satış kaynaklı hareketler `SaleId` ile fişe bağlanabilir. |
| `Products` → `SaleItems` | 1-N | Satış kalemi ürünü ve o andaki birim fiyatı taşır. |
| `Products` → `RecipeItems` | 1-N (iki kez) | Karışım (`MixtureProductId`) ve malzeme (`IngredientProductId`) ayrı iki FK ile bağlanır. |
| `People` → `Sales` | 1-N (iki kez) | Satıştaki personel (`EmployeeId`) ve isteğe bağlı müşteri (`CustomerId`). |
| `Sales` → `SaleItems` | 1-N | Fiş kalemleri; bir fişte aynı ürün tek satırda birleşir. |
| `Sales` → `Payments` | 1-1 | Fiş başına tek ödeme; yöntem ve tutar saklanır. |

**Tasarım kararları:**

1. **Soft delete:** Ürün, kategori, tedarikçi ve müşteri fiziksel olarak silinmez; `IsActive = false` yapılır. Böylece geçmiş satış fişleri ve stok geçmişi bozulmaz.
2. **Satış anındaki fiyat:** `SaleItem.UnitPrice` ürünün o anki fiyatını saklar; ürün fiyatı sonradan değişse bile eski fişler doğru kalır.
3. **Hesaplanan alanlar:** `Sale.SubTotal`, `Sale.Total` ve `SaleItem.LineTotal` veritabanına yazılmaz; kalemlerden ve indirimden türetilir.
4. **TPH kalıtım:** `Customer` ve `Employee`, `Person` tabanından türer; EF Core ikisini tek `People` tablosunda `PersonType` ayırt edici alanıyla saklar.
5. **Decimal dönüşümü:** SQLite `decimal` alanlarını metin olarak tuttuğu için sorgularda tüm decimal alanlar `double`’a dönüştürülür; toplama ve sıralama böylece doğru çalışır.
6. **Birim tutarlılığı:** Stok miktarı ve birim fiyat aynı `SaleUnit` (Gram, Kilogram, Mililitre, Adet) üzerinden tutulur; para ve miktar yuvarlaması `Numbers` sınıfında merkezîleştirilir.

**Örnek veri:** İlk çalıştırmada `DbSeeder` 5 kategori, 3 tedarikçi, 22 ürün (2’si karışım), 6 müşteri, 2 personel ve son 30 güne yayılmış 100’den fazla tamamlanmış satış üretir; rastgelelik sabit `Random(2026)` tohumuyla tekrarlanabilir tutulur. Bu veri, panel grafiklerinin, raporların ve ML.NET tahmininin anahtarsız çalışabilmesi için gereklidir. `DatabaseInitializer` migration varsa `MigrateAsync`, yoksa `EnsureCreatedAsync` çağırır ve ardından tohumlamayı yapar.


### 3.5 Çıktılar ve raporlar (PDF / Excel)

Raporlar `ReportService` tarafından üretilir, `ReportsForm` içinde `GridControl` ile gösterilir ve DevExpress `PrintingSystem` ile PDF veya Excel dosyasına aktarılır. Föyün istediği **.pdf çıktısı** uygulamanın PDF düğmesiyle üretilmiştir; örnek çıktılar `docs/outputs/` klasöründe saklanır.

![Şekil 21 — Uygulamadan alınan gerçek PDF çıktısı: 20.11–05.12.2026 arası 16 günlük günlük satış özeti](outputs/rapor-page-1.png)

*Şekil 21 — Uygulamadan alınan gerçek PDF çıktısı: 20.11–05.12.2026 arası 16 günlük günlük satış özeti*

- **Günlük Satış:** `GetDailySalesAsync(from, to)` yalnızca `Status == Completed` fişleri alır, bitiş gününü dâhil eder (`endExclusive = to + 1 gün`) ve `SoldAt.Date`’e göre gruplayarak gün başına satış sayısı ile yuvarlanmış ciro toplamını döndürür. Örnek: 05.12.2026 → 4 satış, 1.434,70 TL.
- **En Çok Satanlar:** `GetTopProductsAsync(from, to, take)` fiş kalemlerini ürüne göre gruplar; her ürün için toplam miktar ve ciro hesaplanır, ciroya göre azalan sırada ilk `take` ürün döner (servis varsayılanı 10, Raporlar ekranı 20 ister).
- **Dışa aktarma:** `PDF` ve `Excel` düğmeleri `SaveFileDialog` açar (varsayılan adlar `aktar-rapor.pdf` ve `aktar-rapor.xlsx`), ardından `PrintableComponentLink` + `PrintingSystem.ExportToPdf` / `ExportToXlsx` çağrılır ve kaydedildi bilgisi gösterilir.
- **Kapsam:** Açık fişler (`Status == Open`) ve iptal edilenler ciroya, rapora ve tahmine girmez; panel de aynı süzgeci kullanır.
- **Örnek dosyalar:** `docs/outputs/aktar-rapor.pdf` (PDF çıktısı), `docs/outputs/aktar-rapor.xlsx` (Excel çıktısı) ve `docs/outputs/rapor-page-1.png` (PDF’in ilk sayfası).

> **Filigran hakkında:** Ekran görüntülerinde ve PDF/Excel çıktılarında görülen “For evaluation purposes only” yazısı, DevExpress bileşenlerinin lisanssız (deneme) modda çalışmasından kaynaklanır; uygulamanın bir hatası değildir ve lisanslı bileşenle çıktıdan kalkar.


### 3.6 Yapay zekâ entegrasyonu

Projede yapay zekâ iki katmanlı kullanılmıştır: **her zaman, API anahtarı olmadan ve çevrimdışı çalışan ML.NET modelleri** birincildir; **opsiyonel bulut LLM asistanı** ise anahtar tanımlandığında doğal dil sorularını yanıtlar.


#### 3.6.1 ML.NET — satış tahmini (OnlineGradientDescent)

`SalesForecastService.ForecastNextDayAsync` son 30 günün tamamlanmış fişlerinden günlük ciro serisini çıkarır. En az 7 farklı günde satış yoksa model eğitilmez; `HasEnoughData = false` ve “Tahmin için en az 7 günlük satış gerekir…” mesajı döner, uygulama çökmez. Yeterli veride ilk ve son satış günü arasındaki her gün yoğun (seyrek olmayan) bir seriye dönüştürülür:

- **Girdi (özellik):** `DayIndex = (gün − ilkGün) / günAralığı`, yani [0, 1] aralığına ölçeklenmiş gün indeksi.
- **Etiket:** `Revenue = günlükCiro / revenueScale`; `revenueScale` en yüksek günlük cirodur (en az 1), böylece etiket de [0, 1] aralığındadır.
- **Eğitici:** `MLContext(seed: 42)` üzerinde `Concatenate("Features", DayIndex)` ardından `OnlineGradientDescent(labelColumnName: "Revenue", numberOfIterations: 5000)` ile doğrusal regresyon.
- **Tahmin günü:** son satış gününün **ertesi günü** (`lastDay + 1`); ölçeklenmiş tahmin `revenueScale` ile geri çarpılır, negatif olamaz ve `Numbers.RoundMoney` ile yuvarlanır.
- **Sonuç:** mesaj “{n} günlük satıştan ML.NET regresyonu ile tahmin edildi.” biçimindedir. Örnek veriyle (16 gün) 06.12.2026 tahmini **967,92 TL**’dir.

Ham ciro değerleriyle SDCA eğiticisi ıraksadığı için bu hafta özellik ve etiket ölçeklenmiş, eğitici `OnlineGradientDescent` olarak değiştirilmiştir. Bu davranış `SalesForecast_TrainedOnTrend_ReturnsReasonableNextDay` testiyle korunur: 10 günlük sentetik artan seride (1.000 → 1.900 TL) ertesi gün için 1.850–2.050 TL aralığında tahmin beklenir.


#### 3.6.2 ML.NET — ürün önerisi (market-basket)

`RecommendationService` son 90 günün tamamlanmış fişlerini tarar ve aynı sepette birlikte geçen ürünleri sayar. Yeni Satış ekranında seçilen ürün için `GetForProductAsync(ürünId, 5)` çağrılır: ürünle birlikte en sık satılan ürünler birlikte görülme sayısıyla puanlanır ve ilk 5 öneri “Bununla birlikte satın alınır (AI önerisi)” panelinde listelenir. Yeterli birliktelik verisi yoksa öneri en çok satan ürünlere düşer. Günlük satış verisi servis içinde önbelleğe alınır.


#### 3.6.3 Opsiyonel bulut LLM — AiAdvisor

- OpenAI uyumlu `POST {AI_BASE_URL}/chat/completions` uç noktasına `HttpClient` ile istek atılır; varsayılan adres `https://api.openai.com/v1`, model `gpt-4o-mini`, sıcaklık 0.3, zaman aşımı 40 saniyedir.
- Sistem istemi asistanı yalnızca satış, stok, ürün ve rapor konularıyla sınırlar; uydurma veri üretmemesini, sağlık sorusunda “bu bilgi tıbbi tavsiye değildir, uzmana danışın” demesini ister.
- Her soruda günün özeti bağlama eklenir: bugünkü ciro ve satış sayısı, kritik stok, aktif ürün sayısı, son 30 günün en çok satanları ve son 7 günün günlük cirosu.
- API anahtarı **repoya yazılmaz**; `AI_API_KEY`, yoksa `OPENAI_API_KEY` veya `GEMINI_API_KEY` ortam değişkeninden okunur. `AI_BASE_URL` ve `AI_MODEL` ile farklı sağlayıcı seçilebilir.
- Anahtar tanımlı değilse `AiForm` durumda bunu bildirir, **Sor** düğmesi bilgilendirme gösterir; ML.NET tahmini ve önerisi çalışmaya devam eder. Anahtar olmadan bulut asistanı canlı doğrulanmamıştır; bu dürüst eksik 4.1’de yer alır.


#### 3.6.4 Etik ve akademik dürüstlük

Uygulama tıbbi tavsiye vermez; bitki veya ürün önerileri yalnızca dükkânın geçmiş satış verisine dayanır. Proje geliştirilirken kod ve dokümantasyon desteği için yapay zekâ araçlarından yararlanılmış; mimari, iş kuralları, güvenlik (parola hash’i, sır yönetimi) ve testler gözden geçirilip doğrulanmıştır. Ayrıntı için rapor sonundaki AI kullanım beyanına bakılabilir.


### 3.7 Test ve kalite

Proje, xUnit 2.9 ile yazılmış **19 otomatik test** ile doğrulanır. Testler `TestDatabase` yardımcı sınıfıyla her test için bellekte ayrı bir SQLite veritabanı (`DataSource=:memory:`, `EnsureCreated`) açar; böylece testler birbirinden ve geliştirici makinesindeki `%LOCALAPPDATA%\AktarOtomasyonu\aktar.db` dosyasından bağımsızdır.

| Grup | Adet | Kapsam |
| --- | --- | --- |
| `DomainTests` | 9 | Parola hash + doğrulama; asgari parola; aynı ürünün satırda birleşmesi; iskonto hesabı ve ara toplam sınırı; negatif stok engeli; kritik stok sınırı; 10 TL = 1 puan; boş fişin tamamlanamaması. |
| `IntegrationTests` | 2 | `DatabaseInitializer` şemayı kurar ve örnek veriyi yükler; seed edilen admin hesabıyla giriş yapılabilir. |
| `ServiceTests` | 8 | AuthService doğru/yanlış parola; satış tamamlanınca stok düşer ve ödeme eklenir; yetersiz stokta satış reddedilir; reçete marjı fiyatı günceller; çift malzeme reddi; çift kategori adı reddi; panel bugünkü ciroyu hesaplar; ML.NET tahmini sentetik artan seride ertesi gün için makul aralıkta sonuç verir. |

```text
# Derleme (0 hata; tek uyarı DevExpress deneme lisansı DX1000)
dotnet build YMH219.AktarOtomasyonu.sln -c Release

# Testler (19/19 başarılı)
dotnet test tests/Aktar.Tests/Aktar.Tests.csproj -c Release
```


**Test kapsamı dışında kalanlar:** Otomatik testler iş kurallarını, servisleri ve veritabanını kapsar; WinForms ekranları için otomatik UI testi yoktur. Formlar elle ve ekran görüntüsü düzeneğiyle doğrulanmıştır. Bu sınır bilinçli olarak belirtilmiş ve 4.2’deki test otomasyonu başlığına bırakılmıştır.


## 4. PROJEDE ÖNGÖRÜLEN EKSİKLİKLER

Bu bölüm, projenin bugünkü hâlinde henüz tamamlanmamış veya bilinçli olarak sonraki tura bırakılmış konuları dürüstçe listeler. Her eksiğin yanında nedeni ve planlanan adımı belirtilmiştir.


### 4.1 Eksik kalan modüller

| # | Eksik | Bugünkü durum ve neden | Planlanan adım |
| --- | --- | --- | --- |
| 1 | **Kurulum paketi (.exe)** | Henüz üretilmedi. Uygulama kaynaktan `dotnet build` + `dotnet run` ile çalışıyor; makinede yalnızca Build Tools bulunduğu için görsel paketleme stüdyosu kullanılmadı. | `dotnet publish -c Release -r win-x64 --self-contained` ile yayın klasörü üretip NSIS veya Inno Setup ile sihirbaz hazırlamak (bkz. 5.3). |
| 2 | **Rol bazlı yetkilendirme** | Rol (`UserRole.Admin` / `Cashier`) veritabanında saklanıyor ve girişte doğrulanıyor; ancak Ribbon düğmeleri ve ekranlar rol denetimi yapmıyor, kasiyer de yönetim ekranlarını açabiliyor. | `MainForm` içinde düğmelerin role göre gizlenmesi / devre dışı bırakılması ve servislerde yetki denetimi. |
| 3 | **Bulut LLM’in canlı doğrulanması** | `AiAdvisor` kodu ve istem istemi hazır; ancak ortamda API anahtarı tanımlı olmadığı için gerçek bir yanıt canlı test edilmedi. Anahtarsız durumda kullanıcı bilgilendiriliyor. | `AI_API_KEY` tanımlanıp birkaç örnek soruyla yanıt kalitesi, süre ve hata durumları denenmek. |
| 4 | **Personel yönetimi ekranı** | Kullanıcılar yalnızca örnek veriyle geliyor (`admin`, `kasiyer`); personel ekleme, rol değiştirme veya parola sıfırlama ekranı yazılmadı. | `EmployeeService` ve bir `EmployeesForm`: kullanıcı oluşturma, rol atama, pasifleştirme, parola yenileme. |
| 5 | **Son kullanma uyarısı ve yedekleme** | Ürün kartında `HasExpiry` / `ExpiryDate` alanları var; ancak yaklaşan son kullanma tarihleri için uyarı raporu yok ve SQLite dosyasının otomatik yedeği alınmıyor. | SKT uyarı listesi (30 gün kala) ve uygulama kapanırken tarih damgalı `aktar.db` kopyası. |
| 6 | **Otomatik UI testleri** | 19 test iş kurallarını, servisleri ve veritabanını kapsıyor; WinForms ekranları için otomatik arayüz testi yok. Formlar elle ve ekran görüntüsü düzeneğiyle doğrulandı. | Kritik akış (giriş → satış → rapor) için WINAPPDRIVER veya FlaUI tabanlı duman testi. |


### 4.2 İçeriği zenginleştirecek modüller

| # | Modül | Ne getirir? | İlgili teknik |
| --- | --- | --- | --- |
| 1 | **Barkod okuyucu ve hızlı kasa** | Barkod veya PLU ile ürün seçimi, klavye kısayolları ve tek tuşla ödeme; kuyrukta bekleme süresini kısaltır. | `ProcessCmdKey`, barkod aygıtının klavye emülasyonu, `Product.Barcode` alanı. |
| 2 | **Kullanıcı ve yetki ekranı** | Personel CRUD’u, parola sıfırlama, rol bazlı menü ve ekran yetkisi; 4.1’deki 2 ve 4 numaralı eksikleri kapatır. | `EmployeeService`, yeni `EmployeesForm`, `RibbonPageGroup.Enabled`. |
| 3 | **Tedarikçi siparişi ve mal kabul** | Sipariş fişi, teslim alma, eksik/fazla teslim kaydı; stok girişi siparişe bağlanır ve tedarikçi borcu izlenir. | `PurchaseOrder`, `PurchaseOrderItem`, `StockMovement.Reason = Purchase`. |
| 4 | **Son kullanma takibi ve stok sayımı** | SKT uyarı raporu, parti bazlı tüketim ve sayım farkı için düzeltme hareketi. | `ExpiryDate` üzerinde uyarı sorgusu, `StockMovementReason.Correction`. |
| 5 | **Sadakat kampanyaları** | Puanın satışta harcanması, indirim kuponları ve müşteriye özel fiyat; puan birikimi zaten mevcut. | `Sale.ApplyDiscount` ile entegrasyon, `LoyaltyPoints` düşümü, kampanya tablosu. |
| 6 | **LLM ile doğal dil raporu** | “Bu ayın en çok satanı?” gibi soruları yapılandırılmış rapora çevirme; anahtar sağlandığında asistanı rapor sorgularıyla besleme. | `IAiAdvisor`, `IReportService` çıktılarının istem bağlamına eklenmesi. |

**Ek fikirler:** Müşteri geçmişine göre kişiselleştirilmiş öneri (şu an öneri motoru ürün bazlı market-basket çalışıyor), e-fatura / muhasebe entegrasyonu, çok şubeli senkronizasyon için merkezî sunucu ve bulut yedek.


## 5. PROJE TESLİMİ


### 5.1 Teslim paketi

Proje, public GitHub deposu üzerinden kaynak kod ve belgeleriyle birlikte teslim edilir. Depo adresi: **https://github.com/crowroser/YMH219-AktarOtomasyonu**. Aşağıdaki tablo teslim paketinin içeriğini gösterir.

| Bileşen | Konum | Durum |
| --- | --- | --- |
| Kaynak kod | `src/Aktar.Core`, `src/Aktar.Data`, `src/Aktar.Business`, `src/Aktar.Win` | Hazır |
| Test projesi | `tests/Aktar.Tests` (19 test) | Hazır · 19/19 başarılı |
| Çözüm ve bağımlılık | `YMH219.AktarOtomasyonu.sln`, `NuGet.config`, `.gitignore` | Hazır |
| README | `README.md` (Türkçe kurulum, mimari, AI, ekran görüntüleri) | Hazır |
| Mimari belgesi | `docs/MIMARI.md` | Hazır |
| Dönem raporu | `docs/RAPOR.docx`, `docs/RAPOR.pdf`, `docs/RAPOR.md` | Hazır (bu belge) |
| Sunum | `docs/Aktar-Sunum.pptx`, `docs/Aktar-Sunum.pdf`, `docs/SUNUM.md` | Hazır · 26 slayt |
| Diyagramlar ve görseller | `docs/diagrams/`, `docs/screenshots/` | Hazır |
| Örnek çıktılar | `docs/outputs/aktar-rapor.pdf`, `aktar-rapor.xlsx` | Hazır |
| Kurulum paketi (.exe) | — | **Henüz hazır değil** (bkz. 5.3) |


### 5.2 Kurulum adımları (kaynaktan çalıştırma)

Kurulum paketi üretilene kadar uygulama kaynaktan aşağıdaki adımlarla kurulur. Adımlar komut satırından doğrulanmıştır; Visual Studio 2026’da çözümü açıp **F5** ile çalıştırmak da mümkündür.

1. **Ön koşullar:** Windows 10/11 (x64), .NET 8 SDK ve DevExpress 25.1 WinForms bileşenleri kurulu olmalıdır. `NuGet.config` yerel DevExpress beslemesinin yolunu (`C:\Program Files\DevExpress 25.1\Components\System\Components\packages`) tanımlar; bileşenler farklı bir klasöre kurulduysa bu yol güncellenmelidir.
2. **Depoyu klonlayın** ve proje klasörüne girin:

```text
git clone https://github.com/crowroser/YMH219-AktarOtomasyonu.git
cd YMH219-AktarOtomasyonu
```


1. **Çözümü Release modunda derleyin.** Beklenen sonuç: 0 hata; tek uyarı DevExpress deneme lisansı bildirimi (DX1000) olabilir.

```text
dotnet build YMH219.AktarOtomasyonu.sln -c Release
```


1. **Uygulamayı başlatın.** İlk açılışta veritabanı `%LOCALAPPDATA%\AktarOtomasyonu\aktar.db` yolunda oluşturulur, şema kurulur ve örnek veri yüklenir; ardından giriş ekranı açılır.

```text
dotnet run --project src/Aktar.Win/Aktar.Win.csproj
```


![Şekil 22 — Kurulum sonrası ilk açılış: giriş ekranı ve bileşen altındaki demo hesap ipucu](screenshots/login.png)

*Şekil 22 — Kurulum sonrası ilk açılış: giriş ekranı ve bileşen altındaki demo hesap ipucu*

1. **Giriş yapın:** Yönetici için `admin / 1234`, Kasiyer için `kasiyer / 1234`. Girişten sonra Ribbon’lu ana pencere ve gömülü panel açılır; örnek satışlar son 30 güne yayıldığı için panelde 7 günlük ciro grafiği ve en çok satanlar dolu gelir.
2. **Testleri doğrulayın:** 19 testin tamamı başarılı olmalıdır.

```text
dotnet test tests/Aktar.Tests/Aktar.Tests.csproj -c Release
```


**Sorun giderme:** Veritabanını sıfırlamak için uygulama kapalıyken `%LOCALAPPDATA%\AktarOtomasyonu\aktar.db` dosyasını (varsa `-wal` ve `-shm` dosyalarıyla) silmek yeterlidir; sonraki açılışta örnek veri yeniden yüklenir. Bulut asistanını denemek için `setx AI_API_KEY "..."` komutuyla anahtar tanımlanabilir (repoya yazılmaz). Ayrıntılı sorun giderme README’deki “Kurulum ve Çalıştırma” bölümündedir.


### 5.3 Kurulum paketi (.exe) durumu ve planı

> **Dürüst durum:** Föy, projelerin kaynak kodla birlikte **setup (.exe)** dosyası oluşturularak teslim edilmesini ister. Bu paket bu raporun yazıldığı tarihte (20.12.2026) **henüz üretilmemiştir**; teslim şu an public depo ve yukarıdaki kurulum adımlarıyladır. Paketleme için makinede NSIS (`makensis.exe`) kurulu olup aşağıdaki plan hazırdır.

Planlanan paketleme adımları:

1. Kendi kendine yeten yayın klasörünü üretmek: `dotnet publish src/Aktar.Win/Aktar.Win.csproj -c Release -r win-x64 --self-contained true -o publish`. Bu, .NET çalışma zamanını da klasöre kopyalar; DevExpress DLL’leri çıktı klasörüne derleme sırasında gelir, ayrıca deneme lisansıyla dağıtım yapılmaması için lisans notu eklenmelidir.
2. NSIS betiği (`installer/aktar.nsi`) yazmak: `publish` klasörünü `$PROGRAMFILES64\AktarOtomasyonu` altına kopyalamak, Başlat Menüsü ve masaüstü kısayolu oluşturmak, kaldırma kaydı eklemek.
3. `makensis installer\aktar.nsi` komutuyla `AktarOtomasyonu-Setup.exe` dosyasını derlemek; sihirbazın her adımının ekran görüntüsünü bu bölüme ekleyip README’ye kurulum bölümü yazmak.
4. Temiz bir Windows makinesinde kurulumu deneyip `aktar.db`’nin ilk açılışta `%LOCALAPPDATA%` altında oluştuğunu doğrulamak.

Bu adımlar tamamlandığında 5.1 tablosundaki satır “Hazır” olarak güncellenecek ve bu bölüm resimli kurulum anlatımıyla değiştirilecektir.


## 6. SONUÇ


### 6.1 Projenin genel değerlendirmesi

Proje sonunda katmanlı mimariye sahip, DevExpress arayüzlü, SQLite veritabanlı, ML.NET destekli ve 19 otomatik testle doğrulanmış çalışan bir aktar otomasyonu ortaya çıkmıştır. Uygulama; ders kapsamında istenen CRUD, ilişkili tablolar, girdi doğrulama, anlamlı Türkçe hata mesajları, DevExpress arayüzü, GitHub kullanımı ve yapay zekâ entegrasyonu koşullarını karşılar. Kurulum paketi (.exe) ve rol bazlı yetkilendirme gibi eksikler dürüstçe listelenmiş ve her biri için bir sonraki adım tanımlanmıştır.

| Artılar | Eksiler |
| --- | --- |
| Uçtan uca çalışan uygulama: ürün, stok, satış, reçete, rapor ve yapay zekâ aynı kabukta. | Kurulum paketi (.exe) henüz yok; kurulum şu an kaynaktan yapılıyor. |
| Katmanlı mimari ve DI: `Win → Business → Data → Core`, 13 servis arayüzü. | Rol bazlı yetki denetimi uygulanmadı; rol yalnızca bilgi olarak taşınıyor. |
| İş kuralları domain’de kapsüllenmiş; formda iş kuralı yok, toplam ve stok doğrulanmış. | Bulut LLM anahtar olmadığı için canlı doğrulanamadı; yalnızca anahtarsız ML.NET özellikleri denendi. |
| 19 otomatik test: domain, servisler ve bellekte gerçek SQLite ile entegrasyon. | Otomatik UI testi yok; ekranlar elle doğrulandı. |
| Anahtarsız ML.NET: ölçeklenmiş veriyle `OnlineGradientDescent` tahmini ve market-basket önerisi. | Tek cihaz ve yerel SQLite; eşzamanlı çok kullanıcı, otomatik yedek ve bulut yok. |
| Türkçe README, MİMARİ, RAPOR, 26 slaytlık sunum ve public GitHub deposu; ekran görüntüleri ve PDF çıktısı gerçek uygulamadan. | DevExpress deneme lisansı nedeniyle görüntü ve çıktılarda filigran var. |

**Tercih edilme sebebi:** Aktar Otomasyonu’nu yeniden seçerdim; çünkü bu proje soyut sınıfı, kalıtımı, arayüzü, generic repository’yi, istisna yönetimini ve yapay zekâyı aynı iş akışında bir arada kullanmayı zorunlu kıldı. Gerçek bir dükkânın tezgâh akışını modellemek, ders konularının neden var olduğunu uygulamalı olarak gösterdi.


### 6.2 Projenin geliştirme süresi boyunca katkısı

- **Doğrulamayı önce tasarlamak:** Stok, iskonto ve puan gibi kuralları domain nesnelerine koymanın, hataları arayüze ulaşmadan yakaladığını ve testleri kolaylaştırdığını gördüm.
- **Katmanlı düşünmek:** İş kurallarını formdan ayırmak, aynı servisin farklı ekranlardan ve testlerden güvenle çağrılabilmesini sağladı.
- **EF Core ve SQLite deneyimi:** Code First migration, TPH kalıtım, ilişkiler, soft delete ve SQLite’ın `decimal` davranışını öğrendim.
- **DevExpress ile profesyonel arayüz:** GridControl, ChartControl, RibbonControl, LookUpEdit ve PrintingSystem bileşenlerini gerçek ihtiyaçlar için kullandım.
- **Yapay zekâda veri hazırlığının önemi:** Ham ciro değerleriyle SDCA’nın ıraksadığını görüp veriyi [0, 1] aralığına ölçekleyince ve `OnlineGradientDescent` eğiticisini seçince modelin kararlı çalıştığını; bu düzeltmeyi bir regresyon testiyle kalıcı hâle getirmenin değerini kavradım.
- **Kullanıcıya dönük hata mesajı:** Teknik istisnaları Türkçe, nötr ve anlaşılır mesajlara çevirmenin kullanıcı deneyimi açısından önemini gördüm.
- **Süreç disiplini:** Anlamlı commit’ler, README ve dokümantasyonu kodla birlikte güncellemek teslimi kolaylaştırdı.
- **Sonraki tur için ders:** Kurulum paketini ve yetki matrisini ilk haftalarda planlamak gerekir.


## 7. KAYNAKLAR

1. YMH219 Nesne Tabanlı Programlama Dönem Projesi Föyü, `Donem_Projesi_Foyu.pdf` (ders materyali, 4 sayfa).
2. NTP-Rapor Dosyası şablonu (`NTP-Rapor Dosyası.docx`, E-Sağlık Danışmanı örneği) — bu raporun bölüm sırası.
3. Microsoft Learn — C# ve .NET dokümantasyonu: https://learn.microsoft.com/dotnet/csharp/
4. Microsoft Learn — Entity Framework Core dokümantasyonu: https://learn.microsoft.com/ef/core/
5. Microsoft Learn — ML.NET API ve eğiticiler: https://learn.microsoft.com/dotnet/api/microsoft.ml.trainers
6. DevExpress WinForms Belgeleri: https://docs.devexpress.com/WindowsForms/
7. SQLite Dokümantasyonu: https://www.sqlite.org/docs.html
8. xUnit.net Dokümantasyonu: https://xunit.net/
9. OWASP — Password Storage Cheat Sheet: https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html
10. OpenAI API — Chat Completions: https://platform.openai.com/docs/api-reference/chat
11. Proje deposu (kaynak kod, README, belgeler, commit geçmişi): https://github.com/crowroser/YMH219-AktarOtomasyonu

> **Ek — AI kullanım beyanı.** Kod üretimi, hata ayıklama ve dokümantasyon desteği için yapay zekâ araçlarından yararlanılmıştır. Mimari, iş kuralları, güvenlik (parola hash’i, sır yönetimi) ve testler proje sahibi tarafından doğrulanmıştır; uygulama tıbbi tavsiye üretmez.

# Sunum ve Canlı Demo Planı

**Proje:** Aktar Otomasyonu
**Öğrenci:** Muhammed Fatih Gülcü - 220541125
**Ders:** YMH219 Nesne Tabanlı Programlama — Dönem Projesi
**Sunum tarihi:** 23.12.2026
**Önerilen süre:** 12–15 dakika sunum + 3–5 dakika canlı demo
**Sunum dosyası:** [Aktar-Sunum.pptx](Aktar-Sunum.pptx) · [PDF](Aktar-Sunum.pdf) (26 slayt, 16:9)
**Tablet için konuşmacı notları:** [Aktar-Sunum-Notlar.pdf](Aktar-Sunum-Notlar.pdf) (5 sayfa, tüm slayt notları)

> Slayt sırası öğretmenin `NTP-Rapor Dosyası.docx` şablonundaki bölümleri izler:
> Giriş → Proje Planı → Proje Gerçekleştirilmesi → Projede Öngörülen Eksiklikler → Proje Teslim → Sonuç → Kaynaklar.
> Her slaytın konuşmacı notu vardır; notlarda **“Süre kısıtsa”** diye işaretlenen slaytlar atlanabilir.

---

## 1. Slayt akışı

| # | Slayt | Şablon bölümü | İçerik | Süre kısıtsa |
| --- | --- | --- | --- | --- |
| 1 | Kapak | — | Proje adı, öğrenci, ders, GitHub bağlantısı | — |
| 2 | İçindekiler | — | 5 bölüm ve 26 slaytlık akış | — |
| 3 | Problem ve proje tanıtımı | Giriş | Stok belirsizliği, gramajlı satışta hesap hatası, reçete maliyeti, gün sonu raporu → çözüm kutusu | — |
| 4 | Amaç, kapsam, kullanıcılar | Giriş | Amaç, dahil / kapsam dışı, Yönetici ve Kasiyer; rol yetkisinin henüz zorunlu olmadığı notu | — |
| 5 | Teknolojiler | Giriş | C# 12 / .NET 8, DevExpress 25.1, SQLite + EF Core 8, ML.NET 3.0, opsiyonel bulut LLM, xUnit + DI | — |
| 6 | Gantt şeması | Proje Planı | Planlanan (soluk) ve gerçekleşen (kırmızı) çubuklar; 23.12 sunum, 04.01.2027 teslim hedefi | — |
| 7 | İşlevsel ihtiyaçlar | Proje Planı | Olmazsa olmaz 10 madde + kuralların serviste doğrulanması | — |
| 8 | İşlevsel olmayan ihtiyaçlar | Proje Planı | Katmanlı yapı, güvenlik, tutarlılık, test, Türkçe hata, zarif düşüş, çıktı | — |
| 9 | Use-Case diyagramı | Proje Planı (UML) | İki aktör, sistem sınırı, `«include»` stok düş & fiş oluştur, `«extend»` ürün önerisi | — |
| 10 | Class diyagramı | Proje Planı (UML) | 12 sınıf (2 soyut), 8 kalıtım bağı, `Product → RecipeItem` iki FK | — |
| 11 | Sequence (Interaction) | Proje Planı (UML) | `CreateSaleAsync` → 1. `SaveChangesAsync`; `CompleteSaleAsync` → 2. `SaveChangesAsync` | — |
| 12 | Activity diyagramı | Proje Planı (UML) | Üç kulvar; stok yetmezse `InsufficientStockException`, hiçbir şey yazılmaz | — |
| 13 | Mimari | Proje Gerçekleştirilmesi | `Win → Business → Data → Core`, 4 proje, 13 servis, 14 form, 9 tablo | — |
| 14 | OOP ilkeleri | Proje Gerçekleştirilmesi | Kapsülleme, kalıtım, soyutlama & çok biçimlilik, generic repository, koleksiyonlar, istisna | **hızlı geç** |
| 15 | ER diyagramı | Proje Gerçekleştirilmesi | 9 tablo; `People (TPH)`; açık fiş ciroya girmez | — |
| 16 | Formlar I | Proje Gerçekleştirilmesi | Giriş, AnaForm (Ribbon kabuk), Panel, Ürünler | — |
| 17 | Formlar II | Proje Gerçekleştirilmesi | Ürün Düzenle (modal), Kategoriler, Tedarikçiler, Müşteriler, Stok Hareketleri | **hızlı geç** |
| 18 | Formlar III | Proje Gerçekleştirilmesi | Karışımlar, Yeni Satış, Satış Geçmişi, Raporlar | — |
| 19 | Satış akışı | Proje Gerçekleştirilmesi | İki aşamalı kayıt, stok yetersizse davranış, karışım ölçekleme, rapor süzgeci | — |
| 20 | Raporlar ve çıktılar | Proje Gerçekleştirilmesi | Günlük satış, en çok satanlar, PDF / Excel dışa aktarma; gerçek PDF önizlemesi | — |
| 21 | Yapay zekâ | Proje Gerçekleştirilmesi | `OnlineGradientDescent` tahmini, market-basket önerisi, opsiyonel LLM; AiForm ekran görüntüsü | — |
| 22 | Test ve kalite | Proje Gerçekleştirilmesi | 19/19 test (9 domain + 2 entegrasyon + 8 servis), bu hafta düzeltilenler | **hızlı geç** |
| 23 | Eksikler ve modüller | Öngörülen Eksiklikler | 5 açık (paket yok, yetki yok, LLM doğrulanmadı, personel ekranı yok, uyarı/yedek yok) + 6 yeni modül | — |
| 24 | Teslim ve kurulum | Proje Teslimi | Depo ve belgeler; kurulum adımları; `.exe` paketinin henüz hazır olmadığı dürüst notu | — |
| 25 | Sonuç | Sonuç | Artılar, eksiler, tercih ve süreç katkısı | — |
| 26 | Kaynaklar | Kaynaklar | Ders föyü, şablon, GitHub deposu ve resmi dokümantasyon bağlantıları | — |

**Toplam:** 26 slayt. Üç slayt (14, 17, 22) süre kısıtsa hızlı geçilebilir; çekirdek anlatı 23 slayttır.

---

## 2. Canlı demo adımları (3–5 dakika)

0. **Ön hazırlık:** `dotnet test tests/Aktar.Tests/Aktar.Tests.csproj` → 19/19; uygulamayı `dotnet run --project src/Aktar.Win/Aktar.Win.csproj` ile aç. İnternet gerekmez.
1. **Giriş:** önce yanlış parolayla dene, Türkçe nötr mesajı göster; sonra `admin / 1234` ile giriş yap.
2. **AnaForm + Panel:** Ribbon “Ana Menü”yü ve gömülü paneli göster; **Yeni Satış**, son 7 gün ciro grafiği ve en çok satanlar özetini işaret et.
3. **Ürünler:** arama kutusuna `kar` yazıp listenin süzüldüğünü göster; bir ürünü **Düzenle** ile açıp modal `ProductEditForm`'u ve alanları göster.
4. **Stok Hareketleri:** bir ürüne stok girişi yap; hareketin listeye düştüğünü göster.
5. **Yeni Satış:** Karabiber 100 gr + Tarçın 50 gr ekle; satır ve ara toplamın anında hesaplandığını göster. Soldaki **“Bununla birlikte satın alınır”** önerisinden bir ürün ekle.
6. Müşteri seç (veya Misafir bırak), küçük bir indirim gir; **Ödeme: Nakit** seçip **Satışı Tamamla**'ya bas. Stok düştükten sonra **Satış Geçmişi**'nde fişi ve kalemlerini göster.
7. **Karışımlar:** Enerji Karışımı'nın reçetesini ve yeşil “Karışım fiyatı: 0,92 TL / birim” yazısını göster; fiyatın malzeme maliyeti × 1,25 olduğunu söyle.
8. **Raporlar:** Günlük Satış raporunu göster; **PDF** ve **Excel** düğmelerinden birini çalıştırıp dışa aktarmayı göster (deneme sürümü filigranı görülebilir).
9. **Yapay Zekâ:** **Satış Tahmini**'ne bas; ertesi gün için ML.NET tahminini göster. **Sor** düğmesine basınca anahtar yoksa çıkan bilgilendirme mesajını dürüstçe göster.
10. **Kapanış:** GitHub deposunda commit geçmişini ve README'yi göster; eksikler için 23. ve 24. slaytlara atıf yap.

> İpucu: Demo sırasında bir şey ters giderse `%LOCALAPPDATA%\AktarOtomasyonu\aktar.db` dosyasını (varsa `-wal` / `-shm` ile) silmek uygulamayı örnek veriyle sıfırdan başlatır.

---

## 3. Olası sorulara hazır cevaplar

- **Neden SQLite?** Kurulum gerektirmez, dosya tabanlıdır ve demo taşınabilir; Access kullanılmadı. EF Core 8 Code First migration + seed ilk açılışta otomatik uygulanır.
- **Neden ML.NET + LLM birlikte?** ML.NET anahtarsız ve çevrimdışı çalışır: ciro tahmini ve market-basket önerisi. Bulut LLM opsiyoneldir; anahtar yoksa uygulama çalışmaya devam eder, sadece “Sor” özelliği pasif kalır.
- **Satış neden iki aşamada yazılıyor?** `CreateSaleAsync` ön kontrolleri yapar, sepeti kurar ve açık fişi (`Status = Open`) ilk `SaveChangesAsync` ile kaydeder. `CompleteSaleAsync` fişi yükler, stokları düşer (karışımda reçeteyi oranlar), `StockMovement` ve `Payment` ekler, `sale.Complete()` ve `Customer.AddPoints()` çağırır; hepsini ikinci `SaveChangesAsync` tek işlemde yazar. Açık fişler ciroya, panele, rapora ve tahmine girmez.
- **Stok negatife düşer mi?** Hayır. `EnsureStockAsync` satış açılırken ön kontrol yapar, `Product.AdjustStock` ise negatif sonucu `InsufficientStockException` ile engeller. Stok yetmezse satış ve ödeme yazılmaz, kullanıcı Türkçe mesaj görür.
- **Karışım satışında stok nasıl düşer?** Reçetedeki her malzeme için `reçete miktarı ÷ reçete toplamı × satış miktarı` hesaplanır; her malzeme için ayrı `StockMovement` yazılır. Satış satırı, açıldığı andaki birim fiyatı taşır.
- **Güvenlik nasıl?** Parolalar PBKDF2 + salt ile hash'lenir, düz metin saklanmaz. API anahtarı repoda yoktur; `AI_API_KEY` / `OPENAI_API_KEY` / `GEMINI_API_KEY` ortam değişkeninden okunur. `.gitignore` hassas dosyaları dışarıda tutar.
- **Rol bazlı yetki var mı?** Rol veritabanında saklanıyor (Yönetici / Kasiyer) ancak menü ve ekran bazlı yetki denetimi henüz uygulanmadı; 23. slaytta açık eksik olarak listelendi.
- **Testler neyi kapsıyor?** 19 xUnit testi: 9 domain (parola, sepet birleştirme, iskonto, stok, puan…), 2 entegrasyon (migration + seed, seed admin girişi), 8 servis (auth, satış tamamlama/red, reçete, kategori, panel, ML tahmin aralığı). Testler bellekte izole SQLite (`DataSource=:memory:`) kullanır.
- **Tahminde neden `OnlineGradientDescent`?** Gün indeksi ve ciro [0, 1] aralığına ölçeklendi; 5.000 iterasyonlu bu eğitici SDCA'da görülen diverjansı giderdi. Sentetik artan seride ertesi gün tahminini 1.850–2.050 TL aralığında doğrulayan 19. test eklendi; örnek veriyle 06.12.2026 tahmini 967,92 TL.
- **Kurulum paketi (.exe) nerede?** Henüz hazır değil; uygulama kaynaktan `dotnet build` + `dotnet run` ile çalışıyor. Plan: self-contained publish + NSIS veya Inno Setup sihirbazı (24. slaytta açıkça belirtildi).
- **DevExpress lisansı?** Bileşenler kurulu 25.1 ile çalışıyor; lisans yoksa deneme modu kullanılır ve rapor çıktılarında “For evaluation purposes only” filigranı görünür.

---

## 4. Sunum öncesi son kontrol listesi

- [ ] `dotnet build YMH219.AktarOtomasyonu.sln -c Release` → 0 hata (yalnızca DX1000 deneme lisansı uyarısı).
- [ ] `dotnet test tests/Aktar.Tests/Aktar.Tests.csproj` → 19/19 başarılı.
- [ ] `docs/Aktar-Sunum.pptx` ve `docs/Aktar-Sunum.pdf` güncel (26 slayt).
- [ ] Demo makinesinde DevExpress 25.1 bileşenleri ve .NET 8 SDK kurulu; `NuGet.config` yerel besleme yolu doğru.
- [ ] PowerPoint'te slayt gösterisi denendi; 16:9, fontlar Cambria / Calibri / Consolas.
- [ ] İsteğe bağlı: `AI_API_KEY` tanımlanırsa bulut asistanı da canlı gösterilebilir (tanımlı değilse pasif mesaj gösterilir).

# Sunum ve Canlı Demo Planı

**Proje:** Aktar Otomasyonu
**Öğrenci:** Muhammed Fatih Gülcü — 220541125
**Süre önerisi:** 8–10 dakika sunum + 5 dakika demo
**Sunum dosyası:** [Aktar-Sunum.pptx](Aktar-Sunum.pptx) · [PDF](Aktar-Sunum.pdf) (12 slayt)

---

## Slayt akışı

| # | Slayt | İçerik |
| --- | --- | --- |
| 1 | Kapak | Proje adı, ad-soyad, numara, ders |
| 2 | Problem ve amaç | Aktar dükkânında stok, gramajlı satış ve karışım yönetimi zorluğu |
| 3 | Teknolojiler | C# / .NET 8, DevExpress WinForms, EF Core + SQLite, ML.NET, opsiyonel LLM |
| 4 | Mimari | `Core → Data → Business → Win` katmanları ve bağımlılık yönü |
| 5 | Veritabanı | ER diyagramı: ürün–kategori–tedarikçi–satış–ödeme–reçete |
| 6 | OOP | Kapsülleme (`Sale`, `Product`), kalıtım (`Person`), arayüzler, generic repository |
| 7 | Öne çıkan özellikler | Gramajlı satış, karışım reçetesi ve otomatik fiyat, sadakat puanı |
| 8 | Yapay zekâ | ML.NET ciro tahmini + market-basket önerisi; LLM'in opsiyonel rolü |
| 9 | Test ve kalite | 18 xUnit testi, migration + seed, Türkçe hata yönetimi |
| 10 | Sonuç | Kazanımlar, sınırlamalar, GitHub bağlantısı |

---

## Canlı demo adımları

1. `dotnet run --project src/Aktar.Win/Aktar.Win.csproj` ile uygulamayı aç.
2. `admin / 1234` ile giriş yap; yanlış parolada çıkan Türkçe hatayı göster.
3. **Panel** ekranında günlük ciro, kritik stok ve 7 günlük grafiği göster.
4. **Ürünler → Yeni**: boş ad veya seçilmemiş kategoriyle kaydetmeyi dene; doğrulama mesajını göster. Sonra geçerli bir ürün ekle.
5. **Stok Hareketleri**: ürüne stok girişi yap; hareket listesinde göründüğünü göster.
6. **Yeni Satış**: 100 gr karabiber + 50 gr kimyon ekle; satır ve genel toplamı göster.
7. Ürün seçildiğinde **“Bununla birlikte satın alınır”** önerisini göster ve öneriyi sepete ekle.
8. Müşteri seç, indirim uygula, **Satışı Tamamla**; ardından **Satış Geçmişi**'nde fişi ve kalemlerini göster.
9. **Karışımlar**: bir karışımın reçetesini aç; fiyatın malzemelerden hesaplandığını, kaydedince güncellendiğini göster.
10. **Raporlar**: günlük satış raporunu aç, PDF veya Excel olarak dışa aktar.
11. **Yapay Zekâ**: “Satış Tahmini” ile ML.NET tahminini göster. Anahtar yoksa LLM'in pasif uyarısını dürüstçe göster.
12. Kapanışta GitHub commit geçmişini ve README'yi göster.

---

## Olası sorulara hazır cevaplar

- **Neden SQLite?** Kurulum gerektirmez, dosya tabanlıdır ve demo taşınabilir; Access kullanılmadı.
- **Neden ML.NET + LLM birlikte?** ML.NET anahtarsız ve çevrimdışı çalışır; LLM doğal dil esnekliği ekler ama zorunlu değildir.
- **Stok tutarlılığı nasıl sağlanıyor?** Satış, stok hareketi ve ödeme tek `UnitOfWork.SaveChangesAsync` çağrısında yazılır; stok negatife düşemez.
- **Karışım satışında stok nasıl düşüyor?** Reçetedeki malzeme oranları satılan miktara göre ölçeklenir ve her malzemeden düşülür.
- **Güvenlik?** Parolalar PBKDF2 ile tuzlanıp hash'lenir; API anahtarı repoya yazılmaz, ortam değişkeninden okunur.
- **Testler?** 18 xUnit testi: domain kuralları, servisler ve migration + seed entegrasyonu.

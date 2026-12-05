# Mimari ve Tasarım Dokümanı

**Proje:** Aktar Otomasyonu
**Öğrenci:** Muhammed Fatih Gülcü — 220541125

---

## 1. Katmanlı mimari

```text
┌──────────────────────────────────────────────┐
│  Aktar.Win (DevExpress WinForms)             │
│  Formlar, DI kaydı, kullanıcı etkileşimi     │
└──────────────────────┬───────────────────────┘
                       │ servis arayüzleri
┌──────────────────────▼───────────────────────┐
│  Aktar.Business (iş mantığı)                 │
│  Auth, Category, Product, Stock, Sale,       │
│  Mixture, Dashboard, Report, Recommendation, │
│  SalesForecast, AiAdvisor                    │
└──────────────────────┬───────────────────────┘
                       │ IRepository<T> / IUnitOfWork
┌──────────────────────▼───────────────────────┐
│  Aktar.Data (veri erişimi)                   │
│  AktarDbContext, Repository<T>, UnitOfWork,  │
│  DbSeeder, Migration                         │
└──────────────────────┬───────────────────────┘
                       │ entity / enum / DTO
┌──────────────────────▼───────────────────────┐
│  Aktar.Core (domain)                         │
│  Entity'ler, enum'lar, arayüzler, DTO'lar,   │
│  özel istisnalar, PasswordHasher, Numbers    │
└──────────────────────────────────────────────┘
```

Kurallar:

- `Win` katmanı doğrudan `DbContext` kullanmaz; yalnızca `Business` servislerini çağırır.
- İş kuralları entity'lerde ve servislerde; formlarda yalnızca giriş doğrulama ve gösterim vardır.
- `Core` hiçbir katmana bağımlı değildir.

---

## 2. Sınıf yapısı

### 2.1 Domain entity'leri

```text
BaseEntity (abstract)
├── Id, CreatedAt, UpdatedAt, Touch()
├── Category
├── Supplier
├── Product
├── StockMovement
├── Sale
├── SaleItem
├── Payment
├── RecipeItem
└── Person (abstract)
    ├── Customer
    └── Employee
```

| Sınıf | Sorumluluk | Önemli davranışlar |
| --- | --- | --- |
| `BaseEntity` | Ortak kimlik ve zaman damgası | `Touch()` |
| `Category` | Ürün kategorisi | `Update`, `SetActive` |
| `Supplier` | Tedarikçi | `Update`, `SetActive` |
| `Product` | Satılabilir ürün | `AdjustStock`, `ChangePrice`, `SetMinStock`, `UnitLabel` |
| `StockMovement` | Stok giriş/çıkış kaydı | `Delta`, `Reason` |
| `Sale` | Satış fişi | `AddItem`, `RemoveItem`, `ApplyDiscount`, `Complete`, `Cancel` |
| `SaleItem` | Fiş kalemi | `LineTotal`, satış anındaki fiyatı saklar |
| `Payment` | Ödeme | Yöntem ve tutar |
| `RecipeItem` | Karışım malzemesi | `ChangeQuantity` |
| `Person` | Ortak kişi alanları | `FullName`, `Phone`, `Email` |
| `Customer` | Müşteri | `AddPoints`, `RedeemPoints` |
| `Employee` | Personel | `SetPassword`, `VerifyPassword` |

### 2.2 Servisler

| Servis | Arayüz | Görev |
| --- | --- | --- |
| `AuthService` | `IAuthService` | Kullanıcı adı/parola doğrulama |
| `CategoryService` | `ICategoryService` | Kategori CRUD, tekil ad kontrolü |
| `SupplierService` | `ISupplierService` | Tedarikçi CRUD |
| `CustomerService` | `ICustomerService` | Müşteri CRUD |
| `ProductService` | `IProductService` | Ürün CRUD, kategori/tedarikçi doğrulama, açılış stoğu |
| `StockService` | `IStockService` | Manuel stok giriş/çıkış, hareket geçmişi |
| `SaleService` | `ISaleService` | Satış oluşturma, stok düşümü, ödeme, puan |
| `MixtureService` | `IMixtureService` | Reçete kaydetme, maliyetten fiyat hesaplama |
| `DashboardService` | `IDashboardService` | Günlük ciro, top ürünler, 7 günlük seri |
| `ReportService` | `IReportService` | Günlük satış ve en çok satan raporları |
| `RecommendationService` | `IRecommendationService` | Market-basket ürün önerisi |
| `SalesForecastService` | `ISalesForecastService` | ML.NET ile ciro tahmini |
| `AiAdvisor` | `IAiAdvisor` | Opsiyonel LLM sohbeti |

### 2.3 Repository ve Unit of Work

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<T>> ListAsync(CancellationToken cancellationToken = default);
    Task<List<T>> ListAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
    IQueryable<T> Query();
}
```

`Repository<T>` generic yapısı tüm entity'ler için tekrar eden CRUD kodunu ortadan kaldırır. `UnitOfWork`, tek bir `DbContext` üzerinden `SaveChangesAsync` çağrısını yönetir; böylece satış + stok hareketi + ödeme tek işlemde kaydedilir.

---

## 3. Veritabanı şeması

### 3.1 Tablolar

| Tablo | Alanlar | Kısıt / Not |
| --- | --- | --- |
| `Categories` | `Id`, `Name`, `Description`, `IsActive`, `CreatedAt`, `UpdatedAt` | `Name` tekil |
| `Suppliers` | `Id`, `Name`, `Phone`, `Email`, `Address`, `TaxNumber`, `IsActive` | `Name` tekil |
| `Products` | `Id`, `CategoryId`, `SupplierId`, `Name`, `Kind`, `SaleUnit`, `UnitPrice`, `StockQuantity`, `MinStockLevel`, `ExpiryDate`, `IsActive`, `Description` | FK → Categories, Suppliers |
| `StockMovements` | `Id`, `ProductId`, `Delta`, `Reason`, `Note`, `MovedAt` | FK → Products (Cascade) |
| `People` | `Id`, `FullName`, `Phone`, `Email`, `PersonType`, `LoyaltyPoints`, `UserName`, `PasswordHash`, `Salt`, `Role`, `IsActive` | TPH: Customer / Employee |
| `Sales` | `Id`, `CustomerId`, `EmployeeId`, `SoldAt`, `Status`, `DiscountAmount`, `Note` | FK → People |
| `SaleItems` | `Id`, `SaleId`, `ProductId`, `Quantity`, `UnitPrice` | `(SaleId, ProductId)` tekil |
| `Payments` | `Id`, `SaleId`, `Method`, `Amount`, `PaidAt` | 1:1 Sales |
| `RecipeItems` | `Id`, `MixtureProductId`, `IngredientProductId`, `Quantity` | `(Mixture, Ingredient)` tekil |

### 3.2 ER diyagramı

```mermaid
erDiagram
    Categories ||--o{ Products : "1-N"
    Suppliers  ||--o{ Products : "1-N"
    Products   ||--o{ StockMovements : "1-N"
    Products   ||--o{ SaleItems : "1-N"
    Products   ||--o{ RecipeItems : "mixture"
    Products   ||--o{ RecipeItems : "ingredient"
    People     ||--o{ Sales : "customer/employee"
    Sales      ||--o{ SaleItems : "1-N"
    Sales      ||--o| Payments : "1-1"

    Categories {
        int Id PK
        string Name UK
        bool IsActive
    }
    Products {
        int Id PK
        int CategoryId FK
        int SupplierId FK
        string Name
        string Kind
        string SaleUnit
        decimal UnitPrice
        decimal StockQuantity
        decimal MinStockLevel
    }
    Sales {
        int Id PK
        int CustomerId FK
        int EmployeeId FK
        datetime SoldAt
        string Status
        decimal DiscountAmount
    }
    SaleItems {
        int Id PK
        int SaleId FK
        int ProductId FK
        decimal Quantity
        decimal UnitPrice
    }
    Payments {
        int Id PK
        int SaleId FK
        string Method
        decimal Amount
    }
    RecipeItems {
        int Id PK
        int MixtureProductId FK
        int IngredientProductId FK
        decimal Quantity
    }
```

### 3.3 SQLite kararı

EF Core, SQLite'ta `decimal` alanlarını varsayılan olarak metin olarak saklar ve üzerinde toplama/sıralama yapılamaz. `AktarDbContext.ConfigureConventions` içinde tüm `decimal` alanlar `double`'a dönüştürülür; böylece LINQ to Entities toplama ve sıralamaları sorunsuz çalışır. Para ve miktar yuvarlamaları `Numbers` sınıfında tek merkezde tutulur.

---

## 4. Önemli iş akışları

### 4.1 Satış ve stok

```text
SaleForm
  → SaleService.CreateSaleAsync(employeeId, customerId, lines, discount)
      → personel/müşteri aktiflik kontrolü
      → her satır için ürün ve stok kontrolü
      → Sale.AddItem + Sale.ApplyDiscount
  → SaleService.CompleteSaleAsync(saleId, method)
      → normal ürünlerde Product.AdjustStock(-miktar)
      → karışımlarda RecipeItem oranına göre malzeme stoklarını düş
      → Payment oluştur
      → Sale.Complete + Customer.AddPoints
      → tek UnitOfWork.SaveChangesAsync
```

### 4.2 Karışım fiyatı

```text
toplamMaliyet = Σ (malzeme birim fiyatı × miktar)
birimFiyat    = toplamMaliyet / toplamMiktar × 1.25
```

`%25` kâr marjı `MixtureService.Markup` sabitindedir. Reçete kaydedildiğinde karışım ürününün `UnitPrice` alanı otomatik güncellenir.

### 4.3 ML.NET tahmini

Günlük ciro serisi `(gün indeksi, ciro)` çiftlerine dönüştürülür. `Concatenate → Sdca` regresyon hattı eğitilir ve ertesi günün indeksi için tahmin üretilir. 7 günden az veri varsa model çalıştırılmaz; kullanıcıya dürüst bir “yetersiz veri” mesajı döner.

---

## 5. Test stratejisi

| Test sınıfı | Kapsam |
| --- | --- |
| `DomainTests` | Parola hash, satış toplamı/indirim, stok alt sınırı, sadakat puanı |
| `ServiceTests` | Giriş, satış tamamlama ve stok düşümü, yetersiz stok, reçete fiyatı, tekil kategori |
| `IntegrationTests` | Migration + seed, tekrar seed idempotency, seed admin girişi |

Testler her seferinde `DataSource=:memory:` SQLite bağlantısı açar; gerçek `aktar.db` dosyasına dokunmaz.

---

## 6. Ekran–servis eşleşmesi

| Form | Kullandığı servisler |
| --- | --- |
| `LoginForm` | `IAuthService` |
| `MainForm` | DI ile form çözümleme |
| `DashboardForm` | `IDashboardService` |
| `ProductsForm` / `ProductEditForm` | `IProductService`, `ICategoryService`, `ISupplierService` |
| `CategoriesForm` | `ICategoryService` |
| `SuppliersForm` | `ISupplierService` |
| `CustomersForm` | `ICustomerService` |
| `StockForm` | `IStockService`, `IProductService` |
| `MixtureForm` | `IMixtureService`, `IProductService` |
| `SaleForm` | `ISaleService`, `IProductService`, `ICustomerService`, `IRecommendationService` |
| `SalesForm` | `ISaleService` |
| `ReportsForm` | `IReportService` |
| `AiForm` | `IAiAdvisor`, `ISalesForecastService` |

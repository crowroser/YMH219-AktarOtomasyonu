using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Data;

/// <summary>İlk çalıştırmada örnek dükkân verisini üretir.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(AktarDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Categories.AnyAsync(cancellationToken))
            return;

        // --- Kategoriler ---
        var baharat = new Category("Baharatlar", "Karabiber, pul biber, kimyon ve diğer baharatlar");
        var bitkiCayi = new Category("Bitki Çayları", "Ihlamur, papatya, nane ve yeşil çay");
        var yaglar = new Category("Doğal Yağlar", "Zeytinyağı, hindistan cevizi yağı, uçucu yağlar");
        var kuruyemis = new Category("Kuruyemişler", "Ceviz, badem, fındık, kuru üzüm");
        var diger = new Category("Diğer", "Bal, polen ve özel karışımlar");
        db.Categories.AddRange(baharat, bitkiCayi, yaglar, kuruyemis, diger);

        // --- Tedarikçiler ---
        var anadolu = new Supplier("Anadolu Baharat", "0212 555 10 10", "satis@anadolubaharat.com", "İstanbul", "1234567890");
        var ege = new Supplier("Ege Bitki", "0232 555 20 20", "info@egebitki.com", "İzmir", "9876543210");
        var doga = new Supplier("Doğa Yağ", "0312 555 30 30", "siparis@dogayag.com", "Ankara", "4567891230");
        db.Suppliers.AddRange(anadolu, ege, doga);

        await db.SaveChangesAsync(cancellationToken);

        // --- Ürünler ---
        var products = new List<Product>
        {
            new("Karabiber", baharat.Id, SaleUnit.Gram, 0.85m, 5000, 500, ProductKind.Spice, anadolu.Id, null, "Taze çekilmiş karabiber"),
            new("Pul Biber", baharat.Id, SaleUnit.Gram, 0.60m, 4000, 500, ProductKind.Spice, anadolu.Id, null, "Acı pul biber"),
            new("Kimyon", baharat.Id, SaleUnit.Gram, 0.75m, 3000, 400, ProductKind.Spice, anadolu.Id),
            new("Tarçın", baharat.Id, SaleUnit.Gram, 0.90m, 2500, 300, ProductKind.Spice, anadolu.Id),
            new("Zerdeçal", baharat.Id, SaleUnit.Gram, 0.70m, 2000, 300, ProductKind.Spice, anadolu.Id),
            new("Sumak", baharat.Id, SaleUnit.Gram, 0.55m, 3500, 400, ProductKind.Spice, anadolu.Id),

            new("Ihlamur", bitkiCayi.Id, SaleUnit.Gram, 1.20m, 1500, 200, ProductKind.HerbalTea, ege.Id),
            new("Nane", bitkiCayi.Id, SaleUnit.Gram, 0.80m, 1800, 200, ProductKind.HerbalTea, ege.Id),
            new("Papatya", bitkiCayi.Id, SaleUnit.Gram, 1.00m, 1600, 200, ProductKind.HerbalTea, ege.Id),
            new("Yeşil Çay", bitkiCayi.Id, SaleUnit.Gram, 1.10m, 2000, 250, ProductKind.HerbalTea, ege.Id),
            new("Adaçayı", bitkiCayi.Id, SaleUnit.Gram, 0.95m, 1400, 200, ProductKind.HerbalTea, ege.Id),

            new("Zeytinyağı", yaglar.Id, SaleUnit.Milliliter, 0.35m, 10000, 1000, ProductKind.NaturalOil, doga.Id),
            new("Hindistan Cevizi Yağı", yaglar.Id, SaleUnit.Milliliter, 0.50m, 3000, 500, ProductKind.NaturalOil, doga.Id),
            new("Lavanta Yağı", yaglar.Id, SaleUnit.Milliliter, 2.50m, 500, 100, ProductKind.NaturalOil, doga.Id),

            new("Ceviz İçi", kuruyemis.Id, SaleUnit.Gram, 0.90m, 4000, 500, ProductKind.DriedFruit, anadolu.Id),
            new("Badem", kuruyemis.Id, SaleUnit.Gram, 0.80m, 3500, 500, ProductKind.DriedFruit, anadolu.Id),
            new("Fındık", kuruyemis.Id, SaleUnit.Gram, 0.75m, 3000, 500, ProductKind.DriedFruit, anadolu.Id),
            new("Kuru Üzüm", kuruyemis.Id, SaleUnit.Gram, 0.45m, 2500, 400, ProductKind.DriedFruit, anadolu.Id),

            new("Bal", diger.Id, SaleUnit.Gram, 1.50m, 2000, 300, ProductKind.Other, anadolu.Id),
            new("Polen", diger.Id, SaleUnit.Gram, 1.80m, 800, 150, ProductKind.Other, anadolu.Id)
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync(cancellationToken);

        // --- Karışımlar ---
        var enerji = new Product("Enerji Karışımı", diger.Id, SaleUnit.Gram, 1.00m, 1000, 100, ProductKind.Mixture, null, null, "Ceviz, badem ve kuru üzüm karışımı");
        var sakinlestirici = new Product("Sakinleştirici Çay Karışımı", diger.Id, SaleUnit.Gram, 1.00m, 800, 100, ProductKind.Mixture, null, null, "Ihlamur, papatya ve nane karışımı");
        db.Products.AddRange(enerji, sakinlestirici);
        await db.SaveChangesAsync(cancellationToken);

        var ceviz = products.Single(p => p.Name == "Ceviz İçi");
        var badem = products.Single(p => p.Name == "Badem");
        var uzum = products.Single(p => p.Name == "Kuru Üzüm");
        var ihlamur = products.Single(p => p.Name == "Ihlamur");
        var papatya = products.Single(p => p.Name == "Papatya");
        var nane = products.Single(p => p.Name == "Nane");

        db.RecipeItems.AddRange(
            new RecipeItem(enerji, ceviz, 400),
            new RecipeItem(enerji, badem, 300),
            new RecipeItem(enerji, uzum, 300),
            new RecipeItem(sakinlestirici, ihlamur, 400),
            new RecipeItem(sakinlestirici, papatya, 300),
            new RecipeItem(sakinlestirici, nane, 300));

        var enerjiCost = 400 * ceviz.UnitPrice + 300 * badem.UnitPrice + 300 * uzum.UnitPrice;
        var cayCost = 400 * ihlamur.UnitPrice + 300 * papatya.UnitPrice + 300 * nane.UnitPrice;
        enerji.ChangePrice(enerjiCost / 1000m * 1.25m);
        sakinlestirici.ChangePrice(cayCost / 1000m * 1.25m);

        // --- Müşteriler ---
        var customers = new List<Customer>
        {
            new("Ayşe Yılmaz", "0532 111 22 33", "ayse@example.com"),
            new("Mehmet Demir", "0533 222 33 44", "mehmet@example.com"),
            new("Fatma Kaya", "0534 333 44 55", "fatma@example.com"),
            new("Ali Çelik", "0535 444 55 66", "ali@example.com"),
            new("Zeynep Şahin", "0536 555 66 77", "zeynep@example.com"),
            new("Hasan Koç", "0537 666 77 88", "hasan@example.com")
        };
        db.Customers.AddRange(customers);

        // --- Personel ---
        var admin = new Employee("Muhammed Fatih Gülcü", "admin", "1234", UserRole.Admin);
        var cashier = new Employee("Dükkân Kasiyeri", "kasiyer", "1234", UserRole.Cashier);
        db.Employees.AddRange(admin, cashier);

        await db.SaveChangesAsync(cancellationToken);

        // --- Geçmiş satışlar (son 30 gün) ---
        var random = new Random(2026);
        var sellable = products.Where(p => p.Kind != ProductKind.Mixture).ToList();
        var employees = new[] { admin, cashier };

        for (var i = 0; i < 120; i++)
        {
            var daysAgo = random.Next(0, 30);
            var soldAt = DateTime.Now.Date.AddDays(-daysAgo)
                .AddHours(random.Next(9, 20))
                .AddMinutes(random.Next(0, 60));

            var employee = employees[random.Next(employees.Length)];
            var customer = random.Next(4) == 0 ? null : customers[random.Next(customers.Count)];
            var sale = new Sale(employee, customer, soldAt: soldAt);

            var lineCount = random.Next(1, 5);
            var picked = sellable.OrderBy(_ => random.Next()).Take(lineCount).ToList();

            var added = 0;
            foreach (var product in picked)
            {
                // Mevcut stoktan fazla satış üretmemeye çalış; stok biten ürünü atla.
                var available = (int)Math.Floor(product.StockQuantity);
                if (available < 1)
                    continue;

                var desired = product.SaleUnit == SaleUnit.Piece
                    ? random.Next(1, 4)
                    : random.Next(50, 301);
                var quantity = Math.Min(desired, available);
                if (quantity < 1)
                    continue;

                sale.AddItem(product, quantity);
                added++;
            }

            if (added == 0)
                continue;

            if (random.Next(5) == 0)
                sale.ApplyDiscount(Math.Round(sale.SubTotal * 0.05m, 2));

            sale.Complete();
            db.Sales.Add(sale);

            // Stok ve hareket kaydı
            foreach (var item in sale.Items)
            {
                item.Product.AdjustStock(-item.Quantity);
                db.StockMovements.Add(new StockMovement(item.Product, -item.Quantity, StockMovementReason.Sale, "Örnek satış"));
            }

            db.Payments.Add(new Payment(sale, random.Next(2) == 0 ? PaymentMethod.Cash : PaymentMethod.Card, sale.Total));
            if (customer is not null)
                customer.AddPoints(sale.Total);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}

using Aktar.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Data;

public class AktarDbContext : DbContext
{
    public AktarDbContext(DbContextOptions<AktarDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite decimal'i metin olarak saklar ve sıralama/toplama yapamaz.
        // Tüm decimal alanları REAL'a çevirerek sorguların çalışmasını sağlıyoruz.
        configurationBuilder.Properties<decimal>().HaveConversion<double>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Description).HasMaxLength(500);

            entity.HasMany(x => x.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(150);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Email).HasMaxLength(150);
            entity.Property(x => x.Address).HasMaxLength(300);
            entity.Property(x => x.TaxNumber).HasMaxLength(30);

            entity.HasMany(x => x.Products)
                .WithOne(p => p.Supplier)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(150);
            entity.HasIndex(x => x.Name);
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.Kind).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.SaleUnit).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.ToTable("StockMovements");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Reason).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.Note).HasMaxLength(300);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("People");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.Email).HasMaxLength(150);

            entity.HasDiscriminator<string>("PersonType")
                .HasValue<Customer>("Customer")
                .HasValue<Employee>("Employee");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(x => x.LoyaltyPoints);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(x => x.UserName).IsRequired().HasMaxLength(50);
            entity.Property(x => x.PasswordHash).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Salt).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sales");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.Note).HasMaxLength(300);
            entity.Ignore(x => x.SubTotal);
            entity.Ignore(x => x.Total);

            entity.HasOne(x => x.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(x => x.Employee)
                .WithMany(e => e.Sales)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(x => x.Items)
                .WithOne(i => i.Sale)
                .HasForeignKey(i => i.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Payment)
                .WithOne(p => p.Sale)
                .HasForeignKey<Payment>(p => p.SaleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.ToTable("SaleItems");
            entity.HasKey(x => x.Id);
            entity.Ignore(x => x.LineTotal);
            entity.HasIndex(x => new { x.SaleId, x.ProductId }).IsUnique();

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Method).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<RecipeItem>(entity =>
        {
            entity.ToTable("RecipeItems");
            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.MixtureProduct)
                .WithMany()
                .HasForeignKey(x => x.MixtureProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.IngredientProduct)
                .WithMany()
                .HasForeignKey(x => x.IngredientProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.MixtureProductId, x.IngredientProductId }).IsUnique();
        });
    }
}

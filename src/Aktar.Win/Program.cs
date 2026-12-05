using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Aktar.Business.Services;
using Aktar.Core.Entities;
using Aktar.Core.Interfaces;
using Aktar.Data;
using Aktar.Win.Forms;
using Aktar.Win.Ui;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Aktar.Win;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        SkinManager.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

        var dbDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AktarOtomasyonu");
        Directory.CreateDirectory(dbDirectory);
        var dbPath = Path.Combine(dbDirectory, "aktar.db");
        var connectionString = $"Data Source={dbPath}";

        using (var db = new AktarDbContext(new DbContextOptionsBuilder<AktarDbContext>()
                   .UseSqlite(connectionString)
                   .Options))
        {
            DatabaseInitializer.InitializeAsync(db).GetAwaiter().GetResult();
        }

        var services = new ServiceCollection();

        services.AddDbContext<AktarDbContext>(
            options => options.UseSqlite(connectionString),
            ServiceLifetime.Scoped);

        services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
        services.AddTransient<IUnitOfWork, UnitOfWork>();

        services.AddTransient<IAuthService, AuthService>();
        services.AddTransient<ICategoryService, CategoryService>();
        services.AddTransient<ISupplierService, SupplierService>();
        services.AddTransient<IProductService, ProductService>();
        services.AddTransient<ICustomerService, CustomerService>();
        services.AddTransient<IStockService, StockService>();
        services.AddTransient<ISaleService, SaleService>();
        services.AddTransient<IMixtureService, MixtureService>();
        services.AddTransient<IDashboardService, DashboardService>();
        services.AddTransient<IRecommendationService, RecommendationService>();
        services.AddTransient<ISalesForecastService, SalesForecastService>();
        services.AddTransient<IReportService, ReportService>();

        services.AddHttpClient<IAiAdvisor, AiAdvisor>(client =>
            client.Timeout = TimeSpan.FromSeconds(40));

        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<ProductsForm>();
        services.AddTransient<CategoriesForm>();
        services.AddTransient<SuppliersForm>();
        services.AddTransient<CustomersForm>();
        services.AddTransient<StockForm>();
        services.AddTransient<MixtureForm>();
        services.AddTransient<SaleForm>();
        services.AddTransient<SalesForm>();
        services.AddTransient<ReportsForm>();
        services.AddTransient<AiForm>();

        var provider = services.BuildServiceProvider();
        AppServices.Provider = provider;

        Application.Run(provider.GetRequiredService<LoginForm>());
    }
}

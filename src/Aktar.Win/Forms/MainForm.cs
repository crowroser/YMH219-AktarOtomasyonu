using System.Drawing;
using System.Windows.Forms;
using Aktar.Win.Ui;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace Aktar.Win.Forms;

public class MainForm : BaseForm
{
    public MainForm()
    {
        Text = "Aktar Otomasyonu — Yönetim Paneli";
        WindowState = FormWindowState.Maximized;
        IsMdiContainer = true;
        StartPosition = FormStartPosition.CenterScreen;

        var ribbon = new RibbonControl
        {
            Dock = DockStyle.Top,
            ApplicationCaption = "Aktar Otomasyonu"
        };

        var page = new RibbonPage("Ana Menü");

        var saleGroup = new RibbonPageGroup("Satış");
        AddButton(saleGroup, "Yeni Satış", () => OpenChild<SaleForm>());
        AddButton(saleGroup, "Satış Geçmişi", () => OpenChild<SalesForm>());

        var catalogGroup = new RibbonPageGroup("Ürün ve Stok");
        AddButton(catalogGroup, "Ürünler", () => OpenChild<ProductsForm>());
        AddButton(catalogGroup, "Kategoriler", () => OpenChild<CategoriesForm>());
        AddButton(catalogGroup, "Tedarikçiler", () => OpenChild<SuppliersForm>());
        AddButton(catalogGroup, "Müşteriler", () => OpenChild<CustomersForm>());
        AddButton(catalogGroup, "Stok Hareketleri", () => OpenChild<StockForm>());
        AddButton(catalogGroup, "Karışımlar", () => OpenChild<MixtureForm>());

        var analysisGroup = new RibbonPageGroup("Analiz");
        AddButton(analysisGroup, "Panel", () => OpenChild<DashboardForm>());
        AddButton(analysisGroup, "Raporlar", () => OpenChild<ReportsForm>());
        AddButton(analysisGroup, "Yapay Zekâ", () => OpenChild<AiForm>());

        var systemGroup = new RibbonPageGroup("Sistem");
        AddButton(systemGroup, "Hakkında", ShowAbout);
        AddButton(systemGroup, "Çıkış", Close);

        page.Groups.Add(saleGroup);
        page.Groups.Add(catalogGroup);
        page.Groups.Add(analysisGroup);
        page.Groups.Add(systemGroup);
        ribbon.Pages.Add(page);

        Controls.Add(ribbon);

        var status = new StatusStrip { Dock = DockStyle.Bottom };
        status.Items.Add(new ToolStripStatusLabel(
            $"Kullanıcı: {AppServices.CurrentEmployee.FullName} ({AppServices.CurrentEmployee.Role})"));
        status.Items.Add(new ToolStripStatusLabel
        {
            Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight
        });
        Controls.Add(status);

        OpenChild<DashboardForm>();
    }

    private static void AddButton(RibbonPageGroup group, string caption, Action action)
    {
        var item = new BarButtonItem { Caption = caption };
        item.ItemClick += (_, _) => action();
        group.ItemLinks.Add(item);
    }

    private void OpenChild<T>() where T : Form
    {
        var existing = MdiChildren.FirstOrDefault(f => f is T);
        if (existing is not null)
        {
            existing.Activate();
            return;
        }

        var form = AppServices.Get<T>();
        form.MdiParent = this;
        form.WindowState = FormWindowState.Maximized;
        form.Show();
    }

    private void ShowAbout()
    {
        UiHelper.Info(this,
            "Aktar Otomasyonu\n\n" +
            "Nesne Tabanlı Programlama — Dönem Projesi\n" +
            "Muhammed Fatih Gülcü — 220541125\n\n" +
            "DevExpress 25.1 • .NET 8 • EF Core / SQLite • ML.NET");
    }
}

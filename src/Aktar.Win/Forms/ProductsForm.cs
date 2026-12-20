using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Forms;

public class ProductsForm : BaseForm
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    private readonly ISupplierService _suppliers;

    private readonly TextEdit _search = UiHelper.Text();
    private readonly GridControl _grid;
    private readonly GridView _view;
    private List<Product> _all = new();

    public ProductsForm(IProductService products, ICategoryService categories, ISupplierService suppliers)
    {
        _products = products;
        _categories = categories;
        _suppliers = suppliers;

        Text = "Ürünler";
        Status("Ürünler");

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(8, 6, 8, 4)
        };
        _search.Width = 220;
        _search.Properties.NullText = "Ürün adı ara...";
        _search.TextChanged += (_, _) => ApplyFilter();

        toolbar.Controls.Add(_search);
        toolbar.Controls.Add(UiHelper.Button("Yeni", async (_, _) => await OpenEditorAsync(null), 90));
        toolbar.Controls.Add(UiHelper.Button("Düzenle", async (_, _) => await EditSelectedAsync(), 100));
        toolbar.Controls.Add(UiHelper.Button("Sil (Pasifleştir)", async (_, _) => await DeactivateAsync(), 140));
        toolbar.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 90));

        _grid = UiHelper.Grid(out _view);
        _view.DoubleClick += async (_, _) => await EditSelectedAsync();

        Controls.Add(_grid);
        Controls.Add(toolbar);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        _all = await _products.GetAllAsync(includeInactive: true);
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        // TextEdit.Text, değer boşken NullText yer tutucusunu döndürür; gerçek değer EditValue'dadır.
        var term = (_search.EditValue as string)?.Trim() ?? string.Empty;
        var rows = _all
            .Where(p => string.IsNullOrWhiteSpace(term)
                        || p.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                        || (p.Category?.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false))
            .Select(p => new
            {
                p.Id,
                Ürün = p.Name,
                Kategori = p.Category?.Name,
                Tür = KindText(p.Kind),
                Birim = p.UnitLabel,
                Fiyat = p.UnitPrice,
                Stok = p.StockQuantity,
                MinStok = p.MinStockLevel,
                Aktif = p.IsActive ? "Evet" : "Hayır"
            })
            .ToList();

        UiHelper.Bind(_grid, rows);
    }

    private async Task EditSelectedAsync()
    {
        var id = GetSelectedId();
        if (id is null)
            return;

        var product = await _products.GetByIdAsync(id.Value);
        if (product is not null)
            await OpenEditorAsync(product);
    }

    private async Task OpenEditorAsync(Product? product)
    {
        var dialog = new ProductEditForm(_products, _categories, _suppliers, product);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            await LoadAsync();
    }

    private async Task DeactivateAsync()
    {
        var id = GetSelectedId();
        if (id is null)
            return;

        if (!UiHelper.Confirm(this, "Seçilen ürün silinsin mi? Kayıt fiziksel olarak silinmez; pasifleştirilir ve geçmiş satışlar korunur."))
            return;

        await _products.SetActiveAsync(id.Value, false);
        await LoadAsync();
    }

    private int? GetSelectedId()
    {
        var value = _view.GetFocusedRowCellValue("Id");
        return value is null ? null : Convert.ToInt32(value);
    }

    private static string KindText(ProductKind kind) => kind switch
    {
        ProductKind.Spice => "Baharat",
        ProductKind.HerbalTea => "Bitki Çayı",
        ProductKind.NaturalOil => "Doğal Yağ",
        ProductKind.DriedFruit => "Kuruyemiş",
        ProductKind.Mixture => "Karışım",
        _ => "Diğer"
    };
}

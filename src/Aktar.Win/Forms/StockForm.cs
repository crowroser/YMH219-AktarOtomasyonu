using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Common;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Forms;

public class StockForm : BaseForm
{
    private readonly IStockService _stock;
    private readonly IProductService _products;

    private readonly LookUpEdit _product = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly SpinEdit _quantity = UiHelper.Spin(0m, 1_000_000m, 0m, 1m, 3);
    private readonly TextEdit _note = UiHelper.Text();
    private readonly ComboBoxEdit _reason = UiHelper.Combo(new[] { "Düzeltme", "İade", "Fire" });
    private readonly GridControl _grid;
    private readonly GridView _view;

    public StockForm(IStockService stock, IProductService products)
    {
        _stock = stock;
        _products = products;

        Text = "Stok Hareketleri";
        Status("Stok Hareketleri");

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 4; i++)
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        AddRow(editor, 0, "Ürün", _product);
        AddRow(editor, 1, "Miktar", _quantity);
        AddRow(editor, 2, "Not", _note);
        AddRow(editor, 3, "Çıkış nedeni", _reason);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        buttons.Controls.Add(UiHelper.Button("Stok Girişi", async (_, _) => await AddAsync(), 100));
        buttons.Controls.Add(UiHelper.Button("Stok Çıkışı", async (_, _) => await RemoveAsync(), 100));
        buttons.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 80));
        editor.Controls.Add(buttons, 1, 4);

        _grid = UiHelper.Grid(out _view);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(editor, 0, 0);
        root.Controls.Add(_grid, 0, 1);

        Controls.Add(root);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        var products = await _products.GetAllAsync();
        _product.Properties.DataSource = products
            .Select(p => new LookupItem<int>($"{p.Name} ({p.UnitLabel})", p.Id))
            .ToList();
        _product.Properties.DisplayMember = nameof(LookupItem<int>.Text);
        _product.Properties.ValueMember = nameof(LookupItem<int>.Value);

        var movements = await _stock.GetRecentAsync(200);
        UiHelper.Bind(_grid, movements.Select(m => new
        {
            Tarih = m.MovedAt,
            Ürün = m.Product?.Name,
            Miktar = m.Delta,
            Tür = ReasonText(m.Reason),
            Not = m.Note
        }).ToList());
    }

    private async Task AddAsync()
    {
        var productId = SelectedProductId();
        var quantity = Convert.ToDecimal(_quantity.EditValue ?? 0m);

        await _stock.AddStockAsync(productId, quantity, _note.Text);
        UiHelper.Info(this, "Stok girişi kaydedildi.");
        _quantity.EditValue = 0m;
        _note.EditValue = null;
        await LoadAsync();
    }

    private async Task RemoveAsync()
    {
        var productId = SelectedProductId();
        var quantity = Convert.ToDecimal(_quantity.EditValue ?? 0m);
        var reason = _reason.SelectedIndex switch
        {
            1 => StockMovementReason.Return,
            2 => StockMovementReason.Waste,
            _ => StockMovementReason.Correction
        };

        await _stock.RemoveStockAsync(productId, quantity, reason, _note.Text);
        UiHelper.Info(this, "Stok çıkışı kaydedildi.");
        _quantity.EditValue = 0m;
        _note.EditValue = null;
        await LoadAsync();
    }

    private int SelectedProductId()
    {
        if (_product.EditValue is null or 0)
            throw new ValidationException("Önce bir ürün seçin.");
        return Convert.ToInt32(_product.EditValue);
    }

    private static string ReasonText(StockMovementReason reason) => reason switch
    {
        StockMovementReason.Purchase => "Giriş",
        StockMovementReason.Sale => "Satış",
        StockMovementReason.Return => "İade",
        StockMovementReason.Waste => "Fire",
        _ => "Düzeltme"
    };

    private static void AddRow(TableLayoutPanel table, int row, string label, Control control)
    {
        table.Controls.Add(UiHelper.Label(label), 0, row);
        table.Controls.Add(control, 1, row);
    }
}

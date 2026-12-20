using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Forms;

public class MixtureForm : BaseForm
{
    private sealed class RecipeLineView
    {
        public int IngredientProductId { get; init; }
        public string Malzeme { get; init; } = string.Empty;
        public decimal Miktar { get; init; }
        public string Birim { get; init; } = string.Empty;
    }

    private readonly IMixtureService _mixtures;
    private readonly IProductService _products;

    private readonly LookUpEdit _mixture = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly LookUpEdit _ingredient = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly SpinEdit _quantity = UiHelper.Spin(0.001m, 1_000_000m, 0m, 1m, 3);
    private readonly Label _priceLabel;
    private readonly GridControl _grid;
    private readonly GridView _view;

    private List<Product> _allProducts = new();
    private List<RecipeLineView> _lines = new();

    public MixtureForm(IMixtureService mixtures, IProductService products)
    {
        _mixtures = mixtures;
        _products = products;

        Text = "Karışımlar";
        Status("Karışımlar");

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        editor.Controls.Add(_mixture, 0, 0);
        editor.Controls.Add(_ingredient, 1, 0);

        var addPanel = new Panel { Dock = DockStyle.Fill };
        _quantity.Width = 110;
        _quantity.Left = 0;
        var addButton = UiHelper.Button("Malzeme Ekle", async (_, _) => await AddIngredientAsync(), 120);
        addButton.Left = 120;
        addPanel.Controls.Add(_quantity);
        addPanel.Controls.Add(addButton);
        editor.Controls.Add(addPanel, 2, 0);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
        actions.Controls.Add(UiHelper.Button("Reçeteyi Kaydet", async (_, _) => await SaveAsync(), 130));
        actions.Controls.Add(UiHelper.Button("Malzemeyi Çıkar", async (_, _) => await RemoveAsync(), 130));
        actions.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 80));
        editor.Controls.Add(actions, 0, 1);
        editor.SetColumnSpan(actions, 2);

        _priceLabel = new Label
        {
            Text = "Karışım fiyatı: —",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 125, 50)
        };
        editor.Controls.Add(_priceLabel, 2, 1);

        _grid = UiHelper.Grid(out _view);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(editor, 0, 0);
        root.Controls.Add(_grid, 0, 1);

        Controls.Add(root);

        _mixture.EditValueChanged += async (_, _) => await LoadRecipeAsync();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        _allProducts = await _products.GetAllAsync();

        _mixture.Properties.DataSource = _allProducts
            .Where(p => p.Kind == ProductKind.Mixture)
            .Select(p => new LookupItem<int>(p.Name, p.Id))
            .ToList();
        _mixture.Properties.DisplayMember = nameof(LookupItem<int>.Text);
        _mixture.Properties.ValueMember = nameof(LookupItem<int>.Value);

        _ingredient.Properties.DataSource = _allProducts
            .Where(p => p.Kind != ProductKind.Mixture)
            .Select(p => new LookupItem<int>($"{p.Name} ({p.UnitLabel})", p.Id))
            .ToList();
        _ingredient.Properties.DisplayMember = nameof(LookupItem<int>.Text);
        _ingredient.Properties.ValueMember = nameof(LookupItem<int>.Value);

        await LoadRecipeAsync();
    }

    private async Task LoadRecipeAsync()
    {
        _lines = new List<RecipeLineView>();
        if (_mixture.EditValue is not null and not 0)
        {
            var recipe = await _mixtures.GetRecipeAsync(Convert.ToInt32(_mixture.EditValue));
            _lines = recipe.Select(r => new RecipeLineView
            {
                IngredientProductId = r.IngredientProductId,
                Malzeme = r.IngredientProduct.Name,
                Miktar = r.Quantity,
                Birim = r.IngredientProduct.UnitLabel
            }).ToList();

            var price = await _mixtures.CalculatePriceAsync(Convert.ToInt32(_mixture.EditValue));
            _priceLabel.Text = $"Karışım fiyatı: {price:N2} TL / birim";
        }
        else
        {
            _priceLabel.Text = "Karışım fiyatı: —";
        }

        UiHelper.Bind(_grid, _lines);
    }

    private async Task AddIngredientAsync()
    {
        if (_mixture.EditValue is null or 0)
            throw new ValidationException("Önce bir karışım seçin.");
        if (_ingredient.EditValue is null or 0)
            throw new ValidationException("Önce bir malzeme seçin.");

        var ingredientId = Convert.ToInt32(_ingredient.EditValue);
        var quantity = Convert.ToDecimal(_quantity.EditValue ?? 0m);
        if (quantity <= 0)
            throw new ValidationException("Malzeme miktarı sıfırdan büyük olmalıdır.");

        var ingredient = _allProducts.FirstOrDefault(p => p.Id == ingredientId)
                         ?? throw new NotFoundException("Malzeme bulunamadı.");

        var existing = _lines.FirstOrDefault(l => l.IngredientProductId == ingredientId);
        if (existing is not null)
        {
            _lines.Remove(existing);
            quantity += existing.Miktar;
        }

        _lines.Add(new RecipeLineView
        {
            IngredientProductId = ingredientId,
            Malzeme = ingredient.Name,
            Miktar = quantity,
            Birim = ingredient.UnitLabel
        });

        _quantity.EditValue = 0m;
        UiHelper.Bind(_grid, _lines);
        await Task.CompletedTask;
    }

    private async Task RemoveAsync()
    {
        var id = _view.GetFocusedRowCellValue("IngredientProductId");
        if (id is null)
            throw new ValidationException("Çıkarılacak malzemeyi seçin.");

        _lines.RemoveAll(l => l.IngredientProductId == Convert.ToInt32(id));
        UiHelper.Bind(_grid, _lines);
        await Task.CompletedTask;
    }

    private async Task SaveAsync()
    {
        if (_mixture.EditValue is null or 0)
            throw new ValidationException("Önce bir karışım seçin.");
        if (_lines.Count == 0)
            throw new ValidationException("Reçete en az bir malzeme içermelidir.");

        var mixtureId = Convert.ToInt32(_mixture.EditValue);
        var lines = _lines
            .Select(l => new RecipeLineRequest(l.IngredientProductId, l.Miktar))
            .ToList();

        await _mixtures.SetRecipeAsync(mixtureId, lines);
        var price = await _mixtures.CalculatePriceAsync(mixtureId);
        _priceLabel.Text = $"Karışım fiyatı: {price:N2} TL / birim";
        UiHelper.Info(this, "Reçete kaydedildi ve karışım fiyatı güncellendi.");
        await LoadAsync();
    }
}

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

public class SaleForm : BaseForm
{
    private sealed class CartLine
    {
        public int ProductId { get; init; }
        public string Ürün { get; init; } = string.Empty;
        public decimal Miktar { get; set; }
        public string Birim { get; init; } = string.Empty;
        public decimal BirimFiyat { get; init; }
        public decimal Tutar => Math.Round(Miktar * BirimFiyat, 2);
    }

    private readonly ISaleService _sales;
    private readonly IProductService _products;
    private readonly ICustomerService _customers;
    private readonly IRecommendationService _recommendations;

    private readonly LookUpEdit _product = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly SpinEdit _quantity = UiHelper.Spin(0.001m, 100_000m, 100m, 10m, 3);
    private readonly Label _stockInfo = new() { AutoSize = true, ForeColor = Color.DimGray };
    private readonly LookUpEdit _customer = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly SpinEdit _discount = UiHelper.Spin(0m, 1_000_000m, 0m, 1m, 2);
    private readonly ComboBoxEdit _payment = UiHelper.Combo(new[] { "Nakit", "Kart" });
    private readonly Label _subTotalLabel;
    private readonly Label _discountLabel;
    private readonly Label _totalLabel;
    private readonly GridControl _cartGrid;
    private readonly GridView _cartView;
    private readonly GridControl _recommendationGrid;
    private readonly GridView _recommendationView;
    private readonly SimpleButton _completeButton;

    private readonly List<CartLine> _cart = new();
    private Dictionary<int, Product> _productsById = new();

    public SaleForm(
        ISaleService sales,
        IProductService products,
        ICustomerService customers,
        IRecommendationService recommendations)
    {
        _sales = sales;
        _products = products;
        _customers = customers;
        _recommendations = recommendations;

        Text = "Yeni Satış";
        Status("Yeni Satış");

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(8) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

        // Sol taraf: ürün seçimi + öneriler
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var productPanel = new GroupBox { Text = "Ürün seç", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var productTable = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
        productTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        productTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 3; i++)
            productTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        productTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        productTable.Controls.Add(UiHelper.Label("Ürün"), 0, 0);
        productTable.Controls.Add(_product, 1, 0);
        productTable.Controls.Add(UiHelper.Label("Miktar"), 0, 1);
        productTable.Controls.Add(_quantity, 1, 1);
        productTable.Controls.Add(_stockInfo, 0, 2);
        productTable.SetColumnSpan(_stockInfo, 2);

        var addPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
        addPanel.Controls.Add(UiHelper.Button("Sepete Ekle", async (_, _) => await AddToCartAsync(), 120));
        addPanel.Controls.Add(UiHelper.Button("Sepeti Temizle", (_, _) => ClearCart(), 120));
        productTable.Controls.Add(addPanel, 1, 3);
        productPanel.Controls.Add(productTable);

        var recommendationPanel = new GroupBox { Text = "Bununla birlikte satın alınır (AI önerisi)", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var recLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        recLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        recLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        _recommendationGrid = UiHelper.Grid(out _recommendationView);
        recLayout.Controls.Add(_recommendationGrid, 0, 0);

        var recButtons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        recButtons.Controls.Add(UiHelper.Button("Öneriyi Ekle", async (_, _) => await AddRecommendationAsync(), 130));
        recButtons.Controls.Add(UiHelper.Button("Önerileri Yenile", async (_, _) => await RefreshRecommendationsAsync(), 130));
        recLayout.Controls.Add(recButtons, 0, 1);
        recommendationPanel.Controls.Add(recLayout);

        left.Controls.Add(productPanel, 0, 0);
        left.Controls.Add(recommendationPanel, 0, 1);
        root.Controls.Add(left, 0, 0);

        // Sağ taraf: sepet + özet
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));

        var cartPanel = new GroupBox { Text = "Sepet", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var cartLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        cartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        cartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        _cartGrid = UiHelper.Grid(out _cartView);
        cartLayout.Controls.Add(_cartGrid, 0, 0);

        var cartButtons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        cartButtons.Controls.Add(UiHelper.Button("Sepetten Çıkar", async (_, _) => await RemoveFromCartAsync(), 130));
        cartLayout.Controls.Add(cartButtons, 0, 1);
        cartPanel.Controls.Add(cartLayout);

        var summary = new GroupBox { Text = "Özet ve ödeme", Dock = DockStyle.Fill, Padding = new Padding(10) };
        var summaryTable = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
        summaryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        summaryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 4; i++)
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        summaryTable.Controls.Add(UiHelper.Label("Müşteri"), 0, 0);
        summaryTable.Controls.Add(_customer, 1, 0);
        summaryTable.Controls.Add(UiHelper.Label("İndirim (TL)"), 0, 1);
        summaryTable.Controls.Add(_discount, 1, 1);

        _subTotalLabel = SummaryLabel();
        _discountLabel = SummaryLabel();
        _totalLabel = SummaryLabel(bold: true, color: Color.FromArgb(46, 125, 50));

        summaryTable.Controls.Add(UiHelper.Label("Ara toplam"), 0, 2);
        summaryTable.Controls.Add(_subTotalLabel, 1, 2);
        summaryTable.Controls.Add(UiHelper.Label("Toplam"), 0, 3);
        summaryTable.Controls.Add(_totalLabel, 1, 3);

        var payPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
        _payment.SelectedIndex = 0;
        _payment.Width = 100;
        _completeButton = UiHelper.Button("Satışı Tamamla", async (_, _) => await CompleteAsync(), 150);
        payPanel.Controls.Add(UiHelper.Label("Ödeme"));
        payPanel.Controls.Add(_payment);
        payPanel.Controls.Add(_completeButton);
        summaryTable.Controls.Add(payPanel, 1, 4);
        summary.Controls.Add(summaryTable);

        right.Controls.Add(cartPanel, 0, 0);
        right.Controls.Add(summary, 0, 1);
        root.Controls.Add(right, 1, 0);

        Controls.Add(root);

        _product.EditValueChanged += async (_, _) => await OnProductChangedAsync();
        _discount.EditValueChanged += (_, _) => Recalculate();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        await ReloadProductsAsync();

        var customers = await _customers.GetAllAsync();
        var options = new List<LookupItem<int>> { new("(Misafir müşteri)", 0) };
        options.AddRange(customers.Select(c => new LookupItem<int>(c.FullName, c.Id)));
        _customer.Properties.DataSource = options;
        _customer.Properties.DisplayMember = nameof(LookupItem<int>.Text);
        _customer.Properties.ValueMember = nameof(LookupItem<int>.Value);
        _customer.EditValue = 0;

        Recalculate();
    }

    private async Task ReloadProductsAsync()
    {
        var products = await _products.GetAllAsync();
        _productsById = products.ToDictionary(p => p.Id);
        _product.Properties.DataSource = products
            .Select(p => new LookupItem<int>($"{p.Name} ({p.UnitPrice:N2} TL / {p.UnitLabel})", p.Id))
            .ToList();
        _product.Properties.DisplayMember = nameof(LookupItem<int>.Text);
        _product.Properties.ValueMember = nameof(LookupItem<int>.Value);
        _product.EditValue = null;
        _stockInfo.Text = string.Empty;
        UiHelper.Bind(_recommendationGrid, Array.Empty<object>());
    }

    private async Task OnProductChangedAsync()
    {
        if (_product.EditValue is null or 0 || !_productsById.TryGetValue(Convert.ToInt32(_product.EditValue), out var product))
        {
            _stockInfo.Text = string.Empty;
            return;
        }

        _stockInfo.Text = $"Stok: {product.StockQuantity:N3} {product.UnitLabel}   •   Fiyat: {product.UnitPrice:N2} TL / {product.UnitLabel}";
        _quantity.Properties.Increment = product.SaleUnit == SaleUnit.Piece ? 1m : 10m;
        await RefreshRecommendationsAsync(product.Id);
    }

    private async Task RefreshRecommendationsAsync(int? productId = null)
    {
        var id = productId ?? (_product.EditValue is null or 0 ? 0 : Convert.ToInt32(_product.EditValue));
        if (id == 0)
        {
            UiHelper.Bind(_recommendationGrid, Array.Empty<object>());
            return;
        }

        var recommendations = await _recommendations.GetForProductAsync(id, 5);
        UiHelper.Bind(_recommendationGrid, recommendations.Select(r => new
        {
            r.ProductId,
            Ürün = r.ProductName,
            Neden = r.Reason,
            Puan = r.Score
        }).ToList());
    }

    private async Task AddToCartAsync()
    {
        if (_product.EditValue is null or 0)
            throw new ValidationException("Önce bir ürün seçin.");

        var product = _productsById[Convert.ToInt32(_product.EditValue)];
        var quantity = Convert.ToDecimal(_quantity.EditValue ?? 0m);
        AddOrMerge(product, quantity);
        _product.EditValue = null;
        _stockInfo.Text = string.Empty;
        await Task.CompletedTask;
    }

    private async Task AddRecommendationAsync()
    {
        var id = _recommendationView.GetFocusedRowCellValue("ProductId");
        if (id is null)
            throw new ValidationException("Öneri listesinden bir ürün seçin.");

        var product = _productsById[Convert.ToInt32(id)];
        var quantity = product.SaleUnit == SaleUnit.Piece ? 1m : 100m;
        AddOrMerge(product, quantity);
        await Task.CompletedTask;
    }

    private void AddOrMerge(Product product, decimal quantity)
    {
        if (quantity <= 0)
            throw new ValidationException("Miktar sıfırdan büyük olmalıdır.");
        if (product.SaleUnit == SaleUnit.Piece && quantity != decimal.Truncate(quantity))
            throw new ValidationException("Adetle satılan üründe miktar tam sayı olmalıdır.");

        var existing = _cart.FirstOrDefault(c => c.ProductId == product.Id);
        if (existing is not null)
            existing.Miktar += quantity;
        else
            _cart.Add(new CartLine
            {
                ProductId = product.Id,
                Ürün = product.Name,
                Miktar = quantity,
                Birim = product.UnitLabel,
                BirimFiyat = product.UnitPrice
            });

        RefreshCart();
    }

    private async Task RemoveFromCartAsync()
    {
        var id = _cartView.GetFocusedRowCellValue("ProductId");
        if (id is null)
            throw new ValidationException("Sepetten çıkarılacak ürünü seçin.");

        _cart.RemoveAll(c => c.ProductId == Convert.ToInt32(id));
        RefreshCart();
        await Task.CompletedTask;
    }

    private void ClearCart()
    {
        _cart.Clear();
        _discount.EditValue = 0m;
        RefreshCart();
    }

    private void RefreshCart()
    {
        UiHelper.Bind(_cartGrid, _cart.Select(c => new
        {
            c.ProductId,
            c.Ürün,
            c.Miktar,
            c.Birim,
            BirimFiyat = c.BirimFiyat,
            Tutar = c.Tutar
        }).ToList());
        Recalculate();
    }

    private void Recalculate()
    {
        var subTotal = _cart.Sum(c => c.Tutar);
        var discount = Convert.ToDecimal(_discount.EditValue ?? 0m);
        var total = Math.Max(0m, subTotal - discount);

        _subTotalLabel.Text = $"{subTotal:N2} TL";
        _discountLabel.Text = $"{discount:N2} TL";
        _totalLabel.Text = $"{total:N2} TL";
    }

    private async Task CompleteAsync()
    {
        if (_cart.Count == 0)
            throw new ValidationException("Sepet boş. Önce ürün ekleyin.");

        _completeButton.Enabled = false;
        try
        {
            var customerId = Convert.ToInt32(_customer.EditValue ?? 0);
            var discount = Convert.ToDecimal(_discount.EditValue ?? 0m);
            var lines = _cart.Select(c => new SaleLineRequest(c.ProductId, c.Miktar)).ToList();

            var sale = await _sales.CreateSaleAsync(
                AppServices.CurrentEmployee.Id,
                customerId == 0 ? null : customerId,
                lines,
                discount);

            var method = _payment.SelectedIndex == 1 ? PaymentMethod.Card : PaymentMethod.Cash;
            await _sales.CompleteSaleAsync(sale.Id, method);

            UiHelper.Info(this, $"Satış tamamlandı.\nFiş #{sale.Id} • Toplam {sale.Total:N2} TL");

            _cart.Clear();
            _discount.EditValue = 0m;
            _customer.EditValue = 0;
            RefreshCart();
            await ReloadProductsAsync();
        }
        finally
        {
            _completeButton.Enabled = true;
        }
    }

    private static Label SummaryLabel(bool bold = false, Color? color = null) => new()
    {
        AutoSize = true,
        Text = "0,00 TL",
        Font = new Font("Segoe UI", bold ? 11F : 9F, bold ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = color ?? Color.Black
    };
}

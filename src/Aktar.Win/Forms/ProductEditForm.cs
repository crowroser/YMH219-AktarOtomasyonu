using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraEditors;

namespace Aktar.Win.Forms;

public class ProductEditForm : BaseForm
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    private readonly ISupplierService _suppliers;
    private readonly Product? _product;

    private readonly TextEdit _name = UiHelper.Text();
    private readonly LookUpEdit _category = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly LookUpEdit _supplier = new() { Dock = DockStyle.Fill, Properties = { NullText = "Seçiniz" } };
    private readonly ComboBoxEdit _kind;
    private readonly ComboBoxEdit _unit;
    private readonly SpinEdit _price;
    private readonly SpinEdit _minStock;
    private readonly SpinEdit _initialStock;
    private readonly CheckBox _hasExpiry = new() { Text = "Son kullanma tarihi var", AutoSize = true };
    private readonly DateEdit _expiry = UiHelper.Date();
    private readonly MemoEdit _description = UiHelper.Memo();
    private readonly SimpleButton _saveButton;

    public ProductEditForm(
        IProductService products,
        ICategoryService categories,
        ISupplierService suppliers,
        Product? product)
    {
        _products = products;
        _categories = categories;
        _suppliers = suppliers;
        _product = product;

        Text = product is null ? "Yeni Ürün" : "Ürün Düzenle";
        ClientSize = new Size(560, 620);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        _kind = UiHelper.Combo(new[]
        {
            "Baharat", "Bitki Çayı", "Doğal Yağ", "Kuruyemiş", "Karışım", "Diğer"
        });
        _unit = UiHelper.Combo(new[] { "Gram (gr)", "Kilogram (kg)", "Mililitre (ml)", "Adet" });
        _price = UiHelper.Spin(0.01m, 1_000_000m, 0.01m, 0.01m, 2);
        _minStock = UiHelper.Spin(0m, 1_000_000m, 0m, 1m, 3);
        _initialStock = UiHelper.Spin(0m, 1_000_000m, 0m, 1m, 3);

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 11,
            Padding = new Padding(16)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 9; i++)
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

        AddRow(table, 0, "Ürün adı", _name);
        AddRow(table, 1, "Kategori", _category);
        AddRow(table, 2, "Tedarikçi", _supplier);
        AddRow(table, 3, "Tür", _kind);
        AddRow(table, 4, "Satış birimi", _unit);
        AddRow(table, 5, "Birim fiyat (TL)", _price);
        AddRow(table, 6, "Minimum stok", _minStock);
        AddRow(table, 7, "Açılış stoğu", _initialStock);

        table.Controls.Add(UiHelper.Label("Son kullanma"), 0, 8);
        var expiryPanel = new Panel { Dock = DockStyle.Fill };
        _hasExpiry.Location = new Point(0, 8);
        _expiry.Location = new Point(170, 4);
        _expiry.Width = 150;
        _expiry.Enabled = false;
        _hasExpiry.CheckedChanged += (_, _) => _expiry.Enabled = _hasExpiry.Checked;
        expiryPanel.Controls.Add(_hasExpiry);
        expiryPanel.Controls.Add(_expiry);
        table.Controls.Add(expiryPanel, 1, 8);

        table.Controls.Add(UiHelper.Label("Açıklama"), 0, 9);
        table.Controls.Add(_description, 1, 9);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        _saveButton = UiHelper.Button("Kaydet", async (_, _) => await SaveAsync(), 120);
        var cancel = UiHelper.Button("Vazgeç", (_, _) => Close(), 100);
        buttons.Controls.Add(_saveButton);
        buttons.Controls.Add(cancel);
        table.Controls.Add(buttons, 1, 10);

        Controls.Add(table);
        AcceptButton = null;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        var categories = await _categories.GetAllAsync();
        _category.Properties.DataSource = categories;
        _category.Properties.DisplayMember = nameof(Category.Name);
        _category.Properties.ValueMember = nameof(Category.Id);

        var supplierOptions = new List<LookupItem<int>> { new("(Tedarikçi yok)", 0) };
        supplierOptions.AddRange((await _suppliers.GetAllAsync())
            .Select(s => new LookupItem<int>(s.Name, s.Id)));
        _supplier.Properties.DataSource = supplierOptions;
        _supplier.Properties.DisplayMember = nameof(LookupItem<int>.Text);
        _supplier.Properties.ValueMember = nameof(LookupItem<int>.Value);
        _supplier.EditValue = 0;

        if (_product is null)
        {
            _kind.SelectedIndex = 0;
            _unit.SelectedIndex = 0;
            return;
        }

        _name.EditValue = _product.Name;
        _category.EditValue = _product.CategoryId;
        _supplier.EditValue = _product.SupplierId ?? 0;
        _kind.SelectedIndex = (int)_product.Kind;
        _unit.SelectedIndex = (int)_product.SaleUnit;
        _price.EditValue = _product.UnitPrice;
        _minStock.EditValue = _product.MinStockLevel;
        _initialStock.EditValue = _product.StockQuantity;
        _initialStock.Enabled = false;
        _description.EditValue = _product.Description;

        _hasExpiry.Checked = _product.ExpiryDate.HasValue;
        if (_product.ExpiryDate.HasValue)
            _expiry.EditValue = _product.ExpiryDate.Value;
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(_name.Text))
            throw new ValidationException("Ürün adı boş olamaz.");
        if (_category.EditValue is null or 0)
            throw new ValidationException("Kategori seçilmelidir.");

        var supplierId = Convert.ToInt32(_supplier.EditValue ?? 0);

        var input = new ProductInput(
            _name.Text,
            Convert.ToInt32(_category.EditValue),
            (ProductKind)_kind.SelectedIndex,
            (SaleUnit)_unit.SelectedIndex,
            Convert.ToDecimal(_price.EditValue ?? 0m),
            Convert.ToDecimal(_minStock.EditValue ?? 0m),
            supplierId == 0 ? null : supplierId,
            _hasExpiry.Checked ? (DateTime?)_expiry.DateTime : null,
            _description.Text,
            Convert.ToDecimal(_initialStock.EditValue ?? 0m));

        _saveButton.Enabled = false;
        try
        {
            if (_product is null)
                await _products.CreateAsync(input);
            else
                await _products.UpdateAsync(_product.Id, input);

            DialogResult = DialogResult.OK;
            Close();
        }
        finally
        {
            _saveButton.Enabled = true;
        }
    }

    private static void AddRow(TableLayoutPanel table, int row, string label, Control control)
    {
        table.Controls.Add(UiHelper.Label(label), 0, row);
        table.Controls.Add(control, 1, row);
    }
}

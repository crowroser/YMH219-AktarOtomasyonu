using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Forms;

public class SuppliersForm : BaseForm
{
    private readonly ISupplierService _service;
    private readonly TextEdit _name = UiHelper.Text();
    private readonly TextEdit _phone = UiHelper.Text();
    private readonly TextEdit _email = UiHelper.Text();
    private readonly TextEdit _address = UiHelper.Text();
    private readonly TextEdit _taxNumber = UiHelper.Text();
    private readonly GridControl _grid;
    private readonly GridView _view;
    private List<Supplier> _all = new();
    private int? _selectedId;

    public SuppliersForm(ISupplierService service)
    {
        _service = service;
        Text = "Tedarikçiler";
        Status("Tedarikçiler");

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 5; i++)
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        AddRow(editor, 0, "Ad", _name);
        AddRow(editor, 1, "Telefon", _phone);
        AddRow(editor, 2, "E-posta", _email);
        AddRow(editor, 3, "Adres", _address);
        AddRow(editor, 4, "Vergi no", _taxNumber);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        buttons.Controls.Add(UiHelper.Button("Ekle", async (_, _) => await AddAsync(), 80));
        buttons.Controls.Add(UiHelper.Button("Güncelle", async (_, _) => await UpdateAsync(), 90));
        buttons.Controls.Add(UiHelper.Button("Sil (Pasifleştir)", async (_, _) => await DeactivateAsync(), 130));
        buttons.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 80));
        editor.Controls.Add(buttons, 1, 5);

        _grid = UiHelper.Grid(out _view);
        _view.FocusedRowChanged += (_, _) => FillFromSelection();

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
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
        _all = await _service.GetAllAsync(includeInactive: true);
        UiHelper.Bind(_grid, _all.Select(s => new
        {
            s.Id,
            Ad = s.Name,
            Telefon = s.Phone,
            Eposta = s.Email,
            Adres = s.Address,
            VergiNo = s.TaxNumber,
            Aktif = s.IsActive ? "Evet" : "Hayır"
        }).ToList());
    }

    private void FillFromSelection()
    {
        var id = _view.GetFocusedRowCellValue("Id");
        if (id is null)
            return;

        var supplier = _all.FirstOrDefault(s => s.Id == Convert.ToInt32(id));
        if (supplier is null)
            return;

        _selectedId = supplier.Id;
        _name.EditValue = supplier.Name;
        _phone.EditValue = supplier.Phone;
        _email.EditValue = supplier.Email;
        _address.EditValue = supplier.Address;
        _taxNumber.EditValue = supplier.TaxNumber;
    }

    private async Task AddAsync()
    {
        await _service.CreateAsync(Input());
        ClearEditor();
        await LoadAsync();
    }

    private async Task UpdateAsync()
    {
        if (_selectedId is null)
            throw new ValidationException("Önce listeden bir tedarikçi seçin.");

        await _service.UpdateAsync(_selectedId.Value, Input());
        await LoadAsync();
    }

    private async Task DeactivateAsync()
    {
        if (_selectedId is null)
            throw new ValidationException("Önce listeden bir tedarikçi seçin.");
        if (!UiHelper.Confirm(this, "Tedarikçi silinsin mi? Kayıt fiziksel olarak silinmez; pasifleştirilir ve geçmiş ürünler korunur."))
            return;

        await _service.SetActiveAsync(_selectedId.Value, false);
        ClearEditor();
        await LoadAsync();
    }

    private SupplierInput Input() =>
        new(_name.Text, _phone.Text, _email.Text, _address.Text, _taxNumber.Text);

    private void ClearEditor()
    {
        _selectedId = null;
        _name.EditValue = null;
        _phone.EditValue = null;
        _email.EditValue = null;
        _address.EditValue = null;
        _taxNumber.EditValue = null;
    }

    private static void AddRow(TableLayoutPanel table, int row, string label, Control control)
    {
        table.Controls.Add(UiHelper.Label(label), 0, row);
        table.Controls.Add(control, 1, row);
    }
}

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

public class CustomersForm : BaseForm
{
    private readonly ICustomerService _service;
    private readonly TextEdit _fullName = UiHelper.Text();
    private readonly TextEdit _phone = UiHelper.Text();
    private readonly TextEdit _email = UiHelper.Text();
    private readonly GridControl _grid;
    private readonly GridView _view;
    private List<Customer> _all = new();
    private int? _selectedId;

    public CustomersForm(ICustomerService service)
    {
        _service = service;
        Text = "Müşteriler";
        Status("Müşteriler");

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 3; i++)
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        AddRow(editor, 0, "Ad soyad", _fullName);
        AddRow(editor, 1, "Telefon", _phone);
        AddRow(editor, 2, "E-posta", _email);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        buttons.Controls.Add(UiHelper.Button("Ekle", async (_, _) => await AddAsync(), 80));
        buttons.Controls.Add(UiHelper.Button("Güncelle", async (_, _) => await UpdateAsync(), 90));
        buttons.Controls.Add(UiHelper.Button("Sil (Pasifleştir)", async (_, _) => await DeactivateAsync(), 130));
        buttons.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 80));
        editor.Controls.Add(buttons, 1, 3);

        _grid = UiHelper.Grid(out _view);
        _view.FocusedRowChanged += (_, _) => FillFromSelection();

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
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
        UiHelper.Bind(_grid, _all.Select(c => new
        {
            c.Id,
            AdSoyad = c.FullName,
            Telefon = c.Phone,
            Eposta = c.Email,
            Puan = c.LoyaltyPoints,
            Aktif = c.IsActive ? "Evet" : "Hayır"
        }).ToList());
    }

    private void FillFromSelection()
    {
        var id = _view.GetFocusedRowCellValue("Id");
        if (id is null)
            return;

        var customer = _all.FirstOrDefault(c => c.Id == Convert.ToInt32(id));
        if (customer is null)
            return;

        _selectedId = customer.Id;
        _fullName.EditValue = customer.FullName;
        _phone.EditValue = customer.Phone;
        _email.EditValue = customer.Email;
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
            throw new ValidationException("Önce listeden bir müşteri seçin.");

        await _service.UpdateAsync(_selectedId.Value, Input());
        await LoadAsync();
    }

    private async Task DeactivateAsync()
    {
        if (_selectedId is null)
            throw new ValidationException("Önce listeden bir müşteri seçin.");
        if (!UiHelper.Confirm(this, "Müşteri silinsin mi? Kayıt fiziksel olarak silinmez; pasifleştirilir ve geçmiş satışlar korunur."))
            return;

        await _service.SetActiveAsync(_selectedId.Value, false);
        ClearEditor();
        await LoadAsync();
    }

    private CustomerInput Input() => new(_fullName.Text, _phone.Text, _email.Text);

    private void ClearEditor()
    {
        _selectedId = null;
        _fullName.EditValue = null;
        _phone.EditValue = null;
        _email.EditValue = null;
    }

    private static void AddRow(TableLayoutPanel table, int row, string label, Control control)
    {
        table.Controls.Add(UiHelper.Label(label), 0, row);
        table.Controls.Add(control, 1, row);
    }
}

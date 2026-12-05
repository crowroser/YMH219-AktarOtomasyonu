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

public class CategoriesForm : BaseForm
{
    private readonly ICategoryService _service;
    private readonly TextEdit _name = UiHelper.Text();
    private readonly TextEdit _description = UiHelper.Text();
    private readonly GridControl _grid;
    private readonly GridView _view;
    private List<Category> _all = new();
    private int? _selectedId;

    public CategoriesForm(ICategoryService service)
    {
        _service = service;
        Text = "Kategoriler";
        Status("Kategoriler");

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        editor.Controls.Add(UiHelper.Label("Ad"), 0, 0);
        editor.Controls.Add(_name, 1, 0);
        editor.Controls.Add(UiHelper.Label("Açıklama"), 0, 1);
        editor.Controls.Add(_description, 1, 1);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };
        buttons.Controls.Add(UiHelper.Button("Ekle", async (_, _) => await AddAsync(), 80));
        buttons.Controls.Add(UiHelper.Button("Güncelle", async (_, _) => await UpdateAsync(), 90));
        buttons.Controls.Add(UiHelper.Button("Sil (Pasifleştir)", async (_, _) => await DeactivateAsync(), 130));
        buttons.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 80));
        editor.Controls.Add(buttons, 1, 2);

        _grid = UiHelper.Grid(out _view);
        _view.FocusedRowChanged += (_, _) => FillFromSelection();

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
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
            Ad = c.Name,
            Açıklama = c.Description,
            Aktif = c.IsActive ? "Evet" : "Hayır"
        }).ToList());
    }

    private void FillFromSelection()
    {
        var id = _view.GetFocusedRowCellValue("Id");
        if (id is null)
            return;

        var category = _all.FirstOrDefault(c => c.Id == Convert.ToInt32(id));
        if (category is null)
            return;

        _selectedId = category.Id;
        _name.EditValue = category.Name;
        _description.EditValue = category.Description;
    }

    private async Task AddAsync()
    {
        await _service.CreateAsync(new CategoryInput(_name.Text, _description.Text));
        ClearEditor();
        await LoadAsync();
    }

    private async Task UpdateAsync()
    {
        if (_selectedId is null)
            throw new ValidationException("Önce listeden bir kategori seçin.");

        await _service.UpdateAsync(_selectedId.Value, new CategoryInput(_name.Text, _description.Text));
        await LoadAsync();
    }

    private async Task DeactivateAsync()
    {
        if (_selectedId is null)
            throw new ValidationException("Önce listeden bir kategori seçin.");
        if (!UiHelper.Confirm(this, "Kategori silinsin mi? Kayıt fiziksel olarak silinmez; pasifleştirilir ve geçmiş veriler korunur."))
            return;

        await _service.SetActiveAsync(_selectedId.Value, false);
        ClearEditor();
        await LoadAsync();
    }

    private void ClearEditor()
    {
        _selectedId = null;
        _name.EditValue = null;
        _description.EditValue = null;
    }
}

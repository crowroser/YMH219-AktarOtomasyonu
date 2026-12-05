using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Common;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Ui;

/// <summary>ComboBox/LookUpEdit içinde Türkçe metin ile teknik değeri birlikte taşır.</summary>
public sealed record LookupItem<T>(string Text, T Value)
{
    public override string ToString() => Text;
}

public static class UiHelper
{
    public static SimpleButton Button(string text, EventHandler? click = null, int width = 120)
    {
        var button = new SimpleButton
        {
            Text = text,
            Width = width,
            Height = 30,
            Anchor = AnchorStyles.Left
        };
        if (click is not null)
            button.Click += click;
        return button;
    }

    public static TextEdit Text(string? value = null, bool password = false)
    {
        var edit = new TextEdit { Dock = DockStyle.Fill };
        edit.Properties.NullText = string.Empty;
        if (password)
            edit.Properties.PasswordChar = '*';
        edit.EditValue = value;
        return edit;
    }

    public static MemoEdit Memo(string? value = null, int height = 80)
    {
        var edit = new MemoEdit { Dock = DockStyle.Fill, Height = height };
        edit.Properties.NullText = string.Empty;
        edit.EditValue = value;
        return edit;
    }

    public static ComboBoxEdit Combo(IEnumerable<string> items)
    {
        var combo = new ComboBoxEdit { Dock = DockStyle.Fill };
        combo.Properties.Items.AddRange(items.ToArray());
        combo.Properties.NullText = "Seçiniz";
        return combo;
    }

    public static SpinEdit Spin(decimal min, decimal max, decimal value, decimal increment = 1m, int decimals = 3)
    {
        var spin = new SpinEdit { Dock = DockStyle.Fill };
        spin.Properties.MinValue = min;
        spin.Properties.MaxValue = max;
        spin.Properties.Increment = increment;
        spin.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spin.Properties.DisplayFormat.FormatString = "n" + decimals;
        spin.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spin.Properties.EditFormat.FormatString = "n" + decimals;
        spin.EditValue = value;
        return spin;
    }

    public static DateEdit Date(DateTime? value = null)
    {
        var edit = new DateEdit { Dock = DockStyle.Fill };
        edit.Properties.EditMask = "dd.MM.yyyy";
        edit.EditValue = value ?? DateTime.Today;
        return edit;
    }

    public static LookUpEdit Lookup(object dataSource, string displayMember, string valueMember)
    {
        var lookup = new LookUpEdit { Dock = DockStyle.Fill };
        lookup.Properties.DataSource = dataSource;
        lookup.Properties.DisplayMember = displayMember;
        lookup.Properties.ValueMember = valueMember;
        lookup.Properties.NullText = "Seçiniz";
        return lookup;
    }

    public static Label Label(string text, bool bold = false, int width = 0)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = width <= 0,
            Width = width,
            Anchor = AnchorStyles.Left | AnchorStyles.Top,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular)
        };
        return label;
    }

    public static GridControl Grid(out GridView view)
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        view = new GridView();
        grid.MainView = view;
        grid.ViewCollection.Add(view);
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsBehavior.Editable = false;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.OptionsView.ColumnAutoWidth = true;
        return grid;
    }

    public static void Bind(GridControl grid, object data)
    {
        grid.DataSource = data;
        if (grid.MainView is GridView view)
        {
            view.PopulateColumns();
            view.BestFitColumns();
        }
    }

    public static TableLayoutPanel Table(int columns, int rows)
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = columns,
            RowCount = rows,
            Padding = new Padding(12),
            BackColor = Color.Transparent
        };

        for (var i = 0; i < columns; i++)
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
        for (var i = 0; i < rows; i++)
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

        return table;
    }

    public static Panel Row(params Control[] controls)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Height = 36 };
        var left = 0;
        foreach (var control in controls)
        {
            control.Left = left;
            control.Top = 3;
            panel.Controls.Add(control);
            left += control.Width + 8;
        }
        return panel;
    }

    public static void Error(IWin32Window owner, Exception exception)
    {
        var message = exception is DomainException
            ? exception.Message
            : $"Beklenmeyen hata: {exception.Message}";
        XtraMessageBox.Show(owner, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void Info(IWin32Window owner, string message) =>
        XtraMessageBox.Show(owner, message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(IWin32Window owner, string message) =>
        XtraMessageBox.Show(owner, message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}

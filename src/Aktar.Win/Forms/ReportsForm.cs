using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;

namespace Aktar.Win.Forms;

public class ReportsForm : BaseForm
{
    private readonly IReportService _reports;
    private readonly DateEdit _from = UiHelper.Date(DateTime.Today.AddDays(-30));
    private readonly DateEdit _to = UiHelper.Date(DateTime.Today);
    private readonly GridControl _grid;
    private readonly Label _title = new() { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

    public ReportsForm(IReportService reports)
    {
        _reports = reports;
        Text = "Raporlar";
        Status("Raporlar");

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(4, 8, 4, 4) };
        toolbar.Controls.Add(UiHelper.Label("Başlangıç"));
        _from.Width = 110;
        toolbar.Controls.Add(_from);
        toolbar.Controls.Add(UiHelper.Label("Bitiş"));
        _to.Width = 110;
        toolbar.Controls.Add(_to);
        toolbar.Controls.Add(UiHelper.Button("Günlük Satış", async (_, _) => await LoadDailyAsync(), 110));
        toolbar.Controls.Add(UiHelper.Button("En Çok Satanlar", async (_, _) => await LoadTopAsync(), 120));
        toolbar.Controls.Add(UiHelper.Button("PDF", async (_, _) => await ExportAsync("pdf"), 70));
        toolbar.Controls.Add(UiHelper.Button("Excel", async (_, _) => await ExportAsync("xlsx"), 80));

        _grid = UiHelper.Grid(out _);
        var gridPanel = new GroupBox { Text = "Rapor", Dock = DockStyle.Fill, Padding = new Padding(8) };
        gridPanel.Controls.Add(_grid);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(_title, 0, 1);
        root.Controls.Add(gridPanel, 0, 2);

        Controls.Add(root);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadDailyAsync);
    }

    private async Task LoadDailyAsync()
    {
        var rows = await _reports.GetDailySalesAsync(_from.DateTime, _to.DateTime);
        _title.Text = $"Günlük satış özeti ({_from.DateTime:dd.MM.yyyy} - {_to.DateTime:dd.MM.yyyy})";
        UiHelper.Bind(_grid, rows.Select(r => new
        {
            Tarih = r.Date,
            SatışSayısı = r.SaleCount,
            Ciro = r.Revenue
        }).ToList());
    }

    private async Task LoadTopAsync()
    {
        var rows = await _reports.GetTopProductsAsync(_from.DateTime, _to.DateTime, 20);
        _title.Text = $"En çok satan ürünler ({_from.DateTime:dd.MM.yyyy} - {_to.DateTime:dd.MM.yyyy})";
        UiHelper.Bind(_grid, rows.Select(r => new
        {
            Ürün = r.ProductName,
            Miktar = r.Quantity,
            Ciro = r.Revenue
        }).ToList());
    }

    private async Task ExportAsync(string format)
    {
        var extension = format == "pdf" ? "pdf" : "xlsx";
        using var dialog = new SaveFileDialog
        {
            Filter = format == "pdf" ? "PDF dosyası (*.pdf)|*.pdf" : "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = format == "pdf" ? "aktar-rapor.pdf" : "aktar-rapor.xlsx"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        using var printing = new PrintingSystem();
        using var link = new PrintableComponentLink(printing);
        link.Component = _grid;
        link.CreateDocument();

        if (extension == "pdf")
            printing.ExportToPdf(dialog.FileName);
        else
            printing.ExportToXlsx(dialog.FileName);

        UiHelper.Info(this, $"Rapor kaydedildi:\n{dialog.FileName}");
        await Task.CompletedTask;
    }
}

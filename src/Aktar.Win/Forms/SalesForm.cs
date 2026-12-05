using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Forms;

public class SalesForm : BaseForm
{
    private readonly ISaleService _sales;
    private readonly DateEdit _from = UiHelper.Date(DateTime.Today.AddDays(-30));
    private readonly DateEdit _to = UiHelper.Date(DateTime.Today);
    private readonly GridControl _salesGrid;
    private readonly GridView _salesView;
    private readonly GridControl _detailGrid;
    private readonly GridView _detailView;

    private List<Sale> _all = new();

    public SalesForm(ISaleService sales)
    {
        _sales = sales;
        Text = "Satış Geçmişi";
        Status("Satış Geçmişi");

        var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(4, 8, 4, 4) };
        filter.Controls.Add(UiHelper.Label("Başlangıç"));
        _from.Width = 110;
        filter.Controls.Add(_from);
        filter.Controls.Add(UiHelper.Label("Bitiş"));
        _to.Width = 110;
        filter.Controls.Add(_to);
        filter.Controls.Add(UiHelper.Button("Filtrele", async (_, _) => await LoadAsync(), 90));
        filter.Controls.Add(UiHelper.Button("Yenile", async (_, _) => await LoadAsync(), 80));

        _salesGrid = UiHelper.Grid(out _salesView);
        _salesView.FocusedRowChanged += (_, _) => ShowDetails();

        var salesPanel = new GroupBox { Text = "Satışlar", Dock = DockStyle.Fill, Padding = new Padding(8) };
        salesPanel.Controls.Add(_salesGrid);

        _detailGrid = UiHelper.Grid(out _detailView);
        var detailPanel = new GroupBox { Text = "Satış kalemleri", Dock = DockStyle.Fill, Padding = new Padding(8) };
        detailPanel.Controls.Add(_detailGrid);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        root.Controls.Add(filter, 0, 0);
        root.Controls.Add(salesPanel, 0, 1);
        root.Controls.Add(detailPanel, 0, 2);

        Controls.Add(root);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        _all = await _sales.GetRecentAsync(500);

        var from = _from.DateTime.Date;
        var to = _to.DateTime.Date;
        var rows = _all
            .Where(s => s.SoldAt.Date >= from && s.SoldAt.Date <= to)
            .Select(s => new
            {
                s.Id,
                Tarih = s.SoldAt,
                Müşteri = s.Customer?.FullName ?? "Misafir",
                Personel = s.Employee?.FullName,
                Kalem = s.Items.Count,
                Toplam = s.Total,
                Durum = StatusText(s.Status),
                Ödeme = s.Payment is null ? "—" : PaymentText(s.Payment.Method)
            })
            .ToList();

        UiHelper.Bind(_salesGrid, rows);
        ShowDetails();
    }

    private void ShowDetails()
    {
        var id = _salesView.GetFocusedRowCellValue("Id");
        if (id is null)
        {
            UiHelper.Bind(_detailGrid, Array.Empty<object>());
            return;
        }

        var sale = _all.FirstOrDefault(s => s.Id == Convert.ToInt32(id));
        if (sale is null)
        {
            UiHelper.Bind(_detailGrid, Array.Empty<object>());
            return;
        }

        UiHelper.Bind(_detailGrid, sale.Items.Select(i => new
        {
            Ürün = i.Product?.Name,
            Miktar = i.Quantity,
            Birim = i.Product?.UnitLabel,
            BirimFiyat = i.UnitPrice,
            Tutar = i.LineTotal
        }).ToList());
    }

    private static string StatusText(SaleStatus status) => status switch
    {
        SaleStatus.Completed => "Tamamlandı",
        SaleStatus.Cancelled => "İptal",
        _ => "Açık"
    };

    private static string PaymentText(PaymentMethod method) =>
        method == PaymentMethod.Cash ? "Nakit" : "Kart";
}

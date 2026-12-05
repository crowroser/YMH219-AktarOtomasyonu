using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Dtos;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;
using DevExpress.XtraCharts;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Aktar.Win.Forms;

public class DashboardForm : BaseForm
{
    private readonly IDashboardService _dashboard;
    private readonly Label _todayRevenue;
    private readonly Label _todaySales;
    private readonly Label _lowStock;
    private readonly Label _activeProducts;
    private readonly ChartControl _chart;
    private readonly GridControl _grid;

    public DashboardForm(IDashboardService dashboard)
    {
        _dashboard = dashboard;

        Text = "Panel";
        Status("Panel");

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(12)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var stats = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1
        };
        for (var i = 0; i < 4; i++)
            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        _todayRevenue = AddStat(stats, 0, "Bugünkü ciro", Color.FromArgb(46, 125, 50));
        _todaySales = AddStat(stats, 1, "Bugünkü satış", Color.FromArgb(25, 118, 210));
        _lowStock = AddStat(stats, 2, "Kritik stok", Color.FromArgb(198, 40, 40));
        _activeProducts = AddStat(stats, 3, "Aktif ürün", Color.FromArgb(106, 27, 154));
        root.Controls.Add(stats, 0, 0);

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        _chart = new ChartControl { Dock = DockStyle.Fill };
        var series = new Series("Ciro", ViewType.Bar)
        {
            ArgumentDataMember = nameof(DailySalesPoint.Date),
            ArgumentScaleType = ScaleType.DateTime
        };
        series.ValueDataMembers.AddRange(nameof(DailySalesPoint.Revenue));
        _chart.Series.Add(series);

        if (_chart.Diagram is XYDiagram diagram)
        {
            diagram.AxisX.Label.TextPattern = "{A:dd.MM}";
            diagram.AxisY.Label.TextPattern = "{V:0}";
        }

        var chartPanel = new GroupBox { Text = "Son 7 gün ciro", Dock = DockStyle.Fill, Padding = new Padding(8) };
        chartPanel.Controls.Add(_chart);

        _grid = UiHelper.Grid(out _);
        var gridPanel = new GroupBox { Text = "En çok satan ürünler (30 gün)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        gridPanel.Controls.Add(_grid);

        content.Controls.Add(chartPanel, 0, 0);
        content.Controls.Add(gridPanel, 1, 0);
        root.Controls.Add(content, 0, 1);

        Controls.Add(root);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Run(LoadAsync);
    }

    private async Task LoadAsync()
    {
        var summary = await _dashboard.GetSummaryAsync();

        _todayRevenue.Text = $"{summary.TodayRevenue:N2} TL";
        _todaySales.Text = summary.TodaySaleCount.ToString();
        _lowStock.Text = summary.LowStockCount.ToString();
        _activeProducts.Text = summary.ActiveProductCount.ToString();

        _chart.DataSource = summary.Last7Days;
        UiHelper.Bind(_grid, summary.TopProducts.Select(p => new
        {
            Ürün = p.ProductName,
            Miktar = p.Quantity,
            Ciro = p.Revenue
        }).ToList());
    }

    private static Label AddStat(TableLayoutPanel table, int column, string title, Color color)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12)
        };

        var value = new Label
        {
            Text = "—",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = color,
            TextAlign = ContentAlignment.MiddleLeft
        };
        card.Controls.Add(value);
        card.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 24,
            ForeColor = Color.DimGray
        });

        table.Controls.Add(card, column, 0);
        return value;
    }
}

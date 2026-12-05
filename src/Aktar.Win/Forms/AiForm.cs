using System.Drawing;
using System.Windows.Forms;
using Aktar.Core.Interfaces;
using Aktar.Win.Ui;

namespace Aktar.Win.Forms;

public class AiForm : BaseForm
{
    private readonly IAiAdvisor _ai;
    private readonly ISalesForecastService _forecast;
    private readonly MemoEdit _question = UiHelper.Memo("Bu ay en çok satan üç ürün hangisi?", 110);
    private readonly MemoEdit _answer = UiHelper.Memo(null, 200);
    private readonly Label _status = new() { AutoSize = true, ForeColor = Color.DimGray };
    private readonly SimpleButton _askButton;
    private readonly SimpleButton _forecastButton;

    public AiForm(IAiAdvisor ai, ISalesForecastService forecast)
    {
        _ai = ai;
        _forecast = forecast;

        Text = "Yapay Zekâ";
        Status("Yapay Zekâ");

        var questionPanel = new GroupBox { Text = "Sorunuz", Dock = DockStyle.Fill, Padding = new Padding(10) };
        questionPanel.Controls.Add(_question);

        var answerPanel = new GroupBox { Text = "Yanıt", Dock = DockStyle.Fill, Padding = new Padding(10) };
        answerPanel.Controls.Add(_answer);

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(4, 8, 4, 4) };
        _askButton = UiHelper.Button("Sor", async (_, _) => await AskAsync(), 90);
        _forecastButton = UiHelper.Button("Satış Tahmini", async (_, _) => await ForecastAsync(), 120);
        toolbar.Controls.Add(_askButton);
        toolbar.Controls.Add(_forecastButton);
        toolbar.Controls.Add(_status);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(questionPanel, 0, 0);
        root.Controls.Add(toolbar, 0, 1);
        root.Controls.Add(answerPanel, 0, 2);

        Controls.Add(root);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _status.Text = _ai.IsConfigured
            ? "API anahtarı tanımlı. Bulut asistanı kullanılabilir."
            : "API anahtarı tanımlı değil (AI_API_KEY). ML.NET tahmini yine çalışır.";
    }

    private async Task AskAsync()
    {
        if (!_ai.IsConfigured)
        {
            UiHelper.Info(this,
                "Bulut asistanı için AI_API_KEY ortam değişkeni tanımlanmalı.\n" +
                "Örnek: setx AI_API_KEY \"...\"\n\n" +
                "Anahtar repoya yazılmaz. ML.NET satış tahmini anahtarsız çalışır.");
            return;
        }

        _askButton.Enabled = false;
        try
        {
            var result = await _ai.AskAsync(_question.Text);
            _answer.Text = result.Success ? result.Text : $"Hata: {result.Error}";
        }
        finally
        {
            _askButton.Enabled = true;
        }
    }

    private async Task ForecastAsync()
    {
        _forecastButton.Enabled = false;
        try
        {
            var forecast = await _forecast.ForecastNextDayAsync();
            _answer.Text = forecast.HasEnoughData
                ? $"{forecast.ForDate:dd.MM.yyyy} için tahmini ciro: {forecast.PredictedRevenue:N2} TL\n\n{forecast.Message}"
                : forecast.Message;
        }
        finally
        {
            _forecastButton.Enabled = true;
        }
    }
}

using System.Text;
using System.Text.Json;
using Aktar.Core.Dtos;
using Aktar.Core.Interfaces;

namespace Aktar.Business.Services;

/// <summary>
/// OpenAI uyumlu bir sohbet API'sine bağlanan opsiyonel asistan.
/// Anahtar ortam değişkeninden okunur; repoya yazılmaz.
/// </summary>
public class AiAdvisor : IAiAdvisor
{
    private const string SystemPrompt =
        "Sen bir aktar (baharat ve bitki dükkânı) işletmesine yardımcı olan bir asistansın. " +
        "Yanıtlarını Türkçe ve kısa ver. Yalnızca satış, stok, ürün ve rapor sorularına cevap ver. " +
        "Tıbbi tavsiye verme; sağlık sorusunda 'bu bilgi tıbbi tavsiye değildir, uzmana danışın' uyarısı ekle. " +
        "Verilmeyen bir veriyi uydurma.";

    private readonly HttpClient _httpClient;
    private readonly IDashboardService _dashboard;
    private readonly string? _apiKey;
    private readonly string _baseUrl;
    private readonly string _model;

    public AiAdvisor(HttpClient httpClient, IDashboardService dashboard)
    {
        _httpClient = httpClient;
        _dashboard = dashboard;
        _apiKey = Environment.GetEnvironmentVariable("AI_API_KEY")
                  ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")
                  ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        _baseUrl = (Environment.GetEnvironmentVariable("AI_BASE_URL") ?? "https://api.openai.com/v1").TrimEnd('/');
        _model = Environment.GetEnvironmentVariable("AI_MODEL") ?? "gpt-4o-mini";
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_apiKey);

    public async Task<AiAnswer> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
            return new AiAnswer(false, string.Empty, "Yapay zekâ anahtarı tanımlı değil. AI_API_KEY ortam değişkenini ayarlayın.");

        if (string.IsNullOrWhiteSpace(question))
            return new AiAnswer(false, string.Empty, "Soru boş olamaz.");

        try
        {
            var summary = await _dashboard.GetSummaryAsync(cancellationToken);
            var context = BuildContext(summary);

            var payload = new
            {
                model = _model,
                temperature = 0.3,
                messages = new object[]
                {
                    new { role = "system", content = SystemPrompt + "\n\nDükkân özeti:\n" + context },
                    new { role = "user", content = question.Trim() }
                }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/chat/completions");
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
            request.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                return new AiAnswer(false, string.Empty,
                    $"Sağlayıcı hatası ({(int)response.StatusCode}): {Truncate(body, 300)}");

            using var document = JsonDocument.Parse(body);
            var text = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return new AiAnswer(true, string.IsNullOrWhiteSpace(text) ? "Boş yanıt geldi." : text.Trim());
        }
        catch (OperationCanceledException)
        {
            return new AiAnswer(false, string.Empty, "İstek zaman aşımına uğradı.");
        }
        catch (HttpRequestException ex)
        {
            return new AiAnswer(false, string.Empty, $"Bağlantı hatası: {ex.Message}");
        }
        catch (Exception ex)
        {
            return new AiAnswer(false, string.Empty, $"Beklenmeyen hata: {ex.Message}");
        }
    }

    private static string BuildContext(DashboardSummary summary)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Bugünkü ciro: {summary.TodayRevenue:0.00} TL");
        builder.AppendLine($"Bugünkü satış sayısı: {summary.TodaySaleCount}");
        builder.AppendLine($"Kritik stoktaki ürün sayısı: {summary.LowStockCount}");
        builder.AppendLine($"Aktif ürün sayısı: {summary.ActiveProductCount}");
        builder.AppendLine("Son 30 günün en çok satanları:");

        foreach (var product in summary.TopProducts)
            builder.AppendLine($"- {product.ProductName}: {product.Quantity:0.###} birim, {product.Revenue:0.00} TL");

        if (summary.Last7Days.Count > 0)
        {
            builder.AppendLine("Son 7 gün ciro:");
            foreach (var day in summary.Last7Days)
                builder.AppendLine($"- {day.Date:dd.MM.yyyy}: {day.Revenue:0.00} TL");
        }

        return builder.ToString();
    }

    private static string Truncate(string value, int length) =>
        value.Length <= length ? value : value[..length] + "...";
}

#region
using System.Text.Json;
using System.Text.Json.Serialization;
#endregion

namespace StockViewer.Data;

public class PriceLoader
{
    #region singleton
    private static readonly Lazy<PriceLoader> _instance = new(() => new PriceLoader());

    public static PriceLoader Instance => _instance.Value;

    private PriceLoader()
    {
        _httpClient = new HttpClient();
    }
    #endregion

    public record PollingResponse(
        [property: JsonPropertyName("datas")] List<PollingData> Datas
    );

    public record PollingData(
        [property: JsonPropertyName("itemCode")]
        string ItemCode,
        [property: JsonPropertyName("closePrice")]
        string ClosePrice,
        [property: JsonPropertyName("overMarketPriceInfo")]
        OverMarketPriceInfo? OverMarketPriceInfo
    );

    public record OverMarketPriceInfo(
        [property: JsonPropertyName("overPrice")]
        string OverPrice
    );

    private readonly HttpClient _httpClient;

    public async Task<Dictionary<string, decimal>> GetPricesBatchAsync(IEnumerable<string> tickers)
    {
        // 1. 유효한 티커만 추출 및 중복 제거 (방어적 코드)
        var uniqueTickers = tickers
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .ToList();

        if (uniqueTickers.Count == 0) return new Dictionary<string, decimal>();

        // 2. 비동기 Task 리스트 생성 (JS의 map + UrlFetchApp.fetchAll 역할)
        var tasks = uniqueTickers.Select(async ticker =>
        {
            var price = await FetchTargetPriceAsync(ticker);
            return new { Ticker = ticker, Price = price };
        });

        // 3. Task.WhenAll을 통한 Non-blocking 병렬 실행
        var results = await Task.WhenAll(tasks);

        // 4. 결과를 Dictionary로 매핑하여 반환
        return results.ToDictionary(x => x.Ticker, x => x.Price ?? 0);
    }

    /// <summary>
    /// 단일 티커에 대한 API 호출 및 파싱 로직 (시간외 가격 우선, 없으면 종가)
    /// </summary>
    private async Task<decimal?> FetchTargetPriceAsync(string ticker)
    {
        var url = $"https://stock.naver.com/api/polling/domestic/stock?itemCodes={ticker}";

        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            // 스트림 기반 역직렬화로 메모리 할당 최소화
            await using var responseStream = await response.Content.ReadAsStreamAsync();
            var pollingResult = await JsonSerializer.DeserializeAsync<PollingResponse>(responseStream);

            var data = pollingResult?.Datas?.FirstOrDefault();
            if (data is null) return null;

            // 핵심 로직: Null 조건부 연산자(?.)와 Null 병합 연산자(??)를 활용한 우아한 폴백(Fallback) 처리
            // overPrice가 null이거나 비어있으면 closePrice를 할당합니다.
            var targetPriceStr = data.OverMarketPriceInfo?.OverPrice ?? data.ClosePrice;

            if (string.IsNullOrWhiteSpace(targetPriceStr)) return null;

            // "209,500" 형태의 문자열에서 콤마 제거 후 int 파싱
            if (int.TryParse(targetPriceStr.Replace(",", ""), out var parsedPrice))
                return parsedPrice;
        }
        catch (HttpRequestException)
        {
            // 네트워크 오류 처리 로직 (예: _logger.LogError(...))
        }
        catch (JsonException)
        {
            // JSON 파싱 오류 처리 로직
        }

        return null;
    }
}
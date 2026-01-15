using System.Globalization;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;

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

    private readonly HttpClient _httpClient;

    public async Task<long> Load(string stockCode)
    {
        try
        {
            string url = $"https://stock.mk.co.kr/search/list?search_string={stockCode}";
            string html = await _httpClient.GetStringAsync(url);
            var text = Regex.Match(html, @"<span class=""price"">(?<price>[\d,]+)</span>").Groups["price"].Value;
            return long.Parse(text, NumberStyles.Any);
        }
        catch (Exception ex)
        {
            return -1; // 데이터 없음
        }
    }
}
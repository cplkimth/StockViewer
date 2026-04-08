using System.Diagnostics;
using StockViewer.Data;

namespace StockViewer.TestClient;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var prices = await PriceLoader.Instance.GetPricesBatchAsync(["005930", "000660", "035420"]);
        foreach (var price in prices)
        {
            Console.WriteLine($"{price.Key} : {price.Value:N0}");
        }
    }
}
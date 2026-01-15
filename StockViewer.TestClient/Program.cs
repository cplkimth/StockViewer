using System.Diagnostics;
using StockViewer.Data;

namespace StockViewer.TestClient;

internal class Program
{
    private static async Task Main(string[] args)
    {
        long price = await PriceLoader.Instance.Load("0043Y0");
        Console.WriteLine(price);
    }
}
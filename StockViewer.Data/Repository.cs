namespace StockViewer.Data;

public class Repository
{
    #region singleton
    private static Repository _instance;

    public static Repository Instance => _instance;

    private Repository()
    {
    }
    #endregion

    public static readonly string FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), FileName);
    public const string FileName = "StockViewer.xlsx";

    public static bool Load()
    {
        if (File.Exists(FilePath))
            return false;

        _instance = new();

        return true;
    }
}
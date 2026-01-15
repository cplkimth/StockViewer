using DevExpress.XtraEditors;
using DevExpress.XtraWaitForm;
using System.Runtime.InteropServices;

namespace StockViewer;

internal static class Program
{
    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern int AllocConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern int FreeConsole();

    public static bool IsRunTime { get; private set; }

    [STAThread]
    private static void Main(string[] args)
    {
        IsRunTime = true;

#if DEBUG
#else
        AppDomain.CurrentDomain.UnhandledException += ExceptionExtension.UnhandledException_Occurred;
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
#endif
        ApplicationConfiguration.Initialize();

        Application.Run(MainForm.Instance);

        if (args.Length == 0)
            FreeConsole();
    }

    public static void ReportException(Exception ex)
    {
            XtraMessageBox.Show($"예외가 발생했습니다.\r\n{ex.Message}");
    }
}
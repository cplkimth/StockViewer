#region
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using StockViewer.Data;
#endregion

namespace StockViewer;

public partial class MainForm : RibbonForm
{
    #region singleton
    private static readonly Lazy<MainForm> _instance = new(() => new MainForm());

    public static MainForm Instance => _instance.Value;

    private MainForm()
    {
        InitializeComponent();
    }
    #endregion

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        if (DesignMode || Program.IsRunTime == false)
            return;

        if (Repository.Load() == false)
        {
            XtraMessageBox.Show($"바탕화면에 {Repository.FileName} 파일이 없습니다. 프로그램을 종료합니다.");
            Application.Exit();
        }
    }
}
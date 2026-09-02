namespace Ceremony.Domain.Reports;

/// <summary>
/// 一台印表機的列印位置校正值（mm）——業界做精密套印的標準零件。
/// </summary>
/// <remarks>
/// <para>
/// <b>為什麼一定要有這個東西</b>：機械進紙有 ±1~2mm 的個體差異，這是物理事實，任何軟體都消不掉。
/// 做發票／支票／標籤的商業軟體一律的解法是同一個：印一張校正頁、讓現場量出偏差、存成
/// <b>每台印表機一組</b>。沒有這一層，偏差就只能被硬編進版面常數
/// （本專案的 <c>TabletRenderer.GlobalShiftX</c>、<c>DataCardRenderer.FrameShiftX</c> 就是這樣長出來的），
/// 而那等於把座標綁死在某一台機器上——換一台又得重調一次。
/// </para>
/// <para>
/// <b>⚠️ 這不是「列印縮放選項」的後門。</b> v2.3.7／v2.3.8 那三個軸
/// （margins／scaleFactor／pageSize）是**每次列印**、**每個人**都能改的送印參數，代價是整份座標表作廢。
/// 這裡的東西性質完全不同，三條界線一條都不能鬆：
/// <list type="number">
/// <item><b>只有位移，沒有縮放。</b> 縮放由 <see cref="PrintScalePolicy.ScaleMode.ActualSize"/> 固定成 1:1。</item>
/// <item><b>每台印表機一組，不是每份報表一組。</b> 一個常數若對所有報表一致地生效，它才屬於這一層；
/// 只對單一報表生效的偏差是版面問題，要回 renderer 修。</item>
/// <item><b>設定一次，不是每次列印調。</b> 入口是「列印校正」那一頁，不是列印對話框旁邊的旋鈕。</item>
/// </list>
/// </para>
/// </remarks>
public readonly record struct PrintCalibration(double DxMm, double DyMm)
{
    /// <summary>沒有校正。</summary>
    public static readonly PrintCalibration None = default;

    /// <summary>
    /// 單軸上限（mm）。
    /// </summary>
    /// <remarks>
    /// 10mm 是刻意訂得小的：機械進紙誤差的量級是 1~2mm，需要超過 10mm 才對得準，代表問題不在校正層
    /// （多半是選錯紙或版面本身錯了），這時放行只會讓真正的病因更晚被發現。
    /// </remarks>
    public const double LimitMm = 10.0;

    public bool IsZero => DxMm == 0 && DyMm == 0;

    /// <summary>夾進合法範圍；NaN／Infinity 一律當成 0。</summary>
    /// <remarks>
    /// 回 0 而不是丟例外：校正檔是現場可能手改的 JSON，一個打錯的數字不該讓整條列印路徑失敗。
    /// </remarks>
    public PrintCalibration Clamped() => new(Clamp(DxMm), Clamp(DyMm));

    private static double Clamp(double v) =>
        double.IsFinite(v) ? Math.Clamp(v, -LimitMm, LimitMm) : 0;

    public override string ToString() => $"{DxMm:0.##},{DyMm:0.##}mm";
}

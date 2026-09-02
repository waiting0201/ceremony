using Ceremony.Domain.Reports;
using Ceremony.PrintSim;
using SkiaSharp;

// ─────────────────────────────────────────────────────────────────────────────
// 送印套版模擬 —— 「不必印出來，就看得到紙上會長什麼樣」
//
// 為什麼需要它：既有的 debugOverlay 把樣板疊在 **PDF 內容**上，驗的是座標表那一層
//（欄位有沒有落在預印格子裡）。但 B9 壞掉的是**送印通道**那一層——同一份正確的 PDF，
// 經過「選什麼紙 / 轉不轉向 / fit 到哪個基準」之後才變成紙上的墨。那一層在 debugOverlay
// 裡完全看不見，因為它發生在 PDF 產出**之後**。
//
// 這支工具補的就是那一層：吃同一份 PDF，用**正式送印用的那一份 PrintScalePolicy**
// 算出目標矩形與旋轉，畫到一張「實體紙」大小的畫布上，再把樣板掃描件墊在底下。
//
// ⚠️ 它**不能**取代實體套印驗收（A1~A10）。理由兩條，兩條都要記得：
//   ① 樣板掃描件的尺寸只準到約 ±0.3~2%（見輸出的「樣板尺寸落差」一行），
//      在薦牌上就是 2~5mm ⇒ 只抓得到**粗誤**（方向錯、整份縮小、欄位落在完全錯的格子）。
//   ② 真實印表機的可列印區、機械進紙誤差，這裡是**假的**（合成 profile）。
// 它的定位是「把六報表對照組裡『一眼就看得出來』的那一半搬到辦公室做」，不是驗收本身。
// ─────────────────────────────────────────────────────────────────────────────

var opts = Args.Parse(args);
if (opts is null) { Args.PrintUsage(); return 1; }

if (!ReportPageSizes.TryGet(opts.Report, out var page))
{
    Console.Error.WriteLine($"未知的報表類型 '{opts.Report}'，可用：{string.Join(" / ", ReportPageSizes.All.Keys)}");
    return 1;
}

var profile = PrinterProfile.Find(opts.Profile);
if (profile is null)
{
    Console.Error.WriteLine($"未知的 profile '{opts.Profile}'，可用：");
    foreach (var p in PrinterProfile.All) Console.Error.WriteLine($"  {p.Name,-8} {p.Description}");
    return 1;
}

var metrics = profile.MetricsFor(page);
double pageWpt = PrintScalePolicy.CmToPoints(page.WidthCm);
double pageHpt = PrintScalePolicy.CmToPoints(page.HeightCm);

// ⚠️ 這一行是整支工具的重點：目標矩形來自**正式送印的那一份程式碼**。
// 預設是 ActualSize（1:1），與 helper 的預設一致——模擬要模擬的是**現在會印出來的東西**。
var mode = opts.Scale switch
{
    "fit" => PrintScalePolicy.ScaleMode.Fit,
    "fitphysical" => PrintScalePolicy.ScaleMode.FitPhysical,
    "stretch" => PrintScalePolicy.ScaleMode.StretchPhysical,
    _ => PrintScalePolicy.ScaleMode.ActualSize,
};
var dest = PrintScalePolicy.Compute(pageWpt, pageHpt, metrics, mode, new PrintCalibration(opts.CalDxMm, opts.CalDyMm));

// --legacy 重現 2026-09-02 之前的行為（fit ＋ rotate 寫死 0），用來看修正前後的差別。
if (opts.Legacy) dest = Legacy.ComputeWithoutRotation(pageWpt, pageHpt, metrics);

if (dest.IsEmpty) { Console.Error.WriteLine("算不出目標矩形"); return 1; }

// ── 1. 把報表 PDF 光柵化（poppler 的 pdftoppm；macOS 用 brew install poppler） ──
var pageImage = Raster.FromPdf(opts.PdfPath, opts.Dpi, opts.Page);
if (pageImage is null) return 1;

// ── 2. 合成到一張「實體紙」大小的畫布 ──
using var surface = SKSurface.Create(new SKImageInfo(metrics.PhysicalWidthPx, metrics.PhysicalHeightPx));
var canvas = surface.Canvas;
canvas.Clear(SKColors.White);

var (paperWcm, paperHcm) = profile.PaperFor(page);
string? templateNote = Composite.DrawTemplate(canvas, opts.Report, metrics, paperWcm, paperHcm, opts.TemplateRotate);
Composite.DrawPage(canvas, pageImage, dest, metrics);
Composite.DrawGuides(canvas, metrics, dest);

using var snapshot = surface.Snapshot();
using var data = snapshot.Encode(SKEncodedImageFormat.Png, 90);
using (var fs = File.Create(opts.OutPath)) data.SaveTo(fs);

// ── 3. 數字報告 ──
double scalePct = PrintScalePolicy.ScalePercent(pageWpt, pageHpt, metrics, dest);
double PxToCmX(double px) => px / metrics.DpiX * 2.54;
double PxToCmY(double px) => px / metrics.DpiY * 2.54;

Console.WriteLine($"報表      : {opts.Report}  內容 {page.WidthCm}×{page.HeightCm}cm（表單「{page.FormName}」）");
Console.WriteLine($"印表機    : {profile.Name} —— {profile.Description}");
Console.WriteLine($"驅動的紙  : {paperWcm}×{paperHcm}cm @ {metrics.DpiX}dpi"
                  + $"  可列印 {metrics.PrintableWidthPx}×{metrics.PrintableHeightPx}px"
                  + $"  邊界 {metrics.OffsetXPx}px（{PxToCmX(metrics.OffsetXPx) * 10:0.0}mm）");
Console.WriteLine($"縮放模式  : {(opts.Legacy ? "legacy（fit + rotate 寫死 0，2026-09-02 之前）" : mode.ToString())}"
                  + (opts.CalDxMm != 0 || opts.CalDyMm != 0 ? $"　校正 {opts.CalDxMm}x{opts.CalDyMm}mm" : ""));
Console.WriteLine($"目標矩形  : {dest.X},{dest.Y} {dest.Width}×{dest.Height}px  rotate={dest.Rotate}");
Console.WriteLine($"縮放      : {scalePct}%   ← 正常應接近 100");
if (templateNote is not null) Console.WriteLine($"樣板      : {templateNote}");
Console.WriteLine($"怎麼讀    : {Composite.HowToRead(opts.Report)}");

var ink = Composite.InkBounds(pageImage);
if (ink is { } b)
{
    // 墨跡在紙上的實際落點（cm，從紙的左上角量）。旋轉時 PDF 的 x/y 會換軸。
    double sx = (double)dest.Width / (dest.Rotate == 1 ? pageImage.Height : pageImage.Width);
    double sy = (double)dest.Height / (dest.Rotate == 1 ? pageImage.Width : pageImage.Height);

    var (inkX, inkY, inkW, inkH) = dest.Rotate == 1
        // 順時針 90°：PDF 的左上角落到紙上的右上角 ⇒ x 由 bottom 推、y 由 left 推。
        ? (dest.X + dest.Width - b.Bottom * sx, dest.Y + b.Left * sy, b.Height * sx, b.Width * sy)
        : (dest.X + b.Left * sx, dest.Y + b.Top * sy, b.Width * sx, b.Height * sy);

    // DC 座標 → 紙面座標（紙的左上角是 0,0）。
    double leftCm = PxToCmX(inkX + metrics.OffsetXPx);
    double topCm = PxToCmY(inkY + metrics.OffsetYPx);
    double rightCm = PxToCmX(metrics.PhysicalWidthPx - (inkX + inkW + metrics.OffsetXPx));
    double bottomCm = PxToCmY(metrics.PhysicalHeightPx - (inkY + inkH + metrics.OffsetYPx));

    Console.WriteLine($"墨跡尺寸  : {PxToCmX(inkW):0.00}×{PxToCmY(inkH):0.00}cm");
    Console.WriteLine($"離紙緣    : 左 {leftCm:0.00}　上 {topCm:0.00}　右 {rightCm:0.00}　下 {bottomCm:0.00}　(cm)");

    // ⚠️ 這一格是換成 1:1 之後**新出現**的風險。fit 會把內容整體往中心縮
    //（薦牌 92.7% ⇒ 離紙緣憑空多出約 0.4cm），那是一層沒有人設計過、也沒有人知道存在的安全邊界。
    // 1:1 把它拿掉了 ⇒ 座標表裡「離紙緣 0.5cm」這種原本安全的值，現在真的只有 0.5cm。
    double marginCm = PxToCmX(metrics.OffsetXPx);
    var tight = new List<string>();
    if (leftCm < marginCm) tight.Add($"左 {leftCm:0.00}");
    if (topCm < PxToCmY(metrics.OffsetYPx)) tight.Add($"上 {topCm:0.00}");
    if (rightCm < marginCm) tight.Add($"右 {rightCm:0.00}");
    if (bottomCm < PxToCmY(metrics.OffsetYPx)) tight.Add($"下 {bottomCm:0.00}");

    if (tight.Count > 0)
        Console.WriteLine($"🔴 墨跡落進不可列印邊界（{marginCm:0.00}cm）內：{string.Join("、", tight)} ⇒ 這幾邊會被裁掉");
    else if (Math.Min(Math.Min(leftCm, rightCm), Math.Min(topCm, bottomCm)) < marginCm + 0.15)
        Console.WriteLine($"⚠️  墨跡距不可列印邊界（{marginCm:0.00}cm）不到 1.5mm —— 換一台邊界大一點的印表機就會被裁掉");
}
Console.WriteLine($"輸出      : {opts.OutPath}");

if (scalePct is > 0 and < 95)
    Console.WriteLine($"⚠️  縮放只有 {scalePct}% —— 套印在預印紙上時這一定對不準。先查 rotate 與「驅動的紙」兩行。");

var paperMatch = ReportPageSizes.MatchPaper(page, paperWcm * 10, paperHcm * 10);
if (paperMatch == ReportPageSizes.PaperMatch.Mismatch)
    Console.WriteLine("⚠️  驅動的紙不是這份報表要的紙 —— 1:1 之下這會整份印在錯的位置（沒有 fit 幫忙縮進紙裡）。");

return 0;

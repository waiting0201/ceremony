using System.Reflection;
using Ceremony.Domain.Reports;
using Ceremony.Domain.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Ceremony.Infrastructure.Reporting;

/// <summary>
/// 普桌 PDF — 對齊 tmpWorship*.rdlc 6 變體（各變體有各自的姓名座標排版）。
/// </summary>
/// <remarks>
/// 頁面兩種（<see cref="WorshipSheet"/>）：10.5×15cm 單張，或 A4 21×29.7 給驅動 4 合 1；含 worship2 背景紋飾圖（6 變體共用同一張，見 positions §EmbeddedImage）。
/// 變體排版（座標權威：docs/blueprints/printing-reports-positions.md §14–19；客戶樣張 reference/普桌.jpg 佐證）：
/// One 單欄置中、Two 右①左②、Three 上①下右②下左③（三角）、Four 2×2、Five 上 2 下 3、Base 2×3 矩陣。
/// 姓名為直書：顯式每字一行（VerticalText.Stack，免 QuestPDF 窄欄靜默丟字）+ 整組統一字級
/// （VerticalText.GroupFontPt 守住格高，滿足「各容納5個字」需求）+ 同欄上下排間補全形空格
/// （VerticalText.WithBottomGap，2026-07-04 使用者定案）。
/// </remarks>
public sealed class WorshipRenderer
{
    private const string FontFamily = "BiauKai";
    private const double PointsPerCm = 28.3464567;

    // 紙張尺寸須與 Ceremony.Domain.Reports.ReportPageSizes 一致（ReportPageSizeConsistencyTests 鎖住）：
    // 半張版 ＝ ["worship"]、A4 版 ＝ ["worshipa4"]。兩種紙並存的理由見 WorshipSheet。
    // 2026-09-04 使用者指定：實體普桌紋飾紙是 **10.5×15cm**，不是 RDLC 的 A4 21×29.6。
    internal const double PageWidthCm = 10.5;
    internal const double PageHeightCm = 15.0;

    // 2026-12-03（v2.7.3）：A4 版給「驅動 4 合 1 批次印在 A4 上再裁」用。高 29.7 ＝ 標準 A4
    // （RDLC 原 29.6），讓自動選紙命中驅動內建的 A4；內容靠上不置中 ＝ v2.7.0 以前印出來的位置。
    internal const double A4PageWidthCm = 21.0;
    internal const double A4PageHeightCm = 29.7;

    // ── 設計座標系 → 實體紙的仿射映射（2026-09-04）──
    //
    // 本檔**所有座標字面值仍是 RDLC 的 A4 設計值**（positions §14–§19 的座標表因此沒有作廢，
    // 只是多了一層換算），縮放在最後一步 DrawName/DrawNumber/背景圖三個出口統一套用。
    // 為什麼這樣做而不是把 20 幾個字面值各乘 0.5：
    //   (1) 座標表與 code 仍逐行對得起來，日後回頭查客訴沿革不必先做心算
    //   (2) 要回調或改縮放方式只動 Scale / OffsetYCm 兩個常數，不是散在 20 幾處
    //   (3) 同型前例＝ WorshipCardRenderer 的 MapTop/MapLeft（它也是保留原始字面值過映射）
    //   (4) 2026-12-03 起它還換來一件事：A4 版只是 Scale=1／Offset=0 的同一份程式，兩種紙不會分岔
    //
    // **等比**（Sx = Sy = 0.5）而不是分軸拉滿：葫蘆背景是圖，非等比會把它拉變形。
    // 21→10.5 恰好 0.5；29.6×0.5 ＝ 14.8 比紙短 0.2cm，那 0.2 平分成上下各 0.1（OffsetYCm）
    // ＝ 垂直置中，也就是 v2.7.0 之前 fit-to-printable-area 在這張紙上的行為。
    internal const double DesignWidthCm = 21.0;
    internal const double DesignHeightCm = 29.6;

    /// <summary>半張版：設計座標（A4）→ 實體紙的等比縮放倍率。</summary>
    internal const double Scale = PageWidthCm / DesignWidthCm;                        // 0.5

    /// <summary>半張版：等比縮放後上下各留的空白（cm）——把 14.8 的內容垂直置中在 15.0 的紙上。</summary>
    internal const double OffsetYCm = (PageHeightCm - DesignHeightCm * Scale) / 2;    // 0.1

    /// <summary>一種紙的頁面尺寸與「設計座標 → 實體紙」映射。</summary>
    internal readonly record struct SheetGeometry(double PageWidthCm, double PageHeightCm, double Scale, double OffsetYCm)
    {
        public double MapX(double designX) => designX * Scale;

        public double MapY(double designY) => designY * Scale + OffsetYCm;
    }

    internal static SheetGeometry GeometryOf(WorshipSheet sheet) => sheet switch
    {
        WorshipSheet.A4 => new(A4PageWidthCm, A4PageHeightCm, 1.0, 0.0),
        _ => new(PageWidthCm, PageHeightCm, Scale, OffsetYCm),
    };

    // RDLC 姓名格高（cm）。2cm 字變體（Base/Four/Five）與 3cm 字變體（One/Two/Three）各自的格高。
    private const double SlotH = 10.21125;      // 2×3 矩陣 / 2×2 / 上2下3 的每格高

    /// <summary>4~6 位陽上（Four/Five/Base）的**固定**字級（cm）——不因字數縮小，見 DrawLivingNames。</summary>
    /// <remarks>要整組調大小只動這一個常數；<see cref="SlotH"/> 自此只剩「格高／欄位語意」，不再節制字級。</remarks>
    internal const double LivingMatrixFontCm = 2.0;
    private const double OneColH = 18.65146;    // One 與 Three 主欄（單欄長格）
    private const double TwoColH = 17.56667;    // Two 雙欄
    private const double ThreeLowerH = 10.95208; // Three 下排兩格

    // worship2.png 背景圖（EmbeddedResource）只載一次；座標精確到小數 5 位（positions §14，不可四捨五入）。
    private static readonly byte[] BackgroundImage = LoadBackground();

    public byte[] Render(WorshipData data, WorshipSheet sheet = WorshipSheet.HalfSheet)
    {
        var g = GeometryOf(sheet);
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size((float)g.PageWidthCm, (float)g.PageHeightCm, Unit.Centimetre);
                page.Margin(0);
                page.DefaultTextStyle(t => t.FontFamily(FontFamily).FontColor(Colors.Black));

                page.Content().Layers(layers =>
                {
                    layers.PrimaryLayer().Background("#FFFFFF");

                    // worship2 背景紋飾（文字層之下）：Top 0.26141, Left 0.42, W 20.04729, H 28.88438, FitProportional
                    // （設計值；實體落點過 MapX/MapY ＋ Scale，見上方映射說明）
                    layers.Layer()
                        .TranslateX((float)g.MapX(0.42), Unit.Centimetre)
                        .TranslateY((float)g.MapY(0.26141), Unit.Centimetre)
                        .Width((float)g.MapX(20.04729), Unit.Centimetre)
                        .Height((float)(28.88438 * g.Scale), Unit.Centimetre)
                        .Image(BackgroundImage).FitArea();

                    // Number 2cm Bold Center (Top 4.474, Left 5.5875) — 6 變體共用
                    DrawNumber(layers, g, 4.474, 5.5875, 8.903, 2.0 * PointsPerCm, data.Number);

                    DrawLivingNames(layers, g, data);
                });
            });
        }).GeneratePdf();
    }

    /// <summary>
    /// 陽上姓名 6 變體。1~3 位（3cm 字）仍會依格高縮字；**4~6 位（2cm 字）字級固定不縮**。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 2026-09-04 客訴「普桌名字 5 位與 6 位的字體放大，與 4 位時一樣大」。根因：Four/Five/Base
    /// 三個變體本來都走 <see cref="VerticalText.GroupFontPt"/>，字級 ＝ min(2cm, 格高 <see cref="SlotH"/>
    /// 10.21125 ÷ 最長那欄的列數)，而**整組共用同一個字級**。列數 ≤5 時（4 字名＋1 格間距）
    /// 10.21125/5 ＝ 2.04cm 仍 ≥ 2cm ⇒ 不縮；一旦有人是 5 字名（＋間距＝6 列）就掉到 1.70cm，
    /// **整組一起變小**。位數越多越容易踩到那一個長名字，所以現場看到的就是「5、6 位比 4 位小」。
    /// </para>
    /// <para>
    /// 處置與薦牌往者 2026-08-14 那次同型（<see cref="VerticalText.MatrixLayoutNoShrink"/> 的理由）：
    /// 2cm 的三個變體一律固定字級。**Four 一起固定**是刻意的——只改 5/6 位會讓「4 位遇到長名字時
    /// 反而比 5 位小」，與使用者要的「都一樣大」相反。1~3 位（3cm 字、格高不同）不在本次範圍。
    /// </para>
    /// <para>
    /// ⚠️ 代價（同薦牌，已量化，**不要比照修正回去**）：字級不再受格高節制。
    /// 5 字名恰好用滿 5×2＝10cm &lt; 格高 10.21125 ⇒ 需求「各容納 5 個字」完整成立；
    /// 6 字以上會越過下排起點 17.69931 疊到下排姓名上。<see cref="VerticalText.WithBottomGap"/>
    /// 補的那一列是**空白**，不影響 5 字的實際墨跡。
    /// </para>
    /// <para>
    /// ⚠️ 普桌資料卡（<c>WorshipCardRenderer</c>）**刻意不同步**：它的格高是仿射映射後的 4.79cm，
    /// 固定字級在 6 列時會直接壓到下排；本輪客訴也只針對普桌（現場回報資料卡兩張都沒問題）。
    /// </para>
    /// </remarks>
    private static void DrawLivingNames(LayersDescriptor layers, SheetGeometry g, WorshipData data)
    {
        var l = data.LivingNames;
        var pt3 = 3.0 * PointsPerCm;

        switch (data.Template)
        {
            case WorshipTemplate.One:
            {
                var f = VerticalText.GroupFontPt(pt3, (l[0], OneColH));
                DrawName(layers, g, 7.31167, 8.55021, f, l[0]);
                break;
            }
            case WorshipTemplate.Two:
            {
                var f = VerticalText.GroupFontPt(pt3, (l[0], TwoColH), (l[1], TwoColH));
                DrawName(layers, g, 7.31167, 10.34938, f, l[0]);
                DrawName(layers, g, 7.31167, 6.62188, f, l[1]);
                break;
            }
            case WorshipTemplate.Three:
            {
                // 三角排列：①主欄（8.55021）通過下排兩欄（12.10938 / 5.00792）之間，X 不重疊 → 不需上下排空格
                var f = VerticalText.GroupFontPt(pt3, (l[0], OneColH), (l[1], ThreeLowerH), (l[2], ThreeLowerH));
                DrawName(layers, g, 7.31167, 8.55021, f, l[0]);
                DrawName(layers, g, 14.47139, 12.10938, f, l[1]);
                DrawName(layers, g, 14.47139, 5.00792, f, l[2]);
                break;
            }
            case WorshipTemplate.Four:
            {
                // 2×2：上排右①左②、下排右③左④（同欄配對 0↔2、1↔3）
                var n0 = VerticalText.WithBottomGap(l[0], l[2]);
                var n1 = VerticalText.WithBottomGap(l[1], l[3]);
                var f = LivingMatrixFontCm * PointsPerCm;   // 2026-09-04：固定不縮，見 DrawLivingNames 註解
                DrawName(layers, g, 7.31167, 10.4575, f, n0);
                DrawName(layers, g, 7.31167, 7.26334, f, n1);
                DrawName(layers, g, 17.69931, 10.4575, f, l[2]);
                DrawName(layers, g, 17.69931, 7.26334, f, l[3]);
                break;
            }
            case WorshipTemplate.Five:
            {
                // 上 2 下 3：上下欄位 X 錯開（非正對），上排姓名的「正下方」取 X 範圍有重疊者
                // （① 10.14–12.34 疊 ③ 11.08–13.28 與 ④ 8.86–11.06；② 7.58–9.78 疊 ⑤ 6.63–8.83 與 ④）
                var n0 = VerticalText.WithBottomGap(l[0], FirstPresent(l[2], l[3]));
                var n1 = VerticalText.WithBottomGap(l[1], FirstPresent(l[4], l[3]));
                var f = LivingMatrixFontCm * PointsPerCm;   // 2026-09-04：固定不縮，見 DrawLivingNames 註解
                DrawName(layers, g, 7.31167, 10.14, f, n0);
                DrawName(layers, g, 7.31167, 7.5848, f, n1);
                DrawName(layers, g, 17.69931, 11.07715, f, l[2]);
                DrawName(layers, g, 17.69931, 8.86362, f, l[3]);
                DrawName(layers, g, 17.69931, 6.62834, f, l[4]);
                break;
            }
            default: // Base 2×3 矩陣：上排右→左①②③、下排右→左④⑤⑥（同欄配對 0↔3、1↔4、2↔5）
            {
                // 2026-07-18 客訴「六位的要靠右一點，比較置中」：RDLC 原值整組墨跡中心 9.8604，
                // 先 +0.1786 對齊葫蘆中軸 10.039。2026-07-21 客訴仍偏左，再 +0.461 對齊 A4 紙張
                // 實體中心 10.5cm（10.5−10.039）；6 欄 Left 累計自 RDLC +0.6396（positions §14）。
                var n0 = VerticalText.WithBottomGap(l[0], l[3]);
                var n1 = VerticalText.WithBottomGap(l[1], l[4]);
                var n2 = VerticalText.WithBottomGap(l[2], l[5]);
                var f = LivingMatrixFontCm * PointsPerCm;   // 2026-09-04：固定不縮，見 DrawLivingNames 註解
                DrawName(layers, g, 7.31167, 11.7321, f, n0);
                DrawName(layers, g, 7.31167, 9.46794, f, n1);
                DrawName(layers, g, 7.31167, 7.26794, f, n2);
                DrawName(layers, g, 17.69931, 11.71675, f, l[3]);
                DrawName(layers, g, 17.69931, 9.50322, f, l[4]);
                DrawName(layers, g, 17.69931, 7.26794, f, l[5]);
                break;
            }
        }
    }

    private static string? FirstPresent(string? a, string? b)
        => !string.IsNullOrWhiteSpace(a) ? a : b;

    private static byte[] LoadBackground()
    {
        var asm = Assembly.GetExecutingAssembly();
        var name = asm.GetManifestResourceNames().Single(n => n.EndsWith("worship2.png", StringComparison.Ordinal));
        using var stream = asm.GetManifestResourceStream(name)!;
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }

    /// <summary>橫書 Number（RDLC TextAlign=Center）。不用 .Height() 約束（避免行高超出被裁）；行高壓 1.0 倍。</summary>
    /// <remarks>參數一律是**設計座標（A4）**；縮放與位移在這裡統一套用（見 <see cref="Scale"/>）。</remarks>
    private static void DrawNumber(LayersDescriptor layers, SheetGeometry g, double top, double left, double width, double fontPt, string? text)
    {
        if (string.IsNullOrEmpty(text)) return;
        layers.Layer()
            .TranslateX((float)g.MapX(left), Unit.Centimetre)
            .TranslateY((float)g.MapY(top), Unit.Centimetre)
            .Width((float)g.MapX(width), Unit.Centimetre)
            .AlignCenter()
            .Text(text).FontSize((float)(fontPt * g.Scale)).FontFamily(FontFamily).LineHeight(1f).Bold();
    }

    /// <summary>直書姓名：顯式每字一行 + 不約束寬度（RDLC LivingName 無 TextAlign = 靠左，X 直接用 RDLC Left）。</summary>
    /// <remarks>
    /// 參數一律是**設計座標（A4）**與設計字級；縮放與位移在這裡統一套用（見 <see cref="Scale"/>）。
    /// 字級一起乘 <see cref="Scale"/> ⇒ 上游的 <c>GroupFontPt</c>／格高判斷全部留在設計座標系，
    /// 不必為了這次換紙改動任何排版邏輯（也就不會動到 §14–§19 的相對關係）。
    /// </remarks>
    private static void DrawName(LayersDescriptor layers, SheetGeometry g, double top, double left, double fontPt, string? name)
    {
        if (string.IsNullOrEmpty(name)) return;
        layers.Layer()
            .TranslateX((float)g.MapX(left), Unit.Centimetre)
            .TranslateY((float)g.MapY(top), Unit.Centimetre)
            .Text(VerticalText.Stack(name)).FontSize((float)(fontPt * g.Scale)).FontFamily(FontFamily).LineHeight(1f);
    }
}

public sealed record WorshipData(
    string Number,
    string?[] LivingNames,    // 6 元素
    WorshipTemplate Template);

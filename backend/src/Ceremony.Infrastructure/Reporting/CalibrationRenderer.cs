using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Ceremony.Infrastructure.Reporting;

/// <summary>
/// 列印校正頁（A4 直）——業界做精密套印的標準零件之一。
/// </summary>
/// <remarks>
/// <para>
/// <b>為什麼需要它</b>：1:1 送印（<c>PrintScalePolicy.ScaleMode.ActualSize</c>）把「縮放」這個變數
/// 消掉之後，剩下的偏差只有一種來源——**機械進紙的個體差異**（±1~2mm，物理事實，軟體消不掉）。
/// 做發票／支票／標籤的商業軟體一律用同一招處理：印一張帶已知座標的校正頁，讓現場量出偏差，
/// 存成每台印表機一組。沒有這一層，偏差就只能被硬編進版面常數
/// （<c>TabletRenderer.GlobalShiftX</c> 就是這樣長出來的），而那等於把座標綁死在某一台機器上。
/// </para>
/// <para>
/// <b>兩個十字是刻意的，這是整張紙最重要的設計。</b> 一個十字只能量出「位移」；
/// 兩個十字之間的距離能同時驗出「縮放」。現場最容易誤判的就是這兩者——
/// 位移可以用校正值修好，縮放**修不好**（那代表紙選錯了、或送印路徑又長出縮放軸），
/// 而兩者在紙上看起來都只是「印歪了」。把它做進紙面，現場一句話就答得出是哪一種。
/// </para>
/// <para>
/// 紙張刻意用 <b>A4</b>：它是每台驅動都內建的表單，自動選紙一定 <c>exact</c>
/// ⇒ 校正頁本身不會因為選錯紙而測到假的偏差。
/// </para>
/// </remarks>
public sealed class CalibrationRenderer
{
    private const string FontFamily = ReportFonts.Family;
    private const double PointsPerCm = 28.3464567;

    internal const double PageWidthCm = 21.0;
    internal const double PageHeightCm = 29.7;

    /// <summary>十字 A（量位移用）：離紙張左上角各 5.00cm。</summary>
    private const double AxCm = 5.0;
    private const double AyCm = 5.0;

    /// <summary>十字 B（與 A 的距離用來驗縮放）：與 A 相距 11.00 × 19.00cm。</summary>
    private const double BxCm = 16.0;
    private const double ByCm = 24.0;

    /// <summary>十字臂長（單邊）。</summary>
    private const double ArmCm = 2.0;

    private const string GridColor = "#C8C8C8";
    private const string MarkColor = "#000000";

    public byte[] Render()
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size((float)PageWidthCm, (float)PageHeightCm, Unit.Centimetre);
                page.Margin(0);
                page.DefaultTextStyle(t => t.FontFamily(FontFamily).FontColor(Colors.Black));

                page.Content().Layers(layers =>
                {
                    layers.PrimaryLayer().Background("#FFFFFF");

                    DrawGrid(layers);
                    DrawCross(layers, AxCm, AyCm, "A");
                    DrawCross(layers, BxCm, ByCm, "B");
                    DrawInstructions(layers);
                });
            });
        }).GeneratePdf();
    }

    /// <summary>1cm 方格 ＋ 邊緣刻度。淺灰，不與黑色十字搶。</summary>
    private static void DrawGrid(LayersDescriptor layers)
    {
        for (var x = 0; x <= (int)PageWidthCm; x++)
        {
            layers.Layer()
                .TranslateX(x, Unit.Centimetre)
                .Height((float)PageHeightCm, Unit.Centimetre)
                .LineVertical(0.2f).LineColor(GridColor);
            layers.Layer()
                .TranslateX(x + 0.05f, Unit.Centimetre)
                .TranslateY(0.05f, Unit.Centimetre)
                .Text($"{x}").FontSize(5).FontColor(GridColor);
        }

        for (var y = 0; y <= (int)PageHeightCm; y++)
        {
            layers.Layer()
                .TranslateY(y, Unit.Centimetre)
                .Width((float)PageWidthCm, Unit.Centimetre)
                .LineHorizontal(0.2f).LineColor(GridColor);
            layers.Layer()
                .TranslateX(0.05f, Unit.Centimetre)
                .TranslateY(y + 0.05f, Unit.Centimetre)
                .Text($"{y}").FontSize(5).FontColor(GridColor);
        }
    }

    /// <summary>一個十字：臂上每 5mm 一個刻度，方便讀到 0.5mm。</summary>
    private static void DrawCross(LayersDescriptor layers, double cxCm, double cyCm, string label)
    {
        layers.Layer()
            .TranslateX((float)(cxCm - ArmCm), Unit.Centimetre)
            .TranslateY((float)cyCm, Unit.Centimetre)
            .Width((float)(ArmCm * 2), Unit.Centimetre)
            .LineHorizontal(0.6f).LineColor(MarkColor);

        layers.Layer()
            .TranslateX((float)cxCm, Unit.Centimetre)
            .TranslateY((float)(cyCm - ArmCm), Unit.Centimetre)
            .Height((float)(ArmCm * 2), Unit.Centimetre)
            .LineVertical(0.6f).LineColor(MarkColor);

        // 5mm 刻度：橫臂往下、直臂往右各長 0.2cm。
        for (var i = -4; i <= 4; i++)
        {
            if (i == 0) continue;
            double d = i * 0.5;

            layers.Layer()
                .TranslateX((float)(cxCm + d), Unit.Centimetre)
                .TranslateY((float)cyCm, Unit.Centimetre)
                .Height(0.2f, Unit.Centimetre)
                .LineVertical(0.4f).LineColor(MarkColor);

            layers.Layer()
                .TranslateX((float)cxCm, Unit.Centimetre)
                .TranslateY((float)(cyCm + d), Unit.Centimetre)
                .Width(0.2f, Unit.Centimetre)
                .LineHorizontal(0.4f).LineColor(MarkColor);
        }

        layers.Layer()
            .TranslateX((float)(cxCm + 0.15), Unit.Centimetre)
            .TranslateY((float)(cyCm - 0.75), Unit.Centimetre)
            .Text(label).FontSize(16).Bold().FontColor(MarkColor);
    }

    /// <summary>
    /// 使用說明。刻意寫「量幾公分、填什麼數字」，不出現任何內部名詞。
    /// </summary>
    private static void DrawInstructions(LayersDescriptor layers)
    {
        const double left = 1.2;
        const double top = 9.5;

        layers.Layer()
            .TranslateX((float)left, Unit.Centimetre)
            .TranslateY((float)top, Unit.Centimetre)
            .Width(18.5f, Unit.Centimetre)
            .Column(col =>
            {
                col.Spacing(0.35f, Unit.Centimetre);

                col.Item().Text("列印位置校正頁").FontSize(20).Bold();

                col.Item().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(12).LineHeight(1.5f));
                    t.Line("① 用直尺量「十字 A」的中心，到紙張左邊緣、上邊緣的距離。");
                    t.Line("　 兩個都應該正好是 5.00 公分。");
                    t.Line("");
                    t.Line("② 量到的值減 5.00，乘以 10，就是要填的校正值（公釐）。");
                    t.Line("　 例：量到左邊是 5.3 公分 → (5.3 − 5.0) × 10 = 3 → 橫向填 −3");
                    t.Line("　 （填負數表示要把內容往左移；上下同理，往上移填負數）");
                    t.Line("");
                    t.Line("③ 再量「十字 A」到「十字 B」的距離：");
                    t.Line("　 橫向應為 11.00 公分、縱向應為 19.00 公分。");
                });

                col.Item().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(12).LineHeight(1.5f).Bold());
                    t.Line("⚠ 第 ③ 項對不上，就不是位置的問題，是「整份被縮放」——");
                    t.Line("　 校正值救不了，請把量到的數字回報給我們，不要硬填。");
                });

                col.Item().PaddingTop(0.3f, Unit.Centimetre).Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(10).FontColor("#606060"));
                    t.Line("校正值是「每一台印表機各記一組」，換印表機要重新校正一次。");
                    t.Line("紙張請用 A4，並確認印表機的紙張設定也是 A4。");
                });
            });
    }
}

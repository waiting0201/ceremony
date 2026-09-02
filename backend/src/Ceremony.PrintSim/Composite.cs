using Ceremony.Domain.Reports;
using SkiaSharp;

namespace Ceremony.PrintSim;

/// <summary>把樣板、報表內容、參考線畫到「實體紙」畫布上。</summary>
public static class Composite
{
    /// <summary>report type → <c>reference/template/</c> 裡的掃描件檔名。</summary>
    /// <remarks>
    /// 普桌（worship）刻意沒有：<c>reference/template/</c> 下沒有那張掃描件，
    /// 而 <c>Ceremony.Infrastructure</c> 的 DebugTemplates 也沒有 —— 它是六張裡唯一沒有樣板的。
    /// 缺就講出來，不要拿別張頂替（資料卡與普桌資料卡尺寸相同、預印內容完全不同）。
    /// </remarks>
    private static readonly Dictionary<string, string> TemplateFiles = new(StringComparer.OrdinalIgnoreCase)
    {
        ["datacard"] = "資料卡.jpg",
        ["receipt"] = "收據.jpg",
        ["tablet"] = "薦牌.jpg",
        ["text"] = "文牒.jpg",
        ["worshipcard"] = "普桌資料卡.jpg",
    };

    /// <summary>
    /// 這份報表是不是**套印在預印紙上** —— 決定樣板疊圖該怎麼讀。
    /// </summary>
    /// <remarks>
    /// <b>這是本工具最容易被誤讀的一格，所以寫成程式碼而不是註解。</b>
    /// <list type="bullet">
    /// <item>
    /// <b>套印（薦牌／文牒／收據）</b>：紙上已經有預印的雕花／文字，我們只印字進去。
    /// 樣板＝**對位目標**，黑字沒落在灰色格線裡就是錯。
    /// 證據：<c>TabletRenderer</c> 只畫文字；<c>TextRenderer</c>「往者最左欄離左側預印字 0.5cm」、
    /// 「印在預印『臺灣』二字正下方」；<c>ReceiptRenderer</c>「對齊右邊大德＝信封預印『大德　法啟』那一列」。
    /// </item>
    /// <item>
    /// <b>白紙自印（資料卡／普桌／普桌資料卡）</b>：框線、欄位標題、紋飾**全部由我們畫**。
    /// 樣板只是當初訂座標的**設計參考**，不是對位目標 ⇒ 黑灰有位移**不是錯誤**，不要去「修」它。
    /// 證據：<c>DataCardRenderer.DrawTemplate</c> 畫框＋標題＋故／靈位；
    /// <c>WorshipRenderer</c> 畫 worship2.png 全頁紋飾；<c>WorshipCardRenderer</c> 開頭明寫
    /// 「白紙即可列印，不依賴預印卡紙」。
    /// </item>
    /// </list>
    /// </remarks>
    private static readonly HashSet<string> Overprint =
        new(["tablet", "text", "receipt"], StringComparer.OrdinalIgnoreCase);

    public static string HowToRead(string report) =>
        Overprint.Contains(report)
            ? "**套印在預印紙上** ⇒ 樣板是對位目標：黑字沒落在灰色格線裡就是錯"
            : "**白紙自印**（框線／標題／紋飾都是我們畫的）⇒ 樣板只是設計參考，"
              + "黑灰有位移**不是錯誤**，只看內容有沒有被裁掉或整份縮太多";

    public static string? DrawTemplate(
        SKCanvas canvas, string report, PrintScalePolicy.DeviceMetrics m,
        double paperWcm, double paperHcm, int forceRotate)
    {
        if (!TemplateFiles.TryGetValue(report, out var file))
            return "這份報表沒有樣板掃描件（普桌），只能看內容落點，無法對位";

        var path = FindTemplate(file);
        if (path is null) return $"找不到 reference/template/{file}";

        using var bmp = SKBitmap.Decode(path);
        if (bmp is null) return $"讀不到 {file}";

        // 掃描件的方向不一定跟紙一致（資料卡／普桌資料卡的掃描件是直的，紙是橫的）。
        int rotate = forceRotate >= 0
            ? forceRotate
            : ((bmp.Width > bmp.Height) != (paperWcm > paperHcm) ? 90 : 0);

        canvas.Save();
        var dst = new SKRect(0, 0, m.PhysicalWidthPx, m.PhysicalHeightPx);
        switch (rotate)
        {
            case 90:
                canvas.Translate(m.PhysicalWidthPx, 0);
                canvas.RotateDegrees(90);
                dst = new SKRect(0, 0, m.PhysicalHeightPx, m.PhysicalWidthPx);
                break;
            case 180:
                canvas.Translate(m.PhysicalWidthPx, m.PhysicalHeightPx);
                canvas.RotateDegrees(180);
                break;
            case 270:
                canvas.Translate(0, m.PhysicalHeightPx);
                canvas.RotateDegrees(270);
                dst = new SKRect(0, 0, m.PhysicalHeightPx, m.PhysicalWidthPx);
                break;
        }

        // 樣板墊在底下、壓淡，讓報表內容（黑字）一眼分得出來。
        using var paint = new SKPaint { Color = SKColors.White.WithAlpha(255) };
        paint.ColorFilter = SKColorFilter.CreateBlendMode(
            SKColors.White.WithAlpha(150), SKBlendMode.SrcOver);
        canvas.DrawBitmap(bmp, dst, paint);
        canvas.Restore();

        // ⚠️ 掃描件的長寬比與紙的落差 = 這次模擬的精度上限。**不要用它做 ±0.05cm 的判定。**
        double tRatio = rotate is 90 or 270
            ? (double)bmp.Height / bmp.Width
            : (double)bmp.Width / bmp.Height;
        double pRatio = paperWcm / paperHcm;
        double diff = Math.Abs(tRatio - pRatio) / pRatio * 100;

        return $"{file}（{bmp.Width}×{bmp.Height}px，轉 {rotate}°；"
               + $"長寬比與紙差 {diff:0.0}% ⇒ **只能抓粗誤，不能做 ±0.05cm 判定**）";
    }

    public static void DrawPage(
        SKCanvas canvas, SKBitmap pageImage, PrintScalePolicy.DestRect dest,
        PrintScalePolicy.DeviceMetrics m)
    {
        // DestRect 的原點是**可列印區**左上角；畫布的原點是**紙**的左上角 ⇒ 差一個 offset。
        float px = m.OffsetXPx + dest.X;
        float py = m.OffsetYPx + dest.Y;

        // 黑字用正常不透明度蓋在壓淡的樣板上。
        using var paint = new SKPaint { IsAntialias = true, BlendMode = SKBlendMode.Multiply };

        canvas.Save();
        if (dest.Rotate == 1)
        {
            // 順時針 90°：旋轉後局部座標的長寬要互換（與 PrintScalePolicy 的註解同一件事）。
            canvas.Translate(px + dest.Width, py);
            canvas.RotateDegrees(90);
            canvas.DrawBitmap(pageImage, new SKRect(0, 0, dest.Height, dest.Width), paint);
        }
        else
        {
            canvas.DrawBitmap(pageImage, new SKRect(px, py, px + dest.Width, py + dest.Height), paint);
        }

        canvas.Restore();
    }

    public static void DrawGuides(
        SKCanvas canvas, PrintScalePolicy.DeviceMetrics m, PrintScalePolicy.DestRect dest)
    {
        float stroke = Math.Max(2, m.DpiX / 150f);

        // 可列印區：這條線外面的東西**印不出來**（gotchas「不可列印邊界會整欄吃掉 Left<0.5cm」）。
        using var printable = new SKPaint
        {
            Color = SKColors.DodgerBlue.WithAlpha(160), Style = SKPaintStyle.Stroke,
            StrokeWidth = stroke, PathEffect = SKPathEffect.CreateDash([stroke * 6, stroke * 4], 0),
        };
        canvas.DrawRect(
            m.OffsetXPx, m.OffsetYPx, m.PrintableWidthPx, m.PrintableHeightPx, printable);

        // 內容實際落點。
        using var destPaint = new SKPaint
        {
            Color = SKColors.Crimson.WithAlpha(180), Style = SKPaintStyle.Stroke, StrokeWidth = stroke,
        };
        canvas.DrawRect(
            m.OffsetXPx + dest.X, m.OffsetYPx + dest.Y, dest.Width, dest.Height, destPaint);
    }

    /// <summary>PDF 頁面上的墨跡外框（非近白像素）。回 null 代表整頁空白。</summary>
    public static SKRectI? InkBounds(SKBitmap bmp)
    {
        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;

        for (int y = 0; y < bmp.Height; y++)
        {
            for (int x = 0; x < bmp.Width; x++)
            {
                var c = bmp.GetPixel(x, y);
                if (c.Alpha < 8) continue;
                if (c.Red > 240 && c.Green > 240 && c.Blue > 240) continue;

                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }
        }

        return maxX < 0 ? null : new SKRectI(minX, minY, maxX + 1, maxY + 1);
    }

    /// <summary>從執行檔往上找 repo 根（含 <c>reference/template/</c> 的那一層）。</summary>
    private static string? FindTemplate(string file)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "reference", "template", file);
            if (File.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }

        return null;
    }
}

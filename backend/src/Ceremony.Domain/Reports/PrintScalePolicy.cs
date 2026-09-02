namespace Ceremony.Domain.Reports;

/// <summary>
/// 把一頁 PDF 放到印表機頁面上的**目標矩形**——決定 11 的送印路徑唯一的幾何決策點。
/// </summary>
/// <remarks>
/// <para>
/// <b>為什麼這段必須住在 Domain</b>：<c>Ceremony.PrintForm</c> 是 net10.0-windows 的 exe，
/// macOS 開發機與 CI 都跑不到它。決策 9a 的元教訓寫得很清楚——那次拆了「比對」卻沒拆
/// 「位元運算」，於是 <c>0x80010105</c> 的根因在 macOS 與 CI 上完全隱形。
/// **任何不需要 Win32 handle 的邏輯都該住在這裡。**
/// </para>
/// <para>
/// <b>⚠️ 這是本專案最貴的一段程式碼</b>：docs/gotchas.md 的首要元教訓是
/// 「**改列印通道會靜默作廢整份已驗收的座標表**」（v2.3.7 前例：改了 margins／scaleFactor／
/// pageSize，三種報表同時失準，而風險當時已被寫下卻沒做對照組就上線）。
/// 現行 ±0.05cm 的實體套印座標，全部是在 **Chromium 的 fit-to-printable-area 等比縮放置中**
/// 之下驗收的；<see cref="ScaleMode.Fit"/> 的存在就是為了讓那份座標表**在構造上不作廢**。
/// </para>
/// <para>
/// 但「構造上不作廢」不等於「已驗證不作廢」——上線前必須做六報表對照組
/// （同機、同紙、同資料，兩條路徑各印一張疊放透光量測），見
/// docs/blueprints/printing-reports-positions.md 的對位驗收 Checklist。
/// </para>
/// <para>
/// <b>座標系</b>：GDI 印表機 DC 的原點 <c>(0,0)</c> 是**可列印區**的左上角，不是紙的左上角。
/// 紙的左上角在 <c>(-PHYSICALOFFSETX, -PHYSICALOFFSETY)</c>。這一點是 <see cref="ScaleMode.Fit"/>
/// 與 <see cref="ScaleMode.StretchPhysical"/> 差異的全部來源。
/// </para>
/// </remarks>
public static class PrintScalePolicy
{
    /// <summary>PDF 的長度單位是 point（1/72 吋）。</summary>
    private const double PointsPerInch = 72.0;

    public enum ScaleMode
    {
        /// <summary>
        /// **等比**縮放到剛好塞進可列印區，並置中——複製 Chromium PDF 檢視器的行為。
        /// </summary>
        /// <remarks>
        /// ⚠️ **autorotate 是這個語意的一部分，不是額外功能**（見 <see cref="ShouldRotate"/>）。
        /// 2026-08-29 B9 對照組薦牌整份縮小、要改橫印，根因就是 helper 少了這一半：
        /// 11.5×25.5 落在橫向可列印區上，不轉的話等比 fit 只剩 min(25.5/11.5, 11.5/25.5) ≈ 0.451。
        ///
        /// 這是預設，也是唯一會用在正式送印上的模式。刻意**不**把倍率夾在 1.0 以下：
        /// fit 的定義就是「填滿到其中一邊頂到」，紙比內容大的時候該放大就放大，
        /// 否則就不是在複製現行行為，而是發明第三種語意。
        /// </remarks>
        Fit,

        /// <summary>
        /// **非等比**拉滿整張實體紙——舊系統 <c>DrawImage(img, PageBounds)</c> 的語意。
        /// </summary>
        /// <remarks>
        /// ⚠️ **這個模式只給排障用，不得接到任何使用者可見的設定。**
        /// 它存在的唯一理由是：萬一六報表對照組量出偏差，可以用二分法快速定位
        /// 「是縮放模式的問題，還是別的地方」。
        /// 把它接上 UI 就是 v2.3.8 那三個送印軸（margins／scaleFactor／pageSize）的復活，
        /// 而那次的代價是整份座標表作廢。
        /// </remarks>
        StretchPhysical,

        /// <summary>
        /// **1:1 實際大小**，錨定實體紙的左上角——正式送印用的模式。
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>為什麼要換掉 <see cref="Fit"/></b>：fit 的倍率是 <c>min(可列印區 / 內容)</c>，
        /// 而可列印區是**每台印表機的硬體特性**（不可列印邊界從 4mm 到 8mm 都有）
        /// ⇒ 同一份 PDF 在不同機器上就是不同大小。實測（`Ceremony.PrintSim`，四邊 4.2mm）：
        /// 薦牌 92.7%、資料卡 94.3%、普桌 96.0%、文牒 96.8%——**紙越窄縮得越多**。
        /// 薦牌 7.3% 在 25.5cm 上是 1.9cm，是 ±0.05cm 容許值的 19 倍。
        /// 也就是說「在某一台上驗收 ±0.05cm」在 fit 之下**證明不了在別台上也對**。
        /// 做精密套印的正確基準只有 1:1，機械誤差走 <see cref="PrintCalibration"/>。
        /// </para>
        /// <para>
        /// <b>錨點是紙的左上角，不是置中。</b> PDF 的頁面尺寸**就是**那張預印紙的尺寸
        /// （<see cref="ReportPageSizes"/>），座標也是從紙的左上角量的 ⇒ 對齊角落才是恆等變換。
        /// 紙與內容尺寸相同時置中與靠角完全一樣；不同時（＝選錯紙）靠角的行為可預測，
        /// 而置中會讓偏移量隨紙張大小浮動，更難診斷。
        /// </para>
        /// <para>
        /// <b>⚠️ 刻意不夾進可列印區，也刻意不在紙比內容小時縮。</b>
        /// 落在硬體邊界內的內容本來就印不出來（見 docs/gotchas.md「不可列印邊界會整欄吃掉
        /// Left &lt; 0.5cm 的欄位」）；夾進去只會把「被裁掉」偷偷變成「整份被縮」，而後者更難察覺。
        /// 紙比內容小是**選錯紙**，要靠 <c>paperMm</c> 與當下警語講出來，不是靜默 rescale 一張套印表單。
        /// </para>
        /// </remarks>
        ActualSize,

        /// <summary>
        /// 與 <see cref="Fit"/> 完全相同，只是 fit 的基準換成**整張實體紙**而不是可列印區。
        /// </summary>
        /// <remarks>
        /// ⚠️ **這個模式目前不送印，只用來產生診斷數字。** 它存在的唯一理由是回答 B9 的候選根因 ③：
        /// 「Chromium fit 的到底是可列印區還是整張紙？」——helper 每次列印都順手算一份丟進紀錄
        /// （`destRectPhysical`），我們就能在辦公室用同一次現場列印分辨，不必再跑一輪。
        ///
        /// 刻意**不**夾進可列印區：夾了就把它要量的東西（超出可列印區的那一圈）抹掉了。
        /// </remarks>
        FitPhysical,
    }

    /// <summary>
    /// 一台印表機的頁面度量，全部來自 <c>GetDeviceCaps</c>，單位是**裝置像素**。
    /// </summary>
    /// <param name="PrintableWidthPx">HORZRES</param>
    /// <param name="PrintableHeightPx">VERTRES</param>
    /// <param name="PhysicalWidthPx">PHYSICALWIDTH</param>
    /// <param name="PhysicalHeightPx">PHYSICALHEIGHT</param>
    /// <param name="OffsetXPx">PHYSICALOFFSETX（左側不可列印邊界）</param>
    /// <param name="OffsetYPx">PHYSICALOFFSETY（上緣不可列印邊界）</param>
    /// <param name="DpiX">LOGPIXELSX</param>
    /// <param name="DpiY">LOGPIXELSY —— 點陣機常見 X≠Y，不可假設是方的</param>
    public readonly record struct DeviceMetrics(
        int PrintableWidthPx,
        int PrintableHeightPx,
        int PhysicalWidthPx,
        int PhysicalHeightPx,
        int OffsetXPx,
        int OffsetYPx,
        int DpiX,
        int DpiY);

    /// <summary>要把該頁畫進去的矩形，座標系為印表機 DC（原點＝可列印區左上角）。</summary>
    /// <param name="Rotate">
    /// 把頁面**順時針**旋轉 90° 的次數，語意與 <c>FPDF_RenderPage</c> 的 <c>rotate</c> 參數相同。
    /// **本專案只會回 0 或 1**（見 <see cref="ShouldRotate"/>）。
    /// </param>
    /// <remarks>
    /// ⚠️ <c>Rotate == 1</c> 時 <see cref="Width"/>／<see cref="Height"/> 已經是**交換過**的
    /// （＝頁面的高落在裝置 X 軸上）。PDFium 會把頁面塞滿我們給的矩形，所以送進去的長寬比若沒交換，
    /// 出來的就是**非等比拉伸，而且不會有任何錯誤**。
    /// </remarks>
    public readonly record struct DestRect(int X, int Y, int Width, int Height, int Rotate)
    {
        public bool IsEmpty => Width <= 0 || Height <= 0;
    }

    /// <summary>
    /// 頁面要不要旋轉 90°——複製 Chromium 送印 PDF 時的 autorotate 規則。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 規則逐字對齊 Chromium 的 <c>CalculatePosition()</c>：
    /// <c>(destW &gt; destH &amp;&amp; pageW &lt; pageH) || (destW &lt; destH &amp;&amp; pageW &gt; pageH)</c>。
    /// **兩邊都用嚴格不等**，所以正方形頁面**或**正方形目標區域都永遠不轉。
    /// ⚠️ 不要偷懶寫成 <c>(destW &gt; destH) != (pageW &gt; pageH)</c>——那在「正方形目標區域 ＋ 橫向頁面」
    /// 這一格會多轉一次（兩者長寬相等時前者為 false、後者為 true），把內容轉成側躺。
    /// </para>
    /// <para>
    /// ⚠️ **只回 0 或 1，永遠不回 2／3。** 180°／270° 需要知道預印紙的「上緣」是哪一邊，
    /// 而我們不知道；猜錯會把薦牌印成上下顛倒，比縮小更糟。
    /// </para>
    /// <para>
    /// ⚠️ **不可以改用 <c>dmOrientation</c> 來「修方向」。** 三個理由：(a) Chromium 不改它，
    /// 改了就不是在複製它；(b) 它會連帶影響驅動的送紙／紙匣行為，不只是影像擺放；
    /// (c) 那份 DEVMODE 使用者在列印對話框裡還會再改一次 ⇒ 幾何變成兩個人在決定。
    /// **旋轉影像，不要旋轉紙。**
    /// </para>
    /// </remarks>
    public static bool ShouldRotate(double pageWidthPt, double pageHeightPt, DeviceMetrics d) =>
        ShouldRotate(pageWidthPt, pageHeightPt, d.PrintableWidthPx, d.PrintableHeightPx);

    /// <summary>同上，但直接指定目標區域——<see cref="ScaleMode.FitPhysical"/> 的基準是整張紙不是可列印區。</summary>
    private static bool ShouldRotate(double pageWidthPt, double pageHeightPt, int boxW, int boxH) =>
        (boxW > boxH && pageWidthPt < pageHeightPt) || (boxW < boxH && pageWidthPt > pageHeightPt);

    /// <summary>
    /// 算出目標矩形。輸入不合理（尺寸或 DPI ≤ 0）時回傳空矩形，呼叫端必須當成「不要畫」。
    /// </summary>
    /// <remarks>
    /// 回空而不是丟例外：這條路上唯一比「印歪」更糟的是「整個列印流程炸掉」，
    /// 而 <see cref="DestRect.IsEmpty"/> 讓呼叫端有機會記一行診斷再跳過該頁。
    /// </remarks>
    /// <param name="calibration">
    /// 每台印表機的位置校正（mm）。只有 <see cref="ScaleMode.ActualSize"/> 會用它——
    /// 其餘模式是診斷／排障用，多一個變數就不純了。
    /// </param>
    public static DestRect Compute(
        double pageWidthPt, double pageHeightPt, DeviceMetrics d, ScaleMode mode,
        PrintCalibration calibration = default)
    {
        if (pageWidthPt <= 0 || pageHeightPt <= 0) return default;
        if (d.DpiX <= 0 || d.DpiY <= 0) return default;

        if (mode == ScaleMode.ActualSize)
        {
            if (d.PhysicalWidthPx <= 0 || d.PhysicalHeightPx <= 0) return default;
            return ActualSizeRect(pageWidthPt, pageHeightPt, d, calibration.Clamped());
        }

        if (mode == ScaleMode.StretchPhysical)
        {
            if (d.PhysicalWidthPx <= 0 || d.PhysicalHeightPx <= 0) return default;

            // 紙的左上角在 DC 座標的負象限——這正是舊系統 PageBounds 的位置。
            // 刻意不旋轉：它是二分法的探棒，多一個變數就不純了。
            return new DestRect(-d.OffsetXPx, -d.OffsetYPx, d.PhysicalWidthPx, d.PhysicalHeightPx, 0);
        }

        if (mode == ScaleMode.FitPhysical)
        {
            if (d.PhysicalWidthPx <= 0 || d.PhysicalHeightPx <= 0) return default;
            return FitInto(pageWidthPt, pageHeightPt, d, d.PhysicalWidthPx, d.PhysicalHeightPx,
                -d.OffsetXPx, -d.OffsetYPx, clamp: false);
        }

        if (d.PrintableWidthPx <= 0 || d.PrintableHeightPx <= 0) return default;

        return FitInto(pageWidthPt, pageHeightPt, d, d.PrintableWidthPx, d.PrintableHeightPx,
            0, 0, clamp: true);
    }

    /// <summary>1:1 放在紙的左上角（＋校正位移）。</summary>
    private static DestRect ActualSizeRect(
        double pageWidthPt, double pageHeightPt, DeviceMetrics d, PrintCalibration cal)
    {
        // 方向仍要跟著紙走：驅動把同一張紙回報成橫的時候，內容還是得轉，否則就是側躺。
        bool rotate = ShouldRotate(pageWidthPt, pageHeightPt, d.PhysicalWidthPx, d.PhysicalHeightPx);

        double srcXPt = rotate ? pageHeightPt : pageWidthPt;
        double srcYPt = rotate ? pageWidthPt : pageHeightPt;

        int w = (int)Math.Round(srcXPt / PointsPerInch * d.DpiX);
        int h = (int)Math.Round(srcYPt / PointsPerInch * d.DpiY);
        if (w <= 0 || h <= 0) return default;

        // DC 原點是可列印區左上角 ⇒ 紙的左上角在 (-offset, -offset)。校正是唯一加在這裡的位移。
        int x = -d.OffsetXPx + MmToPx(cal.DxMm, d.DpiX);
        int y = -d.OffsetYPx + MmToPx(cal.DyMm, d.DpiY);

        return new DestRect(x, y, w, h, rotate ? 1 : 0);
    }

    private static int MmToPx(double mm, int dpi) => (int)Math.Round(mm / 25.4 * dpi);

    /// <summary>等比 fit 到 <paramref name="boxW"/>×<paramref name="boxH"/> 並置中；原點平移 (originX, originY)。</summary>
    private static DestRect FitInto(
        double pageWidthPt, double pageHeightPt, DeviceMetrics d,
        int boxW, int boxH, int originX, int originY, bool clamp)
    {
        bool rotate = ShouldRotate(pageWidthPt, pageHeightPt, boxW, boxH);

        // 旋轉之後，頁面的「高」落在裝置的 X 軸上 ⇒ 換算像素時必須跟著換軸的 DPI。
        // 這是 DpiX ≠ DpiY 時唯一會靜默印歪的地方（點陣／標籤機常見）。
        double srcXPt = rotate ? pageHeightPt : pageWidthPt;
        double srcYPt = rotate ? pageWidthPt : pageHeightPt;

        // 先把 PDF 的 point 換成這台裝置的像素（X/Y 各用各的 DPI，別假設是方的）。
        double pageWidthPx = srcXPt / PointsPerInch * d.DpiX;
        double pageHeightPx = srcYPt / PointsPerInch * d.DpiY;

        double scale = Math.Min(boxW / pageWidthPx, boxH / pageHeightPx);

        int w = (int)Math.Round(pageWidthPx * scale);
        int h = (int)Math.Round(pageHeightPx * scale);
        if (w <= 0 || h <= 0) return default;

        if (clamp)
        {
            // 四捨五入之後可能比可列印區大 1px，夾一下免得最外圈被驅動裁掉。
            w = Math.Min(w, boxW);
            h = Math.Min(h, boxH);
        }

        return new DestRect(originX + (boxW - w) / 2, originY + (boxH - h) / 2, w, h, rotate ? 1 : 0);
    }

    /// <summary>
    /// 這次實際用了幾 % 的縮放——寫進診斷紀錄用。
    /// </summary>
    /// <remarks>
    /// **這是整條路上 CP 值最高的一個診斷欄位。** 沒有它，「印歪了」在紀錄上與「印對了」長得一樣；
    /// 有了它，選錯紙／少轉向造成的縮放會直接變成紀錄裡一個 45 或 58 的數字，不必問現場。
    /// 回 0 代表算不出來（空矩形或不合理輸入）。
    /// </remarks>
    public static double ScalePercent(double pageWidthPt, double pageHeightPt, DeviceMetrics d, DestRect r)
    {
        if (r.IsEmpty || d.DpiX <= 0 || pageWidthPt <= 0 || pageHeightPt <= 0) return 0;

        double srcXPt = r.Rotate % 2 != 0 ? pageHeightPt : pageWidthPt;
        double srcXPx = srcXPt / PointsPerInch * d.DpiX;
        return srcXPx <= 0 ? 0 : Math.Round(r.Width / srcXPx * 100.0, 1);
    }

    /// <summary>把 cm 換成 point，給 <see cref="ReportPageSizes"/> 的值直接餵進 <see cref="Compute"/>。</summary>
    public static double CmToPoints(double cm) => cm / 2.54 * PointsPerInch;
}

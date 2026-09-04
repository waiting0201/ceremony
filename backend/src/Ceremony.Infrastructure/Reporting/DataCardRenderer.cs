using System.Reflection;
using Ceremony.Domain.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Ceremony.Infrastructure.Reporting;

/// <summary>
/// 資料卡 PDF 渲染（QuestPDF 1:1 還原舊 tmpDataCard.rdlc）。
/// </summary>
/// <remarks>
/// Legacy: reference/old/Ceremony/tmpDataCard.rdlc (A5 橫，25 個 TextBox + 2 Lines)
/// Spec: docs/blueprints/printing-reports-positions.md §1 tmpDataCard.rdlc
/// Blueprint: docs/blueprints/printing-reports.md
///
/// 所有座標單位：公分（對應 RDLC TextBox Top/Left/Width/Height）。
/// FontSize 由 cm 轉 pt：1cm = 28.346 pt。
/// 字型固定 BiauKai / 標楷體（per 嚴格執行條款，禁止 fallback）。
/// </remarks>
public sealed class DataCardRenderer
{
    private const string FontFamily = "BiauKai";            // macOS 內建；Windows 為 "DFKai-SB"，需確認部署機字型
    private const double PointsPerCm = 28.3464567;
    internal const double PageWidthCm = 21.0;

    // 2026-09-04 現場實測：實體卡紙是 210×150mm，不是 A5 的 210×148。差的那 2mm 讓
    // PrinterFormMatcher 的 ±0.5mm 比對判成 SizeMismatch → 依決策 9b「尺寸不符就不寫入」
    // 放棄自動選紙（＝現場回報的「無法自動選紙」）。
    // ⚠️ 座標**一行未動**：1:1 送印錨定實體紙左上角、所有欄位座標也是從左上角量的，
    // 頁高變大只是在下緣補足 2mm 空白，每個欄位的實體落點逐位元不變（同 2026-07-05 薦牌
    // 25.4→25.5 那次的理由）。樣板掃描仍是 148mm，debugOverlay 用 TemplateScanHeightCm。
    internal const double PageHeightCm = 15.0;

    /// <summary>debugOverlay 疊圖用：樣板照片本身的掃描高（200 DPI 量到 21.0×14.8cm）。</summary>
    /// <remarks>
    /// 刻意**不**跟 <see cref="PageHeightCm"/> 一起變成 15.0：疊圖的用途是「照片＝座標系統」，
    /// 拿 15.0 去拉伸 14.8 的掃描件會讓底圖與座標差 1.35%，反而量不準。
    /// </remarks>
    private const double TemplateScanHeightCm = 14.8;

    // 2026-07-21 客訴：往者「故◯◯靈位」窗框（含框、故／靈位、框內亡者名）整體右移 0.8cm。
    // 框（DrawTemplate）與框內亡者名（DrawDeadNamesInWindow）共用此位移，右移後相對位置不變。
    private const double FrameShiftX = 0.8;

    // 窗框中軸（框外緣量測 x 14.973~17.983 的幾何中心，右移 FrameShiftX 後）＝「故」「靈位」所在的
    // 那條線。1、2 位往者的姓名以此置中（見 DrawDeadNamesInWindow），DrawTemplate 的故／靈位共用。
    private const double FrameCenterX = (14.973 + 17.983) / 2 + FrameShiftX; // 17.278

    // 1、2 位往者並排時兩欄之間的留白，避免字貼在一起。原值取自薦牌 TabletRenderer.DeadColumnGap。
    // ⚠️ 2026-08-14 起兩者**刻意分歧**：使用者指定「薦牌往生 2 位時名字間距多 0.2cm」，薦牌那邊
    //    加寬到 0.3cm，指示範圍只有薦牌，資料卡窗框較窄（14.973~17.983 ≈ 3cm）故維持 0.1cm。
    //    不是漏改——要同步請先問使用者。
    private const double FewDeadColumnGap = 0.1;

    // 窗框內亡者矩陣的上排起點：「故」字下緣（樣板量測 5.6388）再往下 0.1cm。
    // 同時是堂號的**下界**（堂號在「故」左右、亡者在「故」下方，兩者不得垂直重疊）——
    // 兩處共用這一個常數，避免「同語意散成多個常數、錯一個沒人發現」（2026-08-06 薦牌客訴的教訓）。
    private const double DeadTopRowY = 5.6388 + 0.1;         // 5.7388

    // ── 堂號（2026-08-14 客訴「資料卡右邊的列印沒有印到堂號」，使用者指定「參考薦牌的列印方式」）──
    // 薦牌是把堂號兩半印在窗框內「故」字的左右兩側（TabletRenderer.cs 的 HallNameSecond/First 兩個
    // DrawText，x 4.4/6.4 分居其窗框中軸 5.685 左右）。資料卡窗框頂（4.394）到「故」字頂（4.585）
    // 只有 0.19cm，塞不下堂號 → 只能同樣走「故」左右兩側，這也正是使用者選定的版面。
    // 「故」字佔用範圍（由 DrawTemplate 以 GlyphFontCm 畫）：X FrameCenterX ± GlyphFontCm/2、
    // Y 4.585~5.6388（下緣為樣板量測硬邊界）。
    private const double GlyphFontCm = 1.10;                 // 「故」「靈位」字級（樣板墨跡量測）
    private const double HallBaseFontCm = 0.6;               // 起點字級，與薦牌／文牒堂號同
    private const double HallBandTop = 4.394 + 0.1;          // 4.494：框頂 + 內留白，不壓框線
    private const double HallBandBottom = DeadTopRowY;       // 5.7388：往者矩陣上緣，硬邊界不得越過
    private const double HallBandHeight = HallBandBottom - HallBandTop; // 1.2448
    private const double FrameInnerLeft = 14.973 + FrameShiftX;  // 15.773（框線本身 0.8pt ≈ 0.028cm）
    private const double FrameInnerRight = 17.983 + FrameShiftX; // 18.783
    private const double GlyphLeft = FrameCenterX - GlyphFontCm / 2;  // 16.728：「故」左緣
    private const double GlyphRight = FrameCenterX + GlyphFontCm / 2; // 17.828：「故」右緣

    // 開發用列印位置檢視工具的樣板照片（EmbeddedResource）；只在 debugOverlay:true 時載入使用，
    // 不進生產列印路徑。詳見 docs/blueprints/printing-reports.md「開發用列印位置檢視工具」。
    private static readonly byte[] TemplateImage = LoadTemplate("datacard-template.jpg");

    public byte[] Render(DataCardData data, bool debugOverlay = false)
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
                    // Primary layer: 整頁背景（white）
                    layers.PrimaryLayer().Background("#FFFFFF");

                    if (debugOverlay)
                    {
                        // 2026-07-05 修正：FitArea() 保留原圖比例、置中留白，樣板照片掃描比例跟頁面
                        // cm 尺寸對不上時會縮小留白（見 TabletRenderer 同一輪修正的說明）。改用
                        // FitUnproportionally() 直接拉伸填滿容器，符合「疊圖＝座標系統」的比對用途。
                        layers.Layer()
                            .TranslateX(0, Unit.Centimetre)
                            .TranslateY(0, Unit.Centimetre)
                            .Width((float)PageWidthCm, Unit.Centimetre)
                            .Height((float)TemplateScanHeightCm, Unit.Centimetre)
                            .Image(TemplateImage).FitUnproportionally();
                    }

                    // 2026-07-18 客訴改版：資料卡改成連 template 一起印（欄位標題／簽名底線／
                    // 「故◯◯靈位」窗框），不再假設印在預印樣板紙上，白紙即可列印。
                    // 座標＝reference/template/資料卡.jpg 200 DPI 墨跡量測（與下方內容欄位同一座標系）。
                    DrawTemplate(layers);

                    // 2026-07-03 改版（見 docs/blueprints/printing-reports.md「資料卡改版」）：原 25-TextBox
                    // 版面是舊 tmpDataCard.rdlc 1:1 還原，但跟目前實際使用的樣板紙
                    // （reference/template/資料卡.jpg，200 DPI 量測）對不起來——樣板 Y=0~2.85cm 是空白、
                    // 沒有「亡者」欄也沒有堂號欄，樣板右側印有跟薦牌同款「故◯◯靈位」窗框圖案。改版方向
                    // （使用者確認）：Number 留左、預繳留右、堂號不印、亡者改印進右側樣板窗框裡（比照
                    // TabletRenderer 直書堆疊），陽上／地址／電話／備註／簽名沿用樣板量到的座標。
                    // 2026-07-18 客訴：編號往下 0.5cm（0.538 → 1.038）
                    // 2026-07-21 客訴：抬頭（NumberTitle）與號碼分開繪製，中間不再用「.」相接，改留固定 0.3cm
                    // 空隙。抬頭起於 Left=1.361；空隙用 QuestPDF Row 版面自動量測抬頭「實際渲染寬度」後插入
                    // ——半形抬頭（如 "No"）字寬遠小於全形，不能用「字數×1.0cm」估算，否則空隙會被撐太寬。
                    DrawNumberField(layers, top: 1.038, left: 1.361, width: 6.204, fontCm: 1.0, title: data.NumberTitle, number: data.Number);
                    // 預繳欄沿用原寬度：樣板窗框（Top=4.40cm 起）在這一列（Top 0.776~1.667cm）之下，不會重疊
                    // 2026-07-21 客訴：預繳整體右移 1.5cm（Left 12.133 → 13.633）
                    DrawText(layers, top: 0.776, left: 13.633, width: 7.629, height: 0.891, fontCm: 0.7, text: data.Prepay);

                    // 2026-08-14 客訴：右側窗框沒印堂號。堂號在「故」左右兩側、亡者在「故」下方，
                    // 兩者共用 DeadTopRowY 當分界，不會互相壓字（見 DrawHallName）。
                    DrawHallName(layers, data.HallNameFirst, data.HallNameSecond);

                    DrawDeadNamesInWindow(layers, data.DeadNames, data.ParaFontSizeCm);

                    // 2026-07-03 起欄位標題（陽上／地址／電話／備註／簽名）由 DrawTemplate 統一繪製
                    // （2026-07-18 前假設樣板紙預印、程式不印標題；現改為程式全印），內容欄位仍
                    // 對齊標題右側原本保留的空白處（Left 座標不變）。
                    //
                    // 2026-07-04 再調整（使用者指定版面）：
                    // 陽上改 3 排×2 欄（原本 2 排較擠、寬度太寬）：LivingNames[0] 第一排；[1]/[3] 第二排前/後；
                    // [2]/[4] 第三排前/後。欄寬只留 6 字寬（0.8cm × 6 = 4.8cm，剛好夠不用更寬）；後欄
                    // Left=9.986、寬 4.8 結束於 14.786，跟右側樣板窗框（Left=14.986 起）留 0.2cm 不重疊。
                    DrawText(layers, top: 2.690, left: 4.328, width: 4.8, height: 0.918, fontCm: 0.8, text: data.LivingNames[0]);
                    DrawText(layers, top: 3.643, left: 4.328, width: 4.8, height: 0.918, fontCm: 0.8, text: data.LivingNames[1]);
                    DrawText(layers, top: 4.596, left: 4.328, width: 4.8, height: 0.918, fontCm: 0.8, text: data.LivingNames[2]);
                    DrawText(layers, top: 3.643, left: 9.986, width: 4.8, height: 0.918, fontCm: 0.8, text: data.LivingNames[3]);
                    DrawText(layers, top: 4.596, left: 9.986, width: 4.8, height: 0.918, fontCm: 0.8, text: data.LivingNames[4]);

                    // 2026-07-05：地址／電話／備註的上下對齊方式改參照陽上——直接對齊樣板量到的標題文字
                    // 「上緣」（同 陽上「陽上：」對齊 Top=2.6924 的做法），取代前一版用位移量（±1cm/±0.5cm）
                    // 推算的座標。樣板量測標題上緣：地址 Top=6.4135、電話 Top=8.8392、備註 Top=9.8679。
                    // 地址／備註寬度縮到 10.4（4.328 起算，結束於 14.728，避開右側窗框 Left=14.986），
                    // 不設 .Height() 故文字過長會自動換到下一行，不會被裁掉。
                    DrawText(layers, top: 6.4135, left: 4.328, width: 10.4, height: 1.870, fontCm: 0.8, text: data.Address);

                    DrawText(layers, top: 8.8392, left: 4.328, width: 15.434, height: 0.626, fontCm: 0.6, text: data.Phone);

                    DrawText(layers, top: 9.8679, left: 4.328, width: 10.4, height: 3.421, fontCm: 0.6, text: data.Remark);

                    // 「確認無誤請簽名：」標題與簽名底線由 DrawTemplate 繪製
                });
            });
        }).GeneratePdf();
    }

    /// <summary>
    /// 把樣板本身印出來（2026-07-18 客訴：資料卡要連 template 都印，白紙即可列印）：
    /// 欄位標題（陽上／地址／電話／備註／確認無誤請簽名）＋簽名底線＋右側「故◯◯靈位」窗框。
    /// 所有座標＝reference/template/資料卡.jpg（200 DPI 掃描）墨跡量測值，
    /// 與既有內容欄位共用同一座標系，故內容欄位座標完全不動。
    /// </summary>
    private static void DrawTemplate(LayersDescriptor layers)
    {
        // 欄位標題：Top 沿用內容欄位既有的「標題上緣」對齊值，Left/字級為樣板墨跡量測
        DrawText(layers, top: 2.690, left: 2.121, width: 3.0, height: 0.7, fontCm: 0.7, text: "陽上：");
        DrawText(layers, top: 6.4135, left: 2.096, width: 3.0, height: 0.7, fontCm: 0.7, text: "地址：");
        DrawText(layers, top: 8.8392, left: 2.134, width: 3.0, height: 0.6, fontCm: 0.6, text: "電話：");
        DrawText(layers, top: 9.8679, left: 2.083, width: 3.0, height: 0.6, fontCm: 0.6, text: "備註：");
        DrawText(layers, top: 13.208, left: 2.057, width: 7.0, height: 0.75, fontCm: 0.75, text: "確認無誤請簽名：");

        // 簽名底線（樣板量測 x 8.23~12.29、y≈13.87、線寬≈0.026cm）
        layers.Layer()
            .TranslateX(8.23f, Unit.Centimetre)
            .TranslateY(13.855f, Unit.Centimetre)
            .Width(4.06f, Unit.Centimetre)
            .LineHorizontal(0.8f);

        // 窗框矩形（樣板外緣量測 x 14.973~17.983、y 4.394~14.046）
        // 2026-07-21 客訴：往者整個列印位置「含整個框」右移 0.8cm。框（矩形＋故／靈位）與框內亡者名
        // （DrawDeadNamesInWindow）共用同一個 FrameShiftX 位移，整體右移後相對位置不變。
        layers.Layer()
            .TranslateX((float)(14.973 + FrameShiftX), Unit.Centimetre)
            .TranslateY(4.394f, Unit.Centimetre)
            .Width(3.010f, Unit.Centimetre)
            .Height(9.652f, Unit.Centimetre)
            .Border(0.8f);

        // 「故」與「靈位」：置中於窗框中軸（右移後 16.478 + 0.8 = 17.278）；墨跡對齊樣板量測（「故」下緣
        // 5.6388、「靈」上緣 11.4427——兩者是 DrawDeadNamesInWindow 亡者矩陣的硬邊界，不可越過）
        // 字級／左右緣收在 GlyphFontCm / GlyphLeft / GlyphRight（堂號要靠這兩條邊定位，見 DrawHallName）
        var glyphFontPt = GlyphFontCm * PointsPerCm;
        DrawVerticalName(layers, top: 4.585, left: GlyphLeft, fontPt: glyphFontPt, text: "故");
        // LineHeight 1.13：讓「靈」上緣落在 11.4427、「位」下緣落在 13.7414（皆為樣板量測值）
        layers.Layer()
            .TranslateX((float)GlyphLeft, Unit.Centimetre)
            .TranslateY(11.33f, Unit.Centimetre)
            .Text(VerticalText.Stack("靈位")).FontSize((float)glyphFontPt).FontFamily(FontFamily).LineHeight(1.13f);
    }

    // 亡者姓名印進樣板右側「故◯◯靈位」窗框圖案的空白處（窗框由 DrawTemplate 繪製）。
    // 窗框座標（reference/template/資料卡.jpg 200 DPI 像素量測）：內緣 Left=14.986~17.9705cm；
    // 「故」字下緣 Y=5.6388cm、「靈位」上緣 Y=11.4427cm。
    // 2026-07-05 改版（使用者指定）：改成跟 TabletRenderer.DrawDeadNames default 分支同一套 2×3
    // 矩陣排法（不再是單欄「、」串接）：1st 中間上、2nd 右邊上、3rd 左邊上、4th 右邊下、5th 左邊下、
    // 6th 中間下；同時整體再往下 0.1cm、往左 0.1cm。
    // 2026-07-21 客訴（兩項）：
    //  (a) 往者字級「列印邏輯」改與薦牌一致——起點字級由 PrintTemplateSelector.ChooseTablet 決定
    //      （1-2 位 0.8/0.5cm、3+ 位 0.6cm，隨 paraFontSizeCm 傳入），再以 VerticalText.MatrixLayout
    //      於窗框內動態等比縮並算下排起點，取代原本寫死 0.6cm + 固定列距 2.6 的 GroupFontPt 做法。
    //      欄位配對同薦牌 2×3：中欄 d0/d5、右欄 d1/d3、左欄 d2/d4。
    // 2026-08-17 使用者指定「資料卡也不縮字、跟薦牌規則一樣」：3+ 位改走 MatrixLayoutNoShrink
    //      （字級恆＝ParaFontSizeCm＝0.6cm），1／2 位維持會縮——**這就是薦牌的規則**（薦牌 1/2 位
    //      走 GroupFontPt 仍受 DeadTextBottom 節制，只有 3+ 位矩陣退出防線，見 TabletRenderer）。
    //      代價與薦牌同型：鏈高 ≥10 單位會越過「靈」上緣（6 位×5 字 ≈ 0.90cm）；≤9 單位（典型
    //      3~4 字姓名含 6 位滿版）逐位元不變。詳見 DrawDeadNamesInWindow。
    //  (b) 整個框（含亡者名）右移 0.8cm（FrameShiftX；框本身於 DrawTemplate 一併右移）。
    // 2026-07-27 客訴：往者 1 位／2 位時姓名沒有在框中置中（框本身不動）。1 位只用中欄、2 位用中欄＋
    // 右欄，都是為 3+ 位矩陣設計的固定欄位，落在框中軸右側；先做過「整組左移 0.3cm」的固定位移，實印
    // 仍不準（1 位變成偏左 0.19cm、2 位偏右 0.18cm，方向相反，固定位移救不了）。改為**依實際字級動態
    // 置中**於框中軸 FrameCenterX：見 DeadColumnsX。3+ 位維持原 2×3 矩陣欄位不動。
    // 「1 位／2 位」判定沿用 PrintTemplateSelector.SlotTier 的 slot-based 語意（與薦牌變體/字級同一套，
    // 不可改用 Count 數總數——名字填在後面欄位有空洞時會誤判，見 PrintTemplateSelector remarks）。
    private static void DrawDeadNamesInWindow(LayersDescriptor layers, string?[] deadNames, double paraFontSizeCm)
    {
        const double topRowY = DeadTopRowY;         // 5.7388
        const double windowGapBottom = 11.4427;     // 「靈」字上緣，硬邊界
        const double safetyMargin = 0.2;
        // 方框可用高：topRowY 到「靈」字上緣扣安全邊界（比照薦牌 DeadMatrixHeight 的固定方框概念）
        // ⚠️ 2026-08-17 起這個值只約束 **1／2 位**（3+ 位不縮字，見下方）。
        const double boxHeight = windowGapBottom - topRowY - safetyMargin; // 5.5039

        var d = deadNames;

        // 字級與下排起點：**與薦牌 TabletRenderer.DrawDeadNames 同一套分流**（2026-08-17 使用者指定
        // 「資料卡也不縮字，跟薦牌規則一樣」）——
        //   3+ 位 → MatrixLayoutNoShrink：字級恆＝paraFontSizeCm（0.6cm），**不因字數再縮**。
        //           ⚠️ 刻意沒有溢出防線：鏈高 ≥10 單位會越過「靈」上緣（6 位×5 字 ≈ 0.90cm）。
        //           這是使用者在「保留最後防線」與「完全不縮」之間明確選的後者，與薦牌 3+ 位矩陣
        //           同型（見 TabletRenderer.DeadTextBottom / VerticalText.MatrixLayoutNoShrink 註解）。
        //           **不要「順手」把它改回 MatrixLayout**——反向鎖見
        //           RendererSmokeTests.DataCard_ThreePlusDead_KeepsBaseFontSize_EvenWhenOverflowing。
        //   1／2 位 → MatrixLayout：仍受 boxHeight 節制而等比縮。這**不是漏改**：薦牌的規則本來就是
        //           「1／2 位有防線（GroupFontPt + DeadTextBottom）、只有 3+ 位矩陣退出」，
        //           2026-08-06 客訴（往者壓到預印「靈位」）的實際路徑正是 2 位分支。
        // 下排起點兩者語意相同：＝上排（有配對者）最長字數 +1 個字高間距後動態決定。
        var (fontCm, bottomOffset) = PrintTemplateSelector.SlotTier(d) > 2
            ? VerticalText.MatrixLayoutNoShrink(
                paraFontSizeCm,
                (d[0], d[5]), (d[1], d[3]), (d[2], d[4]))
            : VerticalText.MatrixLayout(
                paraFontSizeCm, boxHeight,
                (d[0], d[5]), (d[1], d[3]), (d[2], d[4]));
        var fontPt = fontCm * PointsPerCm;
        var bottomRowY = topRowY + bottomOffset;

        // 欄位 X 必須在字級算完之後才決定：直書 CJK 字寬≈字級，置中位置隨縮字而變（同薦牌 DeadCenterX 註解）
        var (leftX, centerX, rightX) = DeadColumnsX(deadNames, fontCm);

        DrawVerticalName(layers, topRowY, centerX, fontPt, d[0]);    // 1st 中間上
        DrawVerticalName(layers, topRowY, rightX, fontPt, d[1]);     // 2nd 右邊上
        DrawVerticalName(layers, topRowY, leftX, fontPt, d[2]);      // 3rd 左邊上
        DrawVerticalName(layers, bottomRowY, rightX, fontPt, d[3]);  // 4th 右邊下
        DrawVerticalName(layers, bottomRowY, leftX, fontPt, d[4]);   // 5th 左邊下
        DrawVerticalName(layers, bottomRowY, centerX, fontPt, d[5]); // 6th 中間下
    }

    /// <summary>
    /// 堂號：兩半分列窗框內「故」字左右（右＝<paramref name="first"/>、左＝<paramref name="second"/>，
    /// 直書右起故右邊先讀），比照薦牌 <c>TabletRenderer</c> 的堂號版面。
    /// </summary>
    /// <remarks>
    /// **刻意與薦牌的繪製手法不同**：薦牌用橫排 <c>DrawText</c> + 窄欄自動換行擠出「一格兩字」，
    /// 因此需要 <c>TabletRenderer.HallTopOf</c> 那個「≥2 字上移 0.2cm」的補償（vMiddle 只用單字高
    /// 算置中，不知道實際渲染成兩列 → 重心下沉）。這裡改用既有的 <see cref="DrawVerticalName"/>
    /// （<c>VerticalText.Stack</c> 每字一行、LineHeight 1），列數是明確的 → 直接以實際字數置中，
    /// 1／2／3 字都自然正確，不需要也不該再抄那個補償。**不要為了「跟薦牌統一」把這裡改回橫排。**
    /// </remarks>
    private static void DrawHallName(LayersDescriptor layers, string? first, string? second)
    {
        if (string.IsNullOrWhiteSpace(first) && string.IsNullOrWhiteSpace(second)) return;

        var (leftX, rightX, fontCm) = HallColumns(first, second);
        var fontPt = fontCm * PointsPerCm;

        // 每側**各自**在可用帶內垂直置中（左右字數可能不同：SplitHallName 對 3 字／5 字以上會整串
        // 進 First、Second 為空）。字數用 ElementCount 而非 .Length——增補平面字（𡍼 等）會多算一列。
        DrawVerticalName(layers, HallTopOf(first), rightX, fontPt, first);
        DrawVerticalName(layers, HallTopOf(second), leftX, fontPt, second);

        double HallTopOf(string? segment)
            => HallBandTop + (HallBandHeight - VerticalText.ElementCount(segment) * fontCm) / 2;
    }

    /// <summary>
    /// 堂號左右兩欄的 X 起點（cm，＝該欄文字左緣）與整組統一字級（cm）。
    /// </summary>
    /// <remarks>
    /// X：各側在「窗框內緣 ↔『故』字邊」的空白帶置中——左帶 <see cref="FrameInnerLeft"/>~
    /// <see cref="GlyphLeft"/>、右帶 <see cref="GlyphRight"/>~<see cref="FrameInnerRight"/>，各寬 0.955cm。
    /// 直書 CJK 字寬 ≈ 字級，所以左緣要用「帶中心 − 字級/2」回推，必須在字級算完之後才決定
    /// （同 <see cref="DeadColumnsX"/> 的理由）。
    /// 字級：起點 <see cref="HallBaseFontCm"/>（與薦牌／文牒堂號同 0.6cm），只有當某側字數在該字級下
    /// 會越過 <see cref="HallBandBottom"/>（＝亡者矩陣上緣）才整組等比縮——沿用 <c>GroupFontPt</c>，
    /// 與往者／陽上的縮字語意一致。實務上 1、2 字都維持 0.6cm，只有 3 字（3 字堂號整串進 First）會縮。
    /// internal 供 <c>Ceremony.Infrastructure.Tests</c> 斷言落點（PDF 內無法直接量測座標）。
    /// </remarks>
    internal static (double LeftX, double RightX, double FontCm) HallColumns(string? first, string? second)
    {
        var fontPt = VerticalText.GroupFontPt(
            HallBaseFontCm * PointsPerCm,
            (first, HallBandHeight),
            (second, HallBandHeight));
        var fontCm = fontPt / PointsPerCm;

        var leftX = (FrameInnerLeft + GlyphLeft) / 2 - fontCm / 2;    // 0.6cm 時 15.9505
        var rightX = (GlyphRight + FrameInnerRight) / 2 - fontCm / 2; // 0.6cm 時 18.0055
        return (leftX, rightX, fontCm);
    }

    /// <summary>
    /// 窗框內亡者三欄的 X 起點（cm，＝該欄文字左緣）：左＝d[2]/d[4]、中＝d[0]/d[5]、右＝d[1]/d[3]。
    /// </summary>
    /// <remarks>
    /// 3+ 位往者：沿用 2×3 矩陣的固定欄位（中欄 16.985、欄距 0.75）。
    /// 1、2 位往者（2026-07-27 客訴「沒有置中」）：改依 <paramref name="fontCm"/> 動態置中於框中軸
    /// <see cref="FrameCenterX"/>——直書 CJK 字寬≈字級，所以欄位左緣要用「中軸 − 該組總寬/2」回推，
    /// 固定位移量做不到（字級 0.8/0.5cm、位數 1/2 各有不同總寬）。
    /// * 只有 1 個名字（不論落在 d[0] 或 d[1]）：單欄置中，左緣＝中軸 − 字級/2
    /// * 2 個名字：對稱分居中軸左右，中間留 <see cref="FewDeadColumnGap"/>（比照薦牌 2 位分支）；
    ///   方向為 d[0]（往者一）在右、d[1]（往者二）在左（2026-07-31 客訴修正，直書右起），
    ///   所以此分支回傳的 CenterX（給 d[0]）在幾何上位於 RightX（給 d[1]）右側——tuple 名稱是
    ///   「矩陣欄位槽位」語意，不是幾何左右。
    /// internal 供 <c>Ceremony.Infrastructure.Tests</c> 斷言置中結果（PDF 內無法直接量測座標）。
    /// </remarks>
    internal static (double LeftX, double CenterX, double RightX) DeadColumnsX(string?[] deadNames, double fontCm)
    {
        const double matrixCenterX = 16.285 - 0.1 + FrameShiftX; // 16.985（置中值 16.185 再右移 0.8cm）
        const double columnGap = 0.75;

        if (PrintTemplateSelector.SlotTier(deadNames) > 2)
            return (matrixCenterX - columnGap, matrixCenterX, matrixCenterX + columnGap);

        // tier 1/2 保證 d[2..5] 全空，只會用到「中欄＝d[0]」與「右欄＝d[1]」
        var hasFirst = !string.IsNullOrWhiteSpace(deadNames[0]);
        var hasSecond = !string.IsNullOrWhiteSpace(deadNames[1]);
        var singleX = FrameCenterX - fontCm / 2;

        if (hasFirst && hasSecond)
        {
            // 2026-07-31 客訴：直書由右往左讀，往者一必須在右、往者二在左（先前左右相反）。
            // 與薦牌 TabletRenderer 2 位分支同向（該處已是 One 右、Two 左）。
            var first = FrameCenterX + FewDeadColumnGap / 2;            // d[0]（往者一）在右
            var second = FrameCenterX - FewDeadColumnGap / 2 - fontCm;  // d[1]（往者二）在左
            return (second - columnGap, first, second);
        }

        return (singleX - columnGap, singleX, singleX);
    }

    private static void DrawVerticalName(LayersDescriptor layers, double top, double left, double fontPt, string? text)
    {
        if (string.IsNullOrEmpty(text)) return;
        // 直書刻意不設 .Width()（見 VerticalText 頂部注解：窄欄自動換行會被 QuestPDF 靜默丟字）
        layers.Layer()
            .TranslateX((float)left, Unit.Centimetre)
            .TranslateY((float)top, Unit.Centimetre)
            .Text(VerticalText.Stack(text)).FontSize((float)fontPt).FontFamily(FontFamily).LineHeight(1f);
    }

    // 編號欄：抬頭（NumberTitle）＋固定 0.3cm 空隙＋號碼。空隙用 Row 的 Spacing，讓版面引擎依抬頭
    // 「實際渲染寬度」定位號碼——半形抬頭（"No"）與全形抬頭（"信"/"寺"）字寬不同，實際量測才會準。
    // 抬頭為空時只印號碼（無前導空隙，起於 left）；號碼為空時只印抬頭。
    private static void DrawNumberField(
        LayersDescriptor layers,
        double top, double left, double width,
        double fontCm,
        string? title, string? number)
    {
        var hasTitle = !string.IsNullOrEmpty(title);
        var hasNumber = !string.IsNullOrEmpty(number);
        if (!hasTitle && !hasNumber) return;
        var fontPt = (float)(fontCm * PointsPerCm);
        var gapPt = (float)(0.3 * PointsPerCm);

        layers.Layer()
            .TranslateX((float)left, Unit.Centimetre)
            .TranslateY((float)top, Unit.Centimetre)
            .Width((float)width, Unit.Centimetre)
            .Row(row =>
            {
                row.Spacing(gapPt); // 抬頭與號碼之間固定 0.3cm（僅在兩者都存在時生效）
                if (hasTitle) row.AutoItem().Text(title).FontSize(fontPt).FontFamily(FontFamily).LineHeight(1f);
                if (hasNumber) row.AutoItem().Text(number).FontSize(fontPt).FontFamily(FontFamily).LineHeight(1f);
            });
    }

    private static void DrawText(
        LayersDescriptor layers,
        double top, double left, double width, double height,
        double fontCm,
        string? text)
    {
        if (string.IsNullOrEmpty(text)) return;
        _ = height; // 保留參數只為了讓每個呼叫點對照 printing-reports-positions.md 的 RDLC Height 值，排版不需要
        var fontPt = (float)(fontCm * PointsPerCm);

        // RDLC 的 Height 很貼齊字高；若直接用 .Height() 約束，QuestPDF 預設行高（>字級）會超出而被裁切 → 整段不顯示。
        // 改以 translate 位移（不裁切），並把行高壓到 1.0 倍字級對齊單行套印。
        layers.Layer()
            .TranslateX((float)left, Unit.Centimetre)
            .TranslateY((float)top, Unit.Centimetre)
            .Width((float)width, Unit.Centimetre)
            .Text(text).FontSize(fontPt).FontFamily(FontFamily).LineHeight(1f);
    }

    private static byte[] LoadTemplate(string fileName)
    {
        var asm = Assembly.GetExecutingAssembly();
        var name = asm.GetManifestResourceNames().Single(n => n.EndsWith(fileName, StringComparison.Ordinal));
        using var stream = asm.GetManifestResourceStream(name)!;
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return ms.ToArray();
    }
}

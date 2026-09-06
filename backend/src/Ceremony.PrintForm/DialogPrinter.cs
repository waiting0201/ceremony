using System.Drawing.Printing;
using System.Runtime.InteropServices;
using Ceremony.Domain.Reports;
using static Ceremony.PrintForm.PrintDialogNative;

namespace Ceremony.PrintForm;

/// <summary>
/// 決策 11 的送印路徑：**自己帶一份 DEVMODE 進舊版列印對話框，然後自己把 PDF 畫到紙上**。
/// </summary>
/// <remarks>
/// <para>
/// 這是舊系統 <c>SignupForm.cs:1764-1799</c> ＋ <c>:1732-1762</c> 的等價物，差別只在
/// 內容來源是 QuestPDF 產的 PDF（經 PDFium）而不是 RDLC 產的 EMF。
/// </para>
/// <para>
/// <b>不變式（改這個檔之前先讀）：這條路徑不得寫入任何共用系統狀態。</b>
/// 沒有 <c>SetPrinter</c>、沒有還原 journal、沒有 <c>prntvpt</c> 預檢、沒有黑名單。
/// 決策 9a～9d 整個系列存在的唯一理由是「我們不擁有那個列印工作，只能去改機器的共用設定」；
/// 擁有之後，那份共用狀態一格都不必碰。在這裡加一行 <c>SetPrinter</c> 不是多一層保險，是純風險。
/// </para>
/// </remarks>
internal static class DialogPrinter
{
    /// <summary>DEVMODE 的來源。三選一而不是猜一個寫死——理由見 <see cref="PrinterInfo2Prefix"/>。</summary>
    internal enum DevModeSource
    {
        /// <summary>GetPrinter Level 2 的 pDevMode。預設，繞開每使用者預設那一份。</summary>
        Printer,

        /// <summary>DocumentProperties(DM_OUT_BUFFER)＝每使用者預設，也就是現場出問題的那一份。</summary>
        User,

        /// <summary>不給 hDevMode，讓對話框自己去取（＝Chromium 今天的行為，對照組用）。</summary>
        None,
    }

    internal sealed record Options(
        string PdfPath,
        IntPtr Owner,
        string? ReportType,
        bool NoForm,
        DevModeSource Source,
        PrintScalePolicy.ScaleMode Scale,
        string? JobName,
        string? CalibrationPath = null,
        // 2026-09-06 使用者要求的「自動選紙只讀名稱」開關（--ignore-size，預設關）。
        // 與 NoForm 是兩個獨立的軸：NoForm ＝完全不選紙，這個是「選、但不看尺寸」。
        bool FormIgnoreSize = false);

    /// <summary>一行 NDJSON 的內容。呼叫端負責序列化。</summary>
    internal sealed record Line(string Event, IReadOnlyDictionary<string, object?> Fields);

    /// <summary>
    /// 跑完整條路徑。<paramref name="emit"/> 會被呼叫兩次以上：
    /// <c>dialog-shown</c>（**在對話框開啟之前** flush）與最後一行帶 <c>result</c> 的。
    /// </summary>
    /// <remarks>
    /// 第一行必須在 <c>PrintDlg</c> 之前送出，因為那支是 modal 的——呼叫端要靠它
    /// 「對話框已經在螢幕上」就 resolve UI，**絕不能等到印完**。
    /// 這是 blueprint 決策 8 的教訓（<c>webContents.print</c> 的 callback 有時不回來，
    /// UI 永久卡在「列印中」）在新路徑上的守法。
    /// </remarks>
    internal static Dictionary<string, object?> Run(Options opt, Action<Line> emit)
    {
        var fields = new Dictionary<string, object?>();

        var settings = new PrinterSettings();
        if (!settings.IsValid)
        {
            fields["result"] = PrintDialogResults.NoDefaultPrinter;
            return fields;
        }

        var printerName = settings.PrinterName;
        fields["devmodeSource"] = opt.Source.ToString().ToLowerInvariant();

        // ① 紙張預選：與決策 9 完全相同的比對，但命中之後改的是**我們手上這份 copy**。
        IntPtr hDevMode = IntPtr.Zero;
        if (opt.Source != DevModeSource.None)
        {
            hDevMode = BuildDevMode(printerName, opt, settings, fields);
        }

        // ② 對話框開啟前先把這一行送出去（見 remarks）。
        emit(new Line("dialog-shown", new Dictionary<string, object?>(fields)));

        var pd = new PRINTDLG
        {
            lStructSize = (uint)Marshal.SizeOf<PRINTDLG>(),
            hwndOwner = opt.Owner,
            hDevMode = hDevMode,
            // 刻意**不設** PD_NOPAGENUMS：頁面範圍是硬需求（卡紙續印，見決策 4）。
            Flags = PD_RETURNDC | PD_USEDEVMODECOPIESANDCOLLATE | PD_NOSELECTION | PD_HIDEPRINTTOFILE,
            nFromPage = 1,
            nToPage = 1,
            nMinPage = 1,
            nMaxPage = ushort.MaxValue,
            nCopies = 1,
        };

        bool ok = PrintDlg(ref pd);
        uint dlgErr = ok ? 0 : CommDlgExtendedError();

        try
        {
            if (!ok)
            {
                // CommDlgExtendedError()==0 ⇒ 使用者自己取消。**這不是錯誤**，呼叫端不得顯示紅字。
                fields["result"] = dlgErr == 0 ? PrintDialogResults.Cancelled : PrintDialogResults.DialogFailed;
                if (dlgErr != 0) fields["win32"] = (int)dlgErr;
                return fields;
            }

            // 使用者可以在對話框裡換印表機 ⇒ 校正值必須查**他真正選的那一台**，不是預設那台。
            var chosen = ReadChosenDevice(pd.hDevNames) ?? printerName;
            fields["chosenPrinter"] = chosen != printerName ? "other" : "default";
            fields["printerHash"] = PrinterFormApplier.HashPrinterName(chosen);
            fields["copies"] = pd.nCopies;

            return Render(pd, opt, fields, chosen);
        }
        finally
        {
            if (pd.hDC != IntPtr.Zero) DeleteDC(pd.hDC);
            FreeIf(pd.hDevMode);
            FreeIf(pd.hDevNames);
        }
    }

    // ───────────────────────── DEVMODE ─────────────────────────

    private static IntPtr BuildDevMode(
        string printerName, Options opt, PrinterSettings settings, Dictionary<string, object?> fields)
    {
        var defaults = new NativeMethods.PRINTER_DEFAULTS { DesiredAccess = NativeMethods.PRINTER_ACCESS_USE };
        if (!NativeMethods.OpenPrinter(printerName, out var hPrinter, ref defaults))
        {
            fields["devmodeError"] = Marshal.GetLastWin32Error();
            return IntPtr.Zero;
        }

        IntPtr owned = IntPtr.Zero;
        IntPtr ownedUser = IntPtr.Zero;
        try
        {
            IntPtr src = opt.Source == DevModeSource.User
                ? ReadUserDefault(hPrinter, printerName, ref ownedUser)
                : ReadPrinterDefault(hPrinter, ref owned);

            // <c>PRINTER_INFO_2.pDevMode</c> **允許是 NULL**（文件明說），而且有驅動就是不給。
            // 原本這裡直接放棄 ⇒ 對話框拿不到我們那份 DEVMODE，於是兩件事同時發生而且都沒有聲音：
            //   ① 自動選紙靜默失效（使用者開著它，紙卻沒被選）
            //   ② 對話框**退回自己去讀每使用者預設**——那正是決策 11 整條路要繞開的東西
            // 所以退而求其次去拿 DocumentProperties 那一份（＝每使用者預設）：
            // 它仍然是「我們自己手上的一份 copy」，改它不寫回系統，決策 11 的不變式不受影響。
            if (src == IntPtr.Zero && opt.Source == DevModeSource.Printer)
            {
                src = ReadUserDefault(hPrinter, printerName, ref ownedUser);
                if (src != IntPtr.Zero) fields["devmodeSource"] = "printer→user";
            }

            if (src == IntPtr.Zero)
            {
                fields["devmodeResult"] = "none";
                return IntPtr.Zero;
            }

            int total = Marshal.ReadInt16(src, NativeMethods.OffsetSize)
                        + Marshal.ReadInt16(src, NativeMethods.OffsetDriverExtra);
            if (total <= 0)
            {
                fields["devmodeResult"] = "bad-size";
                return IntPtr.Zero;
            }

            var hMem = GlobalAlloc(GMEM_MOVEABLE, (UIntPtr)(uint)total);
            if (hMem == IntPtr.Zero)
            {
                fields["devmodeResult"] = "alloc-failed";
                return IntPtr.Zero;
            }

            var dst = GlobalLock(hMem);
            try
            {
                var tmp = new byte[total];
                Marshal.Copy(src, tmp, 0, total);
                Marshal.Copy(tmp, 0, dst, total);

                if (!opt.NoForm) SelectForm(dst, opt.ReportType, settings, fields, opt.FormIgnoreSize);
            }
            finally
            {
                GlobalUnlock(hMem);
            }

            return hMem;
        }
        finally
        {
            if (owned != IntPtr.Zero) Marshal.FreeHGlobal(owned);
            if (ownedUser != IntPtr.Zero) Marshal.FreeHGlobal(ownedUser);
            NativeMethods.ClosePrinter(hPrinter);
        }
    }

    private static IntPtr ReadUserDefault(IntPtr hPrinter, string printerName, ref IntPtr owned)
    {
        int size = NativeMethods.DocumentProperties(IntPtr.Zero, hPrinter, printerName, IntPtr.Zero, IntPtr.Zero, 0);
        if (size <= 0) return IntPtr.Zero;

        owned = Marshal.AllocHGlobal(size);
        return NativeMethods.DocumentProperties(
            IntPtr.Zero, hPrinter, printerName, owned, IntPtr.Zero, NativeMethods.DM_OUT_BUFFER) == NativeMethods.IDOK
            ? owned
            : IntPtr.Zero;
    }

    private static IntPtr ReadPrinterDefault(IntPtr hPrinter, ref IntPtr owned)
    {
        GetPrinter(hPrinter, 2, IntPtr.Zero, 0, out int needed);
        if (needed <= 0) return IntPtr.Zero;

        owned = Marshal.AllocHGlobal(needed);
        if (!GetPrinter(hPrinter, 2, owned, needed, out _)) return IntPtr.Zero;

        return Marshal.ReadIntPtr(owned, OffsetInfo2DevMode);
    }

    /// <summary>
    /// 舊系統 <c>SignupForm.cs:1770-1787</c> 那個比對迴圈的等價物——但比它嚴格。
    /// </summary>
    /// <remarks>
    /// 沿用 <see cref="PrinterFormMatcher"/>（±0.5mm 容差）與 <see cref="PrinterFormPolicy"/>
    /// （只有 Exact ＋實體印表機才選）。舊系統是純字串比對、尺寸不符照樣用，而且**靜默降級無提示**。
    /// 保留 9b 的保守規則有兩個理由：一是「靜默套一張已知不對的紙只會讓現場更晚發現表單建錯」，
    /// 二是不改就不必重驗。
    ///
    /// <paramref name="ignoreSize"/>（2026-09-06，預設 false）打開時就退回舊系統那種純名稱比對——
    /// 但**不是靜默的**：`formResult` 寫 <c>mismatch-applied</c>、`formMismatchMm` 照樣記差值，
    /// 對話框開著時也照樣提示。舊系統的問題從來不是「用了尺寸不符的表單」，是「沒人知道它用了」。
    /// </remarks>
    private static void SelectForm(
        IntPtr pDevMode, string? reportType, PrinterSettings settings, Dictionary<string, object?> fields,
        bool ignoreSize = false)
    {
        if (string.IsNullOrWhiteSpace(reportType)) return;
        if (!ReportPageSizes.TryGet(reportType, out var page)) return;

        fields["formTarget"] = page.FormName;

        var forms = PrinterFormApplier.ReadDriverForms(settings);
        var match = PrinterFormMatcher.Match(reportType, forms);

        // 與 PrinterFormApplier.Apply 同一步：驅動說沒有時再問一次 spooler，把「沒建」與
        // 「建了但驅動沒列出」分開（見 PrinterFormMatcher.FormMatch.NotListed）。兩條路徑的
        // 分類必須一致，否則現場同一台機器會依「用哪條路印」得到兩種不同的說法。
        if (match.Match == PrinterFormMatcher.FormMatch.NotFound)
        {
            try
            {
                match = PrinterFormMatcher.Refine(
                    reportType, match, PrinterFormApplier.ReadServerForms(settings.PrinterName));
            }
            catch
            {
                // 純診斷分類，失敗就維持 not-found。
            }
        }

        var decision = PrinterFormPolicy.Decide(match.Match, IsVirtual(settings), ignoreSize);

        if (!PrinterFormPolicy.WillApply(decision))
        {
            fields["formResult"] = PrinterFormPolicy.ToResult(decision);

            // 表單名這條路走不通時的退路：直接給寬高，不需要表單 ID（決策 9f 的根本解法）。
            // formResult 維持原值——「表單沒選到」仍然是事實，現場的 runbook 動作也還是那一個；
            // 走沒走退路由獨立的 customSize 欄位講，兩件事不要擠進同一格。
            if (PrinterFormPolicy.DecideCustomSize(decision) == PrinterFormPolicy.CustomSizeDecision.Apply)
                ApplyCustomSize(pDevMode, page, fields);

            return;
        }

        // 旗標與值必須同進退（決策 9a 的不變式，SSoT 在 Domain）。
        var kind = match.Form!.Value.Kind;
        uint cur = (uint)Marshal.ReadInt32(pDevMode, NativeMethods.OffsetFields);
        Marshal.WriteInt16(pDevMode, NativeMethods.OffsetPaperSize, kind);
        Marshal.WriteInt16(pDevMode, NativeMethods.OffsetPaperLength, 0);
        Marshal.WriteInt16(pDevMode, NativeMethods.OffsetPaperWidth, 0);
        Marshal.WriteInt32(pDevMode, NativeMethods.OffsetFields, (int)DevModePaperFields.ForFormSelection(cur));

        fields["formResult"] = PrinterFormPolicy.AppliedResult(decision);
        fields["formKind"] = kind;

        // 明知不符還是選了 ⇒ 差值一定要留下。這一格是日後回頭查「印出來少一截」時唯一的線索，
        // 而那正是 2026-09-03 那份 log 能查出普桌資料卡 5mm 的方式。
        if (decision == PrinterFormPolicy.FormApplyDecision.ApplyIgnoringSize)
            fields["formMismatchMm"] = $"{match.WidthDiffMm:0.#}x{match.HeightDiffMm:0.#}";
    }

    /// <summary>
    /// 退路：<c>DMPAPER_USER</c> ＋ 自訂寬高，繞開「驅動有沒有把表單列出來」這件事。
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>只有這條路徑能這樣做</b>：改的是我們自己帶進對話框的 DEVMODE copy，用完即棄。
    /// 檢視器路徑改的是每使用者預設（全域、持久化），在那裡塞自訂尺寸會外溢到 Word/Excel。
    /// </para>
    /// <para>
    /// <b>寫了不代表生效</b>：不少驅動會靜默忽略自訂尺寸或夾到最近的內建紙。所以真正的驗證不在這裡，
    /// 而在對話框回來之後用 <c>GetDeviceCaps</c> 量到的實體紙（<see cref="CheckPaper"/> 的
    /// <c>paperMatch</c>）——那是**裝置實際採用**的尺寸，比回讀 DEVMODE 更接近事實。
    /// </para>
    /// </remarks>
    private static void ApplyCustomSize(
        IntPtr pDevMode, ReportPageSizes.PageSize page, Dictionary<string, object?> fields)
    {
        short w = DevModePaperFields.ToTenthsMm(page.WidthMm);
        short h = DevModePaperFields.ToTenthsMm(page.HeightMm);
        if (w == 0 || h == 0)
        {
            fields["customSize"] = "bad-size";
            return;
        }

        // 旗標與值同進退（決策 9a 的不變式）：三個旗標都設，三個值都寫。
        uint cur = (uint)Marshal.ReadInt32(pDevMode, NativeMethods.OffsetFields);
        Marshal.WriteInt16(pDevMode, NativeMethods.OffsetPaperSize, DevModePaperFields.PaperKindUser);
        Marshal.WriteInt16(pDevMode, NativeMethods.OffsetPaperWidth, w);
        Marshal.WriteInt16(pDevMode, NativeMethods.OffsetPaperLength, h);
        Marshal.WriteInt32(pDevMode, NativeMethods.OffsetFields,
            unchecked((int)DevModePaperFields.ForCustomSize(cur)));

        fields["customSize"] = $"{page.WidthMm:0.#}x{page.HeightMm:0.#}mm";
    }

    private static bool IsVirtual(PrinterSettings settings)
    {
        var n = settings.PrinterName;
        return n.Contains("PDF", StringComparison.OrdinalIgnoreCase)
               || n.Contains("XPS", StringComparison.OrdinalIgnoreCase)
               || n.Contains("OneNote", StringComparison.OrdinalIgnoreCase)
               || n.Contains("Fax", StringComparison.OrdinalIgnoreCase);
    }

    // ───────────────────────── 送印 ─────────────────────────

    private static Dictionary<string, object?> Render(
        PRINTDLG pd, Options opt, Dictionary<string, object?> fields, string chosenPrinter)
    {
        var hdc = pd.hDC;
        if (hdc == IntPtr.Zero)
        {
            fields["result"] = PrintDialogResults.DialogFailed;
            fields["error"] = "PD_RETURNDC 沒有回傳 DC";
            return fields;
        }

        var metrics = ReadMetrics(hdc, fields);
        var calibration = LoadCalibration(opt.CalibrationPath, chosenPrinter, fields);
        CheckPaper(metrics, opt.ReportType, fields);

        PdfiumNative.InitLibrary();
        using var file = new PdfFileAccess(opt.PdfPath);
        var doc = file.Load();
        if (doc == IntPtr.Zero)
        {
            fields["result"] = PrintDialogResults.RenderFailed;
            fields["error"] = $"pdfium={PdfiumNative.GetLastError()}";
            PdfiumNative.DestroyLibrary();
            return fields;
        }

        try
        {
            int pageCount = PdfiumNative.GetPageCount(doc);
            var pages = PrintPageRange.Resolve(pd.Flags, pd.nFromPage, pd.nToPage, pageCount);
            fields["pages"] = pages.Count;
            fields["pageCount"] = pageCount;
            fields["range"] = pages.Count == 0 ? null : $"{pages[0]}-{pages[^1]}";

            if (pages.Count == 0)
            {
                fields["result"] = PrintDialogResults.RenderFailed;
                fields["error"] = "PDF 沒有任何頁";
                return fields;
            }

            var di = new DOCINFO
            {
                cbSize = Marshal.SizeOf<DOCINFO>(),
                lpszDocName = opt.JobName ?? "寶覺寺法會報名系統",
            };

            // StartDoc 成功時回傳的**就是 spooler 的 job id**——記下來，現場才有辦法把
            // 「我們送出去了」與 Windows 列印佇列裡的那一筆對起來。沒有它時，
            // 「按了列印，印表機沒有反應」在紀錄上與「我們根本沒送」長得一樣（2026-08-18 客訴）。
            int jobId = StartDoc(hdc, ref di);
            if (jobId <= 0)
            {
                fields["result"] = PrintDialogResults.DriverRejected;
                fields["win32"] = Marshal.GetLastWin32Error();
                return fields;
            }

            fields["jobId"] = jobId;

            foreach (var pageNo in pages)
            {
                if (!RenderOne(hdc, doc, pageNo - 1, metrics, opt.Scale, calibration, fields))
                {
                    AbortDoc(hdc);
                    return fields;
                }
            }

            if (EndDoc(hdc) <= 0)
            {
                fields["result"] = PrintDialogResults.DriverRejected;
                fields["win32"] = Marshal.GetLastWin32Error();
                return fields;
            }

            fields["result"] = PrintDialogResults.Printed;
            return fields;
        }
        finally
        {
            PdfiumNative.CloseDocument(doc);
            PdfiumNative.DestroyLibrary();
        }
    }

    private static bool RenderOne(
        IntPtr hdc, IntPtr doc, int pageIndex, PrintScalePolicy.DeviceMetrics metrics,
        PrintScalePolicy.ScaleMode scale, PrintCalibration calibration, Dictionary<string, object?> fields)
    {
        var page = PdfiumNative.LoadPage(doc, pageIndex);
        if (page == IntPtr.Zero)
        {
            fields["result"] = PrintDialogResults.RenderFailed;
            fields["error"] = $"第 {pageIndex + 1} 頁載入失敗，pdfium={PdfiumNative.GetLastError()}";
            return false;
        }

        try
        {
            double pageWpt = PdfiumNative.GetPageWidth(page);
            double pageHpt = PdfiumNative.GetPageHeight(page);
            var dest = PrintScalePolicy.Compute(pageWpt, pageHpt, metrics, scale, calibration);

            if (dest.IsEmpty)
            {
                fields["result"] = PrintDialogResults.RenderFailed;
                fields["error"] = $"第 {pageIndex + 1} 頁算不出目標矩形";
                return false;
            }

            // 只記第一頁——同一份 PDF 的每頁尺寸相同，記 5000 行沒有意義。
            fields.TryAdd("destRect", $"{dest.X},{dest.Y},{dest.Width}x{dest.Height}");
            fields.TryAdd("rotate", dest.Rotate);
            fields.TryAdd("scalePct", PrintScalePolicy.ScalePercent(pageWpt, pageHpt, metrics, dest));
            fields.TryAdd("pagePt", $"{Math.Round(pageWpt, 1)}x{Math.Round(pageHpt, 1)}");

            // 另一個 fit 基準會給的答案——B9 候選根因 ③（Chromium fit 的是可列印區還是整張紙）
            // 靠這一格分辨，不必再跑一輪現場。不送印，只記錄。
            var alt = PrintScalePolicy.Compute(pageWpt, pageHpt, metrics, PrintScalePolicy.ScaleMode.FitPhysical);
            if (!alt.IsEmpty) fields.TryAdd("destRectPhysical", $"{alt.X},{alt.Y},{alt.Width}x{alt.Height}");

            if (StartPage(hdc) <= 0)
            {
                fields["result"] = PrintDialogResults.DriverRejected;
                fields["win32"] = Marshal.GetLastWin32Error();
                return false;
            }

            PdfiumNative.RenderPage(
                hdc, page, dest.X, dest.Y, dest.Width, dest.Height, dest.Rotate,
                PdfiumNative.FPDF_ANNOT | PdfiumNative.FPDF_PRINTING);

            if (EndPage(hdc) <= 0)
            {
                fields["result"] = PrintDialogResults.DriverRejected;
                fields["win32"] = Marshal.GetLastWin32Error();
                return false;
            }

            return true;
        }
        finally
        {
            PdfiumNative.ClosePage(page);
        }
    }

    /// <summary>
    /// 查這台印表機的位置校正值。讀不到一律當成「沒有校正」——**永不讓列印因此失敗**。
    /// </summary>
    /// <remarks>
    /// 查的是使用者在對話框裡**真正選中**的那一台（不是預設那台），用的雜湊與診斷紀錄同一個
    /// （<see cref="PrinterFormApplier.HashPrinterName"/>），否則會出現「校正設了卻查不到」。
    /// </remarks>
    private static PrintCalibration LoadCalibration(
        string? path, string printerName, Dictionary<string, object?> fields)
    {
        if (string.IsNullOrWhiteSpace(path)) return PrintCalibration.None;

        string? json = null;
        try
        {
            if (File.Exists(path)) json = File.ReadAllText(path);
        }
        catch (IOException)
        {
            fields["calResult"] = "read-failed";
            return PrintCalibration.None;
        }
        catch (UnauthorizedAccessException)
        {
            fields["calResult"] = "read-failed";
            return PrintCalibration.None;
        }

        var cal = PrintCalibrationStore.Lookup(json, PrinterFormApplier.HashPrinterName(printerName));

        // 只在真的有校正時記——沒校正是常態，記了只是讓每一行都變長。
        if (!cal.IsZero) fields["calMm"] = $"{cal.DxMm:0.##}x{cal.DyMm:0.##}";
        return cal;
    }

    /// <summary>
    /// 驅動**最後實際採用**的紙，跟這份報表要的紙對不對得上。
    /// </summary>
    /// <remarks>
    /// <c>formResult</c> 說的是我們寫了什麼，這一格說的是驅動用了什麼——兩者可以不一致
    /// （驅動靜默忽略自訂尺寸、或夾到最近的內建紙）。1:1 之下紙錯了就是整份印在錯的位置，
    /// 沒有 fit 幫忙縮進紙裡遮掩過去，所以這一格必須看得見。
    /// </remarks>
    private static void CheckPaper(
        PrintScalePolicy.DeviceMetrics m, string? reportType, Dictionary<string, object?> fields)
    {
        if (!ReportPageSizes.TryGet(reportType, out var page)) return;
        if (m.DpiX <= 0 || m.DpiY <= 0) return;

        double wMm = m.PhysicalWidthPx / (double)m.DpiX * 25.4;
        double hMm = m.PhysicalHeightPx / (double)m.DpiY * 25.4;

        fields["paperMatch"] = ReportPageSizes.ToResult(ReportPageSizes.MatchPaper(page, wMm, hMm));

        // 這台的不可列印邊界會不會吃到內容（2026-07-17「薦牌 5 位陽上只印出 3 位」的自動化版）。
        double marginXMm = m.OffsetXPx / (double)m.DpiX * 25.4;
        double marginYMm = m.OffsetYPx / (double)m.DpiY * 25.4;
        fields["marginRisk"] = ReportPageSizes.ToResult(
            ReportPageSizes.CheckMargin(page, marginXMm, marginYMm));
        fields["marginMm"] = $"{Math.Round(marginXMm, 1)}x{Math.Round(marginYMm, 1)}";
    }

    /// <summary>
    /// 讀 <c>GetDeviceCaps</c> 並**全部寫進診斷紀錄**。
    /// </summary>
    /// <remarks>
    /// 今天現場回報「印歪」只能靠土法對照；有了這幾個數字，第一次可以在辦公室算出偏移量。
    /// </remarks>
    private static PrintScalePolicy.DeviceMetrics ReadMetrics(IntPtr hdc, Dictionary<string, object?> fields)
    {
        var m = new PrintScalePolicy.DeviceMetrics(
            GetDeviceCaps(hdc, HORZRES),
            GetDeviceCaps(hdc, VERTRES),
            GetDeviceCaps(hdc, PHYSICALWIDTH),
            GetDeviceCaps(hdc, PHYSICALHEIGHT),
            GetDeviceCaps(hdc, PHYSICALOFFSETX),
            GetDeviceCaps(hdc, PHYSICALOFFSETY),
            GetDeviceCaps(hdc, LOGPIXELSX),
            GetDeviceCaps(hdc, LOGPIXELSY));

        fields["dpi"] = $"{m.DpiX}x{m.DpiY}";
        fields["printablePx"] = $"{m.PrintableWidthPx}x{m.PrintableHeightPx}";
        fields["physicalPx"] = $"{m.PhysicalWidthPx}x{m.PhysicalHeightPx}";
        fields["offsetPx"] = $"{m.OffsetXPx}x{m.OffsetYPx}";

        // 驅動實際採用的紙張尺寸（mm）——「自動選紙到底有沒有生效」在紀錄上唯一直接的證據。
        // formResult 說的是「我們寫了什麼」，這一格說的是「驅動最後用了什麼」，兩者可以不一致。
        if (m.DpiX > 0 && m.DpiY > 0)
        {
            fields["paperMm"] = $"{Math.Round(m.PhysicalWidthPx / (double)m.DpiX * 25.4, 1)}x" +
                                $"{Math.Round(m.PhysicalHeightPx / (double)m.DpiY * 25.4, 1)}";
        }

        // 不是 DT_RASPRINTER 時 PDFium 走不到 GDI 印表機裝置驅動 ⇒ 會退化成整頁點陣圖。
        // 不擋（照樣印得出來），但要看得見。
        // ⚠️ 一律記：翻預設之後必須能回答「這台是不是退化了」，而「欄位不在」與
        // 「值是 RASPRINTER」在紀錄上長得一樣。
        fields["technology"] = GetDeviceCaps(hdc, TECHNOLOGY);

        return m;
    }

    private static void FreeIf(IntPtr hMem)
    {
        if (hMem != IntPtr.Zero) GlobalFree(hMem);
    }

    /// <summary>
    /// 用 <c>FPDF_LoadCustomDocument</c> 的回呼讀檔——理由見 <see cref="PdfiumNative.LoadCustomDocument"/>。
    /// </summary>
    private sealed class PdfFileAccess : IDisposable
    {
        private readonly FileStream _stream;
        private readonly PdfiumNative.GetBlockCallback _callback;   // ⚠️ 必須持有，否則會被 GC 回收
        private PdfiumNative.FPDF_FILEACCESS _access;

        internal PdfFileAccess(string path)
        {
            _stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            _callback = GetBlock;
            _access = new PdfiumNative.FPDF_FILEACCESS
            {
                m_FileLen = (uint)_stream.Length,
                m_GetBlock = Marshal.GetFunctionPointerForDelegate(_callback),
                m_Param = IntPtr.Zero,
            };
        }

        internal IntPtr Load() => PdfiumNative.LoadCustomDocument(ref _access, null);

        private int GetBlock(IntPtr param, uint position, IntPtr buffer, uint size)
        {
            try
            {
                _stream.Seek(position, SeekOrigin.Begin);
                var tmp = new byte[size];
                int read = 0;
                while (read < size)
                {
                    int n = _stream.Read(tmp, read, (int)size - read);
                    if (n <= 0) return 0;
                    read += n;
                }

                Marshal.Copy(tmp, 0, buffer, (int)size);
                return 1;
            }
            catch
            {
                return 0;
            }
        }

        public void Dispose()
        {
            _stream.Dispose();
            GC.KeepAlive(_callback);
        }
    }
}

---
title: RDLC 位置限制參考（19 個模板逐項座標）
purpose: 19 個 RDLC 報表的精確位置（cm）— 新版列印實作必須**嚴格 1:1 還原**這些座標，否則套印預印格式紙會錯位
status: CRITICAL — 列印實作的 single source of truth；任何偏差需 PR review 通過
applicable_when: 實作列印模板、驗證版面、調整 QuestPDF 座標、排查列印錯位問題、PR 涉及列印任何欄位
related_agents:
  - backend-engineer
  - visual-design-architect
  - qa-test-engineer
related_docs:
  - printing-reports.md
  - ../design/visual-design.md
  - ../workflows/qa-testing.md
keywords: [rdlc, 位置, position, layout, 座標, 列印, 套印, tablet, worship, datacard, receipt, text, 嚴格, strict, 1:1]
last_updated: 2026-12-03 (**v2.7.3 客訴兩項**：薦牌往者 1 位左移 0.1cm〔`DeadOneShiftX` 0.1→0〕、文牒地址左移 0.2cm〔單欄 Left 25.7→25.5〕；同日 普桌新增 A4 四合一版 `worshipa4`（§14–§19 座標原封不動、Scale 1），與 10.5×15 半張並存（v2.7.3）；先前 2026-09-04 **普桌實體紙確認為 10.5×15cm，內容整組等比縮 0.5**〔使用者指定。頁面 21×29.6 → 10.5×15；**§14–§19 的座標／字級／格高字面值一行未動**，改的是在 `DrawName`／`DrawNumber`／背景圖三個出口統一乘 `WorshipRenderer.Scale = 0.5` 再加 `OffsetYCm = 0.1`〔等比縮後 14.8 高垂直置中於 15.0〕。**等比**而非分軸拉滿：葫蘆是圖，非等比會變形；字級同乘 Scale ⇒ GroupFontPt／格高判斷全留在設計座標系，排版邏輯零改動，座標表仍是權威、只是多一層換算。⚠️ **實體落點全部改變 ⇒ §14–§19 的實體套印驗收整組作廢要重跑**。⚠️ 連帶：墨跡最靠紙緣 6.2 → **4.2mm**〔PrintSim 六變體實測 上 0.42／左 0.49／下 0.53／右 1.01cm〕＝典型雷射機不可列印邊界 ⇒ 送印會跳 `marginRisk = clipped`，**不是誤報**，上緣葫蘆紋飾真的會被吃掉；要救得往內縮座標＝業務決定。⚠️ 同日稍早一度把「普桌現在印得出來」推論成「105×150 是建錯的」，那是錯的——尺寸不合時程式會忽略該表單、退回自訂寬高，所以印得對只證明兩邊沒對上〔見 gotchas 同名條〕。回歸鎖 `Worship_IsPrintedOnHalfSizeSheet_WithDesignCoordinatesScaledUniformly`；`PrintCalibrationTests` 那支普桌邊界測試語意整個翻轉、已改寫。dotnet 443/151/78 綠〕。同日先前 (**現場實測＋客訴四項**〔① **資料卡／普桌資料卡實體紙 210×148 → 210×150**（現場「無法自動選紙」的根因就是這 2mm 超過 `PrinterFormMatcher` 的 ±0.5mm 容差 ⇒ `mismatch` ⇒ 依決策 9b 不寫入。**座標一行未動**——1:1 錨定紙左上角，2mm 落在下緣；`debugOverlay` 另用 `TemplateScanHeightCm` 保持「照片＝座標系統」）② §3 **薦牌**：堂號右移 0.1、往者 1 位下移 0.1＋右移 0.1、2 位下移 0.1。⚠️ **下界 `DeadTextBottom` 刻意不跟著下移**（離預印「靈」上緣只剩 0.18cm）⇒ 可用高 5.6→5.5，代價是 7 字素的 1 位往者從 0.8 縮到 0.7857cm，**已明碼標價、不是回歸**；同型反例：陽上 1/2 位是整塊下移，因為它下面沒有預印字 ③ §12/§13 **文牒地址左移 0.2cm**（鎖的是嵌入帶**右緣** 26.65→26.45，折兩欄時 Left 會變、右緣才是不變式）④ §14/§18/§19 **普桌 4~6 位字級固定 2cm**〔客訴「5、6 位要跟 4 位一樣大」。根因：整組共用一個字級，有人 5 字名（含間距 6 列）就把 4~6 位一起縮到 1.70cm。同型前例＝薦牌 08-14 `MatrixLayoutNoShrink`。**Four 一起固定是刻意的**，否則 4 位遇長名字反而比 5 位小。⚠️ 代價：6 字以上會疊到下排；普桌資料卡刻意不同步〕。新增回歸鎖 `Tablet_HallNameAndFewDeadNames_ShiftedPerCustomer_20260904`／`Text_Address_ShiftedLeftPerCustomer_20260904`／`Worship_FourFiveAndSixNames_ShareOneFixedFontSize`（後者為**反向鎖**）。dotnet 443/150/78 綠 / npm 266 綠；**四項全部待實體套印複驗**〕。先前 2026-09-02 (**「驗收前提：送印基準」改寫——基準由 fit-to-printable-area 換成 1:1 錨定實體紙**〔決策 12。理由：fit 的倍率是 `min(可列印區/內容)`，而可列印區是**每台印表機的硬體特性** ⇒ 「在某一台驗收 ±0.05cm」證明不了別台也對。實測（PrintSim，四邊 4.2mm）薦牌 92.7%／資料卡 94.3%／普桌 96.0%／文牒 96.8%，薦牌那 7.3% 在 25.5cm 上＝1.9cm＝容許值的 19 倍。1:1 之後倍率恆 100%，本檔座標第一次真正與印表機無關。**座標本身一行未動**——模擬顯示 1:1 之下資料卡黑字直接落在樣板同名欄位上，改的是把送印端錯誤引入的縮放拿掉。⚠️ 殘留偏移一律走**每台印表機校正值**，不要回來改本檔常數；判準是「對所有報表一致生效的偏移屬於校正層」。⚠️ A1~A10 要重跑一次，這是使用者明確接受的成本〕。先前 2026-08-17 (§12 **堂號 ≥2 字格上移 0.2cm**〔`TextRenderer.HallTopOf`；薦牌 2026-08-08 修過、文牒漏掉的同一個 bug，兩張報表堂號格完全同型。根因：0.6cm 字塞 0.7cm 欄寬換行成兩列，但 vMiddle 只用單字高算位移 ⇒ 重心下沉，也比 RDLC 的 VerticalAlign=Middle〈整塊置中〉低。實際 Top 單字格 2.6／≥2 字格 2.4，逐格獨立、以字素計。⚠️ 補償量取薦牌那個**客戶實體套印認可過的 0.2cm**、非幾何全補的 0.3〈(n−1)×0.6/2〉；沿用薦牌已知不足：3 字以上也只補 0.2。回掃 `text_hallname_4chars.pdf`〈江蘇／阜寧〉兩格各確實印出 2 列〈窄欄靜默丟字高風險形狀，此前文牒零覆蓋〉、墨跡塊中心 3.591→3.391、距預印格中心 3.291 尚餘 0.1。回歸鎖 `Text_HallName_MultiCharCell_ShiftsUp`〈含與 `TabletRenderer.HallTopOf` 補償量相等的斷言 + 丟字鎖〉。dotnet 335/145/74 綠；待實體複驗〕。同日先前 (§13 **文牒恰 2 位往生者改置中於堂號中軸**〔客訴「名字要往右一點，可以在兩邊堂號的置中位置」，reference/文牒.png〕：Two 變體原把最左欄硬錨在 `DeadLeftX`〔07-27 的 0.5cm 間距錨點〕、兩欄相對距又只有 1.16299〔比 Base 三欄 2×0.91251 窄〕→ 整組墨跡中心 12.6885、比堂號中軸 13.0258 偏左 0.337cm。改為新 helper `TextRenderer.DeadTwoColumnsX(fontCm)`：`leftX = HallCenterX − (DeadTwoColOffset + fontCm)/2`，**依實際字級回推、排在 `MatrixLayout` 之後**〔gotchas「置中不可用固定位移量」〕；0.8cm 時 Left 11.707/12.870 → **12.04427/13.20726**。⚠️ 副作用刻意：Two 變體最左欄離左側預印字自 0.5→**0.837cm**——0.5 是**下界不是等式**、往右是遠離預印字，**不要比照 07-27 收斂回去**；`DeadLeftX` 本身未動〔Base 三欄與堂號左字仍靠它〕。Base 變體〔1 位 13.020／3~6 位 13.0195〕本來就在同一中軸上，本輪是把 Two 拉回同一條線、不是新規則，故 Base **零改動**。移除常數 `DeadTwoRightX`，新增 `HallFontCm`／`HallCenterX`／`DeadTwoColOffset`。200DPI 回掃 `text_debug_overlay_two.pdf`：往者墨跡 12.103~13.919 中心 **13.011**、對照 `_six.pdf` Base 三欄 11.760~14.249 中心 **13.005**、堂號「堂」「甲」純黑墨跡 11.773~12.230／13.868~14.211 中心 **12.992**〔字面側距因字而異，em 框中心才是 13.0258〕——三者落差 ≤0.02cm。驗證 dotnet 335/144/74 綠，新增回歸鎖 `Text_TwoDeadNames_AreCenteredBetweenHallNames`〔含 0.8/0.7/0.6 三個字級都要置中＝反鎖固定位移量寫法，並一併鎖住 Base 也在同軸〕，`Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText` 內 Two 那條斷言改鎖 helper 的兩欄相對距仍＝RDLC 1.16299；待實體套印複驗。先前 2026-08-17 (§1 **資料卡往者 3+ 位也不縮字**〔使用者指定「跟薦牌規則一樣」〕：`DrawDeadNamesInWindow` 依 `SlotTier` 分流——3+ 位改走 `MatrixLayoutNoShrink`〔字級恆＝`ParaFontSizeCm` 0.6cm〕，1／2 位維持 `MatrixLayout` 會縮**＝薦牌本來的規則**〔只有 3+ 位矩陣退出防線，08-06 客訴的實際路徑 2 位分支防線完整保留，不是漏改〕。⚠️ 代價與薦牌同型且已量化：鏈高 ≥10 單位越過「靈」上緣〔6 位×5 字壓約 0.90cm〕，**不要比照 08-06 修正回去**；典型 3~4 字姓名〔含 6 位滿版，鏈高 ≤9〕逐位元不變。`FewDeadColumnGap` 仍維持 0.1cm 未同步。200DPI 回掃對比改動前：列距 0.495→0.584~0.635、字高 0.44~0.46→0.50~0.56、下排起點 8.750→9.385。驗證 dotnet 335/143/74 綠；`DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow` 改寫成反向鎖 `DataCard_ThreePlusDead_KeepsBaseFontSize_EvenWhenOverflowing`，新增配對的 `DataCard_1and2Dead_StillShrinkToFitWindow_MatrixDeliberatelyExempt`；待實體套印複驗。先前 2026-08-14 (§3 薦牌往者兩項〔使用者指定〕：**(1) 3~6 位往者字級固定 0.6cm、不再因字數縮小**——新增 `VerticalText.MatrixLayoutNoShrink`，薦牌往者矩陣改用它（`MatrixLayout` 本體與陽上／資料卡／文牒三個呼叫端不動）；⚠️ **`DeadTextBottom` 溢出防線自此只約束 1 位／2 位**，使用者在「保留最後防線」與「完全不縮」之間明確選後者，代價已量化（6 位×5 字 → 越過「靈」上緣約 1.0cm），**不要比照 08-06 修正回去**；典型 3~4 字姓名逐位元未變。**(2) 2 位往者欄距 `DeadColumnGap` 0.1→0.3cm＋長名門檻 8→7 字素**（1 位維持 8，兩條門檻刻意不同）；邊界複核右緣 6.435 < 7.163、左緣 4.535 > 4.191；資料卡連動降字級屬預期，但其 `MatrixLayout` 縮放與 `FewDeadColumnGap` 0.1 刻意不同步。驗證 dotnet 305/142/74 綠、新增 5 支回歸鎖並改寫 2 支（矩陣段改**反向鎖**），待實體套印複驗。先前 2026-08-14 (§1 資料卡新增**堂號**座標〔客訴「右邊的列印沒有印到堂號，參考一下薦牌」〕：**推翻 2026-07-03「`HallName` 已移除」那條**——堂號回加，拆兩半分列窗框內「故」字左右〔右＝First、左＝Second〕；可用帶 4.494~5.7388〔下界＝往者矩陣上緣 `DeadTopRowY`，兩者共用同一常數〕、左欄 15.9505／右欄 18.0055 @0.6cm 各自在「框內緣↔故字邊」空白帶置中、3 字自動縮到 0.415cm。繪製用 `DrawVerticalName` 直書而非薦牌的橫排換行，故不需要 `HallTopOf` 補償。先前 2026-08-08 (§3 薦牌三項調整〔使用者指定〕：**(1) 陽上 1／2 位左移 0.1cm＋下移 0.2cm**〔Left 1.53528→1.43528、1.9825/1.00611→1.8825/0.90611；Top 14.00389→14.20389；3-6 位矩陣不動〕——可用高維持 5.5＝**整塊下移**〔使用者在「守住下界、縮可用高」之外明確選的〕，故 1/2 位下界 19.70389 刻意比矩陣框底 19.504 低約 0.2cm、兩者不再重合，⚠️ 不要比照 DeadTextBottom 收斂回同一條線；順手把 5 個裸字面值收成 LivingPair*/LivingOneLeft/LivingTwoLeft* 具名常數。**(2) 堂號該格 ≥2 字時 Top 6.3→6.1**——根因是堂號為橫排欄位、0.6cm 字塞 0.7cm 欄寬會換行成兩列，但 vMiddle 只用單字高算置中 → 重心下沉；逐格獨立判斷〔HallTopOf，以字素計〕，回掃實測上移 0.203cm，並首次證實 4 字堂號沒被 QuestPDF 靜默丟字〔既有測試只用單字，完全沒覆蓋〕。**(3) 往者 ≥8 字素 → ParaFontSize 起點 0.6cm**＝**回復舊系統原始規則**〔`.Length > 7`；07-21 誤調 0.5cm、08-06 整條撤除〕，但語意是**起點**不是固定值、字數改以**字素計含空格**〔對齊直書實際列數，08-06 客訴那筆現在會觸發〕。⚠️ 08-06「字數門檻擋不住溢出」的判斷**仍成立且未被推翻**——溢出防線 DeadTextBottom 本輪完全不動；現為兩層並存：可用高＝溢出防線、字數門檻＝美觀上限。⚠️ 資料卡同源一併回復〔使用者確認〕。驗證：dotnet 284/138 綠；200DPI 回掃對比 HEAD 基準——陽上 Δx −0.102/Δy +0.191、往者 8 字下緣 13.157→12.370、編號逐位元未變、3-6 位矩陣與往者矩陣與 08-06 記錄值一致。新增回歸鎖 Tablet_OneAndTwoLiving_Coordinates_StayWithinPhysicalBounds〔**本輪首次鎖 X**〕／Tablet_HallName_MultiCharCell_ShiftsUp〔含丟字鎖〕／TabletAndDataCard_ParaFontSize_StayInSync_ForLongDeadNames。待客戶實體套印複驗。先前 2026-08-06 (§3 **客訴「往者壓到預印靈位」結案**：客戶實印照片逐像素重現後確認——那筆**不是四位往生者，而是 2 位、每格用全形空格把兩個人名塞成上下兩段**〔8／7 個字素〕，走 2 位分支；根因是該分支可用高用 RDLC 遺留值 **6.31**〔比實際空隙大 0.43cm，等於把 GroupFontPt 的保護上限設在真實邊界外〕，8 字素起吃滿 6.31、下緣落到 13.89 壓進「靈位」〔回掃 13.818〕。**07-21 的「>7 真字 → 0.5cm」門檻擋不住它**〔RealCharCount 不算空格，那格只有 6 真字沒觸發〕⇒ 字數門檻管不了溢出。改動：(1) 三種排法下界收斂成單一 `DeadTextBottom = 13.1946`〔＝3+ 矩陣沿用至今、生產跑過沒客訴的框底；1 位／2 位收齊過來，矩陣數值不變＝零風險；距實體紙「靈」上緣 13.373 尚有 0.18cm；日後只動這一個常數〕，2 位 Top 7.5825 一併對齊 DeadGapTop 7.5946；(2) 字級改**自動縮到剛好**〔撤 0.5cm 門檻，1/2 位一律 0.8cm 起點，8 字素→0.7cm 比舊規則更大且不溢出；連帶刪 RealCharCount；⚠️ 資料卡同源需一併複驗〕。客戶那筆修正後下緣 13.132〔原 13.818〕。回歸鎖 Tablet_AllLayouts_DeadNames_NeverCrossDeadTextBottom／Tablet_1and2Dead_LongNames_AutoShrinkToFit_DumpOverlays，dotnet 277/136/74 綠、待實體複驗。同日先前 (§3 薦牌欄位級微調三項（在 `GlobalShiftX = -0.25` 之上，使用者指定）：**編號右移 0.3cm**（Left 0.5→0.8）、**陽上右移 0.2cm**（1 位 1.33528→1.53528／2 位 1.7825→1.9825、0.80611→1.00611／矩陣最左欄 `LivingMatrixColLeft` 0.5→0.7）、**堂號右移 0.5cm＋下移 0.2cm**（Left 3.9/5.9→4.4/6.4、Top 6.1→6.3）。往者不動、`GlobalShiftX` 不動、其他報表不同步。附帶效果：08-06 前一輪標記的「編號與陽上矩陣左欄落到 X=0.25cm、低於印表機不可列印邊界 0.5cm 下界」風險解除（含位移後編號 0.55、陽上矩陣左欄 0.45）。200DPI 回掃（`tablet_5dead_5living_plain.pdf`）：編號 x 0.584~2.223（前 0.279~1.956，+0.305）、陽上矩陣 x 0.470~2.451 三欄都在（前 0.267~2.273）、往者 x 4.267~6.668 未動。Infrastructure 135 綠，**未加回歸鎖**（同前，等實體套印確認才鎖 X）。 先前 2026-08-06 (§3 薦牌：**整體左移量定案 `GlobalShiftX = -0.25`**（使用者把 08-05 一度指定的 2.5cm 收回為 0.25cm；位移機制不變，仍是套在 DrawText 的單一常數、9 變體全欄位共用、欄間相對關係不變）。200DPI 回掃複驗三個帶都印得出來：編號 x 0.279~1.956、往者矩陣 x 4.267~6.693、陽上矩陣 x 0.267~2.273，全在 MediaBox 內。⚠️ 兩處餘裕很薄、只有實體套印能判：(1) 編號與陽上矩陣左欄落到 X=0.25cm，低於 07-05 為避開印表機不可列印邊界刻意設的 0.5cm 下界；(2) 往者 3+ 矩陣左緣 4.267cm 距樣板窗框內緣 4.191cm 僅 0.076cm。Infrastructure 135 綠，**未加回歸鎖**（等實體套印確認 0.25 是終值再鎖 X）。08-05 那條連同實測數據以摺疊區保留供追溯。 先前 2026-08-05 (§3 薦牌：依使用者指定新增**全域水平位移 `GlobalShiftX = -2.5`**（整體左移 2.5cm，9 變體全欄位共用、套在 DrawText，欄間相對關係不變、只有一個改點）。⚠️ **實測後果已寫進 §3 並回報使用者**：頁面 Margin 0、內容原自 Left 0.5 起排，左移後編號（−2.0）與全部陽上欄位（−1.69~−0.55）落在 PDF 頁面外＝**整組不印**（200DPI 回掃只剩往者一團 x 2.02~4.42cm），往者亦移出樣板窗框（內緣 4.191~7.163）；超出 MediaBox 的內容無法用印表機設定救回，若客訴是「實印整體偏右」根因應在送印端的驅動自訂表單尺寸。**待使用者確認位移量或改走替代方案，未加回歸鎖。** 先前 2026-08-04 (「驗收前提」段追加：2026-08-04 的紙張預選（print-channel-electron 決策 9）只改「選紙這個動作」，送印路徑逐位元未變 → **本檔驗收前提仍成立、不需重驗**；現場變數改述為「程式代勞，但表單名稱與尺寸都要照 runbook 建對」。座標本身未動。先前 2026-08-02 (「驗收前提」段更新：送印路徑改回檢視器視窗 + 原生列印對話框後，本檔的驗收基準與實際送印路徑重合，print-options.ts 已刪除故不再有被程式改動作廢的風險；剩下的變數移到現場〔驅動裡的自訂紙張要等於 PDF 頁面尺寸，否則 fit-to-printable-area 會整份偏〕；座標本身未動。先前 2026-08-01 (檔頭新增「驗收前提：送印基準」段——本檔全部座標是在「送印不指定紙張/邊界/縮放」下驗收的，v2.3.7 改成 1:1 送印導致三種報表同時失準，改動 electron/print-options.ts 等於作廢本檔全部驗收；座標本身未動))；先前 2026-07-31 (§1 資料卡往者 2 位左右相反修正：d[0] 往者一 Left=17.278+0.05、d[1] 往者二 Left=17.278−0.05−fontCm〔原相反〕，整組中心與間隙不變；DeadColumnsX tuple 名稱為矩陣槽位語意非幾何左右。同日先前 2026-07-31 (§3 薦牌客訴續調：往者整體左移 0.05cm，排版中心線 DeadCenterX 5.785→5.735——係 07-21「右移 0.1cm」的回收微調，相對量測基準 5.685 淨右移 0.05cm；1 位置中／2 位左右分居／3+ 位 2×3 矩陣皆由這一個常數推算，各變體相對關係不變；往者 Top、字級規則、陽上、其他報表皆不動。邊界複核（3+ 矩陣 0.6cm 字級）：右欄右緣 ≈6.968cm < 窗框內緣 7.163、左欄左緣 ≈4.502cm > 窗框內緣 4.191，兩側安全。既有回歸測試只鎖垂直邊界與字級、不鎖 X，無須改斷言，Infrastructure 113 綠、待客戶實體套印複驗)；先前 2026-07-28 (§2 郵寄封面客訴兩項：(1) 收件人姓名「對齊右邊大德」——客戶確認語意為**只下移**到預印「大德　法啟」那一列、左緣仍與郵遞區號/地址同線（非移到大德左側緊貼），Name Top 5.44111→6.13（回掃 reference/template/收據封面.jpg 200DPI：預印「大德」墨跡下緣 464px、原姓名下緣 417px，以基線對齊需下移 47px＝0.683~0.698cm，取 0.689）；(2) 地址過長要印到下一行——姓名錨在預印字後不可再被地址推走，改由地址端負責：新增 ReceiptRenderer.CoverAddressFontPt/CoverAddressLineCount，以「地址列頂→姓名列頂」1.459cm 為可用高、字級梯 [16,14,13,12,11,10] 取塞得下的最大值（全形 1／半形 0.5 字寬、欄寬 0.97 安全係數），一般地址（≤2 行 ≈37 全形字）維持 RDLC 原始 16pt 不縮；回掃 11 字 1 行／20 字 2 行皆 16pt、80 全形字 11pt 3 行止於 5.715cm 未觸姓名列 6.147cm。回歸鎖 Receipt_CoverName_SitsOnPrePrintedDaDeRow_AndAddressWrapsAboveIt，Infrastructure 113 綠、待客戶實印複驗)；先前 2026-07-27 (§12/§13 文牒客訴兩項：(1) 往者/陽上「不管幾位字級都跟一位一樣」——改用 VerticalText.MatrixLayout（同薦牌 07-17），字級固定 0.8cm、下排起點動態＝上排最長字數+1 個字高，撤掉 07-21 的 WithBottomGap＋固定列距（那組合把 3 字名縮到 ≈0.50cm）；(2) 往者最左欄離左側預印字「鳴呼既追攀…」欄 0.5cm——撤掉 07-21 誤解成「整體右移 0.5cm」的 DeadShiftX（實際間距變 0.793cm），改絕對錨點 DeadLeftX=11.707（=量測右緣 11.207+0.5），Base/Two 兩變體皆以最左欄對齊、欄間相對距離維持 RDLC；堂號左字（Second）同錨點對齊、右字（First）維持相對 2.03753cm。200DPI 回掃：最左欄墨跡 11.756、堂號「堂」11.769（差 0.013cm），Two 變體最左欄同為 11.756；6 位滿版字高回掃 0.685cm（=0.8cm 字級）、上下排間隔 ~1 個字高、未超框。回歸鎖 Text_NameFontSize_StaysAtBase_RegardlessOfNameCount／Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText，Infrastructure 112 綠、待實體套印複驗)；先前 2026-07-27 (§1 資料卡客訴二度回報「往者 1／2 位沒置中」：改為依實際字級動態置中於框中軸 FrameCenterX=17.278（1 位 left=中軸−fontCm/2；2 位對稱分居、間隙 FewDeadColumnGap=0.1），撤掉前一版固定左移 0.3cm 的 FewDeadShiftX（1 位偏左 0.19／2 位偏右 0.18，方向相反救不了）；200 DPI 回掃 1 位中心 17.266／2 位 17.272（誤差 ≤0.012cm）；框與 3+ 位矩陣不動——回歸鎖 DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame，Infrastructure 110 綠、待實體複驗)；先前 2026-07-21 (§14 普桌六位客訴續調：整組再右移 +0.461cm 對齊 A4 紙張中心 10.5cm（累計自 RDLC +0.6396），普桌資料卡不同步（走卡片葫蘆中軸），77 renderer 測試綠、待實體複驗)；同日 (§12/§13 文牒客訴續調：往者/陽上字級統一 0.9→0.8cm；同欄上下姓名空一個全形 WithBottomGap；往者整體右移 0.5cm DeadShiftX＋下移 0.5cm DeadShiftY（堂號在往者正上方共用同位移一起右移下移）；陽上整體下移 1cm＋右移 1cm LivingShift；地址右移 0.5cm Left 25.4→25.9＋PNG canvas ×Supersample=4 提高解析度 27→108px/字 ≈366DPI；Infrastructure 109 測試綠、待實印複驗)；同日 (§2 收據客訴續調，以 debugOverlay 疊樣板對位定案：Number 上下聯 Left 16.00→15.50 距預印「郵」字約 0.5cm；本體 Name 下移 0.2cm 上聯 Top 2.50→2.70／下聯 12.30→12.50 對齊預印「大德贊助法會」列——客戶原稱「封面」實指收據聯本體；本體 Fee/Number 同列整列 Top 上聯 4.10／下聯 14.20 對齊「新台幣…元整…號」（根因：金額與編號同列，07-18 只下移編號漏了金額補齊到 4.30/14.40，再依回饋整列上移 0.2 至 4.10/14.20）；Number Left 15.50；第 2 頁郵寄封面 Name 維持 5.44111（一度誤改 5.74111 已改回）；新增 ReceiptRenderer.debugOverlay 疊 receipt-template.jpg／Receipt_DebugOverlay_DumpsCalibrationPdf 落地 receipt_overlay.pdf；待實印複驗)；同日 §1 資料卡客訴三項：編號抬頭與號碼分開繪製、中間 0.3cm 空隙、不再用「.」（NumberTitle/Number 分兩欄，號碼 Left＝1.361+抬頭寬+0.3）；往者字級改與薦牌一致（ParaFontSize tier + MatrixLayout 於窗框動態縮，取代寫死 0.6cm）；窗框含整個框右移 0.8cm（FrameShiftX，框+故靈位+亡者名共用）；預繳 Left 12.133→13.633（右移 1.5cm）——回歸鎖 DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow 改用 MatrixLayout 重算、DataCard_number_is_number_only_title_separate，280 單元測試綠、待實體複驗)；同日 §3 薦牌客訴四項微調：編號 Top 0.1→0.2；往者 1/2 位 ≥8 字 ParaFontSize 0.6→0.5cm（3+ 位仍 0.6）；往者中心線 DeadCenterX 5.685→5.785 整體右移 0.1cm；陽上 1/2 位 Left +0.5cm——PrintTemplateSelectorTests 三案例 0.6→0.5、17 Tablet smoke 全過、待實體複驗)；先前 2026-07-18 (§20 普桌資料卡客訴：template 一樣全印——新增 template 元素表（葫蘆重用 worship2.png 墨跡反推圖框/右側三標題含回掃校正/簽名底線），生產字型（非測試 fallback）渲染回掃逐項誤差 ≤0.013cm，內容欄位與映射錨值不變；§1 資料卡客訴改版：template 由程式全印——新增 DrawTemplate 元素座標表（標題/簽名底線/窗框/故靈位，樣板墨跡量測、誤差≤0.05cm），內容欄位與亡者矩陣硬邊界不變；§12/§13 文牒客訴三項＋二輪：DeadName/LivingName 0.8→0.9cm、PhotoAddress 置中「臺灣」正下方（Left 25.4/Top 4.9）/帶 0.75×18.13cm/canvas 27×653px、姓名>地址；§模板選擇邏輯補「只有 N 位＝slot-based 非 count-based」釐清——count 誤實作致空洞資料往生者沒印（客訴根因）；同日稍早 §2 收據客戶樣張校正覆蓋：Name+0.2/Number+0.8右+1.0/Prepay+0.3/年月日+0.5cm 上下聯同步（reference/收據.jpg 手寫註記），待實體複驗；同日盲點 10「Fee 無千分位」更正為寫反——舊收據實為 ToString("N0") 有千分位，新版已對齊；同日 §14 普桌六位客訴置中：6 欄 Left 統一 +0.1786cm 對齊葫蘆中軸 10.039；先前 §3 薦牌 3+ 亡/3-6 陽矩陣改「方框內動態排版」＋編號 Left 0.5、§20 普桌資料卡 worshipcard)))))))))))))
---

## ⚠️ 驗收前提：送印基準（2026-08-01 補充；2026-08-02 更新）

**本檔所有座標，都是在「送印時不指定紙張 / 邊界 / 縮放，全部交回印表機驅動」這個基準下實機驗收的**
——具體來說是 v2.3.6 以前的路徑：PDF 開在 Chromium 內建檢視器 → 使用者按工具列列印鈕 →
Windows 原生對話框 → 驅動當前紙張 + PDF plugin 的 fit-to-printable-area。

這一行是 2026-08-01 客訴（「跟之前我們調好的位置都跑掉了」）的直接產物。v2.3.7 把送印改成
`margins:'none'` + `scaleFactor:100` + 強制自訂 `pageSize`，三種報表的位置同時失準——
因為本檔從未記錄它的驗收前提，送印路徑一換，整份文件就靜默作廢了。

**✅ 2026-08-02 起送印路徑就是上述基準本身**（見
[print-channel-electron.md](print-channel-electron.md)）：程式不再產生任何送印選項，
`print-options.ts` 已刪除。本檔的驗收前提因此不再有被程式改動作廢的風險。

⚠️ **剩下的變數在現場，不在程式**：fit-to-printable-area 是**等比縮放置中**，
所以「驅動裡選的紙 = PDF 的頁面尺寸」是本檔座標成立的前提。
現場印表機必須依 `ReportPageSizes` 建好自訂紙張 form，見
[../design/infrastructure.md](../design/infrastructure.md)。選錯紙 → 整份座標一起偏。

**✅ 2026-08-04 更新：本檔的驗收前提仍然成立，不需要重驗。**
該日新增了「開視窗前依報表名把驅動的預設紙張選成對應自訂表單」
（[print-channel-electron.md](print-channel-electron.md) 決策 9），這**動的是選紙這個動作**
——送印路徑本身（檢視器 → 使用者按 🖨 → PrintDlgEx → fit-to-printable-area）逐位元未變。
上一段所說的現場變數因此變成「程式代勞、但名稱與尺寸都要照 runbook 建對」：
名稱不符＝選不到（退回今天的手動選紙）、尺寸不符＝仍會選它但視窗標題會掛 ⚠。

> 這一段是刻意寫的：本檔檔頭明文要求「哪個檔案一改就作廢它」要被指名，
> 而 2026-08-04 確實動了列印通道**卻沒有**作廢本檔。不寫下來，下一個人會以為又得重驗一次。

### 🔴 2026-09-02 更新：送印基準已改為 **1:1 錨定實體紙**（決策 12）

**前提換了，而且是往「更不容易作廢」的方向換。**

| | 舊基準（2026-09-02 之前） | 新基準 |
|---|---|---|
| 縮放 | fit-to-printable-area（等比縮放置中） | **1:1 實際大小** |
| 錨點 | 可列印區中心 | **實體紙左上角** |
| 倍率取決於 | **每台印表機的可列印區** | 不取決於任何東西，恆為 100% |

**為什麼要換**：fit 的倍率是 `min(可列印區 / 內容)`，而可列印區是每台印表機的硬體特性
（四邊 4mm~8mm 都有）。`Ceremony.PrintSim` 在四邊 4.2mm 的假想機上量出來：
薦牌 **92.7%**、資料卡 94.3%、普桌 96.0%、文牒 96.8%——**紙越窄縮得越多**。
薦牌 7.3% 在 25.5cm 上是 1.9cm ＝本檔 ±0.05cm 容許值的 **19 倍**。

⇒ **在舊基準下，「本檔在某一台印表機上驗收通過」證明不了在別台上也通過。**
這正是「換一台印表機位置又跑掉」的結構性根因。1:1 之後倍率恆為 100%，
本檔座標第一次真正變成**與印表機無關**。

**⚠️ 座標本身一行都沒動。** 模擬顯示 1:1 之下資料卡的黑字直接落在樣板同名欄位標題上
（fit 之下整組往中心飄），⇒ 這次改的是**把送印端錯誤引入的縮放拿掉**，不是重新調整版面。
若實體複驗發現整體仍有偏移，那是**機械進紙誤差**，走
[print-channel-electron.md](print-channel-electron.md) 決策 12 的**每台印表機校正值**，
**不要回來改本檔的常數**——判準是：一個偏移若對所有報表一致地生效，它屬於校正層。

⚠️ **本輪需要重驗**：基準換了，A1~A10 實體套印要重跑一次。這是使用者 2026-09-02
明確接受的成本（「客戶可以接受重新再檢視跟調整列印的位置」），換到的是「以後換印表機不用再調」。


## 📌 適用範圍（2026-05-27 補充）

本規範**雙路徑都適用**：
- **(A) RDLC 直接重用**（若 [printing-reports PoC](printing-reports.md) 通過）→ 對應舊 19 個 .rdlc XML，本檔的座標 / 字級 / 變體選擇邏輯是驗收 ground truth
- **(B) QuestPDF 重畫**（若 PoC 不通過 → fallback）→ 對應新 C# 流式 API 實作，本檔規格逐欄硬寫

兩條路徑的座標、字級、變體選擇必須**完全一致**。本檔不需依路徑改寫。

## ⚠️ 嚴格執行條款（CRITICAL）

**本檔為新版列印實作的唯一規格來源（single source of truth）**。違反以下任一條都會導致預印格式紙錯位、客戶投訴：

1. **零容忍偏差**：所有 `Top / Left / Width / Height` 在新版 PDF 必須與本檔列出的 cm 值一致，**最大容忍誤差 ±0.05cm**（不是 ±0.2cm；那只是「不算嚴重錯誤」的下限）
2. **不得改動座標**：即使視覺上「看起來更整齊」也不能微調。所有座標都是配合**實體預印紙的紋飾框/底圖**設定的，PDF 上看起來不齊不代表印在實體紙上不齊
3. **不得改字型**：必須用標楷體（`BiauKai / DFKai-SB / TW-Kai`）。微軟正黑體、宋體、新細明體一律不可
4. **不得改字色**：全 19 份 RDLC 都是 `#000000`。不可改成深灰或任何其他色
5. **不得自創新版面**：若實際需求需要新模板（例如 7 位陽上），**必須**先 PR 增訂本檔的新章節，才能實作對應 QuestPDF
6. **變體選擇邏輯**（見「模板選擇邏輯」章節）**完全照舊 code**：不可「優化」、不可「合併相似變體」
7. **驗收前必跑「對位驗收 checklist」**（見文末）：實體列印 + 與舊系統並排照相 + 量測誤差

> **歷史 incident**：v1.x 曾因把牌位字級從 0.8cm 改成 0.75cm「看起來更精緻」，結果 200 張牌位印在紋飾紙上字壓到底框，全部報廢重印。本檔每一個數值都有實體紙張對位的歷史原因，**不要動**。

## 為什麼位置很重要

法會列印的 5 種報表中，**牌位 / 普桌 / 文牒**會印在**預印格式紙**上（紙廠提供的紋飾紙、含框線/底圖），欄位位置偏差超過 ±0.2cm 就會印出框線、覆蓋紋飾、超出可印區。新系統 QuestPDF 必須照舊 RDLC 的座標 1:1 還原。

**為什麼資料卡 / 收據也要嚴格**：雖然印在白紙不會「卡到框線」，但承辦人員已習慣固定欄位位置做雙重檢核（眼睛掃過去 + 紙本歸檔位置），改了會降低稽核效率與引發人員抗拒。

座標系：左上角為 (0, 0)，往右 = Left+，往下 = Top+，單位 cm。

## 通用規格

| 屬性 | 值 | 來源 RDLC 屬性 |
|---|---|---|
| 字型 | **標楷體（BiauKai / DFKai-SB）** — 19 個 RDLC 100% 一致 | `<FontFamily>標楷體</FontFamily>` |
| 字色 | **黑色（#000000）** — 全部報表單一色 | `<Color>Black</Color>` |
| 邊界 | Top/Bottom/Left/Right = 0cm（**滿版列印**）— 除 tmpTabletOneOne 上下各 2cm | `<TopMargin>` etc. |
| 座標單位 | cm | XML 顯式標 `Xcm` |
| 字級單位 | cm（主流） / pt（Receipt 用 14pt、16pt） | `<FontSize>` |
| 字級範圍 | 0.6cm ~ 3cm（≈ 17pt ~ 85pt） | — |
| Bold | 僅用於 Number 欄位 + Receipt 編號 | `<FontWeight>Bold</FontWeight>` |
| Italic / Underline | **全無** | — |
| TextAlign 預設 | Left；Number 多為 Center；DataCard 簽名欄 Right | `<TextAlign>` |
| VerticalAlign 預設 | Top；**HallNameFirst/Second 為 Middle**（所有 Tablet/Text 變體）；DataCard 「確認無誤請簽名」為 Bottom | `<VerticalAlign>` |
| Padding | Receipt / Text 系列 2pt 全側；Tablet / Worship 多數無 padding | `<PaddingTop>2pt</PaddingTop>` |
| Border | 99% None；DataCard 含 Solid 與 Dashed 兩條 Line | `<Border>` |
| ConsumeContainerWhitespace | true（多數） | `<ConsumeContainerWhitespace>true</...>` |

> ⚠️ **跨平台字型**：QuestPDF 在 macOS/Linux 需要 bundle 標楷體字型檔。建議用 [TW-Kai 開源台灣標準楷書](https://github.com/g0v/twkai) 或購買 DynaFont DFKai-SB；fallback 鏈：`['BiauKai', 'DFKai-SB', 'TW-Kai', 'STKaiti', '標楷體', serif]`

## 紙張尺寸總覽（必查表）

實作 QuestPDF 前先用此表確認 page size，避免設成錯誤大小。**所有 9 個牌位變體都是 11.5 × 25.4cm 直式**（doc v1 曾誤標部分為橫向超寬版，已更正）。

> ⚠️ **2026-09-04 現場確認（取代下表 tmpWorship 系列的 21×29.6）：普桌實體紋飾紙是 10.5×15cm**，不是 RDLC 的 A4。`WorshipRenderer` 頁面改成 10.5×15，**§14–§19 的座標字面值一行未動**——改的是在 `DrawName`／`DrawNumber`／背景圖三個出口統一乘 `Scale = 0.5`、再加 `OffsetYCm = 0.1`（等比縮放後 14.8 高的內容垂直置中在 15.0 的紙上）。等比而非分軸拉滿：葫蘆是圖，非等比會拉變形。字級一併乘 `Scale` ⇒ `GroupFontPt`／格高判斷全部留在設計座標系，排版邏輯零改動。**因此本檔 §14–§19 的座標表仍然是權威，只是多了一層換算。**
> ⚠️ **2026-12-03（v2.7.3）普桌改為兩種紙並存**：`worship` 是上述 10.5×15 半張；新增 `worshipa4`＝A4 21×29.7、**§14–§19 座標原封不動（Scale 1、不位移）**，給「A4＋驅動 4 合 1」的批次印法——半張版交給 4 合 1 會被縮兩次（葫蘆只剩 1/4，現場客訴）。兩者共用同一份座標，映射見 `WorshipRenderer.GeometryOf`。
> **⚠️ 但實體落點全部改變 ⇒ §14–§19 的實體套印驗收整組作廢，要重跑。** 另一個連帶後果：墨跡最靠紙緣由 6.2mm 減半到 **4.2mm**（PrintSim 六變體實測：上 0.42／左 0.49／下 0.53／右 1.01cm），與典型雷射機的不可列印邊界相同 ⇒ 送印會跳 `marginRisk = clipped`，**那不是誤報，上緣葫蘆紋飾真的會被吃掉**。要救得往內縮座標，那是業務決定。
>
> ⚠️ **2026-09-04 現場實測更正（取代下表 tmpDataCard 的 14.8）**：**資料卡與普桌資料卡的實體卡紙是 21×15cm，不是 A5 的 21×14.8**。現場回報「無法自動選紙」，根因就是這 2mm——驅動裡建的自訂表單是 150mm，程式表裡寫 148mm，差值超過 `PrinterFormMatcher` 的 ±0.5mm 容差 ⇒ 判成 `mismatch` ⇒ 依決策 9b 不寫入 ⇒ 退回手動選紙。`ReportPageSizes` 與兩個 renderer 的 `PageHeightCm` 已改為 `15.0`。
> **⚠️ 本檔的資料卡／普桌資料卡座標一行未動**：1:1 送印錨定的是**紙的左上角**，欄位座標也都是從左上角量的 ⇒ 頁高變大只是在下緣補 2mm 空白，每個欄位的實體落點逐位元不變（同 2026-07-05 薦牌 25.4→25.5 那次的理由）。樣板掃描本身仍是 148mm，`debugOverlay` 因此另用 `TemplateScanHeightCm`——拿 15.0 去拉伸 14.8 的掃描件會讓底圖與座標差 1.35%，反而量不準。
>
> ⚠️ **2026-07-05 使用者更正**：下表 tmpTablet 系列 9 個 Height 值 `25.4` 為 RDLC 原始記錄（保留供追溯），**實體薦牌紙張正確尺寸為 11.5×25.5cm**（高度多 0.1cm）。`TabletRenderer.PageHeightCm` 已改為 `25.5`，9 個變體共用同一常數全部套用；詳見 §3 開頭的覆蓋說明。

| RDLC | Width (cm) | Height (cm) | 方向 | 備註 |
|---|---|---|---|---|
| tmpDataCard | 21 | ~~14.8~~ **15.0** | 橫 | RDLC 原值 14.8 保留供追溯；實體卡紙 21×15（2026-09-04 實測，見上方 ⚠️） |
| tmpReceipt | 21 | 29.7 | A4 直 | Tablix 內容跨 59.4cm（雙聯 + 標籤） |
| **tmpTablet** | **11.5** | **25.4** | **直** | 牌位窄長 |
| **tmpTabletOne** | **11.5** | **25.4** | **直** | 同上（無 PhotoAddress） |
| **tmpTabletOneOne** | **11.5** | **25.4** | **直** | 同上 + Margin Top/Bottom 2cm |
| **tmpTabletOneTwo** | **11.5** | **25.4** | **直** | 同上 |
| **tmpTabletTwo** | **11.5** | **25.4** | **直** | 同上 |
| **tmpTabletTwoOne** | **11.5** | **25.4** | **直** | 同上 |
| **tmpTabletTwoTwo** | **11.5** | **25.4** | **直** | 同上 |
| **tmpTablet_One** | **11.5** | **25.4** | **直** | 同上（注意：底線版本，仍是窄長） |
| **tmpTablet_Two** | **11.5** | **25.4** | **直** | 同上 |
| tmpText | 36.5 | 26.2 | 橫向超寬 | 唯一橫向；含 PhotoAddress |
| tmpTextTwo | 36.5 | 26.2 | 橫向超寬 | 含 PhotoAddress |
| tmpWorship | ~~21~~ **10.5** | ~~29.6~~ **15.0** | 直 | 含 worship2 背景；6 位 LivingName 矩陣 |
| tmpWorshipOne | ~~21~~ **10.5** | ~~29.6~~ **15.0** | 直 | 1 位 LivingName |
| tmpWorshipTwo | ~~21~~ **10.5** | ~~29.6~~ **15.0** | 直 | 2 位 |
| tmpWorshipThree | ~~21~~ **10.5** | ~~29.6~~ **15.0** | 直 | 3 位 |
| tmpWorshipFour | ~~21~~ **10.5** | ~~29.6~~ **15.0** | 直 | 4 位 |
| tmpWorshipFive | ~~21~~ **10.5** | ~~29.6~~ **15.0** | 直 | 5 位 |

**結論：除 tmpText/tmpTextTwo 為橫向超寬（36.5×26.2cm）外，所有牌位變體都是 11.5×25.4cm 直式。**

## 1. tmpDataCard.rdlc（資料卡）

**頁面**：21cm × 14.8cm（A5 橫式）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| txtNumber | =Fields!Number.Value | 0.538 | 1.361 | 6.204 | 1.129 | 1.0cm |
| HallName | =Fields!HallName.Value | 0.776 | 7.961 | 3.241 | 0.891 | 0.6cm |
| txtPrepay | =Fields!Prepay.Value | 0.776 | 12.133 | 7.629 | 0.891 | 0.7cm |
| txtTitleDeadName | "亡者：" | 1.897 | 1.714 | 2.438 | 0.918 | 0.8cm |
| DeadNameOne | =Fields!DeadNameOne.Value | 1.897 | 4.328 | 7.236 | 0.918 | 0.8cm |
| DeadNameTwo | =Fields!DeadNameTwo.Value | 1.897 | 11.763 | 7.259 | 0.918 | 0.8cm |
| Textbox3 (DeadNameThree) | =Fields!DeadNameThree.Value | 2.814 | 4.328 | 7.236 | 0.918 | 0.8cm |
| Textbox4 (DeadNameFour) | =Fields!DeadNameFour.Value | 2.814 | 11.763 | 3.596 | 0.918 | 0.8cm |
| Textbox5 (DeadNameFive) | =Fields!DeadNameFive.Value | 2.814 | 15.535 | 3.638 | 0.918 | 0.8cm |
| Line2 | 虛線分隔 | 4.190 | 4.328 | 15.434 | 0 | Dashed |
| txtTitleLivingName | "陽上：" | 4.707 | 1.714 | 2.438 | 0.918 | 0.8cm |
| Textbox6 (LivingNameOne) | =Fields!LivingNameOne.Value | 4.707 | 4.328 | 7.236 | 0.918 | 0.8cm |
| Textbox7 (LivingNameTwo) | =Fields!LivingNameTwo.Value | 4.707 | 11.763 | 7.259 | 0.918 | 0.8cm |
| Textbox8 (LivingNameThree) | =Fields!LivingNameThree.Value | 5.660 | 4.328 | 7.236 | 0.918 | 0.8cm |
| Textbox9 (LivingNameFour) | =Fields!LivingNameFour.Value | 5.730 | 11.763 | 3.596 | 0.918 | 0.8cm |
| Textbox10 (LivingNameFive) | =Fields!LivingNameFive.Value | 5.730 | 15.535 | 3.638 | 0.918 | 0.8cm |
| txtTitleAddress | "地址：" | 6.753 | 1.714 | 2.438 | 0.918 | 0.8cm |
| txtAddress | =Fields!Address.Value | 6.753 | 4.328 | 15.434 | 1.870 | 0.8cm |
| txtTitlePhone | "電話：" | 8.799 | 1.714 | 2.438 | 0.626 | 0.6cm |
| txtPhone | =Fields!Phone.Value | 8.799 | 4.328 | 15.434 | 0.626 | 0.6cm |
| txtTitleRemark | "備註：" | 9.602 | 1.714 | 2.438 | 0.918 | 0.6cm |
| txtRemark | =Fields!Remark.Value | 9.602 | 4.328 | 15.434 | 3.421 | 0.6cm |
| Textbox13 | "確認無誤請簽名：" | 13.182 | 9.590 | 6.548 | 0.749 | 0.8cm |
| Line1 | 簽名底線 (實線) | 13.931 | 16.125 | 3.638 | 0 | Solid |

> ⚠️ **2026-07-03 改版覆蓋（依規則 5 走 PR review 後生效，見 [DataCardRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/DataCardRenderer.cs)）**：上表是 `tmpDataCard.rdlc` 原始座標（歷史記錄，保留供追溯），但跟目前實際使用的樣板紙（`reference/template/資料卡.jpg`，200 DPI 量測）對不起來——樣板 Y=0~2.85cm 空白，沒有 HallName、也沒有「亡者」欄，樣板右側印有「故◯◯靈位」窗框圖案。**目前實作已改用以下座標，取代上表對應列**：
> - `txtTitleDeadName` / `DeadNameOne~Five`（橫式 5 欄）/ `Line2`：**已移除**，不再繪製。`HallName` 當時亦一併移除，⚠️ **已被 2026-08-14 客訴推翻——現況＝要印，位置改在窗框內「故」字左右，見本節最後一條**
> - **2026-07-05 改版**：亡者姓名改成跟 [TabletRenderer.DrawDeadNames](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) default 分支一樣的 2×3 矩陣（取代前一版單欄「、」串接）：1st 中間上、2nd 右邊上、3rd 左邊上、4th 右邊下、5th 左邊下、6th 中間下。`topRowY=5.7388`（"故" 下緣 5.6388 再往下 0.1cm）、`rowPitch=2.6`、`bottomRowY=8.3388`、`fullHeight≈2.9039`（到「靈」字上緣 11.4427 扣 0.2 安全邊界）；X 座標 `centerX=16.185`（前一版單欄置中值 16.285 再往左 0.1cm）、`leftX/rightX = centerX∓0.75`；**字級基準降到 0.6cm**（原 0.8cm 在窗框內 3 欄會擠到看起來像連在一起，`GroupFontPt` 只會縮不會放大，故降低 base 才留得出欄距）
> - `txtPrepay`／`txtPhone`：不變，沿用上表座標（跟樣板量測值誤差 <0.35cm，視為已對齊；電話使用者未要求調整位置，但 2026-07-05 對齊方式仍改為對齊標題上緣，見下）
> - **2026-07-03 追加**（⚠️ 已被 2026-07-18 客訴改版推翻，見下）：`txtTitleLivingName`（"陽上："）／`txtTitleAddress`（"地址："）／`txtTitlePhone`（"電話："）／`txtTitleRemark`（"備註："）／`Textbox13`（"確認無誤請簽名："）／`Line1`（簽名底線）：**全部移除，不再繪製**——樣板紙本身已預印這些標題文字與簽名底線，程式重畫會造成肉眼可見的雙重疊字。程式只印欄位「內容」，位置對齊各標題右側原本留給內容的 Left 座標
> - **2026-07-18 客訴：`txtNumber` Top `0.538 → 1.038`（往下 0.5cm，Left/字級不變）**
> - **2026-07-18 客訴改版：template 由程式全印**（使用者要求「資料卡的列印需要把 template 都印出來」，白紙即可列印，不再假設預印樣板紙）。`DataCardRenderer.DrawTemplate` 在生產路徑繪製下表元素，座標＝`reference/template/資料卡.jpg`（烘焙轉正 1653×1165 @200 DPI）墨跡量測值；渲染後像素量測 vs 樣板掃描逐項誤差 ≤0.05cm。**內容欄位座標與亡者矩陣硬邊界（「故」下緣 5.6388／「靈」上緣 11.4427）完全不變**：
>
>   | 元素 | Top | Left | 字級/尺寸 | 備註 |
>   |---|---|---|---|---|
>   | "陽上：" | 2.690 | 2.121 | 0.7cm | Top＝內容欄「標題上緣」既有對齊值 |
>   | "地址：" | 6.4135 | 2.096 | 0.7cm | 同上 |
>   | "電話：" | 8.8392 | 2.134 | 0.6cm | 同上 |
>   | "備註：" | 9.8679 | 2.083 | 0.6cm | 同上 |
>   | "確認無誤請簽名：" | 13.208 | 2.057 | 0.75cm | |
>   | 簽名底線 | 13.855 | 8.23 | 長 4.06cm、0.8pt | 樣板 x 8.23~12.29 / y≈13.87 |
>   | 窗框矩形 | 4.394 | 14.973 | 3.010×9.652cm、0.8pt 框線 | 樣板外緣 x 14.973~17.983 / y 4.394~14.046 |
>   | "故" | 4.585 | 中軸 16.478 置中 | 1.10cm | 墨跡下緣 5.626 ≈ 樣板 5.6388（硬邊界） |
>   | "靈位"（直書） | 11.33 | 中軸 16.478 置中 | 1.10cm、LineHeight 1.13 | 墨跡「靈」上緣 11.468 ≈ 樣板 11.4427、「位」下緣 13.691 ≈ 樣板 13.7414 |
> - **2026-07-04 使用者指定版面調整**：
>   - `LivingNameOne~Five` 改 3 排 × 2 欄（原 2 排較擠）：`LivingNameOne` 第一排 `Top=2.690 Left=4.328`；`LivingNameTwo`／`LivingNameFour` 第二排前/後 `Top=3.643 Left=4.328／9.986`；`LivingNameThree`／`LivingNameFive` 第三排前/後 `Top=4.596 Left=4.328／9.986`；每格 `Width=4.8`（6 字寬，`0.8cm×6`），後欄結束於 14.786，避開窗框（`Left=14.986` 起）
> - **2026-07-05 改版（取代 2026-07-04 用位移量推算的座標）**：`txtAddress`／`txtPhone`／`txtRemark` 的上下對齊方式改參照陽上——直接對齊樣板量到的標題文字「上緣」：`txtAddress Top=6.4135`、`txtPhone Top=8.8392`、`txtRemark Top=9.8679`。`txtAddress`／`txtRemark` 的 `Width` 收到 `10.4`（避開窗框 `Left=14.986`），不設 `.Height()` 過長自動換行；`txtPhone` 寬度不變（電話通常短，實務上不會碰到窗框）
> - **2026-07-21 客訴三項微調**（見 [DataCardRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/DataCardRenderer.cs)）：
>   1. **編號抬頭與號碼分開繪製**：不再用「.」相接（`ReportModelBuilders.DataCard` 改傳 `NumberTitle` + `Number` 兩欄，號碼欄不含抬頭）。抬頭起於 `Left=1.361`；抬頭與號碼之間留**固定 0.3cm 空隙**，用 `DrawNumberField` 的 QuestPDF `Row` + `Spacing(0.3cm)` 讓版面引擎依抬頭**實際渲染寬度**定位號碼——**不可用「字數×1.0cm」估算**，半形抬頭（如 SignupType=1 的 "No"、郵撥 "No"）字寬遠小於全形（"信"/"寺"/"觀"/"普"），估算會把空隙撐太寬（客訴根因）。抬頭為空時只印號碼（無前導空隙，起於 1.361）。舊「NumberTitle+"."+號」不再沿用。
>   2. **往者字級邏輯改與薦牌一致**：起點字級由 `PrintTemplateSelector.ChooseTablet` 決定（1-2 位 0.8/0.5cm、3+ 位 0.6cm，經 `DataCardModel.ParaFontSizeCm` 傳入），再以 `VerticalText.MatrixLayout` 於窗框內動態等比縮＋算下排起點，取代原本寫死 `baseFontCm=0.6` + 固定列距 2.6 的 `GroupFontPt`。方框可用高 `boxHeight＝11.4427−5.7388−0.2≈5.5039`；欄位配對同薦牌 2×3（中欄 d0/d5、右欄 d1/d3、左欄 d2/d4）。單一往者因此由 0.6cm 放大到 0.8cm（塞得下時），與薦牌一致。
>      ⚠️ **「一律 `MatrixLayout` 動態縮」這半條已於 2026-08-17 被推翻**（3+ 位改 `MatrixLayoutNoShrink` 不縮字），見本節下方 08-17 條；起點字級取自 `ChooseTablet` 這半條不變。
>   3. **窗框「含整個框」右移 0.8cm**（`FrameShiftX=0.8`）：`DrawTemplate` 窗框矩形 `Left 14.973→15.773`、中軸 `16.478→17.278`（故／靈位隨之），`DrawDeadNamesInWindow` 亡者名中心線 `centerX 16.185→16.985`；框與框內名共用同一位移，右移後相對位置不變。往者 Top（`topRowY=5.7388`／動態 `bottomRowY`）與硬邊界（「靈」上緣 11.4427）不變。
>   4. **預繳右移 1.5cm**：`txtPrepay Left 12.133 → 13.633`（Top/寬度/字級不變）。
>   - 回歸鎖：`DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow`（改用 MatrixLayout 重算不超框）、`ReportNumberFormatTests.DataCard_number_is_number_only_title_separate`；待實體複驗。
> - **2026-07-27 客訴：往者 1 位／2 位時名字要在窗框中置中**（見 `DataCardRenderer.DeadColumnsX`）。**框本身不動**（窗框矩形與故／靈位維持 `FrameShiftX=0.8` 後的位置），**3+ 位不動**（維持 2×3 矩陣 `centerX=16.985`、欄距 0.75）。
>   - **置中基準＝框中軸 `FrameCenterX=17.278`**（框外緣 14.973~17.983 幾何中心 + `FrameShiftX`），即「故」「靈位」所在那條線
>   - **1 位**（不論名字落在 d[0] 或 d[1]）：欄位左緣 `= 17.278 − fontCm/2`
>   - **2 位**：對稱分居中軸左右，中間留 `FewDeadColumnGap=0.1cm`（比照薦牌 2 位分支）——**d[0]（往者一）在右**左緣 `= 17.278 + 0.05`、**d[1]（往者二）在左**左緣 `= 17.278 − 0.05 − fontCm`（2026-07-31 客訴修正：初版左右寫反，見下條）
>   - **必須用 `fontCm` 回推、不能用固定位移量**：直書 CJK 字寬≈字級，1／2 位的組寬本來就不同，字級又有 0.8cm（1-2 位基準）／0.5cm（≥8 真字縮字）／窗框內再等比縮三種可能。**曾誤用「整組固定左移 0.3cm」（`FewDeadShiftX`，已移除）**：實印 1 位變偏左 0.19cm、2 位偏右 0.18cm——方向相反，一個常數救不了兩種情況（客訴二度回報「還是沒置中」的根因）
>   - 「1 位／2 位」判定沿用 `PrintTemplateSelector.SlotTier` 的 **slot-based** 語意（名字填在後面欄位有空洞者落 tier 3、走矩陣），**不可改用 Count 數總數**
>   - 200 DPI 回掃驗證（`reference/output/datacard_{one,two}_dead_centered_plain.pdf`）：框直線 15.761~18.796（中軸 17.278）；1 位墨跡 16.993~17.539、中心 **17.266**（誤差 0.012cm）；2 位整組 16.650~17.894、中心 **17.272**（誤差 0.006cm）。Top 與硬邊界不變。回歸鎖 `DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame`
> - **2026-07-31 客訴：往者 2 位時左右相反**（`DataCardRenderer.DeadColumnsX` tier ≤2 分支）。07-27 置中改版把往者一擺左、往者二擺右；直書由右往左讀，正確順序是**往者一在右、往者二在左**（薦牌 `TabletRenderer` 2 位分支原本就是 One 右／Two 左，資料卡是不一致的那個）。**只對調兩欄 X**：d[0] 左緣 `17.278 + 0.05`、d[1] 左緣 `17.278 − 0.05 − fontCm`；整組中心仍為 17.278、間隙仍 0.1cm，字級／Top／框／3+ 位矩陣／1 位置中全部不動。`DeadColumnsX` 回傳的 `CenterX`（給 d[0]）此分支在幾何上位於 `RightX`（給 d[1]）右側——tuple 名稱是矩陣槽位語意，非幾何左右。回歸鎖同上，補斷言 `CenterX > RightX`。
> - **2026-08-14 客訴：右側窗框沒印堂號**（見 `DataCardRenderer.DrawHallName` / `HallColumns`）。⚠️ **推翻本表上方「`HallName` 已移除、不再繪製」那條**——2026-07-03 依樣板量測判定資料卡沒有堂號欄，把欄位從 `DataCardModel`／`DataCardData`／`ReportModelBuilders.DataCard`／`QuestPdfReportRenderer` 整條移除；現已四層一起接回，版面比照薦牌。
>   - **位置＝窗框內「故」字左右兩側**（右＝`HallNameFirst`、左＝`HallNameSecond`，直書右起故右邊先讀）。框頂 4.394 到「故」頂 4.585 只有 0.19cm，堂號放不進「故」上方，左右是唯一可行位置
>   - **可用帶**：`HallBandTop = 4.494`（框頂 + 0.1 內留白）～`HallBandBottom = DeadTopRowY = 5.7388`（往者矩陣上緣，**硬邊界**）；高 1.2448。`DeadTopRowY` 由堂號與往者**共用同一個常數**（原為 `DrawDeadNamesInWindow` 內區域常數），避免同語意散成多個常數
>   - **X**：各側在「框內緣 ↔『故』字邊」空白帶（各寬 0.955cm）置中 — 左 `= (15.773 + 16.728)/2 − fontCm/2`（0.6cm 時 **15.9505**）、右 `= (17.828 + 18.783)/2 − fontCm/2`（0.6cm 時 **18.0055**）。與 `DeadColumnsX` 同理，必須在字級算完後才回推
>   - **字級**：起點 0.6cm（同薦牌／文牒堂號），用 `VerticalText.GroupFontPt` 只縮不放大 — 2 字（1+1）與 4 字（2+2）維持 0.6cm，3 字（`SplitHallName` 整串進 `First`）縮到 1.2448/3 ≈ **0.415cm**
>   - **Y**：每側**各自**依自身字素數在可用帶內置中（左右字數可能不同）
>   - **繪製手法刻意與薦牌不同**：用 `DrawVerticalName`（`VerticalText.Stack` 每字一行）而非薦牌的橫排 `DrawText` + 窄欄換行，故**不需要也不該抄** `TabletRenderer.HallTopOf` 那個「≥2 字上移 0.2cm」的補償（那是替換行後 `vMiddle` 只用單字高算置中而補的）
>   - 回歸鎖 `DataCard_HallName_SitsBesideGuGlyphAndStaysAboveDeadNames`／`DataCard_HallName_IsActuallyDrawn`／`DataCardHallNameTests`；樣張 `reference/output/datacard_hallname_{2,3,4}char_plain.pdf`（**判讀要看 plain，overlay 的樣板照片是 `FrameShiftX` 前的原位置，會有兩層「故」**）。待實體複驗
>
> **2026-08-17 使用者指定：資料卡往者 3+ 位「也不縮字，跟薦牌規則一樣」**（見 [DataCardRenderer.DrawDeadNamesInWindow](../../backend/src/Ceremony.Infrastructure/Reporting/DataCardRenderer.cs)）
>
> - **這條推翻上面 2026-07-21 第 2 點的一半**：起點字級仍取 `ChooseTablet` 的 `ParaFontSize`（不變），但**縮放改依槽位分流**，與薦牌 `TabletRenderer.DrawDeadNames` 對齊：
>
>   | 往者槽位（`SlotTier`） | 資料卡走的公式 | 薦牌走的公式 | 是否再縮 |
>   |---|---|---|---|
>   | 1 位 / 2 位 | `MatrixLayout`（`boxHeight` 5.5039） | `GroupFontPt`（`DeadGapHeight` 5.6） | **會**（防線保留） |
>   | 3+ 位 | `MatrixLayoutNoShrink` | `MatrixLayoutNoShrink` | **不會**（恆＝`ParaFontSizeCm`＝0.6cm） |
>
> - **1／2 位仍會縮不是漏改**：薦牌的規則本來就是「只有 3+ 位矩陣退出防線」，2026-08-06 客訴（往者壓到預印「靈位」）的實際路徑正是 2 位分支，那條防線兩份報表都完整保留。
> - ⚠️ **代價（與薦牌同型、已量化）**：`boxHeight` 5.5039 ÷ 0.6 ≈ 9.17 ⇒ **鏈高 ≥10 單位就會越過「靈」上緣 11.4427**；6 位 × 5 字（11 單位）壓約 **0.90cm**（薦牌同組輸入約 1.0cm）。使用者在「保留最後防線」與「完全不縮」之間明確選後者，**不要比照 08-06 修正回去**。
> - **典型 3~4 字姓名（含 6 位滿版）鏈高 ≤ 9 單位 → 逐位元不變**（9 × 0.6 = 5.4 ≤ 5.5039）。
> - `FewDeadColumnGap` 維持 0.1cm（**未同步**薦牌 08-14 的 0.3cm — 那次指示範圍只有薦牌、資料卡窗框較窄）。
> - **驗證**：dotnet **335/143/74** 綠。200 DPI 回掃（`datacard_six_dead_matrix_plain.pdf`，6 位 × 5 字）對比改動前基準：列距 0.495 → **0.584~0.635**（≈0.6cm 字級）、字高 0.44~0.46 → **0.50~0.56**、下排起點 8.750 → **9.385**（理論 9.3388 + 字身邊距），與公式吻合。
> - **回歸鎖**：`DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow` → 改寫成**反向鎖** `DataCard_ThreePlusDead_KeepsBaseFontSize_EvenWhenOverflowing`（斷言字級真的沒縮 + 舊公式在同組輸入下會縮 + 典型姓名兩公式逐位元相同）；新增配對的不對稱鎖 `DataCard_1and2Dead_StillShrinkToFitWindow_MatrixDeliberatelyExempt`。**待客戶實體套印複驗。**
> - 詳細背景見 [printing-reports.md](printing-reports.md)「資料卡改版」／「資料卡補印堂號」

## 2. tmpReceipt.rdlc（收據，雙聯）

**頁面**：21cm × 29.7cm（A4），Tablix 高 59.4cm（兩聯堆疊）

雙聯收據：上聯 (Top 0~29.7) 為**收據聯**、下聯 (Top 29.7~59.4) 為**存根聯**，欄位 Top 值相差約 9.8~10cm。

### 上聯（顧客）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Textbox16 | =Fields!Name.Value | 2.30 | 6.73 | 8.257 | 0.726 | 0.6cm |
| Textbox17 | =Fields!Fee.Value | 3.50 | 5.00 | 2.50 | 0.653 | 14pt |
| Textbox18 | =Fields!Number.Value | 3.50 | 15.00 | 2.50 | 0.653 | 14pt Bold |
| Prepay | =Fields!Prepay.Value | 4.70 | 11.50 | 6.00 | 0.653 | 14pt |
| Year | =Fields!Year.Value | 7.60 | 8.00 | 2.50 | 0.653 | 14pt |
| Month | =Fields!Month.Value | 7.60 | 11.50 | 2.50 | 0.653 | 14pt |
| Day | =Fields!Day.Value | 7.60 | 15.00 | 2.50 | 0.653 | 14pt |

### 下聯（存根）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Textbox19 | =Fields!Name.Value | 12.10 | 6.73 | 8.257 | 0.753 | 0.6cm |
| Textbox20 | =Fields!Fee.Value | 13.60 | 5.00 | 2.50 | 0.653 | 14pt |
| Textbox21 | =Fields!Number.Value | 13.60 | 15.00 | 2.50 | 0.653 | 14pt Bold |
| Prepay1 | =Fields!Prepay.Value | 14.50 | 11.50 | 6.00 | 0.653 | 14pt |
| Year1 | =Fields!Year.Value | 17.50 | 8.00 | 2.50 | 0.653 | 14pt |
| Month1 | =Fields!Month.Value | 17.50 | 11.50 | 2.50 | 0.653 | 14pt |
| Day1 | =Fields!Day.Value | 17.50 | 15.00 | 2.50 | 0.653 | 14pt |

> ⚠️ **2026-07-18 客戶樣張校正覆蓋（取代上表 RDLC 原始座標；上表保留供歷史追溯）**：客戶以新系統實印套版後在 `reference/收據.jpg` 手寫標註四項位移，[ReceiptRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/ReceiptRenderer.cs) 已套用（上下聯同步）：
> - **Name** 下移 0.2cm → 上聯 Top 2.50、下聯 12.30
> - **Number** 下移 0.8cm、右移 1.0cm → 上聯 Top 4.30 / Left 16.00、下聯 Top 14.40 / Left 16.00（原壓到預印「為」字，移進「為 ___ 號」空格）
> - **Prepay** 下移 0.3cm → 上聯 Top 5.00、下聯 14.80
> - **Year/Month/Day** 下移 0.5cm → 上聯 Top 8.10、下聯 18.00
>
> 樣張上的大字「郵」為手工蓋章（郵撥戳），非系統列印。樣張同時圈出「2026」（西元年應為民國年）與預繳字樣補「至」「年」——這兩項屬資料層，已同日在 `ReportModelBuilders.Receipt()` 修正。**待客戶實體套印複驗。**
>
> ⚠️ **2026-07-21 客訴續調（再覆蓋上面 07-18 值；[ReceiptRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/ReceiptRenderer.cs) 已套用；以 debugOverlay 疊 `reference/template/收據.jpg` 對位定案，樣張見 `reference/output/receipt_overlay.pdf`）**：
> - **Number 左移 0.5cm** → 上下聯 Left `16.00 → 15.50`（Top 不變 4.30 / 14.40）。使編號距預印「郵」字約 0.5cm；overlay 實測「郵」右緣約 15.0cm。上下聯同步。
> - **本體 Name 下移 0.2cm** → 上聯 Top `2.50 → 2.70`、下聯 `12.30 → 12.50`（Left 6.73、字級不變）。overlay 顯示原名字浮在預印「大德贊助法會」列上方，下移對齊該列。⚠️ 客戶原稱「封面」實指**收據聯本體**（第 2 頁郵寄封面無「大德」）；0.2cm 為 overlay 量測估值，**待實印複驗。**
> - **本體 Fee／Number 同列，整列 Top＝上聯 4.10／下聯 14.20**（Fee Left 5.00、Number Left 15.50）：對齊左右預印「新台幣 … 元整 … 為 … 號」。**根因**：金額與編號本在同一列（「新台幣 _金額_ 元整，此次…編號為 _編號_ 號」）；07-18 只把 Number 下移到該列、Fee（原 3.50/13.60）落單，先補齊到 4.30/14.40 同列，再依客戶回饋整列上移 0.2 → **4.10 / 14.20**。
> - **第 2 頁郵寄封面 Name 不變**（Top 5.44111）：一度誤改為 5.74111，經 overlay 釐清後改回。
>
> 🔧 **新增開發工具**：`ReceiptRenderer.Render(data, debugOverlay: true)` 疊收據樣板照片（EmbeddedResource `receipt-template.jpg`，僅收據本體頁有樣板，封面頁不疊）；測試 `Receipt_DebugOverlay_DumpsCalibrationPdf` 於設 `CEREMONY_PDF_DUMP` 時落地 `receipt_overlay.pdf`。同其他 renderer 的 debugOverlay 慣例。

### 郵寄標籤區（第二頁/續頁）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Textbox22 | =Fields!Zipcode.Value | 33.60 | 4.756 | 2.50 | 0.70 | 16pt |
| Textbox23 | =Fields!Address.Value | 34.371 | 4.756 | 10.676 | 0.70 | 16pt |
| Textbox24 | =Fields!Name.Value | 35.141 | 4.756 | 9.244 | 0.70 | 16pt |

> 上表 Top 為 RDLC 原始值（Tablix 59.4cm 座標系）；程式為第 2 頁獨立頁面，Top 一律 −29.7cm → Zipcode 3.90、Address 4.67056、Name 5.44111。
>
> ⚠️ **2026-07-28 客訴（郵寄封面，取代上表 Name Top；[ReceiptRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/ReceiptRenderer.cs) 已套用）**：客戶提供實印信封回掃 `reference/template/收據封面.jpg`（200DPI），提出兩項：
> - **收件人姓名要「對齊右邊大德」→ Name Top `5.44111 → 6.13`（Left 4.75646 不動、字級 16pt 不動）**。⚠️ **需求釐清**：客戶確認是「**只下移到預印「大德　法啟」那一列**」，姓名左緣仍與郵遞區號／地址同一直線，**不是**移到大德左側緊貼（讀作「林美鳳　　　　大德　法啟」）。錨值推導：回掃圖預印「大德」墨跡 y 432–464px、原姓名墨跡 384–417px，CJK 無下伸部故以墨跡下緣（≈基線）對齊需下移 47px；同一張圖用本 renderer 三個已知 Top（3.90 / 4.67056 / 5.44111 對應墨跡頂 278 / 330 / 384px）線性回歸得 68.79px/cm（以地址字寬反推為 67.3px/cm，取兩者→位移 0.683~0.698cm），故 Top ＝ 5.44111 + 0.689 ≈ **6.13**。回掃新 PDF：姓名墨跡 6.147~6.667cm。**待客戶實體套印複驗。**
> - **地址過長要印到下一行**：地址欄本來就是 10.67562cm 定寬、QuestPDF 會自動斷行，但**第 2 行會往下長**，舊版正好壓在 Top 5.44111 的姓名列上（同一句地址看起來像疊在名字上）。姓名改錨在**預印**「大德」列後**不可再隨地址下移**（否則對不到預印字），故改由地址端負責：`CoverAddressFontPt()` 以「地址列頂 → 姓名列頂」＝ **1.459cm** 為可用高，從 16pt 起試 `[16, 14, 13, 12, 11, 10]`，取換行後仍塞得下的**最大**字級（估算：全形＝1 字寬、半形＝0.5、欄寬打 0.97 安全係數）。
>   - 一般地址（16pt 下 ≤ 2 行 ≈ 37 個全形字，含「台中市烏日區三民街97號」等實例）**完全等於 RDLC 原始 16pt，不縮字**
>   - 回掃驗證：11 字地址 1 行（墨跡 4.686~5.207）；20 字地址 2 行（4.686~5.207 + 5.271~5.766）皆 16pt；極端 80 全形字降到 11pt 排 3 行、墨跡止於 5.715cm，皆未觸及姓名列 6.147cm
>   - QuestPDF `LineHeight(1f)` 實測行距 ≈ 0.92 × 字級（比字級略緊），估算用字級當行距屬**保守**方向，不會低估行數
> - 回歸鎖 `Receipt_CoverName_SitsOnPrePrintedDaDeRow_AndAddressWrapsAboveIt`（Infrastructure 113 綠）；dump 樣張 `receipt_cover_name_row.pdf` / `receipt_cover_long_address.pdf` / `receipt_cover_extreme_address.pdf`
> - 🔧 **封面頁 `debugOverlay` 同日補上**（原本只有收據本體頁有樣板）：EmbeddedResource `receipt-cover-template.png`（＝客戶回掃圖裁成 1441×665 灰階），依量測擺在 Left 0.05 / Top 0 / 20.93 × 9.66cm。回掃驗證新姓名墨跡 6.164~6.672 對樣板預印「大德」6.181~6.655 → **中心差 0.000cm、基線差 0.017cm**；樣張 `reference/output/receipt_cover_name_row_overlay.pdf`。⚠️ 為什麼要裁圖（QuestPDF `Image` 負位移／超出頁寬會整張靜默消失）見 [gotchas.md](../gotchas.md) 與 [printing-reports.md](printing-reports.md)「開發用列印位置檢視工具」

## 3. tmpTablet.rdlc（薦牌 — 基本版）

**頁面**：11.5cm × 25.4cm（窄長牌位，RDLC 原始值）——⚠️ **2026-07-05 使用者確認實體薦牌紙張正確尺寸為 11.5×25.5cm**（高度多 0.1cm），[TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) 的 `PageHeightCm` 已改為 `25.5`，9 個變體（本節 §3 及下方 §4-11）共用同一個常數全部套用。所有欄位座標都是從頁面左上角 (0,0) 起算的絕對值，改頁高不影響既有座標，只補足頁尾多出的 0.1cm 空白，避免印表機用「符合紙張大小」列印時因 PDF 頁面比實體紙張短而整體跑位。下表頁面尺寸沿用 RDLC 原始記錄（歷史追溯用），程式實際頁高請以 25.5cm 為準；**ReportParameter**：`ParaFontSize` 預設 0.8cm（動態調整 DeadName 字級）

> ⚠️ **2026-12-03 客訴（v2.7.3，薦牌專屬，覆蓋下方 09-04 第 2 項的右移）：往者 1 位左移 0.1cm** —— `DeadOneShiftX` 0.1 → **0**，即把 09-04 那次右移收回，1 位回到與 2 位／3+ 矩陣同一條中心線 `DeadCenterX 5.735`（含 `GlobalShiftX` 實際中心 5.485cm）。下移 0.1（`DeadFewShiftY`）不變；常數保留為 0，是「只動 1 位」的唯一改點。回歸鎖 `Tablet_DeadOne_And_TextAddress_ShiftedLeft_20261203`。
>
> ⚠️ **2026-09-04 客訴三項微調（薦牌專屬，覆蓋 08-06／08-08 的對應數值；使用者指定）**：
> 1. **堂號右移 0.1cm**：`HallLeftSecond` 4.4 → **4.5**、`HallLeftFirst` 6.4 → **6.5**（累計自 RDLC 3.9/5.9 為 **+0.6**）。兩格相對距離恆 2.0cm、`Top` 不動；右格含 `GlobalShiftX` 後右緣 6.95cm < 頁寬 11.5 ✅。順手把兩個裸字面值收成具名常數。
> 2. **往者 1 位下移 0.1cm ＋ 右移 0.1cm**（`DeadFewShiftY`／`DeadOneShiftX`）。右移**只給 1 位**：`DeadCenterX`（5.735）是 1／2／3+ 位共用的中心線，動它會把 2 位與矩陣一起帶走。邊界複核（0.8cm 字級、含 `GlobalShiftX`）：右緣 5.985 < 窗框內緣 7.163 ✅、左緣 5.185 > 4.191 ✅。
> 3. **往者 2 位下移 0.1cm**（同 `DeadFewShiftY`；**不**跟著右移，使用者只指定下移）。
>
> ⚠️ **下界 `DeadTextBottom`（13.1946）刻意不跟著下移**——那是 2026-08-06「往者壓到預印靈位」客訴的修正結果，距「靈」上緣 13.373 只剩 0.18cm，整塊下移會吃掉一半以上的餘裕。因此語意是「**起點下移、下界不動 ⇒ 可用高 5.6 → 5.5**」。
> **⚠️ 已量化的代價**：7 字素的 1 位往者原本剛好用滿 5.6cm 保住 0.8cm，現在縮到 **0.7857cm**（−1.8%）。這是明碼標價換「守住靈位那條線」，**不是回歸**；`Tablet_1and2Dead_LongNames_AutoShrinkToFit_DumpOverlays` 內原本斷言 0.8 的那條已改成鎖 `avail/7` 並註明理由。典型 3~4 字姓名只是整體往下 0.1cm。
> **⚠️ 同型反例**：陽上 1／2 位（08-08）是「整塊下移、可用高不變」——因為它**下面沒有預印字**。不要把這兩處收斂成同一種寫法。
> 回歸鎖 `Tablet_HallNameAndFewDeadNames_ShiftedPerCustomer_20260904`。dotnet 443/150/78 綠 / npm 266 綠；**待實體套印複驗**。

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold |
| DeadNameOne | =Fields!DeadNameOne.Value | 7.583 | 4.80 | 0.80 | 6.466 | ParaFontSize |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 1.562 | 0.70 | 5.50 | 0.6cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 14.004 | 0.835 | 0.70 | 1.261 | 0.6cm |
| LivingNameThree | =Fields!LivingNameThree.Value | 14.00 | 0.10 | 0.70 | 1.261 | 0.6cm |
| LivingNameFour | =Fields!LivingNameFour.Value | 15.442 | 0.835 | 0.70 | 1.261 | 0.6cm |
| LivingNameFive | =Fields!LivingNameFive.Value | 15.442 | 0.10 | 0.70 | 1.261 | 0.6cm |

> ⚠️ **2026-07-05 Number 位置改版覆蓋**：[TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) 的 `Number`（掛號）原本畫在左上角原點 `Top=0.0 Left=0.0`，使用者指定往下、往右各移 0.1cm，改為 `Top=0.1 Left=0.1`。此為 9 個變體共用的同一行程式碼，全部變體都套用這個位移。其餘欄位（HallName／DeadName／LivingName）維持上表 RDLC 原始座標不動——使用者確認亡者 3+ 位變體的矩陣排法、陽上排法皆維持現況，僅 Number 需要調整。**（⚠️ 本段之後歷經多輪客訴調整：上表與 §4-11 各變體表一律視為 RDLC 原始值／歷史追溯用，`HallName`／`DeadName`／`LivingName`／`Number` 的現行座標請以本節最後一條 2026-08-06 續調為準。）**
>
> ⚠️ **2026-07-05 追加：OneOne 變體的 Number／LivingNames「1 位陽上」／DeadNames「1 位亡者」都要扣 2cm Margin 補償**：這三處程式碼分別跟 TwoOne/UnderscoreOne/OneTwo/One 等「沒有 Page Margin」的變體共用同一個座標常數（`Number Top=0.1`、`LivingNameOne Top=14.00389`、DeadNames 的 `DeadGapTop=7.5946`）。但只有 OneOne 有 2cm Page Margin，`page.Content()` 的座標原點比真實頁面頂端低 2cm，導致 OneOne 印出來的實體位置比其他共用同一常數的變體低了 2cm（用 `debugOverlay` 疊圖蓋滿整張紙後才第一次看得出來——舊版疊圖只顯示裁切後的內容區，巧合把這個錯位蓋住了）。已在三處分別加上 `data.Template == TabletTemplate.OneOne ? 2.0 : 0.0` 的補償，OneOne 的 content-Y 都要減去這個值。**技術細節**：補償後 Number 的 content-Y 會變成負值（`0.1-2.0=-1.9`），原本擔心會被 QuestPDF 裁掉（先前 debugOverlay 圖片疊圖的負值位移確實被裁），但實測**文字元素不會被裁**，只有 `Image` 疊圖那條路徑會被裁——QuestPDF 對「超出 Margin 的內容」是否裁切依元素類型而定，不能直接類推。
>
> ⚠️ **2026-07-05 亡者欄位改版覆蓋（取代同日稍早的「次要欄位邊界修正」固定值，見下方 why）**：使用者反映「薦牌亡者的列印沒有很正」，先用 `debugOverlay` 疊圖 + 像素量測抓出 Two/Base 變體次要欄位壓邊框的問題，改用固定值 `Left=4.34`／`4.25` 修正過一版；使用者接著給出更完整的規則——**所有亡者欄位改以樣板紙預印的「故」「靈位」字符中心線為排版基準**（1 位完全置中、2 位分居中心線左右、3+ 位沿用 2×3 矩陣但中間欄置中在中心線上），比逐一微調固定值更有原則、也一併解決了先前 Base 變體「只能剛好清邊框」的取捨疑慮。
> - **中心線量測**：`reference/template/薦牌.jpg` 200 DPI 像素量測「故」bounding box 中心 5.6769cm、「靈位」bounding box 中心 5.696cm（幾乎重合），取平均 `DeadCenterX=5.685cm`；跟窗框內緣量測寬度的幾何中心（`(4.191+7.163)/2=5.677cm`）互相印證；把這條線疊回**無任何渲染文字的原始樣板照片**核對，精確貫穿「故」「靈位」視覺中心
> - **§4/§5/§6（1 位亡者，One/OneOne/OneTwo）**：`DeadNameOne` 從固定 `Top=7.5825 Left=4.8` 改為 `Left = DeadCenterX − fontCm/2`（`fontCm` 是 `GroupFontPt` 算出的共用字級，換算成 cm）水平置中在中心線上；`Top` 改用量測值 `DeadGapTop=7.5946`（「故」下緣，跟舊值 `7.5825` 幾乎相同）**緊接在「故」正下方**——中途曾一度改成「垂直置中在故～靈位整個空隙裡」（`Top = 7.5946 + (5.8674 − 文字高度) / 2`），使用者驗收後糾正「要在故的正下方」，故改回貼著故下緣起排，只套用水平置中。`GroupFontPt` 的 avail 從 RDLC 值 `6.466`（比實測空隙 `13.462−7.5946=5.8674` 大）收緊到 `5.8674 − 0.1`，避免長名字縮字上限超出「靈」字上緣（這項改動保留，未被糾正推翻）
> - **§7-9（2 位亡者，TwoOne/TwoTwo/Two）**：`DeadNameOne`／`DeadNameTwo` 改為以 `DeadColumnGap=0.1cm` 對稱分居中心線左右（`rightX = DeadCenterX + Gap/2`、`leftX = DeadCenterX − Gap/2 − fontCm`），取代前一版固定值 `Left=5.3`／`4.34`；`Top` 維持原 RDLC 值 `7.5825`（2 位屬於「上排」列位，非置中情境）
> - **§3/§10/§11（3+ 位亡者，Base/UnderscoreOne/UnderscoreTwo）**：中間欄（One/Six）`Left = DeadCenterX − fontCm/2`；右欄（Two/Four）`Left = DeadCenterX + fontCm/2 + Gap`；左欄（Three/Five）`Left = DeadCenterX − fontCm/2 − Gap − fontCm`，取代前一版固定值 `4.9`／`5.8`／`4.25`
> - **改成動態算位置是這輪最大的方法論改變**：之前所有變體的欄位 X 座標都是編譯期常數，不管字級縮多小位置都不變；現在先算好共用字級才動態算置中位置，縮字後置中點不會偏移，且字級縮小時欄位間距自動變寬（原本固定值只精確涵蓋單一測試案例的字級）
> - 詳細背景見 [printing-reports.md](printing-reports.md)「薦牌實體對位開放問題」2026-07-05 追加段落
>
> ⚠️ **2026-07-17 使用者指定：薦牌 3+ 亡者矩陣、3-6 陽上矩陣改「方框內動態排版」；編號 Left 0.5（本段取代 2026-07-06 全形空白間距做法在薦牌的適用性；普桌 worship/worshipcard 仍沿用 WithBottomGap 不受影響）**。依 `reference/薦牌.jpg` 客訴照片（郵27 新系統 vs 郵2193 舊系統對照）與其上手寫量測：
> - **客訴 3 項**：(1) 往者/陽上各 5 位時字太小（固定列距 1.8639/1.43785 + WithBottomGap 補空格把 3 字名縮到 0.47/0.36cm、4 字名 0.37cm）；(2) 陽上間距（相對縮小的字）太寬、且最左欄 Left=0.1 落在印表機不可列印邊界內**整欄消失**（5 位只印出 3 位）；(3) 編號 Left=0.1 的「郵」左半被裁。
> - **亡者矩陣（Base/UnderscoreOne/UnderscoreTwo）**：排在「故」下緣（7.5946）+0.2cm 起、**寬 2.8cm × 高 5.4cm** 方框內（手寫量測值；框底 13.1946 在「靈」上緣 13.462 之上）。欄距 = 2.8/3 = **0.9333cm**（≈ 舊 RDLC Rectangle 內欄距 0.9），中間欄置中於故/靈位中心線 5.685、左右欄各偏移 ±0.9333（皆以字級中心對齊）。**上排 Top=7.7946 固定；下排 Top 動態** ＝ 上排（有下排配對者）最長字數 +1 個字高間距之後（取代固定 9.4464）。字級 0.6cm 起算，只有「單欄字數」或「上排最長+1+下排最長」鏈超過方框高才整組等比縮（`VerticalText.MatrixLayout`）。典型 3-4 字姓名 5-6 位皆保持 0.6cm 不縮。
> - **陽上矩陣（Two/One/Base，3-6 位）**：起點 = 樣板「陽上」標籤下緣（量測 y=13.579）**+1cm ＝ Top 14.579**（手寫「1cm」註記；舊 14.00389 只離標籤 0.43cm）。欄位 Left：左欄 **0.5**／中欄 1.227／右欄 1.954（欄距沿用 RDLC 0.727；左界 0.5 避開印表機不可列印邊界，右欄右緣 2.554 仍在雕花內緣量測最窄 2.70cm 之內）**（Left 已被下方 2026-08-06 續調覆蓋，現行 0.7／1.427／2.154；欄距不變）**。下界維持 19.504（原 14.00389+5.5）→ 方框高 4.925cm；下排 Top 動態、字級 0.6cm 起算同上。三個變體舊 RDLC 只差 l[0] Left 微調（1.52639/1.56167），改版後**繪製座標統一**（變體選擇邏輯不變）。
> - **編號（9 變體共用）**：Left 0.1 → **0.5**（Top 維持 0.1；OneOne 2cm Margin 補償不變）**（Left 已被下方 2026-08-06 續調覆蓋，現行 0.8）**。
> - 1 位、2 位亡者變體與 1-2 位陽上變體**不變**（1 亡「故正下方」為先前使用者指定；2 陽 l[1] Left=0.306 有同樣的不可列印邊界風險，尚未接獲客訴、待驗證後再議）。
> - 實作：[TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)（`DeadMatrix*`/`LivingMatrix*` 常數）＋ [VerticalText.cs](../../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs) `MatrixLayout`。驗證 PDF：`reference/output/tablet_5dead_5living_overlay.pdf`。回歸測試：`Tablet_Base_FiveDeadFiveLiving_KeepsBaseFontSize`、`MatrixLayout_ShrinksUniformly_OnlyWhenChainOverflows`。
>
> ⚠️ **2026-07-06 使用者指定：亡者／陽上矩陣同一欄「上排」與「下排」姓名之間要留一個全形空白間距**：適用範圍是 DeadName 2×3 矩陣（Base/UnderscoreOne/UnderscoreTwo：d[0]/d[5]、d[1]/d[3]、d[2]/d[4] 三組同欄配對）與 LivingName 3-6 位矩陣（Two/One/Base：l[0]/l[5]、l[1]/l[3]、l[2]/l[4] 三組同欄配對）；1-2 位的變體（單欄或左右並排，無上下配對）不受影響。**做法不動任何 Top/Left 座標**（遵守本檔零容忍偏差條款）：新增 `VerticalText.WithBottomGap(name, below)`，正下方有名字時在姓名尾端補一個全形空格（U+3000）；`VerticalText.Stack` 會把它渲染成多一列空白，`GroupFontPt` 因此多算一列而統一縮字，天然在上排文字尾端與下排起點之間空出一個字高間距。實作見 [VerticalText.cs](../../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs)、[TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) `DrawDeadNames`/`DrawLivingNames`。PDF 已更新至 `reference/output/tablet_5dead_5living_overlay.pdf`，16 個既有 Tablet 測試全數通過。
>
> ⚠️ **2026-07-21 客訴四項微調（取代上列對應數值；經使用者逐項確認）**，實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) ＋ [PrintTemplateSelector.cs](../../backend/src/Ceremony.Domain/Services/PrintTemplateSelector.cs)：
> 1. **編號往下 0.1cm**：Number `Top 0.1 → 0.2`（Left 維持 0.5；9 變體共用；OneOne 2cm Margin 補償不變）。**（`Top 0.2` 仍為現行；`Left` 已被下方 2026-08-06 續調覆蓋為 0.8）**
> 2. **往者 1、2 位、≥8 真字字級再縮小**：`ParaFontSize` 由 `0.6cm → 0.5cm`（**僅** deadTier 1／2 的長名分支；3+ 位往者仍固定 0.6cm）。門檻不變（`RealCharCount > 7`＝含 8 字，中間空格不計入）。此為既有 0.8→0.6 縮字規則的目標值再下修，非新增規則。
> 3. **往者整體右移 0.1cm**：排版中心線 `DeadCenterX 5.685 → 5.785`（1 位置中／2 位左右分居／3+ 位 2×3 矩陣皆以此中心線推算，移一個常數即整體右移）。右移後 3+ 矩陣右欄右緣 ≈7.018cm 仍在窗框內緣 7.163cm 之內（安全）。往者 Top 不變（僅水平位移）。**（此項數值已被下方 2026-07-31 覆蓋，現行值 5.735）**
> 4. **陽上 1、2 位右移 0.5cm**：1 位陽上 `LivingNameOne Left 0.83528 → 1.33528`（OneOne/TwoOne/UnderscoreOne 共用）；2 位陽上 `l[0] 1.2825 → 1.7825`、`l[1] 0.30611 → 0.80611`（OneTwo/TwoTwo/UnderscoreTwo 共用）。附帶緩解 l[1] 原逼近印表機不可列印邊界的風險。3-6 位陽上矩陣**不動**。**（三組數值皆已被下方 2026-08-06 續調再右移 0.2cm 覆蓋，現行 1.53528／1.9825／1.00611，且該輪矩陣一起移）**
> 回歸測試：`PrintTemplateSelectorTests` 三項長名案例斷言由 0.6cm 改 0.5cm（`Tablet_1deadLong_2living_OneTwo_para05`／`Tablet_2dead_2living_dead2Long_para05`／`Tablet_dead8realChars_withSpace_still_para05`）；Tablet renderer 17 項 smoke test 全通過。**待客戶實體套印複驗四項位移。**
>
> ⚠️ **2026-07-31 客訴：往者整體左移 0.05cm（取代上列第 3 項數值）**，實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)：
> - 排版中心線 `DeadCenterX 5.785 → 5.735`。這是 07-21「右移 0.1cm」的**回收微調**（實體套印後仍偏右），相對 2026-07-05 的量測基準 `5.685` 為淨右移 0.05cm。中心線沿革：`5.685`（樣板量測）→ `5.785`（07-21 +0.1）→ `5.735`（本輪 −0.05）。
> - **影響範圍＝全部 9 變體的往者欄位**：1 位置中（`DeadCenterX − fontCm/2`）、2 位左右分居（`± DeadColumnGap/2`）、3+ 位 2×3 矩陣（中欄置中、左右欄 `± DeadMatrixColPitch`）都由這一個常數推算，欄與欄的相對關係不變。
> - **不動**：往者 `Top`（`DeadGapTop`／`DeadMatrixTop`）、方框高與欄距（`DeadMatrixHeight`／`DeadMatrixColPitch`／`DeadColumnGap`）、`ParaFontSize` 字級規則（`PrintTemplateSelector.ChooseTablet` 1/2 位 0.8/0.5cm、3+ 位 0.6cm）、陽上全部欄位、編號；其他報表（資料卡 §1／文牒 §12-13／普桌 §14）各有獨立座標，本輪一律不同步。
> - **邊界複核**（3+ 矩陣、0.6cm 字級）：右欄右緣 ≈ `5.735 + 0.9333 + 0.3 = 6.968cm` < 窗框內緣 `7.163`；左欄左緣 ≈ `5.735 − 0.9333 − 0.3 = 4.502cm` > 窗框內緣 `4.191`，兩側皆安全。
> - 回歸測試：既有 17 項 Tablet smoke 只鎖垂直邊界（`Tablet_Base_LongDeadName_StaysWithinMeasuredWindow`）與字級，不鎖 X，故無須改斷言；Infrastructure 113 測試全綠。**待客戶實體套印複驗。**
>
> ⚠️ **2026-08-06 使用者定案：薦牌整體左移量收為 `0.25cm`（取代下方 08-05 的 2.5cm，該值已證實不可用）**，實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)：
> - **做法不變**：仍是同一個全域常數 `GlobalShiftX`，只把值由 `-2.5` 改為 **`-0.25`**。9 變體、全部欄位共用，欄與欄相對關係不變，單一改點。
> - **位移後落點（全部為正＝都在 MediaBox 內）**（⚠️ 下表「原 Left」為本輪當下的值；編號／堂號／陽上三組已被本節最後一條 2026-08-06 續調再右移，現行值見該表）：
>
>   | 欄位 | 原 Left | 左移 0.25 後 | 200DPI 回掃實測墨跡 x |
>   |---|---|---|---|
>   | 編號（9 變體共用） | 0.5 | 0.25 | **0.279~1.956cm**（−2.5 時整帶空白） |
>   | 堂號 Second/First | 3.9 / 5.9 | 3.65 / 5.65 | （5 亡 5 陽場景無堂號） |
>   | 往者中心線 `DeadCenterX` | 5.735 | 5.485 | **4.267~6.693cm** |
>   | 陽上 1 位 | 1.33528 | 1.08528 | — |
>   | 陽上 2 位 l[0]/l[1] | 1.7825 / 0.80611 | 1.5325 / 0.55611 | — |
>   | 陽上矩陣 左/中/右欄 | 0.5 / 1.227 / 1.954 | 0.25 / 0.977 / 1.704 | **0.267~2.273cm**（三欄都在） |
>
> - **邊界複核（兩處餘裕很薄，實體套印要專門看）**：
>   1. **編號與陽上矩陣左欄落到 X=0.25cm**，低於 2026-07-05 為避開**印表機不可列印邊界**而刻意把 Left 從 0.1 提到 0.5 的下界（當時客訴正是「郵」左半被裁、陽上最左欄整欄消失）。頁面內 ≠ 印得出來，這一項只有實體套印能判。
>   2. **往者 3+ 矩陣左緣 ≈ 5.485−0.9333−0.3 = 4.252cm**（回掃 4.267），距樣板雕花窗框內緣 `4.191` 只剩 **0.076cm**；右緣 6.718（回掃 6.693）< `7.163` 仍寬鬆。再往左就會壓到窗框。
> - **不動**：所有 `Top`、字級規則、欄距、各欄 `Left` 常數的量測語意；其他報表（資料卡 §1／文牒 §12-13／普桌 §14／收據 §2）各有獨立座標，不同步。
> - 驗證：Infrastructure 135 全綠（既有 Tablet smoke 不鎖 X）；`tablet_5dead_5living_plain.pdf` 200DPI 回掃如上表。**未加回歸鎖**——等實體套印確認 0.25 是終值再鎖。
>
> <details><summary>🛑 2026-08-05（已被上條取代）：一度指定「整個左移 2.5cm」，實測編號與陽上整組印不出來</summary>
>
> 實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)：
> - **做法**：新增全域水平位移常數 `GlobalShiftX = -2.5`，套在 `DrawText` 最後一步（`TranslateX(left + GlobalShiftX)`）。9 變體、全部欄位（編號／堂號／往者／陽上）共用同一個位移，欄與欄相對關係完全不變；每個 `Left` 常數維持樣板量測／RDLC 的原始語意，**位移只有一個改點**，要回調或改量只動這一個值。
> - **⚠️ 位移後的實際落點（本頁 `Margin 0`、內容原本自 `Left 0.5` 起排）**：
>
>   | 欄位 | 原 Left | 左移 2.5 後 | 結果 |
>   |---|---|---|---|
>   | 編號（9 變體共用） | 0.5 | **−2.0** | 頁面外，**不印** |
>   | 陽上 1 位 | 1.33528 | **−1.16472** | 頁面外，**不印** |
>   | 陽上 2 位 l[0]/l[1] | 1.7825 / 0.80611 | **−0.7175 / −1.69389** | 頁面外，**不印** |
>   | 陽上矩陣 左/中/右欄 | 0.5 / 1.227 / 1.954 | **−2.0 / −1.273 / −0.546** | 頁面外，**不印**（右欄只剩最後一兩個像素貼在 x=0） |
>   | 堂號 Second/First | 3.9 / 5.9 | 1.4 / 3.4 | 印得出來 |
>   | 往者中心線 `DeadCenterX` | 5.735 | 3.235 | 印得出來，但**整組移出樣板雕花窗框**（內緣 4.191~7.163cm） |
>
> - **實測佐證**（`tablet_5dead_5living_plain.pdf` 200 DPI 回掃，5 亡 5 陽場景）：全頁墨跡只剩 y 7.82~12.57 / x **2.02~4.42cm** 一團（＝往者矩陣），編號帶完全空白，陽上帶只在 x 0.00~0.01cm 留下三條被頁緣切掉的殘影。
> - **為什麼座標端補不回來**：超出 PDF 頁面（MediaBox）的內容是**不存在**，不是印歪——沒有任何印表機設定能把它救回來。若客訴是「實印整體偏右 2.5cm」，根因幾乎必然在送印那端（驅動自訂表單尺寸 ≠ PDF 頁面 11.5×25.5cm → fit-to-printable-area 整份偏移），對照 [gotchas.md](../gotchas.md)「改列印通道會靜默作廢整份座標表」與「不可列印邊界會整欄吃掉 Left<0.5cm 的欄位」兩條——本次是同一機制放大 5 倍。
> - **可行的替代方案**（待使用者選）：(1) 位移量收到 **≤0**（現行內容左界 0.5cm，扣掉印表機不可列印邊界 0.3~0.5cm，實際可左移空間 ≈0）；(2) 只左移**往者**（改 `DeadCenterX`，左移 1.5cm 內仍在窗框內）；(3) 先查驅動表單（`PrinterFormMatcher` / Ceremony.PrintForm 建的自訂表單尺寸是否＝115×255mm），把整體偏移在送印端修掉。
> - 回歸測試：Infrastructure 135 全綠（既有 Tablet smoke 不鎖 X，故無斷言變動）；**未加新回歸鎖**——本項位移待使用者確認後才決定要鎖成哪個值。
>
> </details>

> ⚠️ **2026-08-06（同日續調）使用者指定：編號／陽上／堂號三組欄位級微調（取代上列對應 `Left`／`Top` 數值）**，實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)：
> - **這一輪動的是各欄的來源 `Left`／`Top` 常數，不是 `GlobalShiftX`**（全域左移維持 `-0.25`）。理由：這三項是「欄位之間的相對位置」問題，不是整體偏移；把它們併進全域常數會讓往者一起跑掉。往者（`DeadCenterX`）本輪完全不動。
>
>   | 欄位 | 指定位移 | 原 Left/Top | 新 Left/Top | 含 `GlobalShiftX` 後實際落點 |
>   |---|---|---|---|---|
>   | 編號（9 變體共用） | 右移 0.3cm | Left 0.5 | **0.8** | 0.55 |
>   | 堂號 Second / First | 右移 0.5cm、下移 0.2cm | Left 3.9 / 5.9、Top 6.1 | **4.4 / 6.4、Top 6.3** | 4.15 / 6.15 |
>   | 陽上 1 位（OneOne/TwoOne/UnderscoreOne） | 右移 0.2cm | 1.33528 | **1.53528** | 1.28528 |
>   | 陽上 2 位 l[0] / l[1]（OneTwo/TwoTwo/UnderscoreTwo） | 右移 0.2cm | 1.7825 / 0.80611 | **1.9825 / 1.00611** | 1.7325 / 0.75611 |
>
>   **（陽上 1 位／2 位三個 `Left` 與共用 `Top` 已被下方 2026-08-08 覆蓋：現行 1.43528／1.8825／0.90611、`Top` 14.20389；堂號 `Top` 6.3 現僅適用「該格單字」，≥2 字改 6.1；陽上矩陣與編號本輪不動。）**
>   | 陽上矩陣 左/中/右欄（Two/One/Base，3-6 位） | 右移 0.2cm | 0.5 / 1.227 / 1.954 | **0.7 / 1.427 / 2.154**（改 `LivingMatrixColLeft`，欄距 0.727 不變） | 0.45 / 1.177 / 1.904 |
>
> - **「陽上右移 0.2cm」涵蓋 1 位／2 位／3-6 位矩陣三種排法**（不像 07-21 那次只動 1、2 位），三者維持同方向同量，變體之間不會出現落差。
> - **邊界複核**：
>   1. **08-06 前一輪標記的風險 (1) 解除**——編號從 0.25 回到 **0.55**、陽上矩陣左欄從 0.25 回到 **0.45**，重新回到（或逼近）07-05 為避開印表機不可列印邊界設的 0.5cm 下界之上。
>   2. 陽上矩陣右欄右緣 = `0.7+2×0.727+0.6 = 2.754`、含位移 **2.504cm**，仍在標籤帶左側雕花內緣（量測最窄 2.70cm @y14~14.5）之內。
>   3. 堂號右字右緣 = `6.4−0.25+0.7 = 6.85cm` < 頁寬 11.5cm；兩字相對距離 2.0cm 不變。
>   4. 風險 (2)（往者 3+ 矩陣左緣 4.252cm 距窗框內緣 4.191 僅 0.061）**未變也未改善**——本輪不動往者。
> - **不動**：`GlobalShiftX`、往者全部欄位（`DeadCenterX`／`DeadMatrix*`）、陽上 `Top`／方框高／欄距、編號 `Top`（維持 0.2）、字級規則、OneOne 的 2cm Margin 補償；其他報表（資料卡 §1／文牒 §12-13／普桌 §14／收據 §2）各有獨立座標，不同步。
> - **驗證**：Infrastructure 135 全綠（既有 Tablet smoke 不鎖 X，無斷言變動）。`tablet_5dead_5living_plain.pdf` 200DPI 回掃：編號 x **0.584~2.223**（前 0.279~1.956，實測 +0.305）、陽上矩陣 x **0.470~2.451** 三欄墨跡分別 0.470~1.003 / 1.194~1.727 / 1.930~2.451（前 0.267~2.273，+0.203）、往者 x **4.267~6.668** 未動。堂號無回掃（該場景無堂號資料），落點為推算值。
> - **未加回歸鎖**——同前一輪，等實體套印確認這三個量是終值再鎖 X。**待客戶實體套印複驗。**

> ✅ **2026-08-06（同日第三輪）客訴結案：往者壓到預印「靈位」——根因是 2 位分支的可用高，不是字級規則**，實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) ＋ [PrintTemplateSelector.cs](../../backend/src/Ceremony.Domain/Services/PrintTemplateSelector.cs)：
> - **客戶實印照片逐像素重現**：客戶那筆**不是四位往生者**，而是 **2 位往生者、每一格用全形空格把兩個人名塞成上下兩段**（`往生者一`＝「施　棟　施郭秀鑾」8 個字素、`往生者二`＝「施裕源　施林鳳」7 個字素）。用同一組資料跑我們的 renderer，欄位配置、空格位置、「鑾」壓在「靈」上的相對位置全部吻合。
> - **根因**：2 位分支的可用高用 RDLC 遺留值 **6.31**，比實際空隙大 0.43cm ⇒ `GroupFontPt` 的保護上限設在真實邊界**之外**，自動縮字形同失效。8 個字素起 `8 × (6.31/8) = 6.31` 剛好吃滿，文字下緣落到 **13.89**，壓進「靈位」0.43cm（回掃實測 13.818）。**使用者最初那句「一行 8 個字以上會超出」精準命中門檻。**
> - **07-21 那條「>7 真字 → 0.5cm」門檻擋不住它**：`RealCharCount` 不算空格，客戶那格只有 6 個真字、門檻根本沒觸發。**字數門檻管不了溢出，可用高才是唯一該管的地方**——這也是撤掉該門檻的直接理由。
>
> - **改動 1：三種排法的下界收斂成單一常數 `DeadTextBottom`**
>
>   | 排法 | 舊可用高來源 | 舊下緣 | 新 |
>   |---|---|---|---|
>   | 1 位 | `DeadGapHeight − 0.1` | 13.362 | `DeadTextBottom − DeadGapTop` ＝ **5.6** |
>   | 2 位 | **RDLC 遺留值 6.31**、Top **7.5825** | **13.89** ❌ | 同上 5.6、Top 對齊 `DeadGapTop` 7.5946 |
>   | 3+ 矩陣 | 手寫量測方框 5.4 | 13.1946 | **數值不變**（`DeadTextBottom` 即由它定義） |
>
>   `DeadTextBottom = DeadMatrixTop + 5.4 = 13.1946`。取這個值是因為**它已在生產跑過而且沒有客訴**，是目前唯一有實務背書的下界；1 位／2 位收齊到同一條線，矩陣本身完全不動＝零風險。距實體紙上「靈」字上緣 13.373（＝樣板量測 13.462 − 照片紙外留白 0.089）尚有 **0.18cm**。日後要再往上收只動這一個常數。
> - **改動 2：字級改「自動縮到剛好」**（使用者定案）——`ChooseTablet` 撤掉 `>7 真字 → 0.5cm` 分支，1、2 位一律回 `0.8cm` **起點**，實際字級由可用高等比縮（8 字素 → 0.7cm、10 字 → 0.56、12 字 → 0.47），比舊的固定 0.5cm **更大**且保證不溢出。連帶刪除 `RealCharCount`（唯一呼叫端，且它用 `.Count(char)` 對增補平面造字會多算一倍）。⚠️ **資料卡同步受影響**（同一個 `ParaFontSize` 來源；其 `MatrixLayout` 有界故只是長名變大），需一併複驗。
> - **驗證**：客戶那筆修正後下緣 **13.132**（原 13.818），距「靈」0.24cm，疊圖目視有明顯間隙。回歸鎖 `Tablet_AllLayouts_DeadNames_NeverCrossDeadTextBottom`（三種排法 × 極端字數 + 客戶原始資料，一律不得越過 `DeadTextBottom`；並斷言三者確實收斂到同一條線）、`Tablet_1and2Dead_LongNames_AutoShrinkToFit_DumpOverlays`；`PrintTemplateSelectorTests` 三案改斷言 0.8cm 起點。dotnet **277/136/74** 綠。**待客戶實體套印複驗。**

> ⚠️ **2026-08-08 使用者指定：薦牌三項調整（陽上 1/2 位位移、堂號多字格上移、往者長名字級門檻回復）**，實作 [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) ＋ [PrintTemplateSelector.cs](../../backend/src/Ceremony.Domain/Services/PrintTemplateSelector.cs)：
>
> **(1) 陽上 1 位／2 位：左移 0.1cm、下移 0.2cm**（3-6 位矩陣**不動**——與 08-06 那輪「三種排法一起移」相反，這次使用者只點名 1、2 位）
>
>   | 欄位 | 原 Left/Top | 新 Left/Top | 含 `GlobalShiftX` 後落點 |
>   |---|---|---|---|
>   | 陽上 1 位（OneOne/TwoOne/UnderscoreOne） | 1.53528 / 14.00389 | **1.43528 / 14.20389** | 1.18528 |
>   | 陽上 2 位 l[0] / l[1]（OneTwo/TwoTwo/UnderscoreTwo） | 1.9825 / 1.00611、Top 14.00389 | **1.8825 / 0.90611、Top 14.20389** | 1.6325 / 0.65611 |
>
> - **可用高維持 5.5＝「整塊下移」**（使用者在兩個選項中明確選的：另一個是「守住下界 19.504、把可用高縮成 5.3」）。後果：**1/2 位的文字下界變成 19.70389，比 3-6 位矩陣框底 19.504 低約 0.2cm，兩者不再重合**。⚠️ 這是刻意的，**不要**比照 `DeadTextBottom` 那次把它「收斂回同一條線」——那次是真的散落 bug，這次是使用者的選擇。（附帶更正：08-08 之前兩者也只是「幾乎」重合，1/2 位是 `14.00389+5.5=19.50389`、矩陣是 `14.579+4.925=19.504`，本來就差 0.00011cm；先前記的 19.504 是四捨五入值。）
> - 順手把原本散在 `DrawText` 呼叫參數裡的裸字面值收成具名常數 `LivingPairTop` / `LivingPairHeight` / `LivingOneLeft` / `LivingTwoLeftFirst` / `LivingTwoLeftSecond`——這正是 08-06 往者客訴「同語意散成多個常數、錯一個沒人發現」的同型風險。
> - **邊界複核**：最左緣 `0.90611−0.25 = 0.65611` > 0.5（印表機不可列印邊界），餘裕 0.156cm；最右緣 `1.8825−0.25+0.8 = 2.4325` < 2.70（雕花內緣最窄 @y14~14.5），餘裕 0.268cm；文字下緣 19.70389 < 20.49（預印「拜薦」上緣），餘裕 0.786cm；距預印「陽上」標籤下緣 13.579 拉開到 0.625cm（原 0.425cm）。
>
> **(2) 堂號：該格 ≥2 字時 `Top` 6.3 → 6.1（上移 0.2cm）**
> - **根因**：堂號是**橫排**欄位（非直書），0.6cm 字塞 0.7cm 欄寬，第 2 個字被 QuestPDF 換行往下長成兩列；但 `DrawText` 的 `vMiddle` 只用**單字高**算置中位移（`top + (height − fontCm)/2`），不知道實際渲染兩列 → 整塊視覺重心下沉。以 `Top` 補回，**不動 `vMiddle` 公式**（改公式會連帶影響編號欄）。
> - **逐格獨立判斷**（`HallTopOf`）：`SplitHallName` 2 字→1+1（兩格皆單字，不動）、4 字→2+2（兩格皆上移）、3 字或 5 字以上→整串進 `First`（右格上移、左格空）。門檻用**字素**計不用 `.Length`（增補平面造字會誤判，見 [gotchas](../gotchas.md)）。
> - **200DPI 回掃佐證**（新樣張 `tablet_hallname_4chars.pdf` / `tablet_hallname_2chars.pdf`）：4 字堂號墨跡 y **6.515~7.683**（高 1.168cm ＝兩列 × 0.6）、2 字堂號 y **6.718~7.264**（高 0.546cm ＝一列），上移量實測 **0.203cm**。同時證實**兩字沒有被 QuestPDF 靜默丟字**（gotchas 第 1 條的高風險組合，先前完全沒有測試覆蓋——既有堂號測試只用單字「甲」「堂」）。
>
> **(3) 往者 ≥8 字素 → `ParaFontSize` 起點 0.6cm（＝與 3+ 位往者同級）**
> - 這是**回復舊系統原始規則**（`DeadNameOne.Length > 7 ? "0.6cm" : "0.8cm"`，見下方§模板選擇邏輯），該門檻 07-21 被誤調成 0.5cm、08-06 被整條撤除。
> - **與 08-06 撤除理由的關係（重要，不要當成回退）**：撤除當時的判斷「字數門檻擋不住溢出」**仍然成立且未被推翻**——溢出防線就是 `DeadTextBottom`，本輪**完全不動它**。現在是兩層並存、各司其職：**可用高＝溢出防線**（保證不壓到預印字）、**字數門檻＝美觀上限**（長名字不要比 3+ 位往者還大，這才是使用者這次要的）。所以門檻是**起點**不是固定值，0.6cm 之上仍會依可用高再縮。
> - **字數以字素計、含空格**（使用者定案，與 07-21 的 `RealCharCount`「不算空格」刻意不同）：門檻要對齊「直書實際排幾列」，而列數就是 `VerticalText.Stack` 的字素數。客戶常用全形空格把兩個人名塞進同一格（「施　棟　施郭秀鑾」＝8 字素／6 真字），那種格子看起來就是長長一條，該縮——08-06 客訴那筆現在會觸發。
> - 字級對照（可用高 5.6cm）：7 字素 0.80（不觸發）／**8 字 0.70→0.60**／**9 字 0.62→0.60**／12 字 0.47（門檻與自動縮取小者，無變化）。
> - ⚠️ **資料卡同步受影響且為使用者確認的預期行為**：`ReportModelBuilders.DataCard` 取同一個 `ParaFontSize`（2026-07-21「資料卡往者字級改與薦牌一致」客訴的實作方式），長名往者一併從 0.69 → 0.60cm。使用者在「只改薦牌」與「兩份一起回復舊規則」之間選了後者。
>
> **驗證**：dotnet **284/138** 綠。200DPI 回掃與 `HEAD` 基準逐項對比（同一組資料、同一場景）：陽上 Δx **−0.102** / Δy **+0.191**（掃描解析度 ±0.0127cm/px）；往者 8 字素下緣 13.157 → **12.370**（字級 0.7→0.6，離「靈位」更遠）；**編號逐位元未變**；3-6 位陽上矩陣 x 0.470~2.464、往者矩陣 x 4.267~6.693、編號 x 0.584~2.248，與 08-06 記錄值一致（差值 1~2px ＝回掃工具右緣取樣差異）。新增回歸鎖 `Tablet_OneAndTwoLiving_Coordinates_StayWithinPhysicalBounds`（**本輪首次鎖 X**——位移量與三條實體邊界都鎖，含「刻意不與矩陣框底同線」那條斷言）、`Tablet_HallName_MultiCharCell_ShiftsUp`（含丟字鎖）、`TabletAndDataCard_ParaFontSize_StayInSync_ForLongDeadNames`（薦牌↔資料卡同源鎖）；`PrintTemplateSelectorTests` 空格門檻四案改判 0.6cm、新增增補平面字不得誤判鎖。**待客戶實體套印複驗。**

> ⚠️ **2026-08-14 使用者指定：薦牌往者字級／間距兩項調整**，實作 [VerticalText.cs](../../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs) ＋ [TabletRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) ＋ [PrintTemplateSelector.cs](../../backend/src/Ceremony.Domain/Services/PrintTemplateSelector.cs)：
>
> **(1) 3~6 位往者：字級固定 0.6cm，「不用因為字數再縮小」**
> - 原文：「往生名字 3, 4, 5, 6 位時，字體大小都跟目前 4 位的字體一樣大」。「位」＝**往生者人數**（已向使用者確認；同句後半的「7 個字」才是字數）。
> - 現況根因：3+ 位矩陣走 `VerticalText.MatrixLayout`，會在「上排最長 + 1 格間距 + 下排最長 > 方框高/字級 ＝ 9 單位」時**整組等比縮**。典型 3~4 字姓名（含 6 位滿版，鏈高 ≤ 9 × 0.6 ＝ 5.4cm）不觸發，但 5 字名上下配對 ＝ 11 單位 → 0.49cm，使用者因此看到 5、6 位明顯比 4 位小。
> - 改動：新增 [`VerticalText.MatrixLayoutNoShrink`](../../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs)（字級原樣回傳、只算動態下排起點），薦牌**往者**矩陣改用它。`MatrixLayout` 本體與其餘三個呼叫端（薦牌**陽上**、資料卡、文牒）**完全不動**——使用者只指定往生。
>   （**2026-08-17 更新**：使用者指定「資料卡也不縮字、跟薦牌規則一樣」，資料卡往者 3+ 位一併改走 `MatrixLayoutNoShrink`，見 §1 的 08-17 條；薦牌**陽上**與文牒仍在 `MatrixLayout`。）
> - ⚠️ **`DeadTextBottom` 溢出防線自本輪起只約束 1 位／2 位**：使用者在「保留最後防線（只有真的會壓到預印字才縮）」與「完全不縮、一律 0.6cm」之間**明確選了後者**。代價已量化並回報：6 位 × 5 字 → 鏈高 11 × 0.6 ＝ 6.6cm（方框 5.4cm）→ 下緣 14.39 越過「靈」上緣 13.373 約 1.0cm；3 位單欄 10 字 → 超框 0.6cm。**這不是 bug、不要比照 08-06 把矩陣「修正」回受下界節制**（同型前例：08-08 陽上 1/2 位下界刻意不與矩陣收斂）。08-06 客訴的實際路徑在 **2 位分支**，該防線完整保留。
> - `DeadMatrixHeight = 5.4` 的語意收窄成「方框位置／下排起點基準」，不再節制字級。
>
> **(2) 2 位往者：左右欄水平間距 +0.2cm，長名門檻降到 7 字素**
> - `DeadColumnGap` **0.1 → 0.3**（只有 2 位分支用；1 位置中、3+ 位走 `DeadMatrixColPitch`）。
> - 邊界複核（最大字級 0.8cm、含 `GlobalShiftX = −0.25`）：右欄右緣 `5.735+0.15−0.25+0.8 = **6.435**` < 窗框內緣 7.163；左欄左緣 `5.735−0.15−0.8−0.25 = **4.535**` > 窗框內緣 4.191。兩側皆安全。
> - 長名門檻拆成 **1 位 ≥8 字素（不變）／2 位 ≥7 字素（新）**：`LongDeadNameThresholdOne` / `LongDeadNameThresholdTwo`。使用者這次只點名 2 位，並已明確確認 1 位維持 8——**兩條門檻刻意不同，不要為了「一致」合回同一個常數**。
> - ⚠️ **資料卡連動**（`ReportModelBuilders.DataCard` 取同一個 `ParaFontSize`）：2 位往者 7 字素的案例會一併從 0.8 → 0.6cm，屬 07-21「資料卡往者字級與薦牌一致」既有決策下的預期行為。當時資料卡端**仍保留** `MatrixLayout` 的動態縮放、`FewDeadColumnGap` 也維持 0.1（窗框較窄，使用者只指定薦牌）——**刻意的範圍差異**。
>   （**2026-08-17 更新**：使用者接著指定「資料卡也不縮字」，上述兩項差異只剩 `FewDeadColumnGap` 0.1 未同步；3+ 位縮放已對齊，見 §1 的 08-17 條。）
>
> **驗證**：dotnet **305/142/74** 綠。樣張回掃：`tablet_5dead_5living_plain.pdf`（典型 5 位 3~4 字）字級與位移**與改動前逐位元相同**（測試中以 `MatrixLayout == MatrixLayoutNoShrink` 斷言鎖住）；新樣張 `tablet_2dead_widened_gap.pdf`（間距加寬且兩欄都印得出來、未被 QuestPDF 丟字）、`tablet_autoshrink_2dead7.pdf`（2 位 7 字素 → 0.6cm）、`tablet_6dead_longnames_overflow_overlay.pdf`（疊圖目視上述取捨的極端長相）。回歸鎖：`Tablet_TwoDead_ColumnGap_WidenedAndStaysWithinWindow`（鎖常數 + 兩側窗框邊界 + 渲染丟字）、`MatrixLayoutNoShrink_NeverShrinks_ButKeepsDynamicBottomOffset`、`Tablet_dead2_7elements_para06` / `Tablet_dead2_6elements_para08` / `Tablet_1vs2Dead_Thresholds_AreDeliberatelyDifferent`、`TabletAndDataCard_ParaFontSize_StayInSync_For2Dead7Elements`；改寫 `Tablet_AllLayouts_DeadNames_NeverCrossDeadTextBottom` → `Tablet_1and2Dead_NeverCrossDeadTextBottom_MatrixDeliberatelyExempt`（矩陣段改為**反向鎖**：斷言字級真的沒縮，而不是把斷言刪掉——否則哪天有人把矩陣接回 `MatrixLayout`，沒有測試會叫）、`Tablet_Base_LongDeadName_StaysWithinMeasuredWindow` → `..._KeepsBaseFontSize_EvenWhenOverflowing`。**待客戶實體套印複驗（2 位間距、5/6 位字級）。**

## 4. tmpTabletOne.rdlc（薦牌 — 1 亡者 + 3-6 陽上）

**頁面**：11.5cm × 25.4cm（窄長牌位 — **與 v1 doc 記錄的「36.5×26.2 橫向」不符，已更正**）；**不含 PhotoAddress**（那是 tmpText/tmpTextTwo 才有）；**ReportParameter**：`ParaFontSize` 預設 0.8cm（依 DeadNameOne 長度動態調整為 0.6cm，見變體選擇邏輯）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm (VAlign=Middle) |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm (VAlign=Middle) |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold Center |
| DeadNameOne | =Fields!DeadNameOne.Value | 7.583 | 4.80 | 0.80 | 6.466 | ParaFontSize |
| LivingNameOne~Five | =Fields!LivingNameN.Value | 14.004 / 15.442 | 0.10–1.562 | 0.70 | 1.261–5.50 | 0.6cm |

> 與 tmpTablet 主要差異：陽上欄位排版採 5 格直書（容納 3-6 位陽上）。實際使用情境：DeadName 只有 1 位、LivingName 為 3 位以上（含 6）時用此模板。

## 5. tmpTabletOneOne.rdlc（薦牌 1-1 — 邊距 2cm 簡化版）

**頁面**：11.5cm × 25.4cm；**Margins：Top=2cm, Bottom=2cm**（其他模板皆 0）；**ReportParameter**：`ParaFontSize` 預設 0.8cm

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold |
| DeadNameOne | =Fields!DeadNameOne.Value | 7.583 | 4.80 | 0.80 | 6.466 | ParaFontSize |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 0.835 | 0.80 | 5.50 | 0.8cm |

> 與 tmpTablet 差異：移除 LivingNameTwo~Five；Top/Bottom margin 各 2cm。

## 6. tmpTabletOneTwo.rdlc（薦牌 1-2 — 雙亡者）

**頁面**：11.5cm × 25.4cm

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold |
| Textbox27 (DeadNameOne) | =Fields!DeadNameOne.Value | 7.583 | 5.30 | 0.80 | 6.31 | ParaFontSize |
| Textbox28 (DeadNameTwo) | =Fields!DeadNameTwo.Value | 7.583 | 4.20 | 0.80 | 6.31 | ParaFontSize |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 1.526 | 0.70 | 5.50 | 0.6cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 14.004 | 0.80 | 0.70 | 1.261 | 0.6cm |
| LivingNameThree | =Fields!LivingNameThree.Value | 14.00 | 0.10 | 0.70 | 1.261 | 0.6cm |
| LivingNameFour | =Fields!LivingNameFour.Value | 15.442 | 0.80 | 0.70 | 1.261 | 0.6cm |
| LivingNameFive | =Fields!LivingNameFive.Value | 15.442 | 0.10 | 0.70 | 1.261 | 0.6cm |

> 與 tmpTablet 差異：增加 DeadNameTwo（Left=4.2cm，與 DeadNameOne 錯開 1.1cm）

## 7. tmpTabletTwo.rdlc（薦牌 2 — 雙亡者單陽上）

**頁面**：11.5cm × 25.4cm

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold |
| Textbox27 (DeadNameOne) | =Fields!DeadNameOne.Value | 7.583 | 5.30 | 0.80 | 6.31 | ParaFontSize |
| Textbox28 (DeadNameTwo) | =Fields!DeadNameTwo.Value | 7.583 | 4.20 | 0.80 | 6.31 | ParaFontSize |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 0.835 | 0.80 | 5.50 | 0.8cm |

> 與 OneTwo 差異：陽上僅一位

## 8. tmpTabletTwoOne.rdlc（薦牌 2-1 — 多亡者單陽上，巢狀 Rectangle）

**頁面**：11.5cm × 25.4cm

外層 TextBox：
| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 0.835 | 0.80 | 5.50 | 0.8cm |

**Rectangle2**（Top=7.5825, Left=3.9, Width=2.7, Height=11.469）內含 5 位亡者：

| Name | 綁定 | Top（相對 Rect） | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| DeadNameOne | =Fields!DeadNameOne.Value | 0 | 1.00 | 0.60 | 11.033 | ParaFontSize |
| Textbox27 (DeadNameTwo) | =Fields!DeadNameTwo.Value | 0 | 1.90 | 0.60 | 1.588 | ParaFontSize |
| Textbox28 (DeadNameThree) | =Fields!DeadNameThree.Value | 0 | 0.10 | 0.60 | 1.588 | ParaFontSize |
| Textbox30 (DeadNameFour) | =Fields!DeadNameFour.Value | 1.864 | 1.90 | 0.60 | 5.530 | ParaFontSize |
| Textbox31 (DeadNameFive) | =Fields!DeadNameFive.Value | 1.864 | 0.10 | 0.60 | 5.530 | ParaFontSize |

## 9. tmpTabletTwoTwo.rdlc（薦牌 2-2 — 多亡者雙陽上）

**頁面**：11.5cm × 25.4cm

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 1.283 | 0.80 | 5.50 | 0.8cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 14.004 | 0.306 | 0.80 | 5.50 | 0.8cm |

**Rectangle2 內亡者結構**同 TwoOne。

## 10. tmpTablet_One.rdlc（薦牌_1 — 3+ 亡者 + 1 陽上）

**頁面**：11.5cm × 25.4cm（窄長牌位 — **v1 doc 誤標為 36.5×26.2，已更正**）；**ReportParameter**：`ParaFontSize` 預設 0.6cm（注意：與其他 Tablet 變體 0.8cm 不同）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm (VAlign=Middle) |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm (VAlign=Middle) |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 0.835 | 0.80 | 5.50 | 0.8cm |

**Rectangle2**（多亡者群組）內含 DeadNameOne~Five，巢狀結構同 [§ 8 tmpTabletTwoOne](#8-tmptablettwoonerdlc薦牌-2-1--多亡者單陽上巢狀-rectangle) 的 Rectangle，差異在 `ParaFontSize` 預設 0.6cm。

> 使用情境：DeadName 有 3 位以上 + LivingName 只有 1 位。code 觸發條件見「模板選擇邏輯」§ Tablet 系列 1[c]i 分支。

## 11. tmpTablet_Two.rdlc（薦牌_2 — 3+ 亡者 + 2 陽上）

**頁面**：11.5cm × 25.4cm（**v1 doc 誤標已更正**）；**ReportParameter**：`ParaFontSize` 預設 0.6cm

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| HallNameSecond | =Fields!HallNameSecond.Value | 6.10 | 3.90 | 0.70 | 1.383 | 0.6cm (VAlign=Middle) |
| HallNameFirst | =Fields!HallNameFirst.Value | 6.10 | 5.90 | 0.70 | 1.383 | 0.6cm (VAlign=Middle) |
| Number | =Fields!Number.Value | (置中) | (置中) | 4.296 | 1.132 | 0.8cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 14.004 | 1.283 | 0.80 | 5.50 | 0.8cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 14.004 | 0.306 | 0.80 | 5.50 | 0.8cm |

**Rectangle2**（多亡者群組）內含 DeadNameOne~Five，巢狀結構同 § 8。

> 使用情境：DeadName 有 3 位以上 + LivingName 只有 2 位（無 Three/Four/Five/Six）。實作時若 Rectangle 內 5 個 DeadName 都實際對位有 ±0.05cm 差異，需以舊系統實機列印作對照樣本。

## 12. tmpText.rdlc（文牒 — 含垂直地址圖）

**頁面**：36.5cm × 26.2cm

> **⚠️ 2026-07-18 客訴核可偏差（文牒專屬，覆蓋本節與 §13 的 RDLC 原值）**：
> 1. **DeadName / LivingName 字級 0.8cm → 0.9cm**（起始基準；縮字邏輯不變）。上限受欄距 0.91251cm 制約，再大直書字寬會蓋到隔壁欄。
> 2. **PhotoAddress 印在預印「臺灣」正下方＋加大**：Left 維持 **25.40**（曾右移 0.4 又依使用者回饋移回；「臺灣」疊圖量測 x 25.51~26.04 中心 25.775，帶 25.40~26.15 恰好水平置中）、Top 4.10 → **4.90**（原位蓋到「臺灣」y 3.30~4.64cm，下移至下緣 +0.26cm）；嵌入帶 W 0.66 → **0.75cm**、H 16.8 → **18.13cm**，PNG canvas 25×605 → **27×653px**（整張 ×27/25 等比，FitArea 後每字約 0.75cm、容量維持 ~23 字；帶尾 23.03cm，該欄 4.7cm 以下至頁底無預印字）。**超過單欄容量折兩欄**（使用者指定「太長的到左邊二行」）：平均拆、右欄先讀，canvas 寬 27×2+9=63px、帶寬 1.75cm 往左擴（右緣恆 26.15cm、右欄仍在「臺灣」正下方；左欄區 x 24.4~25.15 在 y≈22.5cm 前無預印字）。
> 3. 客戶指定次序：**姓名必須比地址大**（0.9 > 0.75 ✓；姓名擁擠被縮小時例外，屬版面物理限制）。
> 下表保留 RDLC 原值不改寫（考據用），實作以本註記為準。
>
> **⚠️ 2026-12-03 客訴（v2.7.3，文牒專屬，再覆蓋下方 09-04 的 25.7）：地址再左移 0.2cm** —— 單欄 `Left` 25.7 → **25.5**（嵌入帶右緣 26.45 → **26.25**，常數 `TextRenderer.AddressBandRight`）。折兩欄時整條帶一起左移。累計自 RDLC 25.4：+0.5（07-21）−0.2（09-04）−0.2（12-03）＝ **+0.1cm**。
>
> **⚠️ 2026-09-04 客訴（文牒專屬，再覆蓋下方 07-21 第 5 項的 25.9）：地址左移 0.2cm** —— 單欄 `Left` 25.9 → **25.7**（嵌入帶右緣 26.65 → **26.45**）。實作鎖的是**帶右緣**而不是 Left：折兩欄時 Left 會變、右緣才是不變式（右欄恆在預印「臺灣」正下方）。左移是**遠離**頁右緣、也遠離 07-21 那次為置中而右移的 0.5cm 的上限側，故 07-21 的調整不必回收。回歸鎖 `Text_Address_ShiftedLeftPerCustomer_20260904`；待實體套印複驗。
>
> **⚠️ 2026-07-21 客訴續調（文牒專屬，再覆蓋上列對應數值；實作 [TextRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs)＋[SkiaImageHelpers.cs](../../backend/src/Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs)）：**
> 1. **往者/陽上字級統一 0.8cm**（`NameBaseFontCm` 0.9 → 0.8；07-18 的 0.8→0.9 加大被推翻）。仍 > 地址 0.75cm、< 欄距 0.91251cm；縮字邏輯不變。
> 2. **同欄上、下姓名之間空一個全形**：套用既有 `VerticalText.WithBottomGap`（正下方有名字才在尾端補 U+3000，`GroupFontPt` 多算一列統一縮字、`Stack` 渲染空白列）——往者矩陣 d[0]/d[5]、d[1]/d[3]、d[2]/d[4] 與陽上矩陣 lv[0]/lv[5]、lv[1]/lv[3]、lv[2]/lv[4] 三組同欄配對；不動任何 Top/Left 座標。恰 2 亡（Two 變體）與並排無上下配對者不受影響。
> 3. **往者整體右移 0.5cm＋下移 0.5cm**（`DeadShiftX=0.5`／`DeadShiftY=0.5`，加在 Base/Two 兩變體所有 DeadName Left/Top；「與左邊預印字距 0.5cm」）。相對矩陣結構不變。**堂號（HallNameFirst/Second，Top 2.1）在往者正上方，共用 `DeadShiftX`/`DeadShiftY` 一起右移下移**（Left 11.5→12.0／13.538→14.038、Top 2.1→2.6），維持與往者上下對齊。
> 4. **陽上整體下移 1cm、右移 1cm**（`LivingShiftY=1.0`／`LivingShiftX=1.0`，加在全部 LivingName Top/Left；兩變體共用）。
> 5. **地址（PhotoAddress）右移 0.5cm＋提高解析度**：`bandRight` 25.4+0.75 → **25.9+0.75**（單欄 Left 25.4 → 25.9，右緣 26.15 → 26.65）；PNG canvas 規格 ×`Supersample`（=4，27→108px/字，帶尺寸 0.75×18.13cm 不變 → 每 0.75cm 由 27px 提升到 108px ≈ 366 DPI，列印更銳利）。可容字數、兩欄折行比例等比不變。
> 驗證：`CEREMONY_PDF_DUMP` 落地 `text_mail1_sample.pdf`／`text_six.pdf` 疊圖檢視；Infrastructure 109 測試全綠（含 `Skia_VerticalAddress_*` 以常數斷言、隨 Supersample 等比通過）。**待客戶實體套印複驗五項。**
>
> **⚠️ 2026-07-27 客訴三調（文牒專屬，覆蓋上列第 2、3 項；實作 [TextRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs)）：**
> 1. **「陽上跟往者不管幾位，字體大小都跟一位一樣」** → 往者／陽上矩陣改用 `VerticalText.MatrixLayout`（與薦牌 2026-07-17 同一套做法），**撤掉 07-21 的「固定列距 + `WithBottomGap` 補全形空格 + `GroupFontPt` 以列距當可用高」**。舊做法在同欄上下排都有名字時，可用高被限在列距（往者 2.06375cm／陽上 1.98436cm）內，3 字名 +1 列間距 = 4 列 → 字級掉到 ≈0.50cm，正是客訴「人一多字就變小」。新做法：字級以 `NameBaseFontCm`（0.8cm）起算，**下排起點動態＝「上排（有下排配對者）最長字數 + 1 個字高間距」**，只有「整欄鏈」超出**整欄高**（往者 10.50374cm／陽上 6.72806cm）才整組等比縮 → 1~6 位一律 0.8cm（3 字名整欄鏈僅 7 × 0.8 = 5.6cm，兩個框都綽綽有餘）。上下姓名間距仍恰好一個字高，語意不變。**副作用**：下排不再是固定 Top（往者 5.72264／陽上 17.25916），改為 `上排Top + bottomOffset`。
> 2. **往者最左欄離左側預印字 0.5cm（間距，不是位移）**（⚠️ **2026-08-17 起本條只適用 Base 變體** —— Two 變體的兩欄改以堂號中軸置中，最左欄間距變 0.837cm，見 §13） — 07-21 把客訴的「距 0.5cm」誤實作成「整體右移 0.5cm」（`DeadShiftX`），實際間距變成 0.793cm。改為**絕對錨點**：量測 [reference/template/文牒.jpg](../../reference/template/文牒.jpg)（2866×2023px ↔ 36.5×26.2cm，姓名帶 y 3.6~14cm 內逐欄墨跡掃描），往者左側最近的預印字欄「鳴呼既追攀之無從…」x **10.558~11.207cm**（字寬 0.662，與 RDLC 0.66cm 字級吻合）→ 最左往者欄左緣 = 11.207 + 0.5 = **11.707cm**（`DeadLeftX`）。**Base / Two 兩變體都以「自己的最左欄」對齊此錨點**（Base 原 11.50、Two 原 11.85），欄與欄的相對距離維持 RDLC 原值（Base 欄距 0.91251；Two 兩高欄相距 1.16299）。縱向 `DeadShiftY=0.5` 不變。
> 3. **堂號「同樣對齊」**：`HallNameSecond`（左字）左緣對齊同一個 `DeadLeftX`（RDLC 亦為 11.50，本就與往者區塊原點同一條線），`HallNameFirst`（右字）維持 RDLC 相對距 13.53753 − 11.5 = **2.03753cm** → 13.744。
>
> **覆蓋後實際座標（Base）**：往者三欄 Left 11.707 / 12.620 / 13.532；堂號 11.707（Second）/ 13.74453（First）。**（Two）**：往者兩欄 **12.04427（d[1]）/ 13.20726（d[0]）** —— 2026-08-17 起改以堂號中軸置中，見 §13；`DeadLeftX` 錨點只剩 Base 三欄與堂號左字在用。
> 驗證：200 DPI 回掃 `text_debug_overlay_six.pdf` — 預印欄墨跡右緣 11.198（與量測 11.207 吻合）、最左往者欄墨跡 11.756（框 11.707 + 字身邊距）、堂號「堂」11.769（與往者差 0.013cm）；Two 變體最左欄同為 11.756；6 位滿版字高回掃 0.685cm（= 0.8cm 字級的墨跡高）、上下排間隔 ~1 個字高、未超出方框。回歸鎖 `Text_NameFontSize_StaysAtBase_RegardlessOfNameCount`、`Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText`；`CEREMONY_PDF_DUMP` 另落地 `text_debug_overlay_six.pdf`／`text_debug_overlay_two.pdf` 供實體套印比對。Infrastructure 112 測試全綠。**待客戶實體套印複驗。**

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 3.80 | 31.497 | 4.749 | 1.103 | 1cm Bold |
| HallNameSecond | =Fields!HallNameSecond.Value | 2.10 | 11.50 | 0.70 | 1.383 | 0.6cm |
| HallNameFirst | =Fields!HallNameFirst.Value | 2.10 | 13.538 | 0.70 | 1.383 | 0.6cm |

> **⚠️ 2026-08-17 堂號 ≥2 字格上移 0.2cm（`TextRenderer.HallTopOf`）**：把薦牌 2026-08-08 那輪的補償搬到文牒 —— 兩張報表的堂號格**完全同型**（0.7×1.3825cm、0.6cm 字、橫排 + `vMiddle`），08-08 只修了薦牌。根因同：0.6cm 全形字塞 0.7cm 欄寬 → 第 2 字被 QuestPDF 換行往下長，但 `DrawText` 的 `vMiddle` 只用**單字高**算位移（`top + (height − fontCm)/2`），整塊重心下沉；這同時是**偏離 RDLC** —— RDLC 的 `VerticalAlign=Middle` 是把換行後的整塊置中。實際 Top（含 `DeadShiftY`）：單字格 **2.6**、≥2 字格 **2.4**；逐格獨立判斷、以**字素**計（增補平面造字 `.Length` 會誤判）。⚠️ 補償量取薦牌那個**客戶實體套印認可過的 0.2cm**，不是幾何全補的 0.3cm（(n−1)×0.6/2）；沿用薦牌的已知不足：3 字以上（整串進 First）也只補 0.2。回掃 `text_hallname_4chars.pdf`（堂號「江蘇／阜寧」）：兩格各**確實印出 2 列**（QuestPDF 窄欄靜默丟字的高風險形狀，此前文牒零覆蓋——既有測試只用單字「甲」「堂」），墨跡塊中心 3.591 → **3.391**（正好上移 0.2），距預印格中心 3.291 尚餘 0.1。回歸鎖 `Text_HallName_MultiCharCell_ShiftsUp`（含與 `TabletRenderer.HallTopOf` 補償量必須相等的斷言 + 丟字鎖）。**待客戶實體套印複驗。**
| LivingNameOne | =Fields!LivingNameOne.Value | 15.275 | 21.874 | 0.913 | 6.728 | 0.8cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 15.275 | 20.961 | 0.913 | 1.583 | 0.8cm |
| LivingNameThree | =Fields!LivingNameThree.Value | 15.275 | 20.049 | 0.913 | 1.583 | 0.8cm |
| LivingNameFour | =Fields!LivingNameFour.Value | 17.259 | 20.961 | 0.913 | 1.583 | 0.8cm |
| LivingNameFive | =Fields!LivingNameFive.Value | 17.259 | 20.049 | 0.913 | 1.583 | 0.8cm |
| **PhotoAddress (Image)** | =Fields!PhotoAddress.Value | 4.10 | 25.40 | 0.66 | 16.80 | FitProportional |

> **陽上 (LivingName) 矩陣**：列距 = 17.25916 − 15.2748 = **1.98436cm**。`LivingNameOne` 為整欄高主欄（H 6.72806cm，Left 21.874）；`Two`/`Three` 上排（Top 15.275）、`Four`/`Five` 下排（Top 17.259），對應陣列 `lv[0..4]`。

### 文牒往生者 DeadName（Rectangle2，原點 Top 3.65889 / Left 11.50）

座標 = Rectangle2 原點 + RDLC 各 Textbox 相對位移；FontSize **0.8cm**；次要格 `CanGrow=true`。
**5 格矩陣：主欄整欄高 + 上排(Two/Three) → 下排(Four/Five)，列距 2.06375cm。**

| Slot | 陣列 idx | Top(cm) | Left(cm) | Width | 名目 Height | 角色 |
|---|---|---|---|---|---|---|
| DeadNameOne | d[0] | 3.65889 | 12.41251 | 0.91251 | 10.50374 | **主欄（整欄高）** |
| DeadNameTwo | d[1] | 3.65889 | 13.32502 | 0.91251 | 1.5825 | 上排右 |
| DeadNameThree | d[2] | 3.65889 | 11.50000 | 0.91251 | 1.5825 | 上排左 |
| DeadNameFour | d[3] | 5.72264 | 13.32502 | 0.91251 | 1.5825 | 下排右 |
| DeadNameFive | d[4] | 5.72264 | 11.50000 | 0.91251 | 1.5825 | 下排左 |

- **列距（上排→下排）= 5.72264 − 3.65889 = 2.06375cm**（= RDLC Four/Five 的 Top offset）。
- 次要格 RDLC 名目高僅 1.5825cm 但 `CanGrow=true`；直書可用高應取「到下一格的列距 2.06375cm」，且**只有當正下方格有名字時**才受此界限（對齊 `VerticalText.Avail`）。主欄一律整欄高 10.50374cm。
- 實作對應 [TextRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs) `DrawDeadNames`（`TextTemplate.Base` 分支）與 Render 內陽上 `lv[]` 區塊。
- **⚠️ 2026-07-27 起本表的 Left 與「列距 2.06375」皆已被上方客訴三調覆蓋**：Left 改錨在 `DeadLeftX`=11.707（三欄 11.707 / 12.620 / 13.532），下排 Top 改由 `MatrixLayout` 動態算（不再是固定 5.72264）。本表保留 RDLC 原值供考據。

> **PhotoAddress** 是 Library.DrawText 預產的 25×605px PNG（垂直地址），嵌入 **0.66×16.8cm** 窄帶。新版若改用 QuestPDF 直接畫垂直文字，須保留此區域。

## 13. tmpTextTwo.rdlc（文牒 2）

**頁面**：36.5cm × 26.2cm；陽上 (LivingName)、HallName、Number、PhotoAddress 座標與 § 12 tmpText **一致**（LivingName 同 § 12）。
**差異僅在往生 DeadName**：恰 2 亡，皆整欄高並排（無上下排矩陣）。

### 文牒 2 往生者 DeadName（Rectangle2，原點 Top 3.62361 / Left 11.50）

座標 = Rectangle2 原點 + RDLC 相對位移；FontSize **0.8cm**。

| Slot | 陣列 idx | Top(cm) | Left(cm) | Width | Height | 角色 |
|---|---|---|---|---|---|---|
| DeadNameOne | d[0] | 3.65889 | 13.01299 | 0.91251 | 10.50374 | 高欄（右） |
| DeadNameTwo | d[1] | 3.62361 | 11.85000 | 0.91251 | 10.50374 | 高欄（左） |

- 使用情境：**恰 2 位往生**（DeadNameTwo 有值且 Three~Six 皆空）— 對齊舊 `PrintText` 換 `tmpTextTwo.rdlc` 條件（[SignupForm.cs:1350](../../reference/old/Ceremony/SignupForm.cs)）。
- 實作對應 [TextRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs) `DrawDeadNames`（`TextTemplate.Two` 分支）。
- **⚠️ 2026-07-27 起 Left 已被 § 12 上方客訴三調覆蓋**：最左欄（d[1]）對齊 `DeadLeftX`=11.707、d[0] = 12.870（維持 RDLC 相對距 1.16299）。
- **⚠️ 2026-08-17 客訴再度覆蓋上一條的 Left（縱向與字級全部不動）**：見下方專節。

> **⚠️ 2026-08-17 客訴：2 位往生者要置中於兩邊堂號之間（文牒 Two 變體專屬，覆蓋上列 Left；實作 [TextRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs) `DeadTwoColumnsX`）**
>
> 客訴原文：「文牒往生者 2 位時，名字要往右一點，可以在兩邊堂號的置中位置」（附圖 [reference/文牒.png](../../reference/文牒.png)，堂號「江蘇／阜寧」＝4 字經 `SplitHallName` 拆 2+2）。
>
> **根因**：Two 變體同時吃到兩件事——最左欄硬錨在 `DeadLeftX`（07-27 為「離預印字 0.5cm」設的錨點），而兩欄相對距只有 RDLC 的 1.16299（比 Base 三欄的 2×0.91251 窄）。兩者疊起來讓整組偏左：
>
> | 變體 | 墨跡帶（0.8cm 字級） | 中心 |
> |---|---|---|
> | 堂號兩格（em 框 11.707 / 13.74453，各寬 0.6） | 11.707 ~ 14.34453 | **13.0258** |
> | Base 1 位（主欄 `DeadMidX`） | 12.620 ~ 13.420 | 13.020 |
> | Base 3~6 位（三欄） | 11.707 ~ 14.332 | 13.0195 |
> | **Two 2 位（改動前）** | 11.707 ~ 13.670 | **12.6885**（偏左 0.337cm） |
>
> **只有 Two 是離群值** —— Base 本來就在中軸上（差 ≤0.006cm），所以這是把 Two 拉回同一條線，不是新規則；**Base 零改動**。
>
> **改法**：新增 `HallFontCm = 0.6`、`HallCenterX = (HallSecondX + HallFirstX + HallFontCm)/2` = **13.0258**（堂號是**橫排**欄位、左對齊於 0.7cm 欄寬內，`SplitHallName` 每格只會給 1 或 2 字、2 字換行成上下兩列 → 墨跡寬恆為 0.6cm，**中軸與字數無關**）、`DeadTwoColOffset = 1.16299`（RDLC 兩高欄相對距，保留）；移除常數 `DeadTwoRightX`，改為
> `DeadTwoColumnsX(fontCm)`：`leftX = HallCenterX − (DeadTwoColOffset + fontCm)/2`、`rightX = leftX + DeadTwoColOffset`。
> 0.8cm 時 → **d[1] 12.04427 / d[0] 13.20726**（原 11.707 / 12.870，右移 0.337cm）。**Top、字級、`MatrixLayout` 呼叫、`DeadFullHeight` 全部不動。**
>
> **依實際字級回推、不是固定位移量**：呼叫排在 `MatrixLayout` 算完 `twoFontCm` 之後 —— 對齊 [gotchas.md](../gotchas.md)「套印置中不可用固定位移量，必須中軸 − 組寬/2，且排在字級算完之後」（直書字寬≈字級，一縮字組寬就變）。與資料卡 `DataCardRenderer.DeadColumnsX` 同一套做法。
>
> ⚠️ **副作用（刻意）**：Two 變體最左欄離左側預印字自 0.5cm 變成 **0.837cm**。0.5cm 是「不要壓到預印字」的**下界不是等式**，往右移是遠離它，**不是**退回 07-21 那個被推翻的 `DeadShiftX`（那是整體位移、且方向上會壓過去）。**不要比照 07-27 把 Two 收斂回 `DeadLeftX`。** `DeadLeftX` 本身未動，Base 三欄與堂號左字仍靠它。
> 右緣複核：13.20726 + 0.8 = **14.007**，小於 Base 最右欄的 14.332，也小於既有硬界限 14.5 → 不碰右側預印字。
>
> **驗證**：`dotnet test` 335/144/74 全綠。200DPI 回掃 `text_debug_overlay_two.pdf` 往者墨跡 12.103~13.919（中心 **13.011**）、`text_debug_overlay_six.pdf` Base 三欄 11.760~14.249（中心 **13.005**）、堂號「堂」「甲」純黑墨跡 11.773~12.230／13.868~14.211（中心 **12.992**；字面側距因字而異——「甲」字身窄，故墨跡中心與 em 框中心 13.0258 有 0.03 級差，屬字型特性非版面誤差）——三者落差 ≤0.02cm，遠小於 ±0.2cm 框線容差。
> 回歸鎖 `Text_TwoDeadNames_AreCenteredBetweenHallNames`（0.8/0.7/0.6 三個字級都必須置中 ＝ **反鎖**「寫死位移量」的實作；並一併鎖住 Base 1 位／3~6 位也在同軸，防日後只調一邊讓兩者分家）；`Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText` 的 Two 那條斷言改鎖 helper 兩欄相對距仍＝RDLC 1.16299。**待客戶實體套印複驗。**
>
> **同輪一併補上（使用者核可）**：文牒堂號 ≥2 字格的重心下沉 —— 薦牌 2026-08-08 修過、文牒漏掉的同一個 bug。見 §12 堂號表下方的 08-17 註記。

## 14. tmpWorship.rdlc（普桌 — 6+ 陽上 / fallback 版）

**頁面**：~~21cm × 29.6cm（A4）~~ → **實體紙 10.5 × 15cm**（2026-09-04 現場確認）。
**本節與 §15–§19 的座標、字級、格高全部維持 RDLC 的 A4 設計值不變**，實體落點 ＝
`x × 0.5`／`y × 0.5 + 0.1`（`WorshipRenderer.Scale`／`OffsetYCm`），字級同乘 0.5。
⇒ 下表的 2cm 字在紙上是 1cm、格高 10.21125 在紙上是 5.106cm，相對關係完全不變。
⚠️ 實體套印驗收整組要重跑；`MinInkInsetMm` 6.2 → 4.2（見上方「紙張尺寸總覽」的 ⚠️）。

> ⚠️ **2026-09-04 客訴（普桌專屬，覆蓋 §14／§18／§19 三個 2cm 變體的字級規則）：「名字 5 位與 6 位的字體放大，與名字 4 位時一樣大」**。
> **根因**：Four／Five／Base 都走 `VerticalText.GroupFontPt`，字級 ＝ min(2cm, 格高 10.21125 ÷ 最長那欄的列數)，而**整組共用同一個字級**。列數 ≤5（4 字名＋1 格間距）時 10.21125/5 ＝ 2.04 ≥ 2 ⇒ 不縮；一旦有人是 **5 字名**（＋間距＝6 列）就掉到 **1.70cm**，整組一起變小。位數越多越容易踩到那一個長名字 ⇒ 現場看到的就是「5、6 位比 4 位小」。
> **處置**（同型前例：薦牌往者 2026-08-14 的 `MatrixLayoutNoShrink`）：三個 2cm 變體一律用固定字級 `WorshipRenderer.LivingMatrixFontCm = 2.0`，不再依格高縮。**Four 一起固定是刻意的**——只改 5／6 位會讓「4 位遇到長名字時反而比 5 位小」，與使用者要的「都一樣大」相反。1~3 位（3cm 字、格高不同）不在本次範圍。
> **⚠️ 已量化的代價，不要比照修正回去**：5 字剛好 5×2＝10cm ≤ 格高 10.21125 ⇒ 需求「各容納 5 個字」完整成立；**6 字以上會越過下排起點 17.69931、疊到下排姓名**。`WithBottomGap` 補的那一列是空白，不影響 5 字的實際墨跡。
> **⚠️ 普桌資料卡（§20）刻意不同步**：它的格高是仿射映射後的 4.79cm，固定字級在 6 列時會直接壓到下排；本輪客訴也只針對普桌（現場回報兩張資料卡都沒問題）。
> 回歸鎖 `Worship_FourFiveAndSixNames_ShareOneFixedFontSize`（**反向鎖**：先證明舊路徑在同一組輸入下真的會縮，再斷言現在用固定字級）。`SlotH` 自此只剩「格高／欄位語意」，不再節制字級。

**Background Image**（必須對齊背景紋飾；座標精確到小數第 5 位）：

| 屬性 | 值 |
|---|---|
| Name | Image1 |
| Source | Embedded（`worship2`） |
| Top | 0.26141cm |
| Left | 0.42cm |
| Width | 20.04729cm |
| Height | 28.88438cm |
| Sizing | FitProportional |

**TextBox**（**6 個 LivingName 排成 2 列 × 3 欄矩陣** — v1 doc 只列出 3 個，已補齊 Textbox11/12/13）：

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 4.47354 | 5.5875 | 8.90292 | 2.20583 | 2cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 7.31167 | 11.2711 | 2.2 | 10.21125 | 2cm |
| Textbox9 (LivingNameTwo) | =Fields!LivingNameTwo.Value | 7.31167 | 9.00694 | 2.2 | 10.21125 | 2cm |
| Textbox13 (LivingNameThree) | =Fields!LivingNameThree.Value | 7.31167 | 6.80694 | 2.2 | 10.21125 | 2cm |
| Textbox12 (LivingNameFour) | =Fields!LivingNameFour.Value | 17.69931 | 11.25575 | 2.2 | 10.21125 | 2cm |
| Textbox10 (LivingNameFive) | =Fields!LivingNameFive.Value | 17.69931 | 9.04222 | 2.2 | 10.21125 | 2cm |
| Textbox11 (LivingNameSix) | =Fields!LivingNameSix.Value | 17.69931 | 6.80694 | 2.2 | 10.21125 | 2cm |

> ⚠️ **2026-07-18 客訴修正（取代 RDLC 原值）**：使用者反映「普桌列印，六位的要靠右一點，比較置中」。RDLC 原值（Left 11.0925 / 8.82834 / 6.62834、下排 11.07715 / 8.86362 / 6.62834）在 2cm 字級下整組墨跡範圍 6.62834–13.0925cm、中心 9.8604，偏離葫蘆墨跡中軸 10.039（§20 量測錨值，= Number 欄中心）0.1786cm。修正：**6 欄 Left 統一 +0.1786cm**（保留上下排原有的微小 X 差異），修正後群組中心 10.039 對齊中軸。其餘 1–5 位變體（§15–19）維持 RDLC 原值未動。普桌資料卡（§20）沿用相同字面值過 MapLeft，隨之同步。
>
> ⚠️ **2026-07-21 客訴續調（普桌，取代上一版）**：使用者反映六位仍偏左、要「再右移一點盡量置中」。上一版對齊的是**葫蘆墨跡中軸 10.039**，此次改以 **A4 實體紙張中心 10.5cm** 為目標（21cm 寬 ÷ 2）：**6 欄 Left 再統一 +0.461cm**（10.5−10.039），累計自 RDLC 原值 **+0.6396cm**。修正後六欄 Left＝上排 11.7321 / 9.46794 / 7.26794、下排 11.71675 / 9.50322 / 7.26794（Top 不變）。**普桌資料卡（§20）此次不同步**：卡片走 MapLeft 仿射、中心錨為卡片葫蘆中軸 6.5405（非 A4 10.5），沿用葫蘆中軸對齊仍為置中，故 WorshipCardRenderer 六位維持 +0.1786 版。Infrastructure 77 renderer 測試綠、待實體複驗。

**排版視覺**：

```
   col3 (L=6.81)   col2 (L=9.01)   col1 (L=11.27)
┌────────────────┬────────────────┬────────────────┐
│ Three (Tb13)   │ Two (Tb9)      │ One           │  row1 (T=7.31)
├────────────────┼────────────────┼────────────────┤
│ Six (Tb11)     │ Five (Tb10)    │ Four (Tb12)   │  row2 (T=17.70)
└────────────────┴────────────────┴────────────────┘
```

> ⚠️ **Textbox 名稱與 Field 綁定的順序不是直覺對應**：Textbox9 綁 LivingNameTwo、Textbox10 綁 LivingNameFive、Textbox11 綁 LivingNameSix、Textbox12 綁 LivingNameFour、Textbox13 綁 LivingNameThree。實作 QuestPDF 時依「Field 名稱」決定哪個值放哪個位置，不要照 Textbox 編號順序排。

## 15. tmpWorshipOne.rdlc（普桌 1 — 單陽上 3cm 字級）

**頁面**：21cm × 29.6cm；背景圖同 tmpWorship

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 4.474 | 5.588 | 8.903 | 2.206 | 2cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 7.312 | 8.550 | – | 18.65 | **3cm** |

## 16. tmpWorshipTwo.rdlc（普桌 2 — 雙陽上 3cm）

**頁面**：21cm × 29.6cm

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 4.474 | 5.588 | 8.903 | 2.206 | 2cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 7.312 | 10.349 | – | 17.567 | 3cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 7.312 | 6.622 | – | 17.567 | 3cm |

## 17. tmpWorshipThree.rdlc（普桌 3 — 三陽上 2×2 矩陣 3cm）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 4.474 | 5.588 | 8.903 | 2.206 | 2cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 7.312 | 8.550 | – | – | 3cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 14.471 | 8.550 | – | – | 3cm |
| LivingNameThree | =Fields!LivingNameThree.Value | 14.471 | 5.008 | – | – | 3cm |

## 18. tmpWorshipFour.rdlc（普桌 4 — 四陽上 2cm）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 4.474 | 5.588 | 8.903 | 2.206 | 2cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 7.312 | 10.458 | – | – | 2cm |
| LivingNameFour | =Fields!LivingNameFour.Value | 17.699 | 7.263 | – | – | 2cm |

## 19. tmpWorshipFive.rdlc（普桌 5 — 五陽上 2cm）

| Name | 綁定 | Top | Left | Width | Height | FontSize |
|---|---|---|---|---|---|---|
| Number | =Fields!Number.Value | 4.474 | 5.588 | 8.903 | 2.206 | 2cm Bold Center |
| LivingNameOne | =Fields!LivingNameOne.Value | 7.312 | 10.14 | – | – | 2cm |
| LivingNameTwo | =Fields!LivingNameTwo.Value | 7.312 | 7.585 | – | – | 2cm |
| LivingNameFour | =Fields!LivingNameFour.Value | 17.699 | 8.864 | – | – | 2cm |

## 20. 普桌資料卡（worshipcard — 全新報表，無 RDLC；2026-07-04）

**座標來源不是 RDLC**：頁面 A5 橫 21×14.8cm 預印卡紙（`reference/template/普桌資料卡.jpg`，raw 1165×1653 直向＋EXIF Orientation=6，烘焙成橫向 1653×1165 @200 DPI 後才量測與嵌入 debug 底圖）。葫蘆內 Number＋陽上 6 變體座標由 §14–19 的 WorshipRenderer 座標經**墨跡對墨跡仿射映射**得出，renderer 內保留原始座標字面值統一過 `MapTop`/`MapLeft`（[WorshipCardRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/WorshipCardRenderer.cs)）。

### 映射錨值（暗像素掃描量測，px→cm = px×0.0127）

| 錨 | 值（cm） | 量法 |
|---|---|---|
| 普桌 A4 葫蘆墨跡 | Top 0.64614、高 28.08532、寬 17.96395 | worship2.png（647×976，無 alpha）暗像素 bbox（x 20..626、y 13..961）× fit-by-height 比例 28.88438cm/976px，Y 位移 0.26141 |
| 普桌 A4 葫蘆中軸 | X = 10.039 | = Number 欄中心（5.5875＋8.903/2）。**刻意不用 FitArea 反推 X**（對齊方式有歧義），以「編號置中於葫蘆」的視覺事實當錨；左靠齊假設算出 9.979，僅差 0.06 互相印證 |
| 卡片葫蘆墨跡 | Top 0.7620、Bottom 13.9446（高 13.1826）、Left 2.4003、Right 10.6807（寬 8.2804） | 烘焙後 jpg 左半（x<900px、去邊 25px）暗像素 bbox：x 189..841、y 60..1098 |
| 卡片葫蘆中軸 | X = 6.5405 | = (2.4003+10.6807)/2 |
| 「電話：」label | 上緣 Y 4.4704 | 右半區文字帶掃描 y 352..394px |
| 「備註：」label | 上緣 Y 5.6515 | y 445..484px |
| 冒號右緣 | X 13.4620 | 兩 label 帶皆止於 x 1060px |

### 映射公式

```
Sy = 13.1826 / 28.08532 ≈ 0.46938
Sx =  8.2804 / 17.96395 ≈ 0.46094   （長寬比差 1.8%，形狀吻合）
Sf = min(Sx, Sy) = Sx                （字級縮放，保欄距）

cardTop  = 0.7620 + (worshipTop  − 0.64614) × Sy
cardLeft = 6.5405 + (worshipLeft − 10.039)  × Sx
字級     = 原 2cm/3cm × Sf（→ 0.922cm / 1.383cm）
格高     = SlotH/OneColH/TwoColH/ThreeLowerH × Sy（供 GroupFontPt）
Number  寬 = 8.903 × Sx（Bold Center，字級 2cm×Sf）
```

### 右側橫書欄位（直接量測，非映射）

| 欄位 | Top | Left | Width | FontSize | 備註 |
|---|---|---|---|---|---|
| Phone | 4.4704 | 13.662（冒號右緣＋0.2 間隙） | 6.8 | 0.6cm | 對齊 label 上緣（同資料卡慣例） |
| Remark | 5.6515 | 13.662 | 6.8 | 0.6cm | 不設 `.Height()`，過長自動換行；簽名區 label 上緣在 Y 11.39，留約 5.7cm 換行空間 |

### template 元素（2026-07-18 客訴改版：template 由程式全印，白紙可印）

> 取代原「標題與簽名底線為樣板預印，程式不畫」假設（與 §1 資料卡同日同款客訴）。
> `WorshipCardRenderer.DrawTemplate` 生產路徑繪製，樣板 jpg 仍僅 debugOverlay 對位用。

| 元素 | 墨跡目標（樣板量測） | 繪製座標 | 備註 |
|---|---|---|---|
| 葫蘆輪廓 | bbox Top 0.7620 / Left 2.4003 / W 8.2804 / H 13.1826（即映射錨值） | 圖框 Left 2.4003−20px×(8.2804/607)≈2.12747、Top 0.7620−13px×(13.1826/949)≈0.58142、W 647px≈8.82606、H 976px≈13.55766 | 重用 `worship2.png`（647×976，墨跡 x 20..626 / y 13..961；與卡片樣板同一款線稿，目視比對確認）`FitUnproportionally`；回掃 Top 差 1px 其餘全中 |
| 「電話：」 | Top 4.4704 / Left 11.9380（x 940..1060） | Top 4.4323 / Left 11.8618，字級 0.6cm | 繪製座標＝墨跡目標−渲染回掃差值（BiauKai 墨跡相對 em-box 偏右下） |
| 「備註：」 | Top 5.6388 / Left 11.8872（x 936..1060） | Top 5.6007 / Left 11.8618，字級 0.6cm | 同上 |
| 「確認無誤請簽名」 | Top 11.3792 / Left 11.9126（y 896..946、x 938..1314，墨跡寬 4.788 ⇒ 字級 0.7cm 回掃寬度吻合） | Top 11.3411 / Left 11.8872，字級 0.7cm | 無冒號（樣板墨跡寬恰 7 字） |
| 簽名底線 | y 1086..1088（Top 13.792）、x 1075..1462（Left 13.6525、寬 4.9276） | 同墨跡值，`LineHorizontal(1.0f)`（線厚 3px≈1pt） | 回掃全中 |

校正與驗證流程（防再犯）：**用生產字型渲染**（`ReportFonts.EnsureRegistered()` 註冊真 BiauKai——測試路徑不註冊、走 fallback 字型，兩者 em-box 墨跡偏移差 1~4px，fallback 校正值不可直接沿用）→ pymupdf 200 DPI 點陣化 → 暗像素帶掃描 → 與樣板量測逐項比對，全項誤差 ≤0.013cm（1px）。回歸鎖 `WorshipCard_EmptyContent_StillPrintsTemplate`。

疊圖驗證 PDF：`reference/output/worshipcard_*_overlay.pdf`（6 變體，2026-07-04 目視 OK；實體列印待驗收——改版後為白紙直印，不再是套印對位）。

## 模板選擇邏輯（**直接擷取自 [SignupForm.cs:1148-1228](../../reference/old/Ceremony/SignupForm.cs#L1148-L1228) / :1335-1357 / :1554-1593**）

**這不是推測 — 是 code ground truth**。新版實作必須完全複製此邏輯，不可優化、不可合併變體。

「N 位」判定條件：`name != null && name.Trim() != ""`。「無第 N+1 位」條件：`name == null || name.Trim() == ""`。

> **⚠️ 「只有 N 位」是 slot-based 速記，不是 count-based（2026-07-18 客訴修正，勿再誤讀）**：
> 舊 code 的「只有 1 位」＝「slot 1 有值 **且 slot 2~6 全空**」；「只有 2 位」＝「slot 2 有值**且 slot 3~6 全空**」
> （**不檢查 slot 1**、也不數非空總數）。名字填在後面欄位（有空洞，如只填第 3、4 格）一律落 fallback
> 分支，由 Base 系列模板逐槽全畫。新版曾誤實作成 `Count(IsPresent)==N`——只填第 3、4 格時被誤判
> 「2 位」選 Two 變體，而 Two 變體只綁 slot 1/2 → **往生者整組沒印出來**（文牒客訴根因）。
> 實作見 `PrintTemplateSelector.SlotTier`；回歸鎖在 `PrintTemplateSelectorTests` slot-based 區塊。

### Tablet 系列（PrintTablet）— 9 個變體選擇

```
依「亡者數 × 陽上數」二維選擇 + 動態 ParaFontSize

if (DeadName 只有 1 位) {
    if (LivingName 只有 1 位)        → tmpTabletOneOne.rdlc
    else if (LivingName 只有 2 位)   → tmpTabletOneTwo.rdlc
    else                              → tmpTabletOne.rdlc           // 1 亡 3-6 陽
    ParaFontSize = DeadNameOne.Length > 7 ? "0.6cm" : "0.8cm"
}
else if (DeadName 只有 2 位) {
    if (LivingName 只有 1 位)        → tmpTabletTwoOne.rdlc
    else if (LivingName 只有 2 位)   → tmpTabletTwoTwo.rdlc
    else                              → tmpTabletTwo.rdlc           // 2 亡 3-6 陽
    ParaFontSize = (DeadNameOne.Length > 7 || DeadNameTwo.Length > 7) ? "0.6cm" : "0.8cm"
}
else {  // DeadName 3 位以上（含 6 位）
    if (LivingName 只有 1 位)        → tmpTablet_One.rdlc           // 注意底線版本
    else if (LivingName 只有 2 位)   → tmpTablet_Two.rdlc
    else                              → tmpTablet.rdlc              // 3+ 亡 3-6 陽 (fallback)
    ParaFontSize = "0.6cm" (固定，無動態判斷)
}
```

**關鍵理解**：
- `tmpTablet.rdlc`（基本版檔名）= 3+ 亡 + 3+ 陽（**fallback**），不是「1 亡 1 陽」
- 底線版 `tmpTablet_One / _Two` 專供「3+ 亡者」場景，ParaFontSize 預設更小（0.6cm）以容納更多文字
- `ParaFontSize` 對 1-2 位亡者場景有動態邏輯：DeadName 字長超過門檻 → 縮小到 0.6cm

> **新版現況（2026-08-14 定案，與上方舊 code 有意分歧）**：門檻改以**字素數計、含空格**（對齊直書實際列數，
> 見 §3 的 08-08 條），且 **1 位與 2 位的門檻刻意不同**：
>
> | 往者槽位 | 長名門檻 | `ParaFontSize` 起點 | renderer 端是否再縮 |
> |---|---|---|---|
> | 1 位 | ≥ **8** 字素（`LongDeadNameThresholdOne`） | 觸發 0.6cm，否則 0.8cm | 會（`GroupFontPt`，可用高 5.6cm） |
> | 2 位 | ≥ **7** 字素（`LongDeadNameThresholdTwo`，2026-08-14 使用者指定） | 任一格觸發 → 整組 0.6cm | 會（同上） |
> | 3+ 位 | — | 固定 0.6cm | **不會**（`MatrixLayoutNoShrink`，2026-08-14 使用者指定「不用因為字數再縮小」） |
>
> 兩條門檻不同是使用者明確確認的（只點名改 2 位）；3+ 位不縮的溢出取捨見 §3 的 08-14 條。
>
> **資料卡（§1）自 2026-08-17 起套用同一套規則**（使用者指定「資料卡也不縮字、跟薦牌規則一樣」）：
> 起點字級本來就取自這支 `ChooseTablet`，現在連「是否再縮」也對齊 —— 1／2 位會縮（`MatrixLayout`，
> 可用高 5.5039cm）、3+ 位不縮（`MatrixLayoutNoShrink`）。兩份報表的差異只剩各自窗框幾何
> （5.6 vs 5.5039cm）與 2 位欄距（薦牌 0.3／資料卡 0.1cm，刻意不同步）。文牒與薦牌**陽上**不在此列。
> 實作 `PrintTemplateSelector.ChooseTablet`；回歸鎖 `Tablet_1vs2Dead_Thresholds_AreDeliberatelyDifferent`。

### Text 系列（PrintText）— 2 個變體選擇

```
if (DeadName 只有 2 位)              → tmpTextTwo.rdlc
else                                  → tmpText.rdlc                // 1 亡 OR 3+ 亡 OR 6 亡
```

**關鍵理解**：tmpText 是 fallback；tmpTextTwo **只有「恰好 2 位亡者」**才會被選中。

### Worship 系列（PrintWorship）— 6 個變體選擇

```
// 依 LivingName 最高位數遞減判斷（從 Six 往 One 往下找）
if (LivingNameSix 有值)              → tmpWorship.rdlc              // 6 位（含 6 位陽上的 fallback）
else if (LivingNameFive 有值)        → tmpWorshipFive.rdlc          // 5 位
else if (LivingNameFour 有值)        → tmpWorshipFour.rdlc          // 4 位
else if (LivingNameThree 有值)       → tmpWorshipThree.rdlc         // 3 位
else if (LivingNameTwo 有值)         → tmpWorshipTwo.rdlc           // 2 位
else if (LivingNameOne 有值)         → tmpWorshipOne.rdlc           // 1 位
```

**關鍵理解**：
- 普桌**不考慮 DeadName**（WorshipDataSet 本來就沒 DeadName 欄位）
- `tmpWorship.rdlc`（基本版檔名）對應「**有第 6 位陽上**」，不是「無陽上的 fallback」
- 程式碼用 `if/else if` 而非 `else if (Six != null && Five != null...)`：只要 LivingNameSix 有值就走 tmpWorship；忽略中間是否有空格（「第 1、2、3、5、6 位有值，第 4 位空」仍走 tmpWorship）

### 跨報表選擇（哪些信眾要印哪些報表）

「列印薦牌」、「列印文牒」、「列印普桌」是**獨立 menu item**（不互斥），承辦人員依場合各自勾選。同一筆報名可同時印 3 種報表（資料卡 + 收據 + 薦牌 + 文牒 + 普桌），各自走上述變體選擇。

**普桌（PrintWorship）僅在 SignupType=4（普桌）時 enabled**，其餘類型 menu item 變灰；見 [SignupForm.cs:140-144](../../reference/old/Ceremony/SignupForm.cs#L140-L144)。

## 全局樣式總表

| 屬性 | 全 RDLC 統計 |
|---|---|
| 字體 | **標楷體 100%** |
| 字色 | **#000000 100%**（無紅/灰/其他色） |
| 字級 0.6cm | 多數 HallName / 小標 / 電話 / 備註 |
| 字級 0.8cm | DeadName / LivingName / 地址（最常用） |
| 字級 1cm | DataCard Number / Text Number |
| 字級 2cm | Worship Number / Worship Living（大字直印） |
| 字級 3cm | tmpWorshipOne/Two/Three 的 LivingName（極大字） |
| 字級 14pt | Receipt 主資訊 |
| 字級 16pt | Receipt 郵寄標籤區 |
| Bold | Number 欄位（資料卡 / 收據 / 牌位 / 普桌 / 文牒 5 種報表都是 Bold） |
| TextAlign Center | Number（普桌） / Prepay（資料卡） |
| TextAlign Right | DataCard「確認無誤請簽名」 |
| VerticalAlign Middle | HallNameFirst/Second（牌位/文牒） |
| Padding 2pt | Receipt 全欄、Text 部分欄 |
| Border None | 99% TextBox |
| Line Solid | 簽名底線（DataCard） |
| Line Dashed | DataCard 中段虛線分隔 |
| CanGrow | DeadNameTwo/Three（牌位/文牒） |
| CanShrink | DeadNameFour/Five（牌位） |

## ReportParameter（動態字級）

部分牌位 RDLC 用 `ParaFontSize` 參數控制 DeadName 字級（讓 DeadName 文字過長時可調小）：

| RDLC | ParaFontSize 預設 |
|---|---|
| tmpTablet | 0.8cm |
| tmpTabletOne / OneOne / OneTwo | 0.8cm |
| tmpTabletTwo / TwoOne / TwoTwo | 0.8cm |
| **tmpTablet_One / _Two** | **0.6cm**（兩例外） |

呼叫 LocalReport 時透過 `report.SetParameters(new ReportParameter("ParaFontSize", "0.8cm"))` 傳入。新版 QuestPDF 對應做法：依 DeadName 字數動態決定字級。

## EmbeddedImage（內嵌背景圖）— **更正前述推測**

實際 grep `<Image><Source>Embedded</Source><Value>...</Value>` 後確認：**6 個 tmpWorship*.rdlc 全部使用同一張 `worship2`**，不是 worship2/3/4/5 分別配對。

| RDLC | 引用 EmbeddedImage Name |
|---|---|
| tmpWorship | worship2 |
| tmpWorshipOne | worship2 |
| tmpWorshipTwo | worship2 |
| tmpWorshipThree | worship2 |
| tmpWorshipFour | worship2 |
| tmpWorshipFive | worship2 |

> 每份 RDLC 還內嵌 worship / worship1 兩張未引用的圖（設計者過程留下的死資源）。圖檔已抽出至 [reference/extracted-images/](../../reference/extracted-images/)：
> - **worship2.png**（63 KB）→ 新版要還原的背景圖
> - worship.png / worship1.jpg（死資源，保留備查）
> - tablet-tablet.jpg（tmpTablet 內嵌但未引用）

## DataSet / Fields 對映

| RDLC | DataSet | 主要 Fields |
|---|---|---|
| tmpDataCard | DataCardDataSet | SignupID, Number, Prepay, LivingName1-6, DeadName1-6, Address, Phone, Remark, HallName |
| tmpReceipt | ReceiptDataSet | SignupID, Name, Fee, Number, Zipcode, Address, Year, Month, Day, Prepay |
| tmpTablet* | TabletDataSet | SignupID, HallNameFirst, HallNameSecond, LivingName1-6, DeadName1-6, Number |
| tmpText / tmpTextTwo | TextDataSet | TabletDataSet 全部 + TextAddress + **PhotoAddress (byte[])** |
| tmpWorship* | WorshipDataSet | SignupID, Number, LivingName1-6（**無 DeadName，無 HallName**） |

## Image 元件（PhotoAddress）

僅 tmpText 與 tmpTextTwo 含此元件：

| 屬性 | 值 |
|---|---|
| Name | PhotoAddress |
| Source | Database（從 byte[] 動態載入） |
| Value | =Fields!PhotoAddress.Value |
| MimeType | image/png |
| Sizing | FitProportional（保持比例） |
| Top | 4.1cm |
| Left | 25.4cm |
| Width | 0.66cm |
| Height | 16.8cm |

舊系統由 `Library.DrawText()` 產 25×605 px PNG（垂直疏文地址），存入 TextViewModel.PhotoAddress。新版 QuestPDF 可直接 `column.Item().Rotate(90).Text(...)` 或畫 Canvas。

## QuestPDF 還原指引

1. **Page size + Margin**：用 `page.Size(w, h, Unit.Centimetre)` + `page.Margin(0)`（tmpTabletOneOne 用 `page.MarginTop(2, Unit.Centimetre).MarginBottom(2, Unit.Centimetre)`）
2. **絕對定位**：QuestPDF 用 `container.Translate(x, y).Element(...)` 或 `Canvas` 模擬絕對座標。**禁止使用 Row/Column 的自然流排版**，因為長字串會自動 wrap 或推擠下一個欄位
3. **字體註冊**：啟動時 `FontManager.RegisterFont(File.OpenRead("Fonts/biaukai.ttf"))`；DefaultTextStyle 設 BiauKai。**嚴禁** fallback 到微軟正黑體 — 即使部分罕用字 BiauKai 無法支援，仍應透過 font subset / glyph fallback 補字而非整體改字型
4. **動態字級（ParaFontSize 對應）**：門檻照舊 code（`DeadNameOne.Length > 7`，不是 `> 5`、不是 `> 10`），但**新版有兩處刻意差異**（見上方 §3 的 2026-08-08 段）：
   ```csharp
   // 新版現行（PrintTemplateSelector.IsLongDeadName）：
   //   (a) 以「字素」計、含空格 —— .Length 對增補平面造字會多算一倍；且門檻要對齊直書實際列數
   //   (b) 回傳的是**起點**，renderer 仍會依可用高再等比縮（0.6cm 不是保證值，是上限）
   var isLong = new StringInfo(deadOne ?? "").LengthInTextElements >= 8;
   var paraFontSize = isLong ? 0.6f : 0.8f;
   // 2 位亡者情境另加 deadTwo 判斷（任一達門檻即整組降起點）
   ```
   ⚠️ 這條門檻**不是溢出防線**——不壓到預印「靈位」靠的是 `TabletRenderer.DeadTextBottom`（見 §3 2026-08-06 第三輪）。兩者管的不是同一件事，不可互相取代。
5. **垂直文字（牌位窄欄、普桌大字直書）**：QuestPDF 對中文直書支援不佳，建議用 `SkiaSharp` Canvas API 自繪：每個字 `canvas.DrawText(c, x, y)` 並沿 y 軸遞增字高
6. **PhotoAddress（文牒垂直地址）**：保留舊 `Library.DrawText()` 產 25×605 px PNG 的邏輯（避免 1:1 差異），新版仍存 byte[] 入 `TextViewModel.PhotoAddress`，PDF 端 `container.Image(bytes)`
7. **背景圖（普桌 worship2）**：`page.Background(...).Image("worship2.png")`；位置精確到 `(Top=0.26141cm, Left=0.42cm)` × `(Width=20.04729cm, Height=28.88438cm)` FitProportional。**不可四捨五入**到 0.26/0.42
8. **粗體**：`.Bold()` 在 Number 欄位（DataCard / Receipt 下聯 Number / Tablet Number / Worship Number / Text Number）
9. **置中**：`.AlignCenter()` 在 Number；對應原 TextAlign=Center
10. **邊距 padding**：Receipt 系列加 `.Padding(2, Unit.Point)`
11. **CanGrow / CanShrink**：QuestPDF 預設 auto-size；用 `MinHeight` / `MaxHeight` 約束。**牌位 / 普桌 / 文牒禁用 auto-size**（必須固定 Height，否則套印錯位）
12. **誤差容忍**：所有座標誤差 ≤ ±0.05cm（CI 自動量測）；實體列印 ≤ ±0.2cm（驗收標準）
13. **單位換算**：`0.6cm ≈ 17pt`；`0.8cm ≈ 22.7pt`；`1cm ≈ 28.35pt`；`2cm ≈ 56.7pt`；`3cm ≈ 85pt`

## 對位驗收 Checklist（**每個 RDLC 模板 PR 必跑**）

新版列印模板（QuestPDF 實作）的 PR 進入 review 前，**送 PR 的工程師必須完成以下檢查並把結果貼到 PR description**。QA 收到 PR 後 spot-check 任 2 項做 cross-check。

### A. 靜態檢查（程式內）

- [ ] 模板 page size 與本檔「紙張尺寸總覽」表完全一致
- [ ] 所有 `Top / Left / Width / Height` 數值直接 hardcode 自本檔對應章節（**不可從變數計算**）
- [ ] 字級用本檔列出的精確值（0.6 / 0.7 / 0.8 / 1.0 / 2.0 / 3.0 cm 或 14pt / 16pt），不可換算成接近值
- [ ] Number 欄位 `Bold = true`；Worship Number 額外 `TextAlign = Center`
- [ ] HallNameFirst/Second `VerticalAlign = Middle`
- [ ] 用 BiauKai 字型；無 fallback 到其他字型
- [ ] Margin 全 0（tmpTabletOneOne 例外：Top/Bottom 2cm）
- [ ] 變體選擇邏輯**逐字複製**自「模板選擇邏輯」章節，含 `if/else if` 順序與 `name?.Trim()` 判定

### B. 動態量測（產出 PDF）

對該模板的每個變體都要做：
- [ ] 用 6 種 fixture data 各產一份 PDF：
  - 全部欄位填滿（最大長度）
  - 全部欄位空白（最小，只剩骨架）
  - 只有 1 位亡 + 1 位陽
  - 邊界 case：DeadName 字長 = 7（不觸發 ParaFontSize 縮小）
  - 邊界 case：DeadName 字長 = 8（觸發縮小到 0.6cm）
  - 中文罕用字（如「龘」「靐」）測字型 fallback
- [ ] 開啟生成的 PDF，**量測**每個 TextBox 的 absolute position：
  ```bash
  # 使用 pdfinfo / pdftotext / mutool 抽座標
  mutool info -f new-output.pdf
  pdftotext -bbox-layout new-output.pdf - | grep -E '"[^"]+" .* x="[\d.]+" y="[\d.]+"'
  ```
- [ ] 用以下 Python 腳本對照舊系統 PDF（[scripts/diff-pdf-positions.py](../../scripts/diff-pdf-positions.py)，若不存在於新版實作期建立）：
  ```python
  # 量測舊版 vs 新版每個欄位的 x,y 差值
  # 任一欄位差異 > 0.05cm 即 fail
  ```

### C. 實體列印對位（QA 階段）

- [ ] 把新版 PDF 列印到**對應的預印格式紙**上（牌位紋飾紙 / 普桌紋飾紙 / 文牒紋飾紙）
- [ ] 把舊系統相同 input 列印到同款紙上
- [ ] 兩張紙**疊放透光檢查**：欄位邊緣差異 ≤ 0.2cm
- [ ] 拍照存證（含尺規對照）並附 PR description

### D. 9 個牌位變體 + 6 個普桌變體 + 2 個文牒變體的 fixture 覆蓋

| 模板 | fixture：DeadName 數 | fixture：LivingName 數 | 預期選中 |
|---|---|---|---|
| tmpTabletOneOne | 1 | 1 | ✓ |
| tmpTabletOneTwo | 1 | 2 | ✓ |
| tmpTabletOne | 1 | 3, 4, 5, 6（4 組） | ✓ |
| tmpTabletTwoOne | 2 | 1 | ✓ |
| tmpTabletTwoTwo | 2 | 2 | ✓ |
| tmpTabletTwo | 2 | 3, 4, 5, 6（4 組） | ✓ |
| tmpTablet_One | 3, 4, 5, 6 | 1（4 組） | ✓ |
| tmpTablet_Two | 3, 4, 5, 6 | 2（4 組） | ✓ |
| tmpTablet | 3, 4, 5, 6 | 3, 4, 5, 6（16 組） | ✓ |
| tmpTextTwo | 2（任意 LivingName）| 任意 | ✓ |
| tmpText | 1 / 3 / 4 / 5 / 6 | 任意 | ✓ |
| tmpWorshipOne | — | 1 | ✓ |
| tmpWorshipTwo | — | 2 | ✓ |
| tmpWorshipThree | — | 3 | ✓ |
| tmpWorshipFour | — | 4 | ✓ |
| tmpWorshipFive | — | 5 | ✓ |
| tmpWorship | — | 6 | ✓ |

完整 fixture matrix 共 **45 組牌位 + 6 組文牒 + 6 組普桌 = 57 組**測試案例。CI 自動跑「靜態檢查 + 動態量測」，QA 抽 10 組做實體列印驗證。

## 已知陷阱與邊界 case

實作時容易踩雷的點：

1. **`name == null` vs `name.Trim() == ""`**：舊 code 兩者都判斷，**新版必須沿用**：`name != null && name.Trim() != ""`。只判斷 null 會把空白字串視為「有值」，選錯變體
2. **Textbox 名稱 ≠ Field 名稱**：tmpWorship 內 `Textbox9` 綁 `LivingNameTwo`、`Textbox13` 綁 `LivingNameThree` 等。**依 Field 綁定決定值的位置**，別照 Textbox 編號排
3. **ParaFontSize 對 3+ 亡者場景無動態邏輯**：tmpTablet / tmpTablet_One / tmpTablet_Two 固定 0.6cm，不論 DeadName 長度
4. **tmpReceipt Tablix 跨頁**：ReportSize=29.7cm 但 Tablix 內容 59.4cm（雙聯 + 標籤），新版 QuestPDF 須產 2 頁 PDF。Tablix 內第一聯欄位 Top 在 2-7cm，第二聯在 12-17cm，標籤區 33-35cm（第 2 頁）
5. **tmpTabletOneOne 的 Margin 2cm 是真正的 RDLC Page Margin**，不是 Body Margin。QuestPDF 用 `page.MarginTop(2, Unit.Centimetre)`，不要用 `container.PaddingTop(2cm)`
6. **背景圖座標精度**：worship2.png 的座標精確到小數 5 位（0.26141cm），這是 designer 對著紋飾紙紋路逐次微調的結果。任何「四捨五入到 0.26cm」都會錯位
7. **避 4 顯示是 application 層處理**：DB 仍存 `Number=4`，但 ViewModel 的 `Number` 字串已是「3-1」。RDLC 看到的就是字串，不要再做轉換
8. **薦牌的「點」是排版佔位字符**：HallNameSecond / HallNameFirst 在無堂號時填「．」全形句點，**不是空字串**。新版若改成空字串，整段排版會位移
9. **CanGrow 在 RDLC 預設 true**：但因 Height 已給定，文字超出時會自動撐高 → 推擠下方欄位 → 套印錯位。**新版必須 disable CanGrow**，文字超出寧可截斷也不要撐版
10. **Fee 欄位數字格式**：~~舊版直接 `Fee.ToString()`（無千分位）~~ **2026-07-18 更正：此條先前寫反了**——Fee 只出現在收據，舊版收據是 `Convert.ToInt32(Fee).ToString("N0")`（SignupForm.cs:261/522，**有**千分位，印 `1,200`）。新版 `ReportModelBuilders.Receipt()` 已改 `ToString("N0")` 對齊；回歸鎖 `Receipt_formats_fee_with_thousand_separator`

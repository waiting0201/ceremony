---
title: 列印與報表
purpose: 5 種報表（資料卡 / 收據 / 薦牌 / 文牒 / 普桌）+ 19 個 RDLC 變體 + PDF 合併 + Excel 匯出；以 QuestPDF 取代 RDLC
status: draft
applicable_when: 要新增/修改報表版面、調整列印流程、處理字型、加列印類型
related_agents:
  - software-architect-blueprint
  - backend-engineer
  - visual-design-architect
related_docs:
  - ../design/visual-design.md
  - ../design/api-design.md
  - signup-management.md
  - printing-reports-positions.md
keywords: [print, 列印, 報表, RDLC, QuestPDF, 資料卡, 收據, 薦牌, 文牒, 普桌, PDF, NPOI, ClosedXML, 位置, position]
last_updated: 2026-12-03 (普桌兩種紙（`worship` 10.5×15／`worshipa4` A4 四合一，v2.7.3）；先前 2026-09-06 §6 的 ⚠ 改寫：兩張資料卡 2026-09-06 起**共用驅動表單「資料卡」**〔同 21×15cm、同白卡紙、同紙匣〕⇒ 右鍵互斥停用要擋的理由改為「版面不同、印錯要重印」，不再是「會印在錯的紙上」；順手修掉該處 21×14.8 的尺寸腐化。先前 2026-09-02 (**新增〈套印 vs 白紙自印〉權威分法**〔六份報表分兩類：**薦牌／文牒／收據＝套印在預印紙上**〈`TextRenderer` 錨在預印「臺灣」與預印字 0.5cm；`ReceiptRenderer` 錨在信封預印「大德　法啟」列與預印「郵」字〉；**資料卡／普桌／普桌資料卡＝白紙自印**〈框線／欄位標題／紋飾全由 renderer 自己畫；`WorshipCardRenderer` 開頭明寫「白紙即可列印，不依賴預印卡紙」〉。兩個後果：① 樣板疊圖的讀法不同——白紙那三張黑灰有位移**不是錯誤** ② 縮放偏掉的嚴重度不同。⚠️ **B9 第一輪把「文牒／收據」判成容忍度高是建立在錯誤前提上**，已在 print-channel-electron.md 與 pending-verification.md 更正。⚠️ 普桌是六張裡唯一沒有樣板掃描件的〕。先前 2026-08-17 (**同輪一併補上堂號 ≥2 字格上移 0.2cm**〔`TextRenderer.HallTopOf`；薦牌 08-08 修過、文牒漏掉的同一個 bug，兩張報表堂號格完全同型〈0.7×1.3825cm、0.6cm 字、橫排 + vMiddle〉。單字格 Top 2.6／≥2 字格 2.4，逐格獨立、以字素計。補償量沿用薦牌**客戶認可過的 0.2cm**、非幾何全補的 0.3，回歸鎖斷言兩報表相等。4 字堂號「江蘇阜寧」回掃兩格各 2 列都真的印出來〈此前零覆蓋〉、墨跡塊中心 3.591→3.391。dotnet 335/145/74 綠〕。同日先前 2026-08-17 (**文牒 2 位往生者置中於堂號中軸**〔新增同名段；客訴「名字要往右一點，可以在兩邊堂號的置中位置」〕：Two 變體最左欄被 07-27 硬錨在 `DeadLeftX`、兩欄相對距又只有 1.16299〈比 Base 三欄 2×0.91251 窄〉⇒ 整組中心 12.6885、偏左 0.337cm。改為 `TextRenderer.DeadTwoColumnsX(fontCm)` 以堂號中軸回推〈排在 `MatrixLayout` 之後，不寫死位移量——對齊 gotchas「置中不可用固定位移量」〉，Left 11.707/12.870 → 12.04427/13.20726。**Base 本來就在同軸上**〈1 位 13.020／3~6 位 13.0195，差 ≤0.006cm〉故零改動——這輪是把 Two 拉回同一條線、不是新規則。⚠️ 副作用刻意：Two 最左欄離預印字 0.5→0.837cm〈0.5 是下界不是等式，往右是遠離預印字〉，**不要收斂回去**。dotnet 335/144/74 綠、200DPI 回掃三組中心 13.011／13.005／12.992 落差 ≤0.02cm、新增反鎖 `Text_TwoDeadNames_AreCenteredBetweenHallNames`。待實體複驗。同日先前 (2026-08-17 (**資料卡往者 3+ 位也不縮字**〔新增「資料卡往者 3+ 位不縮字」段〕：使用者指定「跟薦牌規則一樣」＝**依槽位分流**——3+ 位走 `MatrixLayoutNoShrink`〔恆 0.6cm〕、1／2 位維持會縮〔薦牌本來就只有 3+ 位矩陣退出防線，08-06 客訴的 2 位分支防線完整保留，不是漏改〕。⚠️ 代價已量化：鏈高 ≥10 單位越過「靈」上緣，6 位×5 字壓約 0.90cm；典型 3~4 字姓名逐位元不變。`FewDeadColumnGap` 0.1cm 未同步薦牌的 0.3cm。200DPI 回掃列距 0.495→0.584~0.635、下排起點 8.750→9.385；dotnet 335/143/74 綠，`DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow` 改寫成反向鎖 `DataCard_ThreePlusDead_KeepsBaseFontSize_EvenWhenOverflowing` + 新增 `DataCard_1and2Dead_StillShrinkToFitWindow_MatrixDeliberatelyExempt`；待實體套印複驗。先前 2026-08-15 (右鍵兩張資料卡互斥停用〔§1 適用對象段、§6 enable 條件段、驗收 checklist 三處改寫〕：全普桌鎖「列印資料卡」、全非普桌鎖「列印普桌資料卡」、混選皆可；純前端引導，後端 datacard/worshipcard 契約與批次一律不限 SignupType，列印預覽頁下拉不套。見 business-rules-implicit §16.2。先前 2026-08-14 (**資料卡補印堂號**〔新增「資料卡補印堂號」段〕：客訴「資料卡右邊的列印沒有印到堂號，參考一下薦牌」。**根因不在座標而在管線**——2026-07-03 依樣板量測判定「資料卡沒有堂號欄」把 `HallName` 從 `DataCardModel`／`DataCardData`／`ReportModelBuilders.DataCard`／`QuestPdfReportRenderer` **整條移除**，renderer 自然沒有任何一行畫它。修法是四層一起接回，版面比照薦牌：堂號拆兩半分列右側窗框內「故」字左右〔右＝First、左＝Second，直書右起〕，可用帶 4.494~5.7388〔下界＝往者矩陣上緣 `DeadTopRowY`，與往者共用同一個常數〕，左欄 15.9505／右欄 18.0055 @0.6cm 各自在「框內緣↔故字邊」空白帶置中。繪製刻意用 `DrawVerticalName` 直書而非薦牌的橫排換行，故不需要 `HallTopOf` 那個補償。**可轉移教訓：判定「這張表沒有這個欄位」時要「保留欄位只是不畫」，不要從 model 整條移除**——日後回加是跨 4 層的改動，且症狀會誤導人查座標。回歸鎖 `DataCard_HallName_*`／`DataCardHallNameTests`；dotnet test 515 綠。先前 2026-08-12 (§1／§6 新增入口說明：**新增報名表單的「列印資料卡」鈕改依報名類型自動挑卡**——普桌〔SignupType=4〕走 §6 普桌資料卡 `worshipcard`、其餘走 §1 資料卡 `datacard`，按鈕文字同步變「列印普桌資料卡」。與 §6「不限 SignupType」不衝突：那條講**使用者明示選擇**的入口〔右鍵／預覽頁〕不得被系統否決，這條講**系統代選**時要選對。⚠ 兩張卡紙張同為 21×14.8cm 但驅動 form 名不同〔「資料卡」／「普桌資料卡」〕，自動選紙不可互相替代。渲染器與座標完全未動。先前 2026-08-08 (**移除「列印薦牌（對位校正）」右鍵選單項**〔使用者要求：量測工具不該出現在客戶的日常操作面〕。**只拿掉 UI 入口，能力完整保留**——後端 `debugGrid`、`PrintService.printSingle(..., {debugGrid})`、`ReportApi.single(..., {debugGrid})` 與四道回歸鎖全部不動，要用就遠端直接打 `GET /api/v1/reports/tablet?signupId=&debugGrid=true`，或把選單項加回 `signup-list-page.ts`〔該處留了指回本段的註解〕。**可轉移教訓：「現場量測工具不能 dev-gate」講的是能不能在客戶機器上跑，不等於要不要放進客戶的 UI——能力留 API 層、入口需要時才開，兩件事分開處置。** 觸發時機是 08-06 客訴已結案〔根因為 2 位分支 `avail=6.31`，與量測基準無關〕，工具當下沒有現場需求撐住它佔一格選單。npm test 116 綠。先前 2026-08-06 (**客訴「往者壓到預印靈位」結案**：拿到客戶實印照片後逐像素比對，那筆**不是四位往生者走矩陣**，而是 **2 位往生者、每格用全形空格塞兩個人名**〔8／7 個字素〕走 2 位分支，根因就是該分支 `avail=6.31` 的遺留 bug，**與送印路徑無關**。用同一組資料重現，欄位配置與「鑾」壓「靈」的相對位置全部吻合。⚠️ **方法論教訓**：我一開始把照片讀成四位往生者——**「畫面上有幾個名字」不等於「資料填了幾格」**，從照片反推資料要先用**字級**判分支〔矩陣固定 0.6cm、1/2 位 0.8cm 起；本例量到 0.79cm 一眼排除矩陣〕。格線校正版仍有用但不再阻塞。同日先前 (「現場對位校正版」段追加**21 種情況的疊圖掃描結果**〔`ALL_CASES_overlay.pdf` 21 頁合併版 + 每種情況單張，皆在 reference/output/〕：客訴的四位重現不出來〔最壞 13.170、距真實「靈」上緣 13.373 還有 0.20cm〕，但 **2 位長名真的會壓字**〔12 字 −0.17、16 字 −0.50，根因即 `avail=6.31`，先前只是推算現在有回掃佐證〕；**最關鍵**：常見情況全擠在 13.14~13.34 這 0.2cm 帶內〔1 位 7 字 13.157／2 位 7 字 13.144／4~6 位 13.170／1 位 12 字 13.335〕，離邊界只剩 0.03~0.23cm ⇒ **整份下移約 0.2cm 就會同時全部壓字**，這正好解釋「算不出重疊卻實印壓到」，也把「先用格線版排除整份縮放／位移」從保險步驟升級為最可能的根因。同日先前新增「**現場對位校正版**」段：客訴「往生者四位時字壓到預印的靈位」，但依現行座標算 3+ 位矩陣下緣最遠只到 13.1946、離樣板量到的「靈」上緣 13.462 還有 0.27cm 餘裕〔`MatrixLayout` 保證不超框，回掃 13.144 印證〕→ **算出來的餘裕與實印矛盾，代表量測基準或送印路徑有問題**，不是調座標能解。把既有的 `debugGrid`（1cm 刻度格線）接出到現場：右鍵「列印薦牌（對位校正）」→ `GET /reports/tablet?signupId=&debugGrid=true`，印真實資料＋刻度尺，檔名帶 `-calibration`。⚠️ **與 debugOverlay 不同，debugGrid 刻意不做 Development 阻擋**——它要在客戶的 Windows 機器／實體牌位座上用。現場回報三項：相鄰刻度是否真 1.00cm〔先判斷有沒有被驅動縮放〕、「靈」字上緣落在第幾條線、牌位座視窗下緣落在第幾條線。回歸鎖 GenerateTabletHandlerTests／GET_tablet_debugGrid_returns_calibration_PDF／print.service.spec 兩案；dotnet 277/135/74 綠 + npm test 116 綠。**等現場回報後才動座標**。 先前 2026-08-04 (新增「造字＝Unicode 增補平面罕用字」段：客訴「舊系統造字印得出來、新系統只有收據與資料卡陽上正常」的根因是直書路徑逐 `char` 走訪把 surrogate pair 拆成孤兒碼位〔不是字型問題〕；VerticalText 改以字素為單位、SkiaSharp 垂直地址補缺字 fallback；含造字的實體樣張需重新複驗字級/位置。先前 2026-07-31 (列印通道改由 Electron 主行程送印：「列印流程」與「批次範圍列印」段更新〔原本的 dialog.showSaveDialog / PDF.js 規劃已不採用〕、「不做什麼」的 OS 列印一條補註記，細節分流到新 blueprint print-channel-electron.md。同日先前§1 資料卡客訴：往者 2 位時左右相反——DeadColumnsX tier≤2 分支對調兩欄 X，往者一 d[0] 改在右（中軸+0.05）、往者二 d[1] 改在左（中軸−0.05−fontCm），與薦牌 One 右／Two 左一致；整組中心 17.278、間隙 0.1cm、字級/Top/框/3+ 矩陣/1 位置中皆不動，回歸鎖 DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame 補 CenterX>RightX 斷言，Renderer 81 綠、待實體複驗)；先前 2026-07-29 (§收據郵寄封面補註記：Zipcode 來源 `Signups.MailZipcode` 文字快照曾因寫入端漏寫而空白〔renderer 無誤〕，已於後端修正並回填。先前 2026-07-28 批次列印改 job 模型：「批次範圍列印」流程改寫、新增「批次列印進度與取消」段〔三個批次入口顯示真實 i/N 進度 overlay、可取消、合併階段提示、2GB 規模上限〕。先前 2026-07-27 文牒客訴兩項：①往者/陽上「不管幾位字級都跟一位一樣」——改 VerticalText.MatrixLayout（同薦牌 07-17），字級固定 0.8cm、下排起點動態，撤掉 07-21 的 WithBottomGap＋固定列距（把 3 字名縮到 ≈0.50cm）②往者最左欄離左側預印字 0.5cm 是**間距**不是位移——撤掉 07-21 的 DeadShiftX=0.5（實際變 0.793cm），改絕對錨點 DeadLeftX=11.707（量測「鳴呼既追攀…」欄右緣 11.207+0.5），Base/Two 皆以自己的最左欄對齊；堂號 Second 同錨、First 維持相對 2.03753；200DPI 回掃最左欄墨跡 11.756／堂號 11.769、6 位滿版字高 0.685cm 未超框——回歸鎖 Text_NameFontSize_StaysAtBase_RegardlessOfNameCount／Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText，Infrastructure 112 綠、待實體複驗)；同日先前 (資料卡客訴二度回報「往者 1／2 位沒置中」：改依實際字級動態置中於框中軸 17.278（1 位 中軸−fontCm/2、2 位對稱分居留 0.1cm），撤掉固定左移 0.3cm 的 FewDeadShiftX〔固定位移救不了兩種組寬，1 位偏左 0.19／2 位偏右 0.18〕；200 DPI 回掃誤差 ≤0.012cm；框與 3+ 矩陣不動；slot-based 判定用 public PrintTemplateSelector.SlotTier——回歸鎖 DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame，Infrastructure 110 綠、待實體複驗)；先前 2026-07-21 (資料卡客訴三項：編號抬頭與號碼分開繪製、中間 0.3cm 空隙、不再用「.」（NumberTitle/Number 分兩欄）；往者字級改與薦牌一致（ChooseTablet 的 ParaFontSize tier + MatrixLayout 於窗框動態縮，取代寫死 0.6cm+固定列距 2.6）；窗框含整個框右移 0.8cm（FrameShiftX）＋預繳右移 1.5cm（Left 12.133→13.633）——回歸鎖 DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow 改用 MatrixLayout、DataCard_number_is_number_only_title_separate，280 單元測試綠、待實體複驗)；先前 2026-07-18 (普桌資料卡客訴：template 一樣要全印——WorshipCardRenderer.DrawTemplate 生產路徑畫葫蘆（重用 worship2.png 墨跡對墨跡縮放）＋右側標題＋簽名底線，白紙可印；生產字型渲染回掃逐項誤差 ≤0.013cm，內容座標不動，回歸鎖 WorshipCard_EmptyContent_StillPrintsTemplate；同日資料卡客訴改版：template 由程式全印——§1 DrawTemplate 畫標題/簽名底線/窗框/故靈位，白紙可印、內容座標不動、亡者矩陣硬邊界不變，回歸鎖 DataCard_EmptyContent_StillPrintsTemplate；同日文牒三項客訴：往生者沒印（根因＝模板選擇 count-based 誤實作，改 slot-based 對齊舊系統，薦牌同步修）＋地址置中預印「臺灣」正下方（Left 25.4/Top 4.9，三輪使用者回饋收斂）/加大 0.75cm/超長折兩欄（左欄接續）＋亡陽姓名 0.9cm 比地址大，371 測試綠、疊圖 PDF 待實體複驗；同日稍早收據第 1 頁座標依客戶樣張 reference/收據.jpg 校正：Name/Number/Prepay/年月日四項位移上下聯同步，待實體複驗；同日收據補第 2 頁郵寄封面（客訴沒印封面；Zipcode/Address/Name 16pt，空地址也輸出維持頁數）＋ Year 改民國年＋ Fee 千分位 N0 ＋ Prepay 改「預繳至X年Y」；資料卡/文牒 Address 改文牒地址（先前誤用郵寄地址，舊系統兩報表皆取 Text*）；同日普桌/普桌資料卡解鎖：移除 SignupType=4 限制（單筆 422 與批次過濾皆撤回），對齊舊系統選什麼印什麼——客訴右鍵選項被鎖；先前 2026-07-04 新增 §6 普桌資料卡 worshipcard：全新報表、A5 橫預印卡紙、葫蘆內普桌 6 變體縮小版墨跡仿射映射＋右側 Phone/Remark 套印、限 type-4、debugOverlay 支援，疊圖目視 OK 待實體驗收；普桌列印修正完成：One/Two/Three 丟字修復 + 6 變體各自座標 + 每格 5 字縮字 + 同欄上下排全形空格，340 測試綠；先前稽核：丟字範圍精確化為 One/Two/Three 變體、6 變體座標缺口量化、客戶樣張 reference/普桌.jpg 確認 RDLC 排版即客戶要求＋新增「每格容納 5 個字」需求；薦牌實體對位使用者確認 OK 結案；先前：記錄開發用列印位置檢視工具的手動產出 PDF 慣例：一律輸出到 reference/output/，用 CEREMONY_PDF_DUMP + dotnet test filter，暫時測試檔案用完即刪；先前新增 GET /reports/tablet/sample：5 亡者+5 陽上固定樣本 PDF，免 signupId，供列印位置檢視工具直接測試 Base 變體；2026-07-05 薦牌 OneOne 變體 Number/陽上/亡者 Y 座標修正 2cm Margin 偏移；debugOverlay 改用 page.Background()；亡者中心線置中)))))))))))
---

## 背景與動機

舊系統有 **19 個 RDLC 模板** 涵蓋 5 種報表，加上 PDF 合併（PDFsharp）、垂直地址圖片（GDI+ DrawText）、堂號拆分、避 4 顯示等複雜邏輯。

> ✅ **技術選型決策定案（2026-05-27 PoC 結論）：走 QuestPDF 路徑**
>
> ### 決策歷程
> - **v1（2026-05-26）**：規劃 QuestPDF 重畫所有 19 個模板（664 行 [printing-reports-positions.md](printing-reports-positions.md) 規範完成）
> - **v2（2026-05-27 上午）**：客戶提出「如果可行，可直接 copy 舊 RDLC 使用」，啟動 PoC
> - **v3（2026-05-27 下午）PoC 結論**：RDLC 重用**不可行**，定案 QuestPDF；已 ship `GET /api/v1/reports/datacard`（第一個 PoC endpoint）
>
> ### PoC 評估結果
>
> | 項目 | RDLC 重用 | QuestPDF 重畫（本系統採用） |
> |---|---|---|
> | **.NET 10 套件可用性** | ❌ `AspNetCore.Reporting` 2.1.0 在 .NET 10 載入時 throw `FileNotFoundException: System.Security.Permissions`（依賴 .NET Framework GDI+） | ✅ `QuestPDF` 2026.5.0 跨平台 .NET 10 native |
> | **授權成本** | ❌ AspNetCore.Reporting 商用 $500-2000/yr (per trial) | ✅ Community License 免費（寺方營收 < $1M USD/yr 適用） |
> | **跨平台** | ❌ 多數套件 Windows only | ✅ macOS / Linux / Windows / Docker 全跑 |
> | **字型相依** | ❌ 需在部署機安裝標楷體 + 修改 RDLC XML | ⚠️ 同樣需在部署機有標楷體；但無需改 XML（純 C# code） |
> | **位置精度** | 保留原 RDLC 1:1 | ✅ QuestPDF 支援 cm 單位 + TranslateX/Y 絕對定位，1:1 對位 |
> | **dashed line 支援** | RDLC 內建 | ✅ QuestPDF 2026 收回 SkiaSharp 公開 Canvas API，改用 `SkiaImageHelpers.DashedLine` 自繪虛線 PNG 再 embed（2026-05-29 解決） |
> | **維護性** | XML 編輯（停產的 ReportBuilder） | ✅ C# code review、版控、單元測試 |
> | **PoC 實證** | 無法 build | ✅ `/api/v1/reports/datacard` 已 ship，產 34KB PDF 含真實資料 |
>
> ### 採用範圍
>
> - **19 個 RDLC 模板全部用 QuestPDF 重畫**
> - 座標 / 字級 / 變體選擇仍以 [printing-reports-positions.md](printing-reports-positions.md) 為 ground truth（雙路徑共用設計，現實際走 QuestPDF）
> - 首個 PoC：`tmpDataCard.rdlc` → `Ceremony.Infrastructure.Reporting.DataCardRenderer`（已 ship）
> - 後續 18 個（Receipt / 9 Tablet 變體 / 2 Text 變體 / 6 Worship 變體）逐個實作；變體選擇邏輯 ([SignupForm.cs:1148-1696](../../reference/old/Ceremony/SignupForm.cs#L1148)) 用 Domain Service 實現
>
> ### 已知 trade-off / TODO
>
> - ~~**Dashed line**：QuestPDF 2026 不直接支援；目前 PoC 用 solid~~ ✅ **已解決（2026-05-29）**：`SkiaImageHelpers.DashedLine` 產虛線 PNG 再 embed（見「列印資料套入」段）
> - **印表機實機對位**：需客戶在預印格式紙上實際列印 1 張薦牌做最終驗收（PoC 已產出 PDF，可印；deferred 等客戶提供印表機環境）
> - **效能**：QuestPDF 渲染 1 頁 ~50-200ms，可接受；大批次合併 PDF（如報名清單列印）用 `PdfMerger` 或同 QuestPDF

## 列印資料套入（**2026-05-29 完成 4 項 + 關鍵 bug 修正**）

「列印資料還沒套入」的根因其實是一個 QuestPDF bug（見下方），順帶完成 4 項版面精修。

### 🐛 關鍵 bug：QuestPDF `.Height()` + 預設 line-height 靜默裁字

5 個 renderer 原本用 QuestPDF `.Height()` 把每個 text box 夾成 RDLC 的精確高度；但 QuestPDF 預設 line-height ≈ 1.2–1.5× 字級**超過**那些貼緊的高度，QuestPDF 遇放不下的文字會**靜默裁切 / 丟棄**（不報錯）。結果 Number、所有 label（亡者:/陽上:/地址:/電話:）、phone、prepay、簽名 label 等**沒印出**（pdftotext 驗證修正前 ~17 欄位只有 4 個有渲染）。

**修正（5 個 renderer 全改）**：
- 不再用 `.Height()` 夾文字；VerticalAlign=Middle/Bottom 改用 **translate Y offset** 模擬
- 每個 text span 設 `.LineHeight(1f)`
- 修正後全欄位正確渲染（pdftotext + pdftoppm 影像雙重驗證）

> 詳見 [gotchas.md](../gotchas.md)「QuestPDF `.Height()` + 預設 line-height」條。**新做任何精確套印的 text，一律 `LineHeight(1f)` + translate 控高，不用 `.Height()` 夾。**

### 完成的 4 項

1. **worship2.png 背景嵌入**（WorshipRenderer）：worship2.png copy 到 `Ceremony.Infrastructure/Reporting/Assets/worship2.png` 設 `EmbeddedResource`，載一次當底層繪製（Top 0.26141 Left 0.42 W 20.04729 H 28.88438 cm，FitProportional）；Worship Number 改置中（TextAlign center）且不再被裁。
2. **Tablet 9 變體座標**（TabletRenderer）：依 `TabletTemplate` 切換；座標由 9 個 `tmpTablet*.rdlc` XML **權威抽出**（含 Tablix→cell→Rectangle 巢狀絕對座標計算）；`tmpTabletOneOne` 用 Page Top/Bottom margin 2cm；DeadName 字級來自 `ParaFontSize`。
3. **Text 2 變體 + PhotoAddress 垂直地址**（TextRenderer）：依 `TextTemplate`（Base / Two）切換；DeadName 座標取自 `tmpText.rdlc` / `tmpTextTwo.rdlc` 的 Rectangle2（絕對 = Rect 原點 + 相對）。PhotoAddress 改為真正的 **25×605px 垂直地址 PNG**，由新 `SkiaImageHelpers.VerticalAddress` 產生（1:1 移植舊 [Commons/Library.cs:34-124](../../reference/old/Ceremony/Commons/Library.cs#L34-L124) System.Drawing → SkiaSharp）：中文直排、`[a-zA-Z0-9\-\(\)]` 旋轉 90°；嵌入 Top 4.1 Left 25.4 W 0.66 H 16.8 FitProportional。
4. **DataCard 虛線**（DataCardRenderer）：虛線（Line2）改為真虛線 PNG（新 `SkiaImageHelpers.DashedLine`，先前因 QuestPDF 2026 收回 SkiaSharp Canvas API 而以 solid 替代）；實線簽名線（Line1）不變。

### SkiaSharp 採用（補 QuestPDF 缺口）

QuestPDF 2026 收回公開 SkiaSharp `Canvas` API，像素級自繪（旋轉文字、虛線）改走新 helper `Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs`（`VerticalAddress` + `DashedLine`，SkiaSharp 3.119.4 早已被引用）產 PNG 再 embed。**取代了原本「QuestPDF 直接畫垂直文字、虛線」的規劃**（見下方「技術選型」表已更新）。

### 座標抽取方法（authoritative）

variant-specific 座標**以 RDLC XML 為唯一權威**逐張抽出，含 Tablix → cell → Rectangle 的巢狀「絕對座標 = 父原點 + 相對位移」計算，非目測。

### 字型註冊（**2026-05-29 修正：必須顯式註冊，否則 silently fallback**）

QuestPDF **與** SkiaSharp **都**需要標楷體。**關鍵踩雷**：renderer 用 `FontFamily("BiauKai")`，但 macOS 的 BiauKai.ttc 內部家族名其實是「標楷體-繁 / BiauKaiTC」，並非 "BiauKai" → SkiaSharp 找不到 → **silently fallback 到 PingFang TC**（`pdffonts` 實測）。PingFang 字寬與標楷體不同，導致薦牌/文牒直書字寬、文字尺寸、位置全跑掉（這就是「薦牌尺寸有問題」真因，**非座標錯**——座標經 RDLC 逐一比對皆正確）。

**修正**：新增 [ReportFonts.cs](../../backend/src/Ceremony.Infrastructure/Reporting/ReportFonts.cs)，啟動時（`AddCeremonyInfrastructure`）以 `FontManager.RegisterFontWithCustomName("BiauKai", stream)` 把 OS 的標楷體檔註冊成自訂家族名 "BiauKai"，所有 renderer 即穩定解析。字型來源依序：
1. 環境變數 `CEREMONY_KAI_FONT`（部署明確指定，最高優先）
2. Windows `C:\Windows\Fonts\kaiu.ttf`（DFKai-SB 內建）
3. macOS `BiauKai.ttc`（on-demand asset，glob AssetsV2）
4. Linux TW-Kai（全字庫正楷體，開源可散布）
找不到 → 印警告（**不 silently fallback**，對齊「禁止 fallback」條款）。**部署機仍必須安裝/打包標楷體**（Windows 內建即可；Linux/容器需 TW-Kai 或 `CEREMONY_KAI_FONT`）。

> ⚠️ **直書姓名不可靠窄欄自動換行**：薦牌姓名欄寬≈字級，換成真標楷體（全形字寬≈1em≈欄寬）後 QuestPDF 因「單字放不下」**靜默丟字**（整欄消失）。TabletRenderer 已改為**顯式每字一行**（`StackVertical`，\n 分隔、不約束寬度）。**Worship（普桌）已於 2026-07-04 套用同一修正（連同 6 變體各自座標，見下）。**

### 「造字」＝ Unicode 增補平面罕用字（**2026-08-04 修正**）

客訴「舊系統的造字印得出來，新系統只有收據、資料卡陽上正常，其他都亂碼」。**不是字型問題，是逐字拆字的直書排版把字拆壞了。**

- **這些字是什麼**：不是 Big5 造字區（PUA）。實查 dev DB，`Signups.Name` 7 筆、`Believers.DeadNameOne` 7 筆含 **CJK Ext-B（U+20000 以上）** 罕用字（`𡍼`／`𤆬`／`𣸸`／`𥰁`…），PUA 區 **0 筆**。這種字在 `nvarchar` 佔 **兩個 UTF-16 code unit（surrogate pair）**。
- **壞在哪**：`VerticalText.Stack` 的 `foreach (var ch in text)` 會在 surrogate pair 中間插 `\n`，兩半各自變成無效碼位；`GroupFontPt` / `MatrixLayout` 的 `name.Length` 把一個字算成兩列，連帶把整組字級縮錯；`SkiaImageHelpers.VerticalAddress` 的 `text[i]` 同一個病。
- **為什麼只有收據與資料卡陽上倖存**：那兩處是**唯一整串交給 QuestPDF 橫書輸出**的欄位，字沒被拆，缺字時 Skia 還會自動 fallback（實測收據 PDF 內 `家歷` 用 BiauKai、`𡍼` 用 PingFangTC）。報表沒有「壞的」與「好的」之分，只有「逐字拆」與「不拆」之分。
- **修正**：`VerticalText` 新增 `Elements()` / `ElementCount()`（text element／字素），`Stack` / `GroupFontPt` / `MatrixLayout` / `SkiaImageHelpers.VerticalAddress` / `AddressColumns` / `ReceiptRenderer.CoverAddressLineCount` 全改以字素為單位。**本層之後不得再出現 `foreach (var ch in ...)` 或姓名的 `.Length`。**
- **Skia 那條另需缺字 fallback**：`canvas.DrawText` 用單一 typeface、**完全沒有 fallback**，標楷體沒有的字會整字畫不出來（留空白，比豆腐更難察覺）。已加 `SKFontManager.Default.MatchCharacter` 逐字素補字型；**行高／步進／字級一律沿用標楷體 metrics**，fallback 只換字形不換版面，故地址欄位不位移。
- **驗證**：`pdftotext` 產出不得含 U+FFFD 且必須找得到該字（薦牌／文牒／資料卡三張實測 0 個 U+FFFD）；垂直地址 PNG 以像素掃描確認該字有墨。回歸鎖見 `RendererSmokeTests` 造字段（7 條）。
- **連帶**：修正後含造字的姓名列數變少 → **字級會變大、下排起點會變**（`MatrixLayout`）。這批座標屬 [printing-reports-positions.md](printing-reports-positions.md) 的零容忍範圍，**含造字的實體樣張需重新複驗**。

### 薦牌字型/直書/重疊修正驗證（2026-05-29）

**字型 + 直書（第一輪）**：dev real DB `GET /reports/tablet`（1 亡 1 陽 OneOne）：
- `pdffonts`：PingFangTC-Semibold（fallback）→ **BiauKaiHK-Regular（標楷體）**
- 影像：姓名整欄消失（只剩編號）→「往/生/甲」「陽/上/一」正確直書、位置對齊 RDLC

**多名重疊（第二輪，回應「往生/陽上重疊」）**：以測試 harness 渲染 9 變體 × 多字姓名（3 字）目視：
- **判斷名字數量**：`PrintTemplateSelector.ChooseTablet` 與舊 [SignupForm.cs PrintTablet:1148](../../reference/old/Ceremony/SignupForm.cs#L1148) 連續填值情境一致；**Base 版面只有 5 亡 + 5 陽格**（RDLC 無第 6 格 → 第 6 個名字不印，**與舊系統一致**，非 bug）
- **文字大小**：ParaFontSize（亡者 >7 字→0.6cm 否則 0.8cm）與舊一致；陽上字級依變體 0.6/0.8cm 對齊 RDLC
  - **字長以「真實字數」計（排除半/全形空格，`PrintTemplateSelector.RealCharCount`）**：使用者在姓名中間刻意輸入的排版間隙不計入 >7 字門檻（直書渲染仍保留間隙）。**刻意偏離 legacy**（舊 `Trim().Length` 計入中間空格）；詳見 [business-rules-implicit.md](../business-rules-implicit.md) 薦牌字級段與 [gotchas.md](../gotchas.md)「姓名中間空格」
- **文字位置**：與 RDLC 絕對座標一致
- **重疊真因**：RDLC 次要格 `CanGrow=true`，名目格高很矮但實際會長到「下一格之前」。可用高度應取**到下一格的列距**，不是名目格高：往生上排(Top7.5825)→下排(Top9.4464) 列距 **1.8639cm**；陽上上排(Top14.00389)→下排(Top15.44174) 列距 **1.43785cm**
- **修正（兩段）**：
  1. 直書改**整組統一字級縮字**（見下「字級策略修正」）；縮字級不壓行高 → 字不互疊
  2. **可用高度改用「列距」而非名目格高**（第二輪，回應「字體大小」）：先前用名目格高（往生 1.5875）會把 3 字往生名過度縮小；改用列距 1.8639 後，**3 字往生名（0.6×3=1.8<1.8639）維持舊系統 0.6cm 不縮**、且不溢出。陽上列距 1.43785 較窄，3 字陽上仍會略縮（無法避免，舊版同樣擠）
- 影像驗證（2d4l/4d4l/3d3l）：往生名**全部回到 0.6cm 原字級且不重疊**；陽上次要欄略縮但分開不疊；主姓名維持原字級

**文牒往生/陽上重疊（第三輪，回應「文牒往生者重疊」）**：TextRenderer 先前**未**套用直書/縮字修正（仍 width-wrap）→ 同類重疊。
- **數量判斷**：`ChooseText` 與舊 [SignupForm.cs PrintText:1335](../../reference/old/Ceremony/SignupForm.cs#L1335) 一致（恰 2 亡→tmpTextTwo，否則 tmpText）
- **文字大小**：舊 PrintText **無 ParaFontSize**，亡/陽固定 0.8cm（RDLC）→ 與新版一致
- **修正**：抽共用 [`VerticalText`](../../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs)（`Stack` + `GroupFontPt` + `Avail`），薦牌/文牒共用；文牒亡者矩陣列距 **2.06375cm**、陽上 **1.98436cm**

**字級策略修正（第四輪，回應「文字變有大有小」）**：逐格各縮 → 同張字有大有小（主欄大次要小），使用者要**一致字級**。
- 改 `GroupFontPt`：**整組（所有往生 / 所有陽上 各一組）統一字級** = min(舊字級, 每格「可用高/字數」) → **全組同大小**、最擠的也塞得下、不重疊；不需要時 = 舊字級
- 影像驗證：文牒 5 亡 → 5 個往生**同大小**且不疊（之前主欄較大）；文牒/薦牌 3 亡 3 陽 → 全 0.8/0.6 不縮；薦牌 4 亡 4 陽 → 往生同大小、陽上整組同縮不疊
- 往生與陽上是**兩組各自統一**（對齊舊系統 ParaFontSize 只管往生、陽上另有固定字級）
- 影像驗證（文牒 3d3l/5d2l/2d2l + 薦牌 3d3l/4d4l 回歸）：皆不重疊，且僅在「正下方有名字」時才縮字

### 測試

`backend/tests/Ceremony.Infrastructure.Tests/Reporting/RendererSmokeTests.cs` — 9 Tablet 變體 + 2 Text 變體 + DataCard/Receipt/Worship + `VerticalText.Stack`（直書）+ `VerticalText.GroupFontPt`（整組統一字級，4 case）helper + `debugGrid` 校正格線 等；Infrastructure 全套 **69 綠**。

### 文牒 2 位往生者置中於堂號中軸（2026-08-17）

客訴（附截圖 [reference/文牒.png](../../reference/文牒.png)）：「文牒往生者 2 位時，名字要往右一點，可以在兩邊堂號的置中位置」。

**根因是下面 07-27 那輪的兩個決定疊起來**：Two 變體的最左欄被硬錨到 `DeadLeftX`（「離左側預印字 0.5cm」的錨點），而它兩欄的相對距只有 RDLC 的 1.16299cm——比 Base 三欄的 2×0.91251 窄。結果整組墨跡帶 11.707~13.670、中心 **12.6885**，比堂號中軸 **13.0258** 偏左 0.337cm。

關鍵查證：**只有 Two 是離群值**。Base 1 位（主欄）中心 13.020、Base 3~6 位（三欄）13.0195，與堂號中軸只差 0.006cm ⇒ 客戶要的置中**本來就是既有設計**，這輪是把 Two 拉回同一條線，**Base 完全不動**。

**改法**：`TextRenderer` 新增 `HallFontCm`（0.6）／`HallCenterX = (HallSecondX + HallFirstX + HallFontCm)/2`／`DeadTwoColOffset`（1.16299），移除常數 `DeadTwoRightX`，改為 helper `DeadTwoColumnsX(fontCm)` = 中軸 − (欄距 + 字寬)/2。0.8cm 時 Left 由 11.707/12.870 變成 **12.04427/13.20726**；Top、字級、`MatrixLayout` 呼叫、欄高皆不動。堂號中軸與字數無關——它是**橫排**欄位、`SplitHallName` 每格只給 1~2 字，2 字在 0.7cm 欄內換行成上下兩列，墨跡寬恆為 0.6cm。

**依實際字級回推、不寫死位移量**：呼叫排在 `MatrixLayout` 算完字級之後，對齊 [gotchas](../gotchas.md)「套印置中不可用固定位移量，必須中軸 − 組寬/2」那條（＝資料卡 2026-07-27「1／2 位沒置中」二度客訴的結論），與 `DataCardRenderer.DeadColumnsX` 同一套做法。

⚠️ **副作用（刻意）**：Two 變體最左欄離預印字自 0.5cm 變成 **0.837cm**。0.5cm 是「不要壓到預印字」的**下界不是等式**，往右移是遠離它，**不是**退回 07-21 被推翻的 `DeadShiftX`；`DeadLeftX` 本身未動（Base 三欄與堂號左字仍靠它）。右緣 14.007 < Base 最右欄 14.332 < 硬界限 14.5。

200 DPI 回掃驗證：`text_debug_overlay_two.pdf` 往者墨跡 12.103~13.919（中心 **13.011**）、`text_debug_overlay_six.pdf` Base 三欄 11.760~14.249（中心 **13.005**）、堂號「堂」「甲」純黑墨跡 11.773~12.230／13.868~14.211（中心 **12.992**；「甲」字身窄造成的字型側距差，非版面誤差）——三者落差 ≤0.02cm。dotnet **335/144/74 綠**；回歸鎖 `Text_TwoDeadNames_AreCenteredBetweenHallNames`（0.8/0.7/0.6 三種字級都必須置中＝**反鎖**「寫死位移量」的實作，並一併鎖住 Base 同軸）。**待客戶實體套印複驗。**

**同輪一併補上：堂號 ≥2 字格上移 0.2cm**（`TextRenderer.HallTopOf`）—— 這是薦牌 2026-08-08 修過、文牒漏掉的**同一個 bug**，兩張報表的堂號格**完全同型**（0.7×1.3825cm、0.6cm 字、橫排 + `vMiddle`）。根因同：0.6cm 字塞 0.7cm 欄寬 → 第 2 字被 QuestPDF 換行往下長，但 `vMiddle` 只用單字高算位移（`top + (height − fontCm)/2`）→ 整塊重心下沉；這同時是**偏離 RDLC**，RDLC 的 `VerticalAlign=Middle` 是把換行後的整塊置中。實際 Top（含 `DeadShiftY`）：單字格 **2.6**、≥2 字格 **2.4**；逐格獨立判斷、以**字素**計。

⚠️ 補償量沿用薦牌那個**客戶實體套印認可過的 0.2cm**，不是幾何全補的 0.3cm（(n−1)×0.6/2）—— 格子同型時，客戶眼睛看過的值比自己新算一個安全，也讓兩張報表行為一致（回歸鎖直接斷言兩者補償量相等）。沿用薦牌的已知不足：3 字以上（整串進 First）也只補 0.2。

截圖那筆客戶資料正是 4 字堂號「江蘇阜寧」（每格 2 字）。回掃 `text_hallname_4chars.pdf`：兩格**各確實印出 2 列**（「窄欄靜默丟字」的高風險形狀，此前文牒零覆蓋——既有測試只用單字「甲」「堂」，與薦牌 08-08 發現的情況一模一樣），墨跡塊中心 3.591 → **3.391**（正好上移 0.2），距預印格中心 3.291 尚餘 0.1。回歸鎖 `Text_HallName_MultiCharCell_ShiftsUp`。dotnet **335/145/74 綠**。**待客戶實體套印複驗。**

### 文牒兩項客訴修正（2026-07-27）

客訴：「1. 陽上跟往者不管幾位，字體大小都跟一位一樣　2. 往者要跟左邊文牒本來的文字距離 0.5 公分，堂號也是同樣對齊」。

1. **字級不隨人數縮小** — 根因是 2026-07-21 那輪引進的「固定列距 + `WithBottomGap` 補全形空格 + `GroupFontPt` 以**列距**當可用高」：同欄上下排都有名字時可用高被限在列距（往者 2.06375cm／陽上 1.98436cm），3 字名 +1 列間距＝4 列 → 整組縮到 ≈0.50cm，人一多字就明顯變小。改用 [`VerticalText.MatrixLayout`](../../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs)（**與薦牌 2026-07-17 同一套做法**）：字級以 `NameBaseFontCm`＝0.8cm 起算，**下排起點動態＝「上排（有下排配對者）最長字數 + 1 個字高間距」**，只有「整欄鏈」超出**整欄高**（往者 10.50374／陽上 6.72806cm）才整組等比縮。3 字名整欄鏈只要 7 × 0.8 = 5.6cm，兩個框都綽綽有餘 → **1~6 位一律 0.8cm**，上下姓名間距仍恰好一個字高（語意不變，只是改由 offset 而非補空格達成）。副作用：下排不再是固定 Top（往者 5.72264／陽上 17.25916）。
2. **「距離 0.5 公分」是間距、不是位移** — 07-21 把同一句客訴實作成 `DeadShiftX = 0.5`（整組**右移** 0.5cm）。RDLC 原座標下往者最左欄離左側預印字本來就有 0.293cm → 右移後實際間距 **0.793cm**，所以客戶再度回報（踩雷詳見 [gotchas](../gotchas.md)）。改成**絕對錨點**：量測 `reference/template/文牒.jpg`（2866×2023px ↔ 36.5×26.2cm，姓名帶 y 3.6~14cm 逐欄墨跡掃描）得往者左側最近的預印字欄「鳴呼既追攀之無從…」x **10.558~11.207cm** → `DeadLeftX = 11.207 + 0.5 = 11.707cm`。**Base / Two 兩變體都以「自己的最左欄」對齊此錨點**（Base 原 11.50、Two 原 11.85），欄與欄的相對距離維持 RDLC 原值。
3. **堂號「同樣對齊」**：`HallNameSecond`（左字）左緣對齊同一個 `DeadLeftX`，`HallNameFirst`（右字）維持 RDLC 相對距 2.03753cm → 13.744。縱向 `DeadShiftY=0.5` 與陽上 `LivingShift` 1cm 皆不動。

200 DPI 回掃驗證（`text_debug_overlay_six.pdf`）：預印欄墨跡右緣 **11.198**（與量測 11.207 吻合）／最左往者欄墨跡 **11.756**（框 11.707 + 字身邊距）／堂號「堂」**11.769**（與往者差 0.013cm）；Two 變體最左欄同為 11.756；6 位滿版字高 **0.685cm**（＝0.8cm 字級的墨跡高）、上下排間隔 ~1 個字高、未超出方框。回歸鎖 `Text_NameFontSize_StaysAtBase_RegardlessOfNameCount`、`Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText`；`CEREMONY_PDF_DUMP` 另落地 `text_debug_overlay_six.pdf`／`text_debug_overlay_two.pdf`。**待客戶實體套印複驗。**

### 文牒三項客訴修正（2026-07-18）

客訴：「文牒往生者的部分沒有印出來；地址右移 0.4cm、字體加大；陽上跟往生者名字也加大，要比地址大」。

1. **往生者沒印出來（根因）**：[PrintTemplateSelector](../../backend/src/Ceremony.Domain/Services/PrintTemplateSelector.cs) 的 `ChooseText`/`ChooseTablet` 曾誤實作成 **count-based**（`Count(IsPresent)==2` → Two），但舊系統是 **slot-based**（「只有 2 位」＝ slot 2 有值且 slot 3~6 全空，不看 slot 1、不數總數；SignupForm.cs:1164/1190/1350）。名字填在後面欄位（空洞資料，如只填第 3、4 格）時被誤判 2 位 → 選 Two 變體 → Two 變體只畫 slot 1/2 → **往生者整組消失**。修正：抽 `SlotTier` 逐槽判定（1＝slot1 有且後全空；2＝slot2 有且後全空；其餘 fallback），文牒/薦牌同步修（薦牌同款潛在雷）；緊湊資料（無空洞）行為不變。回歸鎖：`PrintTemplateSelectorTests` slot-based 區塊 5 case。
2. **地址印在預印「臺灣」正下方＋加大**：三輪定位收斂——首輪依客訴右移 0.4cm（Left 25.8），二輪「蓋到臺灣」下移（Top 4.1 → **4.9**；「臺灣」PPM 逐像素量測 y 3.30~4.64cm，下緣 +0.26cm），三輪「向左移 0.4 在臺灣兩字下」移回 Left **25.4**（「臺灣」x 25.51~26.04 中心 25.775，帶 25.4~26.15 恰好水平置中；該欄 4.7cm 以下至頁底全空）；嵌入帶 W 0.66 → **0.75cm**、H 16.8 → **18.13cm**；`SkiaImageHelpers.VerticalAddress` canvas 25×605/字級 25px → **27×653/字級 27px**（整張 ×27/25 等比 → 每字約 0.75cm，原 0.66cm；容量維持 ~23 字——曾只放大字級不放大高度，24 字長地址尾端被裁）。四輪追加**兩欄折行**：超過單欄 ~23 字時平均拆兩欄（右欄先讀、多的字給右欄），canvas 63px／帶 1.75cm 往左擴、右欄固定「臺灣」正下方；回歸鎖 `Skia_VerticalAddress_LongAddress_WrapsToSecondColumnOnLeft`。
3. **亡/陽姓名加大且比地址大**：`TextRenderer.NameBaseFontCm` 0.8 → **0.9cm**（起始基準，縮字邏輯不變；上限受欄距 0.91251cm 制約）。0.9 > 0.75 滿足「姓名比地址大」；姓名擁擠被 GroupFontPt 縮小時例外（版面物理限制，同 2026-07-02 修正的既有結論）。

檢視 PDF（`reference/output/`，樣板疊圖）：`text_review_3d3l_overlay.pdf`（3 亡 3 陽常見情境）、`text_review_2d_overlay.pdf`（恰 2 亡 Two 變體）、`text_review_holes_overlay.pdf`（只填第 3、4 格——修正前整組消失的重現資料）、`text_review_longaddr_overlay.pdf`（24 字長地址容量驗證）。**待客戶實體套印複驗。**

### 文牒兩項客戶回饋修正（2026-07-02，源自 `reference/文牒問題.pdf` 手寫註記）

客戶提供一張舊系統實際列印的文牒樣張（郵撥類報名，「郵1」= `NumberTitle=郵` + 編號 1，非另一種列印模板；見下方「編號欄」考據），上面手寫兩處修正意見：

1. **地址要再黑一點**：[SkiaImageHelpers.VerticalAddress](../../backend/src/Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs)（垂直地址 25×605px PNG）原用 `IsAntialias=true`；在這麼窄的欄位、這麼小的點陣尺寸下，抗鋸齒邊緣的半透明灰階像素佔比偏高，肉眼看起來偏灰而非純黑。**修正**：改 `SKFont.Edging=SKFontEdging.Alias` + `IsAntialias=false`（與同檔案 `DashedLine` 既有的做法一致），有畫到的像素一律純黑（alpha=255 時 RGB=0,0,0）。回歸鎖：`Skia_VerticalAddress_NoAntiAliasedGrayEdges`（掃描每個像素驗證無灰階邊）。
2. **往生（DeadName）姓名字級要跟陽上（LivingName）一樣大，但不能因此重疊，且不能靠縮小陽上來湊**：`TextRenderer` 「往生」「陽上」兩組**各自獨立**呼叫 `VerticalText.GroupFontPt`（共用同一 0.8cm 基準），各自都是「自己那組不重疊」的安全上限。姓名字數不多的常見情境（如該 PDF 樣張：2 位往生、3 位陽上）兩組本來就都不需縮字，**自然一樣大**，不需要額外邏輯。
   - **曾經走過的彎路（已撤回）**：一度加了 `VerticalText.Harmonize(a, b) = Math.Min(a, b)`，兩組算完各自安全上限後取交集套用到兩組，想讓「兩組視覺一致」。但真的拿一筆往生超過 3 位、且有名字帶開頭全形空格的 dev DB 真實資料（`987F3061-...`，5 位往生）測過後發現：這種資料往生會被自己的次要格擠到需要縮到 ~0.516cm，Harmonize 會把陽上（原本可以維持 0.8cm 的「黃清霞」）也一起拖小到 0.516cm——客戶明確反映**不要縮小陽上**，要的是「盡量放大往生」而非「必要時犧牲陽上」。
   - **數學上的硬限制**：往生次要格（Two/Three）可用高度＝列距（如 tmpText 為 2.06375cm），當名字字數（含刻意保留的開頭全形空格）撐到 4 行以上時，該格能用的字級上限就是「列距 ÷ 行數」，物理上不可能再放大而不疊到下一格（Four/Five）。這種擁擠情境下往生就是會比陽上小，這是版面空間不夠、不是程式邏輯錯誤，**不能靠犧牲陽上換取兩組一致**。
   - **最終定案**：往生／陽上維持各自獨立計算，不跨組對齊。名字不多時自然一樣大（滿足客戶原始訴求）；名字擁擠到需要縮小時，只縮往生自己，陽上不受影響。回歸鎖：`Text_DeadAndLivingFontSizes_MatchWhenNeitherNeedsShrinking`（取自該 PDF 樣張的真實姓名/地址）+ `Text_DeadNameShrinks_WithoutDraggingDownLivingName`（驗證往生縮字不影響陽上）。已用 `pdftoppm` 影像驗證：常見情境兩組字級一致、地址列印純黑；擁擠情境（dev DB 真實 5 位往生）往生縮小但陽上維持 0.8cm。

> **「郵1」考據**：舊系統 `SignupType` 共 5 類（1=No、2=寺、3=觀、4=普、**5=郵＝郵撥**），列印 Number 欄為 `NumberTitle+號`（見下方「報表『編號欄』字串格式」段），故「郵1」= 郵撥類第 1 號，用同一套 `tmpText`/`tmpTextTwo` 模板列印，**不是**額外的郵寄專用列印格式（已查證舊 19 個 RDLC 無第三種文牒變體）。

### 薦牌實體對位（2026-07-02 發現，2026-07-03～07-05 多輪修正，**✅ 2026-07-04 使用者確認 OK，結案**）

跟上面文牒的同一個蔡家測試資料，但這次客戶反映的是**薦牌**（[TabletRenderer](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)）：實際列印紙條插入蓮花瓶牌位座後，文字位置對不準視窗（跑到視窗外、蓋到雕花邊框）。

排查已排除三種常見成因：座標對照 `tmpTablet.rdlc` XML 逐一核對 1:1 吻合、實際跑 `TabletRenderer` 轉圖檢視文字不重疊不超出頁面邊界、`GroupFontPt` 的全形空格修正（見上方「文牒兩項客戶回饋修正」#2 同源 helper）本來就已套用在薦牌。判斷是「RDLC 校準當年的牌位座實體尺寸」與「客戶現有牌位座」不一致——這是**紙條 vs 實體外殼視窗的對位問題**，原本判斷光看 PDF 無法反推正確修正量。

**已做**：`TabletRenderer.Render(data, debugGrid: true)` 疊 1cm 刻度格線的診斷版本（不進生產路徑），供印出後插入實體牌位座量測。回歸鎖 `Tablet_DebugGrid_ForRealComplaintScenario_DumpsCalibrationPdf`。

**2026-07-03 用 `debugOverlay` 樣板照片量測，修正了一個確定的 bug**：疊上 `reference/template/薦牌.jpg`（200 DPI）後用像素分析量出雕花窗框內緣 Y 範圍 6.2294~16.0782cm。發現 Base/UnderscoreOne/UnderscoreTwo 變體主欄（One，無第 6 位搭配時）原本可用高度 `deadFull=11.0331cm` 從 top=7.5825 算到 18.6156cm，比窗框內緣底部多出約 2.5cm——14 字以上長名字會被印到窗框外。已改為量測值 `deadFull=8.4957`，回歸鎖 `Tablet_Base_LongDeadName_StaysWithinMeasuredWindow`。這個修正是「從量測值直接反推」，不是憑空猜測，但**樣板照片是否等於客戶目前實際使用的牌位座仍未確認**，所以仍歸類為部分修正而非結案。

**2026-07-05 使用者確認/微調**：
- 亡者（3 位以上變體，Base/UnderscoreOne/UnderscoreTwo）的「1 中間上、2 右邊上、3 左邊上、4 右邊下、5 左邊下、6 中間下」排法——使用者確認**現況已經是這樣，不用改**（One/Two 等其他變體維持原本的簡單高欄排版，不套用這個矩陣）
- 陽上排法——使用者要求**維持參照舊系統（RDLC）排法**，不重新設計成跟亡者一樣工整的中間/左/右對稱座標（目前 `DrawLivingNames` 各變體的 Left 座標，例如 Base 分支 `l[4] Left=0.13528` 跟 `l[1] Left=0.83528` 不對稱，是 RDLC 原始值，非 bug，不動）
- **Number 位置**：左上角原點往下、往右各移 0.1cm（`0.0, 0.0` → `0.1, 0.1`），純位置微調，不影響字級/字型

**2026-07-05 追加：使用者反映「薦牌亡者的列印沒有很正」，追查後發現並修正兩個確定的邊界問題**（用 `debugOverlay` 疊圖 + 像素量測比對，不是憑感覺）：
- **Two/TwoOne/TwoTwo 變體（恰好 2 位亡者）**：次要欄位（Two，d[1]）原 RDLC 值 `Left=4.2`，跟樣板量測窗框內緣左界 `4.191cm` 幾乎貼齊（實測渲染墨色起點只有約 0.06cm 淨空），肉眼看起來壓在雕花邊框上。改為 `Left=4.34`（4.191+0.15 安全邊界），跟主欄 One（`Left=5.3`）之間仍留有間距不會互撞
- **Base/UnderscoreOne/UnderscoreTwo 變體（3 位以上亡者）**：次要欄位（Three/Five，d[2]/d[4]）原 RDLC 值 `Left=4.0`，比窗框內緣左界（4.191cm）**還要更偏左**——比 Two 變體的問題更嚴重。用 3 位亡者實測（`蔡氏三`）確認文字整個印到雕花邊框外面。改為 `Left=4.25`（剛好清邊框，留約 0.06cm 淨空）。**已知取捨**：受窗框寬度物理限制（扣掉安全邊界後，剩餘寬度不夠同時容納「不縮字的中間欄」+「不貼邊框的左欄」），無法像 Two 變體一樣留到 0.15cm 邊界，只能做到剛好清邊框；使用者已確認接受這個取捨（極端情況：中間欄與左欄同時用滿版基礎字級、皆未觸發縮字時，理論上仍有極小機率互相貼近，但已比修正前直接印出邊框外好很多）
- 回歸鎖：現有 `Tablet_DebugGrid_ForRealComplaintScenario_DumpsCalibrationPdf`（Two 變體場景）新增疊圖產出 `tablet_alignment_complaint_overlay.pdf`；新增 `Tablet_Base_ThreeDeadNames_DumpsThreeColumnOverlay`（Base 變體 3 位亡者疊圖，`tablet_base_three_dead_overlay.pdf`）
- PDF 存於 `reference/output/{tablet_two_variant_overlay,tablet_base_three_dead_overlay}.pdf`

**2026-07-05 再追加：改用「故／靈位」字符中心線為排版基準，取代逐一微調的固定座標**。使用者給出明確規則：亡者排版以樣板紙預印的「故」「靈位」兩組靜態字的**字符中心線**為準——1 位亡者完全置中在中心線上；2 位時分居中心線左右；3 位以上時沿用既有 2×3 矩陣（1st 中間上、2nd 右邊上、3rd 左邊上、4th 右邊下、5th 左邊下、6th 中間下），中間欄置中在中心線上。

- **量測中心線**：用像素分析抓「故」與「靈位」兩組字的 bounding box 中心，分別為 5.6769cm / 5.696cm（幾乎重合，取平均 `DeadCenterX = 5.685`）；這個值也跟窗框內緣量測寬度的幾何中心（`(4.191+7.163)/2=5.677cm`）幾乎一致，互相印證量測無誤——另外把這條中心線疊回**原始樣板照片**（無任何渲染文字）核對，精確貫穿「故」與「靈位」視覺中心。
- **改成動態算位置**：這是這輪最大的方法論改變——之前所有變體的欄位 X 座標都是編譯期常數（不管字級縮多小，位置固定），這次改成**先算好 `GroupFontPt` 共用字級，再用字級動態算置中位置**（`Left = DeadCenterX − fontCm/2` 這類公式），因為要置中的是「實際渲染寬度」，縮字後如果位置不跟著變就會偏一邊。三種情境都改寫：
  - 1 位（One/OneOne/OneTwo）：`Left = DeadCenterX − fontCm/2`，完全置中
  - 2 位（Two/TwoOne/TwoTwo）：以 `DeadColumnGap=0.1cm` 對稱分居中心線左右（One 右、Two 左），取代前一輪用固定值 `Left=4.34` 硬修
  - 3+ 位（Base/UnderscoreOne/UnderscoreTwo）：中間欄置中、左右欄各以 `DeadColumnGap` 對稱分居兩側，取代前一輪用固定值 `Left=4.25` 硬修——這個新算法在字級縮到最小的極端情況下自動有更多邊框淨空（不像前一輪的固定值只精確涵蓋單一測試案例），一併解決了 Base 變體「剛好清邊框」的取捨疑慮
- 回歸測試新增 `Tablet_OneDeadName_DumpsCenteredOverlay`（1 位亡者置中疊圖）；`Tablet_DebugGrid_ForRealComplaintScenario_DumpsCalibrationPdf`／`Tablet_Base_ThreeDeadNames_DumpsThreeColumnOverlay` 同步驗證新算法。PDF 存於 `reference/output/tablet_one_dead_centered_overlay.pdf` 等
- `dotnet test` 314 個測試全數通過

**2026-07-05 再追加、後又修正：1 位亡者的垂直位置**。使用者指出「只有一位時，亡者位置沒在故靈位正中間」——當時把它理解成「整體垂直置中在故～靈位的空隙裡」，改成 `topY = 故下緣 + (空隙高度 − 實際文字高度) / 2`。使用者驗收後糾正：**「還是不對，要在故的正下方」**——「正中間」指的是水平方向在中心線上，不是把文字整塊漂浮置中在故跟靈位中間的空白處；垂直方向應該緊接在「故」正下方起排。改回 `topY = DeadGapTop`（故下緣 Y=7.5946cm，跟改版前的舊值 `7.5825`幾乎相同，等於保留原本的垂直起點、只套用水平置中）。`GroupFontPt` 的 avail 仍保留收緊到「故～靈位空隙 5.8674cm − 0.1 安全邊界」，避免長名字縮字上限跟實測空隙脫節（這部分改動是對的，沒有被這次糾正推翻）。**只有 1 位亡者這個情境需要水平置中**——2 位與 3+ 位矩陣都是明確的「上排/下排」列位，維持故下緣起排不變。

**✅ 結案（2026-07-04）**：使用者確認薦牌目前列印結果 OK。先前「樣板照片是否 100% 對應客戶實際牌位座」的疑慮由使用者驗收解除，不再需要 debugGrid 刻度回報。`debugGrid` / `debugOverlay` 工具保留（dev-only），日後客戶更換牌位座樣式或再出現對位客訴時，依同一套「疊圖量測 → 修正 → 實體驗收」流程處理。

**🔁 2026-08-06 重啟**：客訴「往生者四位時，字壓到預印的『靈位』」。這一次**不能**再靠樣板照片量測解決——見下方「現場對位校正版」。

### 現場對位校正版（debugGrid 接出到現場，2026-08-06）

**為什麼要重做這個工具**：客訴「四位往生者的字壓到預印的靈位」，但依現行座標算，四位那條路徑（3+ 位 2×3 矩陣）的文字下緣**最遠只到 13.1946cm**，離樣板照片量到的「靈」字上緣 13.462cm 還有 0.27cm 餘裕——`VerticalText.MatrixLayout` 保證「上排 + 1 格間距 + 下排」不超過方框，回掃 `tablet_base_long_dead_name.pdf` 實測墨跡止於 13.144 也印證了這點。**算得出來的餘裕與實印結果矛盾，代表量測基準本身（或送印路徑）有問題，不是座標值調一調就好**。所以先把刻度尺印在同一張紙上、插進實體牌位座，用回報的刻度反推真正的可用區。

- **入口（⚠️ 2026-08-08 起改為僅 API）**：走 `GET /api/v1/reports/tablet?signupId=...&debugGrid=true`，印的是**那一筆真實資料** + 1cm 桃紅刻度格線（`TabletRenderer.DrawCalibrationGrid`，橫向 0~11、縱向 0~25 各一條並標數字）。檔名帶 `-calibration` 尾綴，好與正式版並排比對。
  - **原本的右鍵選單項「列印薦牌（對位校正）」已移除**（2026-08-08，使用者要求）：**它是量測工具不是報表，不該出現在客戶的選單裡**——客戶看到一個印出滿版桃紅格線的「列印」選項只會困惑或誤按，而右鍵選單是報名維護的日常操作面。08-06 那次客訴的根因（2 位分支 `avail=6.31`）已結案且**與量測基準無關**，這個工具當下沒有現場需求撐住它佔一格選單。
  - **能力完整保留、只拿掉 UI 入口**：後端 `debugGrid` 參數、`PrintService.printSingle(type, id, { debugGrid })`、`ReportApi.single(..., { debugGrid })` 與四道回歸鎖全部不動。下次再遇到「算不出重疊卻實印壓字」時的兩條路：①遠端協助直接打上面那個 URL；②把選單項加回 `signup-list-page.ts`（該處留有指回本段的註解，加回來就是一個 `ContextMenuItem`，`onClick` 呼叫 `print.printSingle('tablet', id, { debugGrid: true })`）。
  - **教訓**：「現場量測工具不能 dev-gate」（下一條）解決的是**能不能在客戶機器上跑**，不等於**要不要放進客戶的日常 UI**。這兩件事分開處置：能力留在 API 層（隨時可用），入口只在需要時才開。
- **⚠️ 與 `debugOverlay` 的關鍵差異：`debugGrid` 不做 `Development` 阻擋，生產環境也能印。** 它是**現場量測工具**，必須在客戶的 Windows 機器、實體薦牌紙、實體牌位座上使用；擋在 Development 等於這個工具不存在。`debugOverlay`（疊樣板掃描照）維持 dev-only 不變。
- **不進批次列印**：一次印一張就夠，批次只會浪費紙。
- **給現場的量測步驟（回報這三項）**：
  1. 用尺量**相鄰兩條刻度線**在實體紙上的距離是不是 1.00cm。**這一項要先做**——不是 1.00cm 就代表整份 PDF 被驅動縮放（自訂表單尺寸 ≠ 11.5×25.5cm → fit-to-printable-area），那要先修送印端，座標一個都不用動（見 [gotchas.md](../gotchas.md)「改列印通道會靜默作廢整份座標表」）
  2. 預印「靈」字**上緣**落在第幾條線、離該線幾 mm
  3. 牌位座插進去後，**可見視窗下緣**落在第幾條線（可能比「靈」字更早擋住——若是這一項，那從樣板照片永遠量不到）
- **接線**：`ReportsController.Tablet` → `GenerateTabletHandler.HandleAsync(..., debugGrid)` → `IReportRenderer.RenderTablet(model, debugOverlay, debugGrid)` → `TabletRenderer.Render(data, debugGrid)`（renderer 這一層 07-03 就有了，只是一直沒有現場入口）。前端 `PrintService.printSingle(type, id, { debugGrid })` 組 query；`reportType` 仍傳 `'tablet'`，紙張 SSoT 與 `X-Report-Page-Size` 才會照薦牌走——**校正版若用錯紙張，量出來的刻度就沒有意義**。
- **回歸鎖**：`GenerateTabletHandlerTests`（debugGrid 有傳到 renderer、檔名帶 `-calibration`）、`GET_tablet_debugGrid_returns_calibration_PDF`（格線版位元組數必須大於正式版，相等就代表參數沒接到）、`print.service.spec.ts` 兩案（Electron query 組法 + 瀏覽器 HttpParams）。

#### 同日追加：用 `debugOverlay` 掃過 21 種情況（結論：**紙面上四位不會壓到，但 2 位長名真的會**）

在請現場印格線版之前，先用既有的樣板疊圖把各種人數 × 名字長度掃一遍。變體與字級一律走生產路徑（`PrintTemplateSelector.ChooseTablet`）決定，不手動指定。樣張在 `reference/output/`：`ALL_CASES_overlay.pdf`（21 頁合併版，一次翻完）、`ALL_CASES_overlay_grid.pdf`（同上再加 1cm 刻度）、以及每種情況的 `case_*_{overlay,grid,plain}.pdf` 單張。

200DPI 回掃 `plain` 版量往者墨跡下緣，對照**真實**「靈」字上緣 **13.373**（＝樣板量測 13.462 − 照片紙外留白 0.089，見下段）：

| 情況 | 變體 / 字級 | 往者墨跡下緣 | 距「靈」 |
|---|---|---|---|
| 1 位 3 字 | One 0.8cm | 9.957 | 3.42 |
| 1 位 7 字 | One 0.8cm | 13.157 | 0.22 |
| 1 位 8 字 | One 0.5cm | 11.544 | 1.83 |
| **1 位 12 字** | One 0.5cm | **13.335** | **⚠️ 0.04** |
| 2 位 3 字 | Two 0.8cm | 9.944 | 3.43 |
| 2 位 7 字 | Two 0.8cm | 13.144 | 0.23 |
| 2 位 8 字 | Two 0.5cm | 11.532 | 1.84 |
| **2 位 12 字** | Two 0.5cm | **13.538** | **❌ 壓字 0.17** |
| **2 位 16 字** | Two 0.5cm | **13.868** | **❌ 壓字 0.50** |
| 3 位 6 字 | Base 0.6cm | 11.366 | 2.01 |
| 4 位 6 字 | Base 0.6cm | 13.157 | 0.22 |
| 4 位（右欄 4+1+4 頂滿方框） | Base 0.6cm | 13.170 | 0.20 |
| 5 位 4 字 / 6 位 4 字 / 6 位 8 字 | Base 0.6cm | 13.170 | 0.20 |

陽上全部情況（1 位長名／2 位長名／6 位）墨跡下緣最大 **19.456**，離預印「拜薦」上緣 20.49 還有 1cm 以上，**安全**。

> 🛑 **下面第 1、3 點的推論在同日拿到客戶實印照片後被推翻**（第 2 點成立且正是根因）：客訴那筆**不是四位往生者走矩陣**，而是 **2 位往生者、每格用全形空格塞兩個人名**走 2 位分支——也就是第 2 點那個 `avail=6.31` 的 bug。掃描表本身的數據仍然正確，只是「四位」這個前提是誤讀。結案見下一段。

**三個結論**：

1. ~~**客訴的四位重現不出來**——最壞情況也停在 13.170、還差 0.20cm。⇒ 問題在紙面之外（實體牌位座視窗，或送印端把整份縮放／位移）。~~（**已推翻**：客訴根本不走矩陣那條路徑）
2. **但 2 位長名是真的會壓字**（12 字起，16 字達 0.50cm），根因就是 §3 記的 `avail=6.31`。這是獨立於客訴的既有 bug，之前只是推算，現在有回掃佐證。
3. **常見情況全部擠在 13.14~13.34 這 0.2cm 帶內**（1 位 7 字 13.157、2 位 7 字 13.144、4 位 13.170、5/6 位 13.170、1 位 12 字 13.335），離真實邊界只剩 0.03~0.23cm。~~這使「先用格線版排除整份縮放／位移」升級為最可能的根因。~~（**已推翻**：根因是第 2 點。但這個觀察本身仍有價值——它說明**餘裕普遍很薄**，所以修正時把三種排法收斂到同一條有實務背書的下界，而不是各自微調。）

#### ✅ 結案（同日，拿到客戶實印照片後）

客戶提供實印照片後逐像素比對，**根因確定就是上面第 2 點的 2 位 `avail=6.31`**，與送印路徑無關：

- 客訴那筆**不是四位往生者**，而是 **2 位往生者、每一格用全形空格把兩個人名塞成上下兩段**——`往生者一`＝「施　棟　施郭秀鑾」（8 個字素）、`往生者二`＝「施裕源　施林鳳」（7 個字素）。用同一組資料跑我們的 renderer，欄位配置、空格位置、「鑾」壓在「靈」上的相對位置**全部吻合**（樣張 `reference/output/cust_E_two_slots_with_space_overlay.pdf`）。
- 8 字素 × (6.31/8) 剛好吃滿錯誤的可用高 → 下緣 13.89（回掃 13.818），壓進「靈位」0.43cm。**使用者最初那句「一行 8 個字以上會超出」精準命中門檻。**
- **為什麼我一開始判斷成四位**：照片上看到四個人名，就假設是四位往生者走 3+ 位矩陣。**「畫面上有幾個名字」不等於「資料填了幾格」**——使用者用全形空格在一格裡排兩個人，是這個領域的實際用法（也正是使用者一開始說的「上下名字加空格」）。從照片反推資料時，要先用**字級**判斷走哪條分支（矩陣固定 0.6cm、1/2 位 0.8cm 起）：本例量到 0.79cm，一眼就能排除矩陣。
- 修正見 [printing-reports-positions.md §3](printing-reports-positions.md) 2026-08-06 第三輪條目。修正後同一筆資料下緣 **13.132**（原 13.818）。
- **格線校正版仍然有用但不再是阻塞**：它現在的用途是確認送印端沒有整份縮放／位移（第 3 點指出餘裕普遍只有 0.2cm 左右，值得一次量清楚）。

**⚠️ 但這一輪疊圖也抓到一個真的量測基準錯誤**：`reference/template/薦牌.jpg` 是 907×2023px @200DPI ＝ **11.519 × 25.692cm**，比實體紙 11.5×25.5cm **高出 0.192cm**——因為照片包含紙張外的留白。紙緣線實測在 **y = 7px = 0.089cm**（該列 880/907 都是暗像素），左緣在 x ≈ 3px = 0.038cm；以「紙上緣 0.089 + 25.5cm」推得紙下緣落在 y=2015px、離照片底 2023px 差 8px，以「紙左緣 0.038 + 11.5cm」推得紙右緣 x=909px、比照片寬 907px 多 2px（右側被裁）——四個邊互相吻合，這個判讀是自洽的。

**後果**：§3 所有「從樣板照片量到」的 Y 座標都是**照片座標**，比真實紙張座標大 **0.089cm**（X 大 0.038cm）。也就是「靈」字上緣在實體紙上其實是 **13.373**（不是 13.462），四位的真實餘裕是 **0.18cm** 而非文件以為的 0.27cm。疊圖之所以量到 13.373 而不是 13.462，是因為 `FitUnproportionally()` 把 25.692cm 的照片拉伸填進 25.5cm 的頁面，剛好近似抵掉了這個偏差——**等於這個 bug 一直被疊圖工具遮住**。

**⚠️ 不可以直接把全部 Y 減 0.089**：歷次實體套印客訴微調（07-21 編號下移 0.1／07-31 往者左移 0.05 等）是**在有這個偏差的情況下**憑實印回饋調出來的，已經吸收掉一部分。要動基準必須跟現場刻度回報一起重算，不能兩邊各減一次。

### 套印 vs 白紙自印（**權威分法，2026-09-02 釐清**）

六份報表分成性質完全不同的兩類，而這件事決定「樣板疊圖要怎麼讀」與「縮放偏掉有多嚴重」。

| 報表 | 性質 | 依據 |
|---|---|---|
| **薦牌** | **套印**：紙上已有預印牌位雕花，我們只印文字 | `TabletRenderer` 只畫編號／往者／陽上／堂號，不畫任何框線 |
| **文牒** | **套印** | `TextRenderer`「往者最左欄離左側**預印字** 0.5cm」（`DeadLeftX`）、「印在**預印**『臺灣』二字正下方」 |
| **收據** | **套印**（本體與信封封面都是） | `ReceiptRenderer`「對齊右邊大德＝下移到信封**預印**『大德　法啟』那一列」、「距**預印**『郵』字 0.5cm」 |
| **資料卡** | **白紙自印** | `DataCardRenderer.DrawTemplate` 自己畫欄位標題（陽上／地址／電話／備註／確認無誤請簽名）、簽名底線、窗框矩形、「故」「靈位」 |
| **普桌** | **白紙自印** | `WorshipRenderer` 把 `worship2.png` 全頁紋飾當背景畫出來。**兩種紙**（v2.7.3）：`worship` 10.5×15 單張、`worshipa4` A4 給驅動 4 合 1，見 [get-reports-worshipa4.md](api-endpoints/get-reports-worshipa4.md) |
| **普桌資料卡** | **白紙自印** | `WorshipCardRenderer` 開頭明寫「**白紙即可列印，不依賴預印卡紙**」；自己畫葫蘆線稿＋右側標題＋簽名底線 |

**為什麼這個分法重要（兩個直接後果）**：

1. **樣板疊圖的讀法不同。** 套印那三張，`reference/template/` 的掃描件是**對位目標**——黑字沒落在灰色格線裡就是錯。
   白紙那三張，掃描件只是當初訂座標用的**設計參考**，我們自己會把框畫出來 ⇒
   **黑灰有位移不是錯誤**，去「修」它反而是製造 bug。`Ceremony.PrintSim` 每次執行都會把這一句印出來
   （`Composite.HowToRead`），就是為了防這個誤讀。
2. **縮放偏掉的嚴重度不同。** 白紙那三張全部一起縮，紙上沒有東西要對齊，容忍度確實高；
   套印那三張只要縮放不是 100%，墨就一定離開預印格線。
   ⚠️ **B9 第一輪把「文牒／收據」判成容忍度高，是建立在錯誤前提上的**（見
   [print-channel-electron.md](print-channel-electron.md) 2026-08-29 段的更正）。

⚠️ **普桌是六張裡唯一沒有樣板掃描件的**（`reference/template/` 與 `Assets/DebugTemplates/` 都沒有），
所以它也沒有 `debugOverlay`。它是白紙自印，本來就不需要對位——但要注意這代表它的座標**沒有掃描件可回掃驗證**。

### 開發用列印位置檢視工具（樣板疊圖，2026-07-03）

在 `debugGrid`（格線）之外，新增另一種對位輔助：把 `reference/template/` 底下的實體樣板掃描照（文牒.jpg / 資料卡.jpg / 薦牌.jpg，200 DPI）疊在產出 PDF 的文字層底下，讓開發人員直接肉眼比對欄位是否落在樣板框線/欄位內，比純格線更直覺。

- **觸發**：既有 3 個 GET endpoint 加 `debugOverlay` query 參數 —
  `GET /api/v1/reports/{datacard,tablet,text}?signupId=...&debugOverlay=true`。普桌本身已有真背景圖故不適用；收據**當時**沒有樣板圖，後來補上（本體 2026-07-21 `receipt-template.jpg`、郵寄封面 2026-07-28 `receipt-cover-template.png`），但收據的 `debugOverlay` 只走 `ReceiptRenderer.Render(data, debugOverlay: true)`＋測試 dump，沒有加 endpoint。
- **環境限制**：僅 `ASPNETCORE_ENVIRONMENT=Development` 可用；其他環境一律回 404（不是 403，避免洩漏功能存在），見 [ReportsController](../../backend/src/Ceremony.Api/Controllers/ReportsController.cs)。
- **實作**：比照 [WorshipRenderer](../../backend/src/Ceremony.Infrastructure/Reporting/WorshipRenderer.cs) 既有的 `EmbeddedResource + LoadBackground()` 手法，樣板照複製進 `Reporting/Assets/DebugTemplates/`（英文檔名，中文檔名做 EmbeddedResource 邏輯名稱有建置風險）；`DataCardRenderer` / `TextRenderer` / `TabletRenderer` 的 `Render(...)` 各加 `bool debugOverlay = false`，預設 `false` 不影響生產路徑。`TabletTemplate.OneOne`（頁面有 2cm 上下 margin）疊圖需對齊內容區高度，其餘變體對齊整張頁面——跟既有 `debugGrid` 一樣可以同時開啟。
- **已知限制（重要，不要誤用）**：掃描樣板尺寸跟 RDLC 座標換算出的頁面尺寸有小誤差（例如文牒頁 36.5×26.2cm，掃描圖換算約 36.4×25.7cm），資料卡樣板另有 EXIF 側拍需轉正。這個工具**只能做粗略肉眼比對**，不能取代 [printing-reports-positions.md](printing-reports-positions.md) 的 RDLC ground truth、`debugGrid` 實體校正、或下面「本輪仍未做」列的 `±0.05cm CI 座標量測自動化`（規劃中，尚未實作）。
- **回歸測試**：`RendererSmokeTests.cs` 的 `DataCard_DebugOverlay_DumpsCalibrationPdf` / `Text_DebugOverlay_DumpsCalibrationPdf` / `Tablet_DebugOverlay_DumpsCalibrationPdf`。
- **⚠️ 手動產出 PDF 供肉眼檢視時，固定輸出到 `reference/output/`（CRITICAL，勿忘）**：這個資料夾已整個列在 `.gitignore`（`reference/`），不會誤入 repo，且既有大量疊圖 PDF 都放在這裡（如 `tablet_current_base_overlay.pdf`、`datacard_five_living_wrapped_overlay.pdf`），維持慣例方便使用者一次找到所有檢視用 PDF。做法：`CEREMONY_PDF_DUMP=/Users/tim/agents/ceremony/reference/output dotnet test backend/tests/Ceremony.Infrastructure.Tests --filter "FullyQualifiedName~<TestName>"`（`RendererSmokeTests.cs` 底部的 `DumpIfRequested(pdf, "name.pdf")` 只在此環境變數有設值時才落地，CI 不設就不影響）。若沒有現成測試涵蓋要的資料組合（例如任意亡者/陽上人數排列），可在 `backend/tests/Ceremony.Infrastructure.Tests/Reporting/` 新增一個暫時測試檔案直接組 `TabletData`/`DataCardData`/`TextData` 呼叫對應 `Renderer.Render(data, debugOverlay: true)`，`dotnet test` 跑完＋確認 PDF 落地後**該暫時測試檔案要刪除**（不是長期回歸測試，只是產出工具，避免污染測試套件）。
- **附帶發現**：疊圖後可直接肉眼看到薦牌 Base/OneOne 變體的文字貼近甚至超出雕花窗框邊緣、資料卡的欄位標籤（陽上／地址／電話／備註）與樣板紙上已印的標籤重複繪製而略為錯位——與「薦牌實體對位開放問題」互相印證，兩者後續處理見下方對應段落。
- **✅ 2026-07-03 追加：`GET /api/v1/reports/tablet/sample`（5 位亡者 + 5 位陽上固定樣本，免 signupId）**——原本 `debugOverlay` 只加在既有 3 個 GET endpoint 上，仍要求 `signupId` 對應一筆真實 DB 報名資料；使用者要能直接輸出「5 位亡者 + 5 位陽上」的薦牌 PDF 做列印位置檢視，但 dev DB 不一定剛好有這種資料組合。新增 `GenerateTabletSampleHandler`（`Ceremony.Application.Reports`，不依賴 `ISignupRepository`）+ `ReportModelBuilders.TabletSample()`（固定假資料：亡者一~五、陽上一~五，經 `PrintTemplateSelector.ChooseTablet` 算出落在 `TabletTemplate.Base`——3+ 亡 3+ 陽的 fallback、也是排版最擁擠的 2×3 矩陣變體）。`ReportsController` 加 `[HttpGet("tablet/sample")]`，`debugOverlay` 預設 `false`、可搭配 `?debugOverlay=true` 疊樣板照片；同既有 debugOverlay 端點僅 `Development` 環境放行，其他環境 404。整合測試 `GET_tablet_sample_returns_5dead5living_PDF_in_development`；`dotnet test` 322 個測試全數通過；實機用 `pdftoppm` 轉圖確認 5 位亡者置中在「故／靈位」矩陣、5 位陽上落在陽上欄，樣板疊圖正確對齊。
- **✅ 2026-07-05 修正：`.FitArea()` 導致疊圖縮小、留白**——使用者反映「只有一位往生者的 template 引用有問題，似乎 template 變比較小，上方跟右方有一大片留白」。根因：三個 renderer 最初都用 `.Image(TemplateImage).FitArea()`（保留原圖比例、置中/靠邊留白），但樣板掃描照的實際比例（掃描誤差）跟我們假定的頁面／內容區 cm 比例對不上，尤其**薦牌 OneOne 變體**（內容區扣掉上下 2cm margin 後是 11.5×21.5cm，比例 1.87）跟樣板照片原生比例（11.52×25.69cm，比例 2.23）落差最大，疊圖因此明顯縮小、右側留白達寬度 16%。改用 `.FitUnproportionally()`（直接拉伸填滿容器，忽略原圖比例）——這個工具的用途本來就是「假設樣板照片＝我們的 cm 座標系統」去比對位置，容許非等比縮放反而更符合這個假設，比保留比例留白更正確。像素量測確認修正後三個 renderer 的疊圖都填滿容器寬高達 99.8%+ 以上（先前薦牌 OneOne 只有 83.7%）。三個 renderer 都受影響已一併修正（不只薦牌）。
- **✅ 2026-07-05 真正修正：改用 `page.Background()` 繞開 Margin 裁切，OneOne 疊圖終於蓋滿整張紙**——使用者追問「上下也（跟）右有留白，再確認一下」，且明確指出「那不是正常的留白」，不接受「這是 QuestPDF 限制」的說法，並提示參考 3 位亡者（Base 變體，無 margin）的疊圖方式。重新檢討後發現關鍵：先前失敗的負值 `TranslateY(-2cm)` 是在 **`page.Content().Layers(...)`** 底下操作，這個座標系統本來就會被 `page.Margin(...)` 裁切；但 QuestPDF 另外提供 **`page.Background(...)`**，是畫在「整張實體紙」座標系統、完全不受 `page.Content()` 的 Margin 影響。把疊圖從 `page.Content()` 內的 `Layer` 改成 `page.Background().Image(TemplateImage).FitUnproportionally()`，並把 `layers.PrimaryLayer().Background("#FFFFFF")` 在 `debugOverlay=true` 時改用 `Colors.Transparent`（否則白底會蓋掉 Background 疊的樣板照片；PrimaryLayer 仍要保留呼叫以維持 Layers 容器尺寸）。修正後像素量測確認 OneOne 疊圖四邊留白全部歸零（含上下 margin 區域），完整看到牌位圖案全貌，文字仍在 `page.Content()` 座標系統內、依然遵守 margin。回歸測試 `Tablet_DebugOverlay_DumpsCalibrationPdf(OneOne)` 通過（先前用負值位移的版本這裡會失敗）。**教訓**：先前「這是 QuestPDF 限制、不是 bug」的結論下得太早——只證明了「在 `page.Content()` 座標系統內」這條路走不通，沒有進一步排查 QuestPDF 是否有繞過 Margin 的其他 API；使用者不接受「限制」說法、要求再查，才找到 `page.Background()` 這個正確路徑。

- **✅ 2026-07-05 疊圖修好後，露出了一個更早就存在、被舊工具遮住的真實排版 bug**：使用者接著指出「留白可以了，但是 y 軸的位置不對，請參考三位亡者的 y 軸位置」，具體點名 Number、陽上、亡者三處。因為疊圖以前只顯示內容區（21.5cm）裁切後的畫面，OneOne 的文字位置錯誤剛好被裁掉的範圍「巧合遮住」；疊圖蓋滿整張紙後，錯位第一次真正被看見。用 cm 尺標疊在渲染結果上精確量測，確認根因：**Number（`Top=0.1`）、LivingNames「1 位陽上」分支（`Top=14.00389`，OneOne 與 TwoOne/UnderscoreOne 共用）、DeadNames「1 位亡者」分支（`DeadGapTop=7.5946`，OneOne 與 OneTwo/One 共用）這三處都是「多個變體共用同一個座標常數」，但只有 OneOne 有 2cm Page Margin**——`page.Content()` 的座標原點比真實頁面頂端低 2cm，所以只有 OneOne 印出來的實體位置會比共用同一個常數的其他變體（TwoOne/UnderscoreOne/OneTwo/One，這些都沒有 margin）低 2cm。實測驗證：LivingNames 修正前印在 true-page Y≈16.0cm，比樣板紙預印的「陽上」標籤（Y≈12.5~13.7cm）多空了快 2.3cm；Number 修正前印在 Y≈2.3cm，不是預期的頁面頂端附近。
  - **修法**：三處都加 `var marginCompensation = data.Template == TabletTemplate.OneOne ? 2.0 : 0.0;`，content-Y 一律減去這個補償值，讓 OneOne 印出來的實體頁面高度跟共用同一個座標常數的其他變體一致。
  - **關鍵技術發現**：原本擔心負值 `TranslateY`（例如 `0.1 - 2.0 = -1.9`）會像先前 debugOverlay 圖片疊圖那樣被 QuestPDF 整層裁掉——**但實測文字（`Text` fluent API）不會被裁掉**，只有先前疊圖用的 `Image` + `.FitUnproportionally()`/`.FitArea()` 那條路徑會被裁；`回歸測試（含檢查 PDF 位元組數變大的測試）全數通過證實這點。這代表 QuestPDF 對「超出 Margin 範圍的內容」是否裁切，**依內容類型而不是座標系統統一決定**，不能從一種元素的行為直接類推到另一種。
  - PDF 已更新至 `reference/output/`，`dotnet test` 314 個測試全數通過（無需新增測試，既有測試已能驗證內容真的畫出來）。

- **✅ 2026-07-28 追加：郵寄封面（收據第 2 頁）也能疊圖**——客戶提供實印信封回掃（`reference/template/收據封面.jpg`），先前封面頁完全沒有樣板可對位、只能憑座標推。作法與其他樣板不同的三點：
  - **不是整頁掃描**：只有信封本體那一塊（約頁面左上 21.2 × 9.8cm），所以**不能**像其他 renderer 拉滿整頁，要依量測的偏移／尺寸擺放（`ReceiptRenderer.CoverTemplate*`）。scale 與原點是拿「圖上本 renderer 印出來的三欄墨跡」對照同一筆資料新版 PDF 的實際墨跡解出來的：68.85 px/cm、原點 (0.05, −0.10)cm
  - **踩到兩個 QuestPDF `Image` 的雷（文字都不會中，只有圖片會）**：①位移為負 → **整張圖不畫**（不是只裁掉超出的部分）②容器寬度超出頁面（原圖 1458px＝21.18cm > A4 21cm）→ **同樣整張不畫**。兩者都在**資產端**解掉：裁成 1441×665 的灰階 PNG（上緣裁 7px＝0.10cm 讓 y0 落在 0、右緣裁到 20.93cm），改用正值位移；順帶檔案從 JPG 69KB → 灰階 PNG 81KB，可接受。**教訓補充**：07-05 已知「Image 會被 Margin 裁、文字不會」，這次多學到「不合法的位移／尺寸不是裁切而是靜默整張消失」，而且**沒有任何警告**，只能靠回掃像素確認圖真的畫出來了（PDF 位元組變大不代表畫得到——圖片一定會被嵌進檔案）
  - **回掃驗證（150DPI）**：新姓名墨跡 6.164~6.672cm、樣板預印「大德」6.181~6.655cm → **中心差 0.000cm、基線差 0.017cm**；樣張 `reference/output/receipt_cover_name_row_overlay.pdf`

### 資料卡改版（2026-07-03，用 `debugOverlay` 樣板量測發現版面結構落差後改版）

用 `debugOverlay` 疊 `reference/template/資料卡.jpg` 後，用 cm 格線 + 像素分析精確量出樣板實際版面，發現舊 25-TextBox 版面（1:1 還原 `tmpDataCard.rdlc`）跟樣板紙有結構性落差：**樣板 Y=0~2.85cm 完全空白，沒有「亡者」欄、也沒有堂號（HallName）欄**——樣板上第一個出現的欄位是「陽上：」（Top≈2.6924cm），跟舊程式碼畫在 Top=4.707cm 差了約 2cm；樣板右側印有一個跟薦牌同款的「故◯◯靈位」窗框圖案（量測內緣 Left=14.986~17.9705cm，「故」字下緣 Y=5.6388cm、「靈位」上緣 Y=11.4427cm）。

**使用者確認的改版方向**：
- Number（掛號）留左（沿用原座標，不受影響）
- 預繳（Prepay）留右（沿用原座標——原本以為會跟窗框重疊而縮窄，後來確認窗框 Top=4.40cm 起，跟預繳所在列（Top 0.776~1.667cm）不重疊，改回原寬度）
- ~~堂號（HallName）不印——已從 `DataCardData`/`DataCardModel`/`ReportModelBuilders.DataCard` 整條移除，不是保留欄位只是不畫~~ ⚠️ **已被 2026-08-14 客訴推翻，現況＝要印，見下方「資料卡補印堂號」**
- 亡者姓名改印進右側樣板窗框裡，比照 [TabletRenderer](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) 用 `VerticalText.Stack` + `GroupFontPt` 直書堆疊（見 `DataCardRenderer.DrawDeadNamesInWindow`）：多位亡者以「、」串接成一欄，縮字塞進窗框缺口（量測高度 5.8039cm，扣 0.3cm 安全邊界）
- 陽上／地址／電話／備註／簽名：陽上整段（含 2 排）依樣板量到的 Top≈2.69cm 上移（其餘列距不變）；地址/電話/備註/簽名原本座標跟樣板量測值已經很接近（誤差 <0.35cm），沿用不動
- 原本分隔「亡者」跟「陽上」的虛線（Line2）已移除——樣板該位置本來就沒有印線，亡者欄拿掉後這條線也失去意義

**2026-07-03 追加：拿掉重複標題**（⚠️ **已被 2026-07-18 client 要求推翻，見 §1 客訴改版**——template 改由程式全印，標題/底線/窗框以樣板量測座標重新畫回 `DrawTemplate`；本段保留供追溯當時決策）。疊圖後發現「陽上：」「地址：」「電話：」「備註：」「確認無誤請簽名：」樣板紙本身就已經預印這些欄位標題（跟簽名底線），程式又在幾乎同一位置重畫一次同樣的文字，肉眼看起來是淡淡的疊字/雙重印。使用者確認樣板已有標題，**程式不再印任何標題文字，只印欄位內容**（Left 座標維持在標題右側原本留給內容的位置不變）：拿掉 5 個標題 `DrawText` 呼叫、拿掉整個 `Line1`（簽名底線，樣板已印）；連帶清掉這之後就沒人用的 `DrawLine` method 與 `DrawText` 的 `vAlign`/`VerticalAlign` 參數（原本只有簽名標題那行用 `Bottom`，拿掉後全部呼叫都是預設 `Top`，簡化掉未使用的分支）。

**回歸測試**：`DataCard_MultipleDeadNames_StayWithinMeasuredWindow`（4 位亡者串接縮字仍需留在窗框內）、`DataCard_DebugOverlay_DumpsCalibrationPdf`。

**跟薦牌不同的地方**：資料卡是平面 A5 紙，不像薦牌要塞進實體 3D 牌位座——這裡的座標修正可以直接照樣板照片量測值定案，不需要像薦牌那樣等實機插入測試。

### 資料卡補印堂號（2026-08-14 客訴）

客訴：「資料卡列印 右邊的列印沒有印到堂號　參考一下薦牌的列印方式」。

**根因不在座標，在管線**：2026-07-03 那次改版依樣板量測判定「資料卡印刷紙張沒有堂號欄」，把 `HallName` **整條移除**——`DataCardModel` / `DataCardData` / `ReportModelBuilders.DataCard` / `QuestPdfReportRenderer.RenderDataCard` 全部沒有這個欄位，`DataCardRenderer` 自然也沒有任何一行畫它。薦牌與文牒則一直都有（`SignupReportContext.SplitHallName(s.HallName)` → 兩個 `DrawText`）。修法是把四層一起接回來，不是調座標。

**版面（使用者選定）**：比照薦牌——堂號拆兩半、**分列右側窗框內「故」字的左右兩側**（右＝`First`、左＝`Second`，直書右起故右邊先讀）。資料卡窗框頂（4.394）到「故」字頂（4.585）只有 0.19cm，塞不下堂號，「故」左右是唯一可行、也與薦牌／文牒視覺一致的位置。

座標（`DataCardRenderer`，全部具名常數，單位 cm；皆已含 `FrameShiftX = 0.8`）：

| 項目 | 值 | 說明 |
|---|---|---|
| 可用帶上緣 `HallBandTop` | 4.494 | 框頂 4.394 + 0.1 內留白 |
| 可用帶下緣 `HallBandBottom` | 5.7388 | ＝`DeadTopRowY`（往者矩陣上緣），**硬邊界** |
| 左欄（`Second`）X | 15.9505 @0.6cm | 在「框內緣 15.773 ↔『故』左緣 16.728」空白帶置中 |
| 右欄（`First`）X | 18.0055 @0.6cm | 在「『故』右緣 17.828 ↔ 框內緣 18.783」空白帶置中 |
| 字級 | 起點 0.6cm | 同薦牌／文牒；用 `GroupFontPt` 只縮不放大 |
| 垂直 | 每側各自置中於可用帶 | 左右字數可能不同（3 字／5 字以上整串進 `First`） |

`DeadTopRowY` 由堂號與往者矩陣**共用**（原本是 `DrawDeadNamesInWindow` 內的區域常數），避免「同語意散成多個常數、錯一個沒人發現」——這正是 2026-08-06 薦牌壓字客訴的根因型態。

**繪製手法刻意與薦牌不同**：薦牌堂號用橫排 `DrawText` + 窄欄自動換行擠出「一格兩字」，因此需要 `TabletRenderer.HallTopOf` 那個「≥2 字上移 0.2cm」的補償（`vMiddle` 只用單字高算置中，不知道實際渲染成兩列 → 重心下沉）。資料卡改用既有的 `DrawVerticalName`（`VerticalText.Stack` 每字一行、`LineHeight(1f)`），列數明確 → 直接以實際字數置中，1／2／3 字都自然正確，**不該再抄那個補償，也不要為了「跟薦牌統一」改回橫排**。

**碰撞複核**：堂號右欄（18.0055~18.6055）水平上會與 3+ 位往者矩陣右欄（17.735~18.335）及 1-2 位往者的動態欄位重疊，但垂直上堂號下緣 ≤ 5.7388 ＝往者上緣，不相撞（薦牌是同樣的安排：堂號下緣 7.69 vs 矩陣上緣 7.7946）。

**回歸鎖**：`DataCard_HallName_SitsBesideGuGlyphAndStaysAboveDeadNames`（2/4/3 字三種長度的落點與邊界）、`DataCard_HallName_IsActuallyDrawn`（真的畫出來 + 落地樣張）、`DataCardHallNameTests`（builder 套用與薦牌同一支 `SplitHallName`）。

**⚠️ 判讀樣張要看純列印版**（`datacard_hallname_*_plain.pdf`）：`debugOverlay` 疊的樣板照片是 `FrameShiftX` 右移 0.8cm **之前**的原位置，會出現兩層「故」與兩層框線，堂號左半看起來像壓在（樣板那層的）「故」上，實際沒有。

**可轉移教訓**：依樣板量測判定「這張表沒有這個欄位」時，**優先「保留欄位、只是不畫」，不要把欄位從 model 整條移除**。移除當下省下的是幾行程式碼，日後客訴要回頭加卻是跨 4 層（Model / DTO / Builder / Renderer）的改動，而且症狀（「沒印到」）會誤導人往座標方向查。已記入 [gotchas](../gotchas.md)。

**2026-07-04 使用者指定版面微調**：
- **陽上改 3 排 × 2 欄**（原本 2 排、欄寬過寬較擠）：`LivingNames[0]` 第一排；`[1]`／`[3]` 第二排前／後；`[2]`／`[4]` 第三排前／後。欄寬只留 6 字寬（`0.8cm × 6 = 4.8cm`，剛好夠不用更寬）；前欄 `Left=4.328`，後欄 `Left=9.986` 寬 `4.8` 結束於 `14.786`，跟右側樣板窗框（`Left=14.986` 起）留 0.2cm 不重疊；三排 `Top` 分別為 `2.690`／`3.643`／`4.596`（沿用原本 0.953cm 列距）
- **地址上移 1cm**（`6.753→5.753`），**寬度收到 10.4cm**（`4.328` 起算結束於 `14.728`，避開窗框），不設 `.Height()` 故文字過長會自動換行、不裁切
- **備註下移 0.5cm**（`9.602→10.102`），寬度同樣收到 10.4cm 避開窗框，可多行
- **亡者窗框內文字再靠右 0.3cm**（`DrawDeadNamesInWindow` 的 `columnLeft` 從 `15.985` 改 `15.985 + 0.3`），窗框內緣右界 `17.9705` 仍有 1.4cm+ 餘裕，不會超框
- 電話欄位使用者未要求調整，維持原座標不動
- 回歸測試新增 `DataCard_FiveLivingNamesAndWrappedText_DumpsCalibrationPdf`（5 位陽上 + 刻意寫長的地址/備註觸發換行），用 `debugOverlay` 疊圖目視確認新版面互不重疊；PDF 存於 `reference/output/datacard_five_living_wrapped_overlay.pdf`

**2026-07-05 使用者再指定版面調整**：
- **地址／電話／備註改為對齊陽上的方式**（對齊樣板量到的標題文字「上緣」，而非用位移量推算）：地址 `Top=6.4135`、電話 `Top=8.8392`、備註 `Top=9.8679`，直接取代前一版用 ±1cm/±0.5cm 位移算出來的座標——原本的位移量沒有對齊到樣板實際標題位置，這次改成跟陽上同一套方法（量測標題上緣）才會準
- **亡者改成跟薦牌一樣的 2×3 矩陣**，取代原本單欄「、」串接：1st 中間上、2nd 右邊上、3rd 左邊上、4th 右邊下、5th 左邊下、6th 中間下（完全比照 [TabletRenderer.DrawDeadNames](../../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) default 分支的排法），並整體再往下 0.1cm、往左 0.1cm
  - `DrawDeadNamesInWindow` 改寫：`topRowY=5.7388`、`rowPitch=2.6`、`bottomRowY=8.3388`、`fullHeight≈2.9039`（到「靈」字上緣扣 0.2 安全邊界），三欄 X：`centerX=16.185`、`leftX/rightX = centerX∓0.75`
  - **踩雷**：窗框內緣只有 2.9845cm 寬，容不下 3 欄用 0.8cm 字級——`GroupFontPt` 只會縮不會放大，短名字（1 字）在只受高度限制時可以維持 0.8cm base，但 0.8cm 字寬跟 0.75cm 欄距幾乎沒有間隙，肉眼看起來 3 欄黏在一起。改把這個窗框專用的 `baseFontCm` 降到 0.6cm（其餘欄位不受影響），才留得出欄距；用 `甲乙丙丁戊己` 6 個相異單字疊圖實測確認 3 欄真的分開、不黏在一起（回歸測試 `DataCard_SixDistinctDeadNames_MatrixColumnsDoNotTouch`）
- 回歸測試：`DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow`（滿 6 位亡者含長名字驗證矩陣不超框；⚠️ 已於 2026-08-17 改寫成反向鎖並更名，見下節）、`DataCard_SixDistinctDeadNames_MatrixColumnsDoNotTouch`、`DataCard_OneDeadName_MatrixCenterTopRenders`（典型單一亡者情境）；PDF 存於 `reference/output/{datacard_six_dead_matrix_overlay,datacard_six_distinct_dead_overlay}.pdf`

### 資料卡往者 3+ 位不縮字（2026-08-17 使用者指定）

使用者指定：「現在資料卡也不縮字，跟薦牌規則一樣」。這是 2026-08-14 薦牌「3~6 位往者不用因為字數再縮小」的範圍擴大——那次刻意只動薦牌（`MatrixLayout` 的其餘三個呼叫端不碰），本次把資料卡也納進來。

**「跟薦牌規則一樣」＝依槽位分流，不是全部不縮**。薦牌的規則本來就只有 3+ 位矩陣退出防線：

| 往者槽位（`PrintTemplateSelector.SlotTier`） | 資料卡 | 薦牌 | 是否再縮 |
|---|---|---|---|
| 1 位 / 2 位 | `MatrixLayout`（可用高 5.5039cm） | `GroupFontPt`（可用高 `DeadGapHeight` 5.6cm） | **會** |
| 3+ 位 | `MatrixLayoutNoShrink` | `MatrixLayoutNoShrink` | **不會**（恆＝`ParaFontSizeCm` 0.6cm） |

1／2 位保留縮字**不是漏改**：2026-08-06「往者壓到預印靈位」客訴的實際路徑正是 2 位分支，那條防線兩份報表都完整保留。起點字級（`ChooseTablet` 的 `ParaFontSize`）自 2026-07-21 起就已同源，本次不動。

**⚠️ 代價（使用者明確選的取捨，與薦牌同型）**：資料卡窗框可用高 5.5039 ÷ 0.6 ≈ 9.17 ⇒ **鏈高 ≥10 單位就會越過「靈」上緣（11.4427）**，6 位 × 5 字（11 單位）壓約 **0.90cm**（薦牌同組輸入約 1.0cm）。**不要把它「修正」回 `MatrixLayout`**——反向鎖擋在那裡就是為了讓這種好心修改會失敗。典型 3~4 字姓名（含 6 位滿版，鏈高 ≤ 9 單位）**逐位元不變**。

**未同步的一項**：`FewDeadColumnGap` 仍是 0.1cm（薦牌 2026-08-14 加寬到 `DeadColumnGap` 0.3cm）。那次指示範圍只有薦牌，且資料卡窗框較窄（≈3cm），維持原值。

**驗證**：dotnet **335/143/74** 綠。200 DPI 回掃（`datacard_six_dead_matrix_plain.pdf`，6 位 × 5 字）對比改動前基準——列距 0.495 → **0.584~0.635**、字高 0.44~0.46 → **0.50~0.56**（＝0.6cm 字級的墨跡高）、下排起點 8.750 → **9.385**（理論 9.3388 + 字身邊距），與公式吻合。

**回歸鎖**：`DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow` 改寫成 `DataCard_ThreePlusDead_KeepsBaseFontSize_EvenWhenOverflowing`（**反向鎖**：斷言字級真的沒縮、舊公式在同組輸入下會縮、典型姓名兩公式逐位元相同——不是把斷言刪掉了事）；新增配對的不對稱鎖 `DataCard_1and2Dead_StillShrinkToFitWindow_MatrixDeliberatelyExempt`。**待客戶實體套印複驗。**

### 本輪仍未做（remaining）

- ✅ **(已修 2026-07-04) Worship（普桌）陽上姓名不顯示 + 6 變體各自座標**（新舊對照稽核後確認為同一工作項，一次修完）
  - **原問題（實際渲染驗證）**：silent 丟字發生在 One/Two/Three 變體（3cm 字塞進寫死的 2.2cm 欄寬 → QuestPDF 整欄丟掉，PDF 只剩 Number）；且 6 變體全部共用 Base 的 2×3 矩陣座標、只切字級
  - **客戶樣張佐證（[reference/普桌.jpg](../../reference/普桌.jpg)，紅筆標註普595–600）**：客戶手圈 ①–⑥ 位置順序與舊 RDLC 各變體完全一致 → 確認「照 RDLC 1:1 還原」即客戶要求。並帶出兩條定案需求：**「各容納5個字」**（每格 5 字，對應「3 字姓名＋闔家」型態）與**「同欄上下排名字之間要有空格」**
  - **修法（WorshipRenderer 全面改寫）**：姓名改 `VerticalText.Stack` 顯式每字一行 + 不約束寬度（免丟字）；6 變體各自座標依 [printing-reports-positions.md](printing-reports-positions.md) §14–19（One 單欄置中 8.55021 / Two 雙欄 10.34938+6.62188 / Three 三角＝主欄 8.55021 通過下排 12.10938+5.00792 之間 / Four 2×2 / Five 上 2 下 3 / Base 2×3 矩陣）；`GroupFontPt` 整組統一字級守格高（One/Two/Three base 3cm、其餘 2cm；avail=RDLC 格高）；有上下排的變體（Base 0↔3/1↔4/2↔5、Four 0↔2/1↔3、Five 上下欄 X 錯開取重疊者）套 `WithBottomGap` 全形空格——5 字＋空格＝6 列由縮字吸收（10.21125/6≈1.70cm）
  - **驗證**：新增回歸鎖 `Worship_LivingNames_AreNotSilentlyDropped`（6 變體逐一比對有/無姓名 PDF 位元組差）+ `Worship_CustomerSampleScenarios_DumpCalibrationPdfs`（樣張普595–600 六情境）；全套 340 測試綠；6 張 PDF 轉圖目視與客戶樣張排版一致，存於 `reference/output/worship_*.pdf`
- **客戶實機列印驗收**（需印表機環境）
- **±0.05cm CI 座標量測自動化**
- ✅ **(已修 2026-05-29)** SkiaImageHelpers（文牒垂直地址 PNG）字型：原 `SKTypeface.FromFamilyName("BiauKai")` 在 OS 找不到家族名 → `SKTypeface.Default`（無中文字符）→ 地址整排 **tofu 方框**。**關鍵**：Skia 的 `FromFamilyName` 與 QuestPDF 的 `FontManager` 是兩條獨立解析路徑，ReportFonts 註冊進 QuestPDF 救不到 Skia。已改為 `SKTypeface.FromFile(ReportFonts.ResolvedPath)` 載入同一字型檔（快取）；影像驗證地址正確直排標楷體、數字旋轉 90°
- ✅ **(已修 2026-05-29)** 文牒垂直地址**字會黏在一起**：每字往下步進原照搬舊 GDI+ 公式 `MeasureString.Height − 9`，但 GDI+ MeasureString.Height 膨脹（含 line gap，≈1.4–1.5× 字級），SkiaSharp 的 `Descent−Ascent` 已是緊湊行高（25.6px），再 −9 變 16.6px < 字面 23px → 重疊。改為**步進 = 字型行高**（不再 −9/−10）→ 字距正常、不黏（影像驗證）

> **🔴 列印有位置限制（必看）**
>
> 牌位 / 普桌 / 文牒會印在**預印格式紙**（紙廠提供、含框線/紋飾/底圖）上，欄位位置偏差超過 ±0.2cm 就會印出框線外、覆蓋紋飾、或超出實體印表機可印區（0cm margin = 滿版）。
>
> **19 個 RDLC 的所有控件精確座標（Top / Left / Width / Height / FontSize，全部 cm）已抽出至 [printing-reports-positions.md](printing-reports-positions.md)**。新版 QuestPDF 模板必須照此 1:1 還原，否則套印錯位。

## 範圍

### 做什麼
- 5 種報表類型：資料卡 / 收據 / 薦牌 / 文牒 / 普桌
- 對應舊 19 個 RDLC 的版面（紙張尺寸、字級、欄位位置 ≤ 0.2cm 誤差）
- PDF 輸出 + 預覽（嵌入前端 PDF.js）
- 多筆批次列印 → PDF 合併為單檔
- 垂直地址圖片（文牒）— 用 SkiaSharp 產 25×605 PNG（`SkiaImageHelpers.VerticalAddress`）再 embed（QuestPDF 2026 收回 Canvas API，無法直接畫旋轉文字）
- 堂號拆分（2 字 1+1、4 字 2+2）
- 編號避 4 顯示
- Excel 匯出（信眾與報名 32 欄）

### 不做什麼
- HTML 印表機驅動（仍用後端 PDF）
  ※ 2026-07-31 起送印改由 Electron 主行程帶著紙張／邊界／縮放參數執行，不再是使用者自己在 PDF 檢視器裡按列印
  — 見 [print-channel-electron.md](print-channel-electron.md)
- 雲端列印
- 報表動態設計（admin 編模板）— 未來功能

## 報表版面規格（必須對齊舊系統）

> 各模板的逐欄位精確座標見 [printing-reports-positions.md](printing-reports-positions.md)。本節僅列**頁面級**規格。

### 1. 資料卡（tmpDataCard）

| 屬性 | 值 |
|---|---|
| 紙張 | 21cm × 14.8cm（A5 橫式） |
| 方向 | Portrait（自定義卡片） |
| 邊界 | 0cm 滿版 |
| 字型 | 標楷體 |
| 字級 | 0.6cm（小標注）~ 1cm（主內容） |
| 特殊 | **template 由程式全印（2026-07-18 客訴改版）**：欄位標題（陽上/地址/電話/備註/確認無誤請簽名）＋簽名底線＋右側「故◯◯靈位」窗框全部由 `DrawTemplate` 繪製，白紙即可列印，不再假設印在預印樣板紙上（2026-07-03~07-17 期間為套印模式：標題全移除、只印內容） |

欄位（2026-08-14 起）：Number / Prepay / 5×LivingName / 5×DeadName（印進右側樣板窗框）/ Address / Phone / Remark / **HallName**（拆兩半、分列窗框內「故」字左右，見下方「資料卡補印堂號」；2026-07-03~08-13 期間曾整條移除）

> **適用對象（2026-08-12、2026-08-15 修訂）**：新增報名表單的「列印資料卡」鈕只在**非普桌**
> （`SignupType` ≠ 4）時走本報表；普桌改走 §6 普桌資料卡。
> **列表右鍵「列印資料卡」自 2026-08-15 起在「選取列全為普桌」時停用**（提示改印普桌資料卡），
> 混選與非普桌可印。見 [business-rules-implicit §16.1 / §16.2](../business-rules-implicit.md)

> ✅ **2026-07-18 客訴改版：把 template 都印出來**。使用者要求資料卡列印時連 template 一起印（不再依賴預印樣板紙）。`DataCardRenderer.DrawTemplate` 在生產路徑繪製：5 個欄位標題（字級 0.6~0.75cm）、簽名底線（x 8.23~12.29 / y 13.87）、窗框矩形（x 14.973~17.983 / y 4.394~14.046）、「故」與「靈位」（字級 1.10cm，置中窗框中軸 16.478）；全部座標＝`reference/template/資料卡.jpg` 200 DPI 墨跡量測（詳表見 [printing-reports-positions.md](printing-reports-positions.md) §1）。「故」下緣 5.639 /「靈」上緣 11.443 維持亡者矩陣硬邊界不變，內容欄位座標完全未動。渲染後像素量測 vs 樣板掃描逐項誤差 ≤0.05cm、`debugOverlay` 疊圖目視重合。回歸鎖 `DataCard_EmptyContent_StillPrintsTemplate`（空內容也必須畫 template，防退回套印模式）。
>
> ✅ **2026-07-21 客訴三項微調**（見 [DataCardRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/DataCardRenderer.cs)，座標詳表見 [printing-reports-positions.md](printing-reports-positions.md) §1）：(1) **編號抬頭與號碼分開繪製**——不再用「.」相接，抬頭起 `Left=1.361`、與號碼間留**固定 0.3cm 空隙**（`ReportModelBuilders.DataCard` 改傳 `NumberTitle`+`Number` 兩欄；`DrawNumberField` 用 QuestPDF `Row`+`Spacing(0.3cm)` 依抬頭**實際渲染寬度**定位號碼，半形抬頭 "No" 與全形 "信" 空隙皆準——不可用「字數×1.0cm」估算）；(2) **往者字級邏輯改與薦牌一致**——起點字級由 `PrintTemplateSelector.ChooseTablet` 決定（1-2 位 0.8/0.5cm、3+ 位 0.6cm，經 `DataCardModel.ParaFontSizeCm` 傳入），再以 `VerticalText.MatrixLayout` 於窗框內動態縮＋算下排起點，取代原本寫死 `baseFontCm=0.6` + 固定列距 2.6 的 `GroupFontPt`（單一往者因此放大到 0.8cm）；(3) **窗框「含整個框」右移 0.8cm**（`FrameShiftX=0.8`，框+故靈位+框內亡者名共用位移，相對位置不變）＋**預繳右移 1.5cm**（`txtPrepay Left 12.133→13.633`）。回歸鎖 `DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow`（改用 MatrixLayout 重算不超框）、`DataCard_number_is_number_only_title_separate`；待實體複驗。
>
> ✅ **2026-07-27 客訴：往者 1 位／2 位姓名在窗框中置中**（見 `DataCardRenderer.DeadColumnsX`）。1 位只用中欄、2 位用中欄＋右欄——這兩個欄位是為 3+ 位 2×3 矩陣設計的固定座標，落在框中軸右側，所以少人數時看起來沒置中。改為**依實際字級動態置中於框中軸 `FrameCenterX=17.278`**（＝「故」「靈位」所在線）：1 位左緣 `= 中軸 − fontCm/2`；2 位對稱分居中軸左右、中間留 `FewDeadColumnGap=0.1cm`（比照薦牌 2 位分支，順帶解掉 0.8cm 字級塞進 0.75cm 欄距會互相貼住的問題）。**框（矩形＋故／靈位）不動、3+ 位矩陣不動**。
>
> ⚠️ **踩雷（本輪二度客訴的根因）**：第一版做成「整組固定左移 0.3cm」（`FewDeadShiftX`，已移除）。固定位移量**不可能**同時對到 1 位與 2 位——兩者組寬不同（1 位＝`fontCm`、2 位＝`2×fontCm+0.1`），字級本身又有 0.8cm（1-2 位基準）／0.5cm（≥8 真字）／窗框內再等比縮三種可能；實測 0.3cm 讓 1 位偏左 0.19cm、2 位偏右 0.18cm，方向相反。**置中一律用字級回推**（同薦牌 `DeadCenterX − fontCm/2` 的做法，且必須在 `MatrixLayout` 算完字級之後才決定 X）。
>
> 「1 位／2 位」判定沿用 `PrintTemplateSelector.SlotTier` 的 **slot-based** 語意（`SlotTier` 因此由 private 改 public），與薦牌變體/字級判定同一套；**不可在此改用 Count 數總數**，名字填在後面欄位（有空洞）時會誤判——同一個誤實作正是 2026-07-18 文牒「往生者沒印」的客訴根因。200 DPI 回掃驗證（`reference/output/datacard_{one,two}_dead_centered_plain.pdf`）：框直線 15.761~18.796（中軸 17.278）／1 位墨跡中心 **17.266**／2 位整組中心 **17.272**，誤差 ≤0.012cm。回歸鎖 `DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame`（0.8/0.5 兩種字級 × 1 位／只填第 2 格／2 位，含空洞資料走矩陣）；110 Infrastructure 測試綠、待實體複驗。
>
> ✅ **2026-07-31 客訴：往者 2 位時左右相反**（見 `DataCardRenderer.DeadColumnsX` tier ≤2 分支）。07-27 置中改版把 d[0]（往者一）擺左、d[1]（往者二）擺右，方向錯誤——直書由右往左讀，**往者一必須在右、往者二在左**（薦牌 `TabletRenderer` 2 位分支本來就是 One 右／Two 左，資料卡才是不一致的那個）。改為 d[0] 左緣 `= 中軸 + 0.05`、d[1] 左緣 `= 中軸 − 0.05 − fontCm`；整組仍對稱置中於 `FrameCenterX=17.278`、中間仍留 `FewDeadColumnGap=0.1cm`，**字級、垂直位置、框、3+ 位矩陣、1 位置中全部不動**。注意 `DeadColumnsX` 回傳 tuple 的 `LeftX/CenterX/RightX` 是**矩陣欄位槽位**語意（Center→d[0]、Right→d[1]），不是幾何左右——此分支的 `CenterX` 在幾何上位於 `RightX` 右側。回歸鎖 `DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame` 補斷言 `CenterX > RightX`；81 Renderer 測試綠、待實體複驗。
>
> ✅ **2026-07-18 對齊舊系統兩項**：(1) Address 改用**文牒地址**（`TextCity+TextZone+TextAddress`）——舊系統右鍵與批次兩路徑都取 Text\*（SignupForm.cs:233/502），新版先前誤用郵寄地址；(2) Prepay 字樣改「預繳至X年Y」（SignupForm.cs:220/489），先前為「預繳 X Y」。回歸鎖 `DataCard_uses_text_address` / `DataCard_prepay_uses_legacy_wording`。

### 2. 收據（tmpReceipt）

| 屬性 | 值 |
|---|---|
| 紙張 | 21cm × 29.7cm（A4），Tablix 高 59.4cm（雙聯） |
| 方向 | Portrait |
| 邊界 | 0cm |
| 字型 | 標楷體 |
| 特殊 | 雙聯（收據聯 + 存根聯），上下兩半 A4；**每筆固定 2 頁**：第 2 頁為郵寄封面（Zipcode / Address / Name，16pt），地址空白也照樣輸出（維持舊系統頁數與送紙順序） |

欄位：Name / Zipcode / Address / Fee / Number / Year / Month / Day（民國年月日）/ Prepay

> ✅ **2026-07-18 客戶樣張座標校正**：客戶實印套版後在 `reference/收據.jpg` 手寫標註，第 1 頁四項位移已套用（上下聯同步）：Name 下移 0.2cm、Number 下移 0.8cm＋右移 1.0cm（原壓到預印「為」字）、Prepay 下移 0.3cm、年月日列下移 0.5cm。新座標值見 [printing-reports-positions.md §2 改版覆蓋註記](printing-reports-positions.md)；**待客戶實體套印複驗**。樣張大字「郵」為手工郵撥戳，非系統列印。
>
> ✅ **2026-07-18 四項修正**：(1) 客訴收據沒印封面——`ReceiptRenderer` 原本只畫第 1 頁上下聯，漏了 RDLC Tablix 59.4cm 的第二半（郵寄封面頁 Textbox22-24），已補第 2 頁（座標見 [printing-reports-positions.md §2 郵寄標籤區](printing-reports-positions.md)，Top 取原始值 −29.7cm）；Zipcode 用 `MailZipcode`、Address 用 `MailCity+MailZone+MailAddress`（同舊 SignupForm.cs:520-521，**收據是唯一用郵寄地址的報表**，資料卡/文牒用文牒地址）。⚠ **2026-07-29**：`MailZipcode` 是 `Signups` 的文字快照欄，新版寫入端曾漏寫 → **新系統建立的報名，封面郵遞區號一律空白**（renderer 無誤，是資料面缺口）；寫入端已修 + DbUp 0004 回填，見 [gotchas.md](../gotchas.md)。(2) Year 原誤印西元年，已改民國年（`now.Year - 1911`，對齊舊 `taiwanCalendar.GetYear`）。(3) Fee 補千分位 `ToString("N0")`（舊 SignupForm.cs:522；印 `1,200`）。(4) Prepay 字樣改「預繳至X年Y」（舊 SignupForm.cs:527；先前為「預繳 X Y」）。回歸鎖 `RendererSmokeTests.Receipt_RendersPdf`（驗 2 頁）/ `Receipt_EmptyAddress_StillTwoPages` / `ReportNumberFormatTests.Receipt_prints_roc_year_month_day` / `Receipt_fills_mailing_cover_fields` / `Receipt_formats_fee_with_thousand_separator` / `Receipt_prepay_uses_legacy_wording`；目視 PDF 已存 `reference/output/receipt_with_cover.pdf`。

### 3. 薦牌（tmpTablet × 9 變體）

| 屬性 | 值 |
|---|---|
| 紙張 | 11.5cm × 25.5cm（牌位窄長；2026-07-05 使用者確認實體紙張尺寸，原 RDLC 值 25.4cm 少 0.1cm，已在 `TabletRenderer.PageHeightCm` 修正，9 變體共用） |
| 方向 | Portrait |
| 邊界 | 0cm |
| 字型 | 標楷體 |
| 特殊 | 9 變體（基本 + One / OneOne / OneTwo / Two / TwoOne / TwoTwo / _One / _Two） |

欄位：HallNameFirst / HallNameSecond / Number / 6×LivingName / 6×DeadName

> ✅ **第 6 位往生/陽上必印滿（修正 legacy 缺陷，2026-06-30 已實作）**：legacy RDLC + 原 renderer 只畫 `d[0..4]`/`l[0..4]`，第 6 格 silently 丟掉。已在 `TabletRenderer`（往生 default + 陽上 Two/One/Base）補 `[5]`，座標（補矩陣空位）往生6 `Top9.4464/L4.9`、陽上6 `Top15.44174/L1.56167`，納入 `GroupFontPt` 分組。回歸鎖 `RendererSmokeTests`、pdftoppm 影像驗證。視覺圖 [reference/diagrams/tablet-text-sixth-name-position.png](../../reference/diagrams/tablet-text-sixth-name-position.png)。詳見 [business-rules-implicit.md §18](../business-rules-implicit.md)。

> **變體選擇邏輯（已完整反推）**：詳見下方「變體選擇邏輯」章節。可選擇：(a) 還原 9 個 RDLC 結構，或 (b) 新版改用單一彈性模板 + 條件式渲染。**建議 (a)**：版面已驗證可用，1:1 還原最安全。

### 4. 文牒（tmpText × 2 變體）

| 屬性 | 值 |
|---|---|
| 紙張 | 36.5cm × 26.2cm（超寬） |
| 方向 | Landscape |
| 邊界 | 0cm |
| 字型 | 標楷體 |
| 特殊 | 含**垂直地址**（PhotoAddress byte[]） |

舊系統用 Library.DrawText 生成 25×605 PNG 嵌入 RDLC。**新版同樣產 25×605 PNG**（`SkiaImageHelpers.VerticalAddress`，1:1 移植 Library.cs：中文直排、`[a-zA-Z0-9\-\(\)]` 旋轉 90°）再 embed — 因 QuestPDF 2026 收回 SkiaSharp Canvas API，無法直接畫旋轉文字。

欄位：HallNameFirst / HallNameSecond / Number / 6×LivingName / 6×DeadName / 垂直地址圖

> ✅ **2026-07-18 地址來源修正**：垂直地址改用**文牒地址**（`TextCity+TextZone+TextAddress`，舊 SignupForm.cs:350-352/608 兩路徑皆同）——新版先前誤用郵寄地址。回歸鎖 `Text_uses_text_address`。

> **往生/陽上欄位的逐格絕對列印座標、列距、主欄**見 [printing-reports-positions.md § 12（tmpText）/ § 13（tmpTextTwo）](printing-reports-positions.md)：tmpText 往生 5 格矩陣列距 **2.06375cm**、陽上 **1.98436cm**；tmpTextTwo 恰 2 亡皆整欄高。此表為對位驗收與排查重疊的 single source of truth。

> ✅ **第 6 位往生/陽上必印滿（同薦牌，2026-06-30 已實作）**：文牒同印往生 + 陽上，原 `TextRenderer`（陽上 inline / 往生 tmpText）只畫 `[0..4]`。已補 `[5]`，座標（補矩陣空位）往生6 `Top5.72264/L12.41251`、陽上6 `Top17.25916/L21.87382`。回歸鎖 + 影像驗證（往生+陽上各 6 位全印）。詳見 [business-rules-implicit.md §18](../business-rules-implicit.md)。

### 5. 普桌（tmpWorship × 6 變體）

| 屬性 | 值 |
|---|---|
| 紙張 | 21cm × 29.6cm（A4） |
| 方向 | Portrait |
| 邊界 | 0cm |
| 字型 | 標楷體 |
| 特殊 | 含背景圖 `worship2`；姓名 2cm 大字；分頁設定 StartAndEnd |

欄位：Number / 6×LivingName（無 DeadName、無 HallName）

### 6. 普桌資料卡（worshipcard，2026-07-04 新增，**全新報表、舊系統無對應 RDLC**）

| 屬性 | 值 |
|---|---|
| 紙張 | 21cm × 14.8cm（A5 橫），**白紙可印**（樣板 reference/template/普桌資料卡.jpg 僅量測/對位用） |
| 方向 | Landscape |
| 邊界 | 0cm |
| 字型 | 標楷體 |
| 特殊 | template（左葫蘆輪廓＋右側「電話：／備註：／確認無誤請簽名」標題＋簽名底線）**由程式全印**（2026-07-18 客訴改版，見下）；掃描 jpg 不進生產 PDF，僅 `debugOverlay` 對位用 |

欄位：Number / 6×LivingName（葫蘆內）＋ Phone / Remark（右側橫書）

- **葫蘆內＝普桌牌位縮小版**（使用者 2026-07-04 定案）：編號 Bold 置中＋陽上直書，依人數套與普桌完全相同的 6 變體（`PrintTemplateSelector.ChooseWorship`），等於給信眾核對簽名用的牌位預覽。座標**不重新設計**，用「墨跡對墨跡」仿射映射從 `WorshipRenderer` 搬（錨值與公式見 [printing-reports-positions.md](printing-reports-positions.md) §20）；字級同步縮放（2cm→約 0.92cm、3cm→約 1.38cm），`GroupFontPt` 格高用映射後值守住「各容納 5 字」縮字行為
- 右側 Phone（`Signup.Phone`）/ Remark（`Signup.Remark`）對齊樣板 label 上緣與冒號右緣（量測值見 positions §20），Remark 過長自動換行（不設 `.Height()` 不裁字）
- ✅ **2026-07-18 客訴改版：template 全印**（與資料卡同日同款客訴「普桌資料卡一樣也是要把 template 印出」）。`WorshipCardRenderer.DrawTemplate` 在生產路徑繪製：**葫蘆輪廓**重用 `worship2.png`（與卡片樣板同一款線稿，目視比對確認）以「墨跡落在樣板量測 bbox」反推圖框後 `FitUnproportionally` 縮放；右側三個標題（電話：／備註：0.6cm、確認無誤請簽名 0.7cm）＋簽名底線（x 13.6525 起、寬 4.9276 / y 13.792）依樣板墨跡量測繪製，繪製座標含渲染回掃校正（詳表見 positions §20）。校正與驗證用**生產字型**（`ReportFonts` 註冊真 BiauKai）渲染回掃，逐項誤差 ≤0.013cm；內容欄位座標完全未動。回歸鎖 `WorshipCard_EmptyContent_StillPrintsTemplate`（空內容也必須畫 template，防退回套印模式）
- **後端不限 SignupType**（2026-07-18 解鎖，原「限 type-4 丟 `WORSHIP_ONLY_TYPE_4`」已撤回）：任何型別都回 200 PDF，批次不過濾，對齊舊系統
- **入口二：新增報名表單的「列印資料卡」鈕自動選用（2026-08-12 使用者定案）**——該鈕依剛新增那筆的
  `SignupType` 分流：4（普桌）→ 本報表、其餘 → §1 資料卡，按鈕文字同步變「列印普桌資料卡」
- **前端右鍵 enable 條件（2026-08-15 使用者定案）**：選取列**全非普桌**時「列印普桌資料卡」停用
  （提示改印資料卡）、**全普桌**時反過來停用「列印資料卡」；**混選兩者皆可印**。
  只是前端引導，後端契約不變（見上一條）。列印預覽頁下拉不套此規則。
  ⚠ 兩張卡紙張同為 **21×15cm**，2026-09-06 起**連驅動自訂表單都共用「資料卡」那一張**
  （同一種白卡紙、同一個紙匣，見 `ReportPageSizes`）⇒ 要擋的理由**不是**「會印在錯的紙上」，
  而是**版面完全不同、印錯要重印**，而兩者外觀相近、當場不易察覺。
  詳見 [business-rules-implicit §16.1 / §16.2](../business-rules-implicit.md)、[signup-management.md](signup-management.md)
- 實作：[WorshipCardRenderer.cs](../../backend/src/Ceremony.Infrastructure/Reporting/WorshipCardRenderer.cs)；endpoint blueprint [get-reports-worshipcard.md](api-endpoints/get-reports-worshipcard.md)
- 驗證：`RendererSmokeTests.WorshipCard_*`（6 變體、丟字回歸鎖、電話/備註渲染、6 情境 dump 含 overlay 版）；`reference/output/worshipcard_*_overlay.pdf` 疊圖 6 變體目視 OK（2026-07-04）；**實體卡紙套印驗收待使用者確認**

## 變體選擇邏輯（**完整反推自舊 SignupForm.cs**）

### 薦牌 9 變體（PrintTablet line 1148）

3×3 矩陣：**DeadName 深度** × **LivingName 深度**

| | LivingName 1 only | LivingName 2 only | LivingName 3+ 或多個 |
|---|---|---|---|
| **DeadName 1 only** | tmpTabletOneOne | tmpTabletOneTwo | tmpTabletOne |
| **DeadName 1+2** | tmpTabletTwoOne | tmpTabletTwoTwo | tmpTabletTwo |
| **DeadName 3+** | tmpTablet_One | tmpTablet_Two | **tmpTablet（預設）** |

「DeadName 1 only」= DeadName1 有值 + DeadName2..6 全空
「LivingName 1 only」= LivingName1 有值 + LivingName2..6 全空

### 薦牌字級（ParaFontSize 參數）

| DeadName 條件 | 字長判定 | ParaFontSize |
|---|---|---|
| 僅 DeadName1 | > 7 字 | 0.6cm |
| 僅 DeadName1 | ≤ 7 字 | 0.8cm |
| DeadName1+2 任一 | > 7 字 | 0.6cm |
| DeadName1+2 都 | ≤ 7 字 | 0.8cm |
| DeadName 3+ | 任意 | **固定 0.6cm** |

### 文牒 2 變體（PrintText line 1335）

| 條件 | RDLC |
|---|---|
| DeadName2 有值 **AND** DeadName3..6 全空 | `tmpTextTwo` |
| 其他（含 DeadName 3+） | `tmpText`（預設） |

### 普桌 6 變體（PrintWorship line 1554）

**依 LivingName 最高有值位置**決定：

| 最高有值的 LivingName | RDLC |
|---|---|
| LivingNameSix（或全填）| `tmpWorship` |
| LivingNameFive | `tmpWorshipFive` |
| LivingNameFour | `tmpWorshipFour` |
| LivingNameThree | `tmpWorshipThree` |
| LivingNameTwo | `tmpWorshipTwo` |
| 僅 LivingNameOne | `tmpWorshipOne` |

> **6 個普桌 RDLC 都用同一張 `worship2` 背景圖**（不是 worship2/3/4/5 分別配對）。

### 資料卡 / 收據 — 固定無變體

| 報表 | RDLC |
|---|---|
| 資料卡 | `tmpDataCard`（永遠） |
| 收據 | `tmpReceipt`（永遠） |

## 列印流程

### 單筆 / 多筆列印

```
1. SignupForm 多選列 → 右鍵「列印XX」
2. 彈出 CustomDialogForm 對等元件：選 PDF / 預覽
3. 後端 POST /reports/{type} body: { signupIds[] }
4. 後端流程：
   a. 從 DB 取所有 signupIds 對應 SignupView 資料
   b. 套用堂號拆分、避 4 顯示
   c. 對每筆建立 QuestPDF Document
   d. 多筆 → 各自 render → PdfSharp 合併（或 QuestPDF 內建 multi-page）
   e. 回傳 application/pdf bytes
5. 前端：
   - PDF：用 Electron dialog.showSaveDialog 存檔
   - 預覽：iframe + PDF.js
6. 預覽可再按「列印」呼叫 OS 印表機 dialog
```

### 批次範圍列印（**2026-07-28 改 job 模型**）

```
1. SignupForm 底部 plPrint：起~迄編號 + 類型
2. 「列印」→ 套用當前搜尋篩選 + 編號範圍
3. POST /reports/batch/jobs → 後端同步驗證＋查詢，回 202 {jobId, total}
4. 前端開進度 overlay，每 250ms GET /reports/batch/jobs/{id} 取 completed
5. 完成 → GET /reports/batch/jobs/{id}/file 取合併 PDF → 開新分頁 / iframe 預覽
```

### 批次列印進度與取消（**2026-07-28 新增**）

三個批次入口（報名維護的編號區間列印、多選右鍵列印、`/reports/preview` 批次產生）都會跳出
置中的進度 overlay，顯示真實的「第 i / 共 N 筆」百分比與取消鈕；完成後 overlay 自動消失。
**單筆列印不走這條**（很快，不需要進度條）。

- 進度是**真的**：後端每渲染完一筆就回報一次，不是估算動畫。
- 筆數跑滿但尚未結束時顯示「合併 PDF…」（PdfSharp 正在合併，實測 799 筆需 ~1.6s）。
- 按「取消」會真的中止後端渲染（最多多跑當下這一筆），不產生 PDF。
- 完整契約、錯誤碼與取捨理由見
  [api-endpoints/post-reports-batch-jobs.md](api-endpoints/post-reports-batch-jobs.md)；
  視覺規格見 [visual-design.md「進度 Overlay」](../design/visual-design.md)。
- **規模上限**：合併走 `MemoryStream`，超過 2 GB 會失敗（實測 19018 筆 datacard）。
  屬既有限制，見 [performance.md](../design/performance.md)。

## 技術選型

| 面向 | 舊 | 新 | 理由 |
|---|---|---|---|
| 模板引擎 | RDLC + Microsoft.Reporting.WinForms | **QuestPDF** | 跨平台、純 C#、編譯期型別安全 |
| PDF 合併 | PDFsharp | QuestPDF 內建 multi-document 或 PdfSharpCore | 跨平台版本 |
| 垂直文字 | GDI+ DrawText 產生 PNG | **SkiaSharp 產 25×605 PNG**（`SkiaImageHelpers.VerticalAddress`，1:1 移植 Library.cs）再 embed | QuestPDF 2026 收回 Canvas API，改走 SkiaSharp 自繪 |
| 虛線 | RDLC 內建 | **SkiaSharp 產虛線 PNG**（`SkiaImageHelpers.DashedLine`）再 embed | 同上；先前 solid 替代已解決 |
| Excel | NPOI .xls | **ClosedXML .xlsx** | 較新格式、活躍維護 |
| 預覽 | PrintPreviewDialog (EMF) | PDF.js in iframe | 跨平台、簡單 |

## QuestPDF 結構範例（薦牌）

```csharp
public class TabletReport : IDocument
{
    private readonly TabletViewModel _data;

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(11.5f, 25.4f, Unit.Centimetre);
            page.Margin(0);
            page.DefaultTextStyle(x => x.FontFamily("BiauKai").FontSize(14));

            page.Content().Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().AlignCenter().Text(_data.HallNameFirst);
                    row.RelativeItem().AlignCenter().Text(_data.HallNameSecond);
                });

                col.Item().Element(NumberSection);
                col.Item().Element(LivingNamesSection);
                col.Item().Element(DeadNamesSection);
            });
        });
    }

    void NumberSection(IContainer c) => c.AlignCenter().Text(_data.NumberDisplay);
    // ...
}
```

## 字型策略

- 桌面 Electron 端：bundle 標楷體 (BiauKai) + 微軟正黑體於 `assets/fonts/`，CSS `@font-face` 註冊
- 後端 QuestPDF：從 `Reporting:FontDirectory` 載入字型檔 → `FontManager.RegisterFontFromEmbeddedResource`
- 跨平台 fallback：`'BiauKai', '標楷體', 'DFKai-SB', serif`

## 避 4 顯示工具

`Domain.Services.AvoidFourFormatter.Format(int number) → string`

```csharp
public static string Format(int number)
{
    var s = number.ToString();
    var left = s[..^1];  // 除末位
    var last = number % 10;
    return last == 4 ? $"{left}3-1" : s;
}
```

例：104 → "103-1"、14 → "13-1"、105 → "105"。**單元測試覆蓋所有個位 0-9 與多位數**。

## 堂號拆分工具

`Domain.Services.HallNameSplitter.Split(string hallName) → (string First, string Second)`

```csharp
public static (string, string) Split(string hallName)
{
    var clean = (hallName ?? "").Replace("-", "").Trim();
    return clean.Length switch
    {
        2 => (clean[..1], clean[1..]),
        4 => (clean[..2], clean[2..]),
        _ => (clean, "")  // 其他長度：原樣放 First
    };
}
```

## 跨層影響

| 層級 | 是否影響 | 變動摘要 |
|---|---|---|
| 視覺 | 是 | 5 種報表版面對齊 |
| 前端 | 是 | reports feature + PDF.js viewer |
| 後端 | 是 | Reporting module + QuestPDF templates × 5 |
| API | 是 | `/reports/*` |
| 資料庫 | 否 | 純讀取 |
| 基礎建設 | 是 | 字型檔 bundle |
| 安全 | 部分 | 列印 audit log（含 signupIds） |

## 位置驗收（**重要**）

每個 RDLC 變體都要與舊系統列印物**並排比對**：
- 用實體紙列印一張 → 疊在舊系統的同尺寸列印物上對齊四角
- 透光（或在燈箱）檢查每個欄位的偏移
- 偏移 ≤ 0.2cm 才算通過
- 牌位 / 文牒這類預印紙特別嚴格：欄位必須完全落在預印區內

座標來源：[printing-reports-positions.md](printing-reports-positions.md) 為 single source of truth；如需調整版面，**先改該檔，再改 code**。

## 驗收標準

- [ ] 5 種報表逐張與舊 RDLC 並排比對，欄位位置誤差 ≤ 0.2cm
- [ ] 雙聯收據對位正確（測實體列印）
- [ ] 文牒垂直地址正確排列（中文不旋轉、ASCII 90°）
- [ ] 堂號拆分 2/4 字均正確；其他長度回 fallback
- [ ] 避 4：個位 4 → "3-1"；逐位數測試
- [ ] 寺方（SignupType=2）的 number 顯示**僅 NumberTitle**「寺」，不附數字
- [ ] 普桌（牌位）不限 SignupType，選什麼印什麼（2026-07-18 解鎖，對齊舊系統）；後端 worshipcard 亦不限
- [ ] 右鍵兩張資料卡互斥停用：全普桌鎖「資料卡」、全非普桌鎖「普桌資料卡」、混選皆可（2026-08-15，§16.2）
- [ ] 多筆合併 PDF 順序與選取順序一致
- [ ] Excel 匯出 32 欄與舊系統一致；.xlsx 可開
- [ ] 列印 audit log 寫入

## 風險與未解問題

- ~~19 個 RDLC 變體的觸發條件未文件化~~ ✅ **已反推**（見上方「變體選擇邏輯」）
- 標楷體在 macOS/Linux 缺字 — 確認 bundle 字型後字數覆蓋率
- 雙聯 59.4cm 紙張在某些印表機可能不支援 — 改為兩頁分別 21×29.7cm 也可
- ~~普桌背景圖 `worship2` 需從舊 RDLC 提取~~ ✅ **已提取** [reference/extracted-images/worship2.png](../../reference/extracted-images/worship2.png)

## 參考資料

- [scratch/05-printing.md](../../.scratch/explore/05-printing.md)：19 RDLC inventory + ViewModel + DrawText + Hall split
- [scratch/03-signup-main.md](../../.scratch/explore/03-signup-main.md) §9：Print pipeline、CombinePDFs
- 舊原始碼：[reference/old/Ceremony/Commons/Library.cs](../../reference/old/Ceremony/Commons/Library.cs)、所有 `tmp*.rdlc`

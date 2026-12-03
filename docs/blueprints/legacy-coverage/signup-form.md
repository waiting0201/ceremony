---
title: SignupForm Legacy Coverage
purpose: 反向稽核 — SignupForm 所有方法/事件的新系統對應狀態（1944 行，最複雜）
applicable_when: 完成 signups 查詢 / 列印 / RDLC 變體相關 endpoint 後勾選；月度稽核；上線前 gate
legacy_form: SignupForm.cs
legacy_path: reference/old/Ceremony/SignupForm.cs
legacy_lines: 1944
audit_status: complete
coverage_percentage: 100
last_audited: 2026-08-05
baseline_completed: 2026-05-27
total_methods: 43
related_agents:
  - backend-engineer
  - qa-test-engineer
related_docs:
  - ../api-endpoints/README.md
  - ../printing-reports.md
  - ../printing-reports-positions.md
  - README.md
keywords: [legacy, coverage, signup, rdlc, variant]
last_updated: 2026-12-03 (rows 13/32：普桌兩種紙（`worship` 10.5×15、`worshipa4` A4 四合一，v2.7.3）；先前 2026-08-31 row 24 搜尋改寫：加分頁與 `SignupID` tiebreaker，刪掉「無 TOP 上限（與舊系統一致）」的敘述並標為**刻意偏離**〔舊系統一次回全部，新版捲到底續載，體感相同〕；row 17 匯出改走 `SearchAllAsync`〔不再 reuse SearchSignupsHandler，否則會被分頁靜默截斷〕；row 16 批次列印新增第三種選取模式 `searchQuery` 並記錄 2100 參數上限的修正。先前 last_updated: 2026-08-06 (row 30 `PrintTablet()` 補上 forward 藍圖連結 [get-reports-tablet.md](../api-endpoints/get-reports-tablet.md)〔這支長期只有 coverage 沒有 forward 藍圖，趁 `debugGrid` 現場對位校正版一起補建〕，並更新該列：`RealCharCount` 刻意偏離**已移除**〔客訴實測證明字數門檻擋不住溢出——客戶那筆 8 個字素只有 6 個真字、門檻沒觸發〕，字級起點改一律 0.8cm、溢出改由 renderer 可用高唯一負責。覆蓋率與勾選狀態未變。先前 2026-08-05 (row 3 `btnNew_Click` 由「✅ 已實作」改「⚠️ 刻意偏離」：工具列「新增報名」補回代入邏輯——恰好選 1 筆時轉呼叫 `actionAddFrom`（與右鍵「代入新增」共用同一條路徑），沒選或選多筆才空白新增；偏離點是舊版 `selectedcount > 0 → SelectedRows[0]` 在新系統多選常態下會「隨機拿第一列代入」，故收斂為恰好 1 筆。row 7 補記兩入口共用 `actionAddFrom`。先前 2026-08-02 (rows 36/37 更新：列印流程整條回歸舊系統形狀——row 37 由「⚠️ 部分對應」升為「✅ 已實作」〔開 PDF 檢視器視窗＝PrintPreviewDialog、使用者按工具列列印鈕＝PrintDialog 原生 PrintDlgEx〕，row 36 記錄新版改用 Chromium 的 fit-to-printable-area〔v2.3.7 的 1:1 送印已撤回，程式不再產生任何送印選項〕；row 16 補記 batch/plan 與同步版 batch 端點移除、後端合併改串流落檔。先前 2026-07-31 (rows 16/24 更新：搜尋編號改起迄區間（`Number >= @NumberStart AND Number <= @NumberEnd`）、批次列印起迄改為只需填一端，只填一端＝只查/只印那一筆——兩者皆為新版加值（舊 nudSearchNumber 單格、舊 nudStart/nudEnd 兩格必填）；順手修正 row 24 誤植的「TOP 200 限制」（實作無 TOP）。同日先前 rows 36/37 由「❌ 故意捨棄」改為「⚠️ 語意刻意不同／部分對應」：舊 printDocument_PrintPage 是 DrawImage 拉滿 PageBounds 的 fit-to-page，新版改 1:1 送印並提供 fit 退路；printPreview_PrintClick 的對話框改自建、紙張改 X-Report-Page-Size，但「依 PaperName 撈驅動自訂 form」做不到，現場仍需建同尺寸紙張)。先前 2026-07-29 (rows 22/42 更新：`showAll`（顯示完整表格）取消 localStorage 持久化、每次開頁不勾〔反而更貼近舊 cbShowAll 每次開 Form 未勾〕；「全部」新版增強收斂為只解除年份/法會/類型，其餘條件仍可搜尋。先前 2026-07-28 rows 16/33 補上批次列印 job 版對應〔UI 改走 POST /reports/batch/jobs，查詢/驗證邏輯不變，進度與取消為新版加值、舊系統無對應〕；同日先前 row 18 註記「5 個搜尋範圍 checkbox 預設全勾」為刻意偏離舊系統〔舊 Designer 未設 Checked〕；先前 2026-07-18 (row 13 列印普桌解鎖：撤回 422 WORSHIP_ONLY_TYPE_4，不限 SignupType 對齊舊系統)))))
---

> ✅ **完成 (2026-06-02)**：43 個方法中 39 個已實作、4 個故意捨棄（WinForms printDocument 內部 :34-37，改走 Web/PDF 路徑）。查詢 / 列印（5 類 + RDLC 變體）/ 右鍵選單 / 搜尋範圍切換 / 顯示完整欄位 / 歷程 全 ship。
> **報表編號字串（2026-06-02 已修正）**：`GenerateReportHandlers.SignupReportContext` 改為依列印類型分別組字串 — 資料卡 `NumberTitle + "." + 號`、收據 純號碼、薦牌/文牒 `SignupType==2` 僅 NumberTitle 否則 `NumberTitle+號`、普桌 `NumberTitle+號`（先前一律 `{title}-{num}` 連字號為錯誤，已不再偏離舊行為）。
> ⚠️ 已知關鍵段落：
> - RDLC 變體選擇邏輯：薦牌 9 變體 `PrintTablet()` (1148-1333) / 文牒 2 變體 `PrintText()` (1335-1552) / 普桌 5 變體 `PrintWorship()` (1554-1696) — 詳見 [printing-reports-positions.md](../printing-reports-positions.md)
> - 報名查詢 + 避 4 顯示 + 變更紀錄 整合
> - PredicateBuilder 動態搜尋（`LoadSearchSignups` 807-864）

## 稽核總覽

| 項目 | 值 |
|---|---|
| 總方法 / 事件 / 邏輯區塊數 | 43 |
| ✅ 已實作 | 39 |
| ❌ 故意捨棄 | 4 |
| ⏳ 缺口待補 | 0 |
| 🤔 待確認 | 0 |
| 覆蓋率 | 100% |

## 方法 / 事件 / 邏輯區塊清單

| # | 舊方法/事件 | 舊 code line | 行為摘要 | 新系統狀態 | 對應 endpoint | 備註 |
|---|---|---|---|---|---|---|
| 1 | `SignupForm()` constructor | 56-69 | 初始化表單、DB 服務、載入法會/列印類型 | ✅ 已實作 (部分) | `GET /api/v1/categories` + 前端 init | 載入法會 dropdown 由 GET /categories 提供；列印類型 enum 在前端 |
| 2 | `btnSearch_Click` | 71-74 | 觸發搜尋報名資料 | ✅ 已實作 | `GET /api/v1/signups` | 觸發為前端責任 |
| 3 | `btnNew_Click` | 76-90 | 新增報名 (含代入邏輯) | ⚠️ 刻意偏離 | 前端 overlay | **2026-08-05 補回代入邏輯**：`openCreateOverlay()` 在**恰好選 1 筆**時轉呼叫 `actionAddFrom(rows[0])`（＝與右鍵「代入新增」同一條路徑），沒選或選多筆才是空白新增（`fromSignupId: null`）。此前一律空白新增，與舊系統的「選了列就代入」不符。⚠️ **偏離點**：舊版是 `selectedcount > 0` 就取 `SelectedRows[0]`，新系統多選是常態（批次列印動輒數百列），沿用會變成「隨機拿第一列代入」→ 收斂為恰好 1 筆。連帶取捨：這一次不還原跨路由草稿（草稿不會被覆寫，清掉選取即可拿回），見 [signup-management.md](../signup-management.md) |
| 4 | `btnEdit_Click` | 92-110 | 編輯已選擇報名資料 | ✅ 已實作 | 前端 overlay + `PUT /api/v1/signups/:id` | `actionEdit(item)` / `goEditSelected()` 開編輯 overlay → `signup-edit-form.submit()` → `UpdateSignupHandler` |
| 5 | `dgvSignups_CellClick` | 112-119 | 選擇 DataGridView 行 | ✅ 已實作 | 前端 row select | `signup-list-page` `selectedIds` signal + `toggleRow` / row click（單筆/多筆選取）|
| 6 | `dgvSignups_RowHeaderMouseClick` | 121-149 | 右鍵選單：新增/編輯/列印 | ✅ 已實作 | 前端 context menu | `openRowMenu`（右鍵）+ kebab 入口 → `ContextMenuService`；選單含 代入新增/修改資料/列印各類/刪除/瀏覽歷程 |
| 7 | `tsmiAdd_Click` | 151-166 | 右鍵新增報名 | ✅ 已實作 | 前端 overlay | 選單「代入新增」`actionAddFrom(item)`（`fromSignupId` 帶入 → `prefillFromSignup`）；2026-08-05 起工具列鈕（row 3）也共用 `actionAddFrom`，兩個入口只有一種代入語意（舊系統本就是逐行重複的同一段程式）|
| 8 | `tsmiEdit_Click` | 168-186 | 右鍵編輯報名 | ✅ 已實作 | 前端 overlay + `PUT /api/v1/signups/:id` | 選單「修改資料」`actionEdit(item)` → 編輯 overlay → `UpdateSignupHandler` |
| 9 | `tsmiPrintDataCard_Click` | 188-240 | 列印資料卡 (含格式選擇) | ✅ 已實作 (核心 PDF) | `GET /api/v1/reports/datacard?signupId=` | PoC 已確認 QuestPDF 路徑可行；含格式選擇對話 UI 由前端負責 |
| 10 | `tsmiPrintReceipt_Click` | 242-271 | 列印收據 (含格式選擇) | ✅ 已實作 (核心 PDF) | `GET /api/v1/reports/receipt?signupId=` | QuestPDF 路徑；UI 格式對話由前端處理 |
| 11 | `tsmiPrintTablet_Click` | 273-321 | 列印薦牌 (含大廳名分割) | ✅ 已實作 (核心 PDF, base variant) | `GET /api/v1/reports/tablet?signupId=` | 9 變體選擇邏輯入 `Domain.Services.PrintTemplateSelector.ChooseTablet`；目前 Renderer 使用 base 座標，variant-specific 座標 TODO |
| 12 | `tsmiPrintText_Click` | 323-378 | 列印文牒 (含大廳名+地址合成) | ✅ 已實作 (核心 PDF, base variant) | `GET /api/v1/reports/text?signupId=` | 2 變體 `ChooseText`；PhotoAddress 25×605px 圖檔 TODO |
| 13 | `tsmiPrintWorship_Click` | 380-403 | 列印普桌 (含格式選擇) | ✅ 已實作 | `GET /api/v1/reports/worship?signupId=`（10.5×15 單張）＋ `GET /api/v1/reports/worshipa4?signupId=`（A4 四合一，v2.7.3） | 6 變體 `ChooseWorship`；**不限 SignupType**（2026-07-18 對齊舊系統選什麼印什麼，撤回原 422 WORSHIP_ONLY_TYPE_4）；worship2.png 背景已嵌入；2026-07-04 六變體各自座標 + 直書 Stack + GroupFontPt 縮字（每格 5 字）+ 同欄上下排全形空格 |
| 14 | `tsmiDelete_Click` | 405-426 | 刪除報名紀錄 (確認對話) | ✅ 已實作 | `DELETE /api/v1/signups/:id` | `DeleteSignupHandler` 硬刪除（沿用舊行為）；SignupLog 保留作審計 |
| 15 | `tsmiLog_Click` | 428-445 | 顯示報名修改日誌 | ✅ 已實作 | 前端 nav `/signups/:id/logs` + `GET /api/v1/signups/:id/logs` | 選單「瀏覽歷程」`actionLogs(item)` → `navigateByUrl('/signups/:id/logs')` → `signup-logs-page` + `ListSignupLogsHandler` |
| 16 | `btnPrint_Click` | 447-653 | **複合邏輯：編號範圍查詢 + 5 種列印類型**（206 行；含 1148-1228 RDLC 薦牌 9 變體選擇、1335-1357 文牒 2 變體、1554-1593 普桌動態字級） | ✅ 已實作 | `POST /api/v1/reports/batch` | `BatchReportHandler` + `SignupRepository.SearchByNumberRangeAsync`（編號範圍 + year/yearGte/ceremony/signupType 篩選）。**2026-08-31 新增第三種選取模式 `searchQuery`**（「選取符合條件的全部 N 筆」，走無上限的 `SearchAllAsync`；搜尋改分頁後前端湊不出完整 id 集合）＋修掉 `SearchByIdsAsync` 的 SQL 2100 參數上限（既有 bug，勾超過 2100 筆會炸）+ 5 種 reportType（reuse `ReportModelBuilders` 共享單筆 handler 邏輯）+ `PdfSharpMerger` 合併；worship 不另限 SignupType、只跟隨呼叫端篩選（2026-07-18 解鎖，同舊 case 5）；錯誤碼 `編號錯誤` / `報表類型錯誤` / `BATCH_NO_SIGNUPS`。**2026-07-28**：UI 改走 job 版 `POST /api/v1/reports/batch/jobs`（+ GET 進度 / GET file / DELETE 取消），查詢與驗證邏輯不變（`BatchReportHandler.ResolveAsync`）、渲染搬到 `BatchReportComposer`；**進度回報與取消是新版加值，舊系統無對應**（舊 `btnPrint_Click` 全程凍結 UI）。同步版 endpoint 後端保留為相容契約與整合測試。**2026-07-31**：起迄改為只需填一端（只填一端＝另一端補同值、只印那一筆），兩端皆空才是 400「編號錯誤」；舊 `nudStart`/`nudEnd` 兩格必填，此為新版加值。**2026-08-02**：同步版 `POST /reports/batch` 與分段用的 `POST /reports/batch/plan` 已移除，`batch/jobs` 成為唯一入口；成品合併成單一 PDF（＝舊 `CombinePDFs`），後端改串流落檔以解除 PdfSharp 2 GB 上限 |
| 17 | `btnExportExcel_Click` | 655-728 | 匯出搜尋結果為 Excel | ✅ 已實作 | `POST /api/v1/signups/export` | `ExportSignupsHandler` 用 ClosedXML (.xlsx)；32 欄對齊舊順序。**2026-08-31 改為直接注入 `ISignupRepository` 走 `SearchAllAsync`**（不再 reuse `SearchSignupsHandler`）——搜尋加了分頁之後繼續共用等於讓匯出被靜默截斷成一頁，而舊系統匯出的是整個 grid＝全部搜尋結果。正規化改走共用的 `SignupQueryNormalizer`，確保匯出與搜尋是同一組 WHERE |
| 18 | `cbSearchName_CheckedChanged` | 730-741 | 切換姓名搜尋鍵啟用 | ✅ 已實作 | 前端 form logic | `signup-list-page` `scopeName` checkbox；任一 scope* 勾選 → 啟用 `searchKey` 輸入（見 #43）。**刻意偏離：5 個 scope 預設全勾**（舊 Designer 未設 `Checked`＝全不勾），2026-07-28 使用者指定 |
| 19 | `cbSearchLivingName_CheckedChanged` | 743-754 | 切換陽上名搜尋鍵啟用 | ✅ 已實作 | 前端 form logic | `scopeLivingName` checkbox 驅動 searchKey 啟用 |
| 20 | `cbSearchDeadName_CheckedChanged` | 756-767 | 切換亡名搜尋鍵啟用 | ✅ 已實作 | 前端 form logic | `scopeDeadName` checkbox 驅動 searchKey 啟用 |
| 21 | `cbSearchPhone_CheckedChanged` | 769-780 | 切換電話搜尋鍵啟用 | ✅ 已實作 | 前端 form logic | `scopePhone` checkbox 驅動 searchKey 啟用 |
| 22 | `cbShowAll_CheckedChanged` | 782-793 | 切換完整欄位顯示 | ✅ 已實作 | 前端 grid columns | `showAll` signal（`toggleShowAll`）。**2026-07-29 起不持久化**：原本用 effect 寫 `localStorage['ceremony.signupList.showAll']`，客訴「不用預設勾選」→ 每次開頁一律不勾（舊系統 `cbShowAll` 同樣是每次開 Form 都未勾，此改動反而更貼近舊行為） |
| 23 | `dgvSignups_DataBindingComplete` | 795-805 | 資料繫結完成後調整欄位顯示 | ✅ 已實作 | 前端 grid hook | 欄位可見性由 `showAll` signal + computed 欄位清單驅動（取代繫結後 hook）|
| 24 | `LoadSearchSignups()` public | 807-864 | **複合邏輯：動態述詞搜尋 + 結果繫結** (OR/AND 組合，PredicateBuilder) | ✅ 已實作 | `GET /api/v1/signups` | `SignupRepository.SearchAsync` 用 Dapper StringBuilder 動態組 WHERE；AND/OR 兩群組邏輯逐條對齊；用既有 `dbo.SignupView` view；LIKE wildcard escape；ORDER BY Year/CeremonySort/NumberTitle/Number**/SignupID**（末欄 tiebreaker 為 2026-08-31 分頁所需，沒有全序 OFFSET 會靜默漏列/重複列）。**2026-08-31 加分頁**：一批 200 筆、`total` 只在 page=1 為真總數。⚠️ **刻意偏離**：舊系統一次回傳全部（`.ToList()` 無 Take/Skip），新版改為捲到底自動續載——**使用者體感相同**（往下捲就有），但每次請求變小、可取消，不再出現「三台同時搜尋一起卡 8 秒」。匯出與「依條件批次列印」另走 `SearchAllAsync`（刻意無上限），維持舊系統「匯出整個 grid」的語意。**2026-07-31**：編號條件由單值 `Number = @Number` 改為區間 `Number >= @NumberStart AND Number <= @NumberEnd`，只給一端時 `SearchSignupsHandler.Normalize` 補成同值 → 退化為等值（＝舊行為）；**起迄區間是新版加值，舊 `nudSearchNumber` 只有一格** |
| 25 | `LoadCeremony()` helper | 866-883 | 載入法會下拉清單 | ✅ 已實作 | `GET /api/v1/categories` | `signup-list-page.loadCategories()` 填法會篩選下拉 |
| 26 | `LoadPrintType()` helper | 885-913 | 載入列印類型清單 (5 類) | ✅ 已實作 | enum | `REPORT_TYPES` → 右鍵列印選單項（資料卡/收據/薦牌/文牒/普桌）|
| 27 | `LoadSignupType()` helper | 915-954 | 載入報名類型清單 (5 類+全部) | ✅ 已實作 | enum | `SIGNUP_TYPES`（`shared/util/signup-type`）→ `signupTypes` 餵報名類型下拉 |
| 28 | `PrintDataCard()` helper | 956-1050 | 列印資料卡 (預覽/PDF 輸出) | ✅ 已實作 | `GET /api/v1/reports/datacard` | `DataCardRenderer` (QuestPDF) + `GenerateDataCardHandler`；25 個 TextBox 座標 + 2 lines 1:1 還原 tmpDataCard.rdlc；產 34KB PDF；Address 用文牒地址、Prepay「預繳至X年Y」（2026-07-18 對齊修正，先前誤用郵寄地址與「預繳 X Y」字樣） |
| 29 | `PrintReceipt()` helper | 1052-1146 | 列印收據 (預覽/PDF 輸出) | ✅ 已實作 | `GET /api/v1/reports/receipt` | `ReceiptRenderer` (QuestPDF) + `GenerateReceiptHandler`；每筆固定 2 頁：A4 直 21×29.7cm 上+下聯（14pt 主資訊）＋第 2 頁郵寄封面 Zipcode/Address/Name（16pt，2026-07-18 補上——先前漏印封面頁）；Year 為民國年、Fee 千分位 N0、Prepay「預繳至X年Y」（皆 2026-07-18 對齊修正） |
| 30 | `PrintTablet()` helper | **1148-1333** | **RDLC 薦牌 9 變體選擇邏輯**（動態 RDLC 檔案選擇 + 字級調整） | ✅ 已實作 (selector + base render) | `GET /api/v1/reports/tablet` | `Domain.Services.PrintTemplateSelector.ChooseTablet` 純函式 9 變體（含 0.6/0.8cm para 字級邏輯）+ `TabletRenderer` 11.5×25.4cm；單元測試 9 變體 100% 通過；**variant-specific 座標** TODO（目前全 variants 都用 base 座標）。**⚠️ 刻意偏離 legacy（2026-06-02）**：原 1179/1203 字級門檻用 `DeadName.Trim().Length > 7`（計入中間空格）；新版改用 `RealCharCount`（排除半/全形空格）。原因：使用者用姓名中間空格作刻意排版間隙，不應污染字級門檻（直書渲染仍保留間隙）。詳見 [gotchas.md](../../gotchas.md)「姓名中間空格」。**Blueprint（2026-08-06 補建）**：[get-reports-tablet.md](../api-endpoints/get-reports-tablet.md)——含 `debugGrid` 現場對位校正版；✅ **2026-08-06 更新**：`RealCharCount` 這條刻意偏離**已移除**——它擋不住真正的溢出〔客戶實印壓到「靈位」那筆是 2 位往者、每格用全形空格塞兩個人名共 8 個字素，RealCharCount 只算 6 真字、門檻沒觸發〕，卻讓沒有溢出風險的長名字被無條件縮到 0.5cm。字級起點改為一律 0.8cm，溢出改由 renderer 的可用高〔`TabletRenderer.DeadTextBottom`，三種排法共用〕唯一負責。**相對 legacy 的淨差異因此縮小**：舊 1179/1203 的字級門檻新版不再有對應規則，改為「自動縮到剛好」〔使用者 2026-08-06 定案〕 |
| 31 | `PrintText()` helper | **1335-1552** | **RDLC 文牒 2 變體邏輯**（陽上亡名判定） | ✅ 已實作 (selector + base render) | `GET /api/v1/reports/text` | `ChooseText` (2 dead → Two；其他 Base) + `TextRenderer` 36.5×26.2cm 橫；Number 1cm Bold；PhotoAddress 區塊以文字暫繪（25×605px PNG TODO）；地址用文牒地址（2026-07-18 對齊修正，先前誤用郵寄地址） |
| 32 | `PrintWorship()` helper | **1554-1696** | **RDLC 普桌 5 變體邏輯**（動態字級調整） | ✅ 已實作 | `GET /api/v1/reports/worship` | `ChooseWorship` 6 變體（按 LivingName 最高位）+ `WorshipRenderer`（RDLC 21×29.6 設計座標；實體紙兩種：10.5×15 單張 Scale 0.5／A4 21×29.7 Scale 1 給驅動 4 合 1，v2.7.3）；One/Two/Three 字級 3cm、其餘 2cm；**各變體各自座標**（One 單欄置中 / Two 雙欄 / Three 三角 / Four 2×2 / Five 上2下3 / Base 2×3 矩陣，右至左）；worship2.png 背景已嵌入 |
| 33 | `CombinePDFs()` helper | 1698-1722 | 合併多個 PDF 流 (PdfSharp) | ✅ 已實作 | `Infrastructure.Reporting.PdfSharpMerger` | PdfSharp 6.2.4（.NET 10 cross-platform，等價舊 .NET Framework PdfSharp）；介面在 `Application.Reports.IPdfMerger`；行為對齊舊 CombinePDFs 逐頁 AddPage；**2026-07-28** 呼叫點由 `BatchReportHandler` 移到 `BatchReportComposer.Render`（合併前後各加一次 `ThrowIfCancellationRequested`），合併行為本身不變。已知規模上限：`MemoryStream` 2 GB（19018 筆 datacard 會爆），屬既有限制 |
| 34 | `CreateStream()` helper | 1725-1730 | 建立列印用記憶流 | ❌ 故意捨棄 | – | WinForms RDLC/printDocument 內部；改 QuestPDF → PDF 串流路徑，不重用 RDLC |
| 35 | `printDocument_BeginPrint` event | 1732-1735 | 初始化列印頁面索引 | ❌ 故意捨棄 | – | 桌面 printDocument 生命週期；改 PDF 多頁（無需自行維護分頁索引）|
| 36 | `printDocument_PrintPage` event | 1737-1762 | 繪製列印頁面 (EMF → 影像) | ⚠️ 語意刻意不同 | Chromium PDF 檢視器 | 舊版是 `DrawImage(點陣圖, PageBounds)` **非等比拉滿整張紙**（＝永遠 fit-to-page，這才是「舊系統不用調設定」的真正原因）；**2026-08-02 新版改由 Chromium PDF 檢視器的 fit-to-printable-area 等比縮放置中**（v2.3.7 的 1:1 送印已撤回，程式不再產生任何送印選項）。代價：驅動裡選的紙必須等於 PDF 頁面尺寸，否則整份縮小置中 → 現場自訂紙張是必要前置。見 [print-channel-electron.md](../print-channel-electron.md) |
| 37 | `printPreview_PrintClick` | 1764-1799 | 啟動列印對話 (含紙張設定查詢) | ✅ 已實作（2026-08-02 對齊） | `electron/print.ts` `showViewerWindow` | **改為與舊系統同構**：開 PDF 檢視器視窗（＝ `PrintPreviewDialog`）→ 使用者按工具列列印鈕 → **Windows 原生 `PrintDlgEx`**（＝ `PrintDialog`，有印表機／份數／紙張／方向／頁面範圍與「內容」按鈕）。先前的自建對話框已移除。舊版「依 `PaperName` 撈驅動自訂 form」仍無對應——但新版根本不傳紙張參數，這件事完全交給使用者在驅動裡選，見 [infrastructure.md](../../design/infrastructure.md) |
| 38 | `PanelSearchSwitch()` helper | 1801-1838 | 切換搜尋面板控制項狀態 | ✅ 已實作 | 前端 form mode | `signup-list-page` 搜尋表單控制項狀態由 reactive form 直接管理（scope*/searchKey 啟用連動）|
| 39 | `PanelPrintSwitch()` helper | 1840-1874 | 切換列印面板控制項狀態 | ✅ 已實作 | 前端 form mode | 列印改右鍵選單項 `enabledWhen`（依選取筆數啟用/禁用），取代列印面板控制項切換 |
| 40 | `PanelControlSwitch()` helper | 1876-1910 | 切換控制面板控制項狀態 | ✅ 已實作 | 前端 form mode | 控制按鈕（修改/刪除/歷程）以選取狀態 computed 控制可用性 |
| 41 | `GetNumberText()` helper | 1912-1927 | **避 4 規則** (個位 4 → "3-1") | ✅ 已實作 | `Domain.Services.AvoidFourFormatter` | 純函式；單元測試覆蓋 |
| 42 | `ShowCompleteColumn()` helper | 1929-1936 | 切換進階欄位可見性 | ✅ 已實作 | 前端 grid columns | `showAll` signal 控制進階欄位顯示 + computed 欄位清單（**不持久化**，見 row 22）。**⚠️ 新版增強（2026-07-27，2026-07-29 收斂，無舊對應）**：搜尋面板另加「全部」checkbox（置於「範圍」上方），勾選＝解除年份/法會/類型三個範圍限制（其餘條件仍生效、仍可按搜尋），三者值保留但停用，取消勾選即以原條件重查還原。舊系統達成同一目的的做法是從 `MainForm.btnSignup_Click` 再 `Show()` 一個 SignupForm 視窗並排比對；新版為 SPA 單一 `/signups` 路由，改用同頁模式切換。詳見 [signup-management.md](../signup-management.md) §「全部」checkbox |
| 43 | `EnabledSearchKey()` helper | 1938-1942 | 啟用/禁用搜尋鍵欄位 | ✅ 已實作 | 前端 form logic | `signup-list-page` effect：任一 scope*（姓名/陽上/亡名/電話）勾選 → `searchKey.enable()`，全不勾 → `disable()` |

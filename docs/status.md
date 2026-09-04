---
title: Project Status
purpose: 追蹤本專案目前進度、待辦清單、已完成項目、阻塞項；每次任務開始/完成/卡住都要更新
applicable_when: 開始任何任務前要先讀本檔、收到新需求要新增、完成任務要移到 Done、卡住要移到 Blocked
related_agents: []
related_docs:
  - blueprints/README.md
  - workflows/feature-development.md
keywords: [status, 狀態, 進度, todo, backlog, in-progress, blocked, done, roadmap]
last_updated: 2026-09-04 (**發版 v2.7.1**〔收錄 v2.7.0 之後 5 筆：資料卡 210×150、普桌 105×150 結案、普桌改印半張紙、9/3 現場診斷紀錄、載入預繳原封搬來源那一季。五筆全是修既有行為的缺陷 ⇒ PATCH；bd0e8df 的 `feat(print)!` 指列印幾何非對外 API，同 v2.7.0 前例不升 MINOR，偏離記在條目內。無 migration。dotnet 445/151/78 綠／npm 266 綠／ng build 綠／electron:compile 0 err。⏳ 待現場 A11~A15〔A15 最需要看〕、B29，另欠 v2.7.0 的 B24~B28 與 B21〕。同日先前 (**載入預繳改為「原封搬來源那一季的資料」**〔客訴「載入 115 中元到秋季，電話卻是更早的那筆」。根因：2026-07-04 對齊稽核的「Name/Phone 一律留 null」在新版資料模型下等於丟資料——null 會被 SignupView COALESCE 回退成信眾主檔的舊值。改為原封沿用來源報名列的 Name/Phone/堂號/員工類型/固定編號，log 快照寫有效值；使用者定案分組與保號也改讀 COALESCE(s,b)，推翻 2026-07-21「預繳保號讀信眾」。dotnet 445/151/78 綠〕。同日先前 (**普桌改 10.5×15cm、內容整組等比縮 0.5**〔使用者確認實體紋飾紙尺寸。座標字面值一行未動，縮放集中在 DrawName／DrawNumber／背景圖三個出口〔Scale 0.5 ＋ OffsetYCm 0.1 垂直置中〕。⚠️ §14–§19 實體套印驗收整組作廢要重跑〔A15〕；墨跡內縮 6.2→4.2mm ＝典型雷射機邊界 ⇒ 會跳 marginRisk=clipped，不是誤報。⚠️ 中途下錯過一次結論〔把「印得出來」推論成「表單建錯」〕，教訓寫進 gotchas：印得對只證明兩邊沒對上。dotnet 443/151/78 綠〕。同日先前 (**現場實測紙張尺寸＋列印位置客訴四項**〔資料卡／普桌資料卡 210×148→**210×150**〔「無法自動選紙」的根因：2mm 超過 ±0.5mm 容差 ⇒ mismatch ⇒ 不寫入 ⇒ 手動選紙。座標一行未動〕；薦牌堂號右移 0.1／往者 1 位下移+右移 0.1／2 位下移 0.1〔⚠️ 下界不跟著下移，長名字縮 1.8%〕；文牒地址左移 0.2；普桌 4~6 位字級固定 2cm〔反向鎖〕。普桌的 105×150 **已釐清**：那張表單根本沒被用到〔尺寸不符 ⇒ 決策 9b 不選它 ⇒ 決策 12 ③ 退回 DMPAPER_USER ＋ 我們自己的 210×296〕，「能印」正是「沒對上」的結果。⚠️ 把程式改成配合它反而會印歪 ⇒ **處置是現場把表單改回 21×29.6cm、程式零改動**〔A15〕，教訓寫進 gotchas。新增 A11~A14 待實體複驗。dotnet 443/150/78 綠／npm 266 綠〕。先前 2026-09-02 (**發版 v2.7.0**〔收錄 v2.6.0 之後 4 筆：helper autorotate、決策 12〔1:1 送印＋每台校正＋自訂紙張寬高＋單一路徑〕、marginRisk、報名維護稀疏視窗。package.json 的 2.7.0 在決策 12 那批就改好了，本次補上 tag 與標頭。`feat(print)!` 的 `!` 指內部設定與列印幾何〔config key 換 printViaViewer、刪 resetPrintPathOnce〕，不是對外 API ⇒ 仍歸 MINOR，偏離記在條目內。無 migration。dotnet 443/147/78 綠／npm 266 綠／ng build 綠／electron:compile 0 err。⏳ 待現場 B24~B28 與 B21〕。同日先前 2026-09-02 (**報名維護捲動改稀疏視窗**〔客訴「按『底部』無法跳至頁面最底部、滑桿也無法一次拉到最底部」——根因是 8/31 續載版的捲軸只認已載入的批次，也就是當時就標為「需現場複驗」的 B21 取捨。使用者在「載完為止再跳」與「真總高度虛擬視窗」之間選了後者：rows 改成長度＝真總數的稀疏陣列、未載入的槽畫成佔位列、捲到哪補哪一頁，捲軸幾何改吃真總長度。後端零改動〔ORDER BY 末尾已有 SignupID tiebreaker ⇒ 隨機跳頁安全〕。四個連帶決定：捲動 debounce 120ms、trackBy 改索引並移除跨批去重、shift 範圍跨未載入區段先補頁再選、失敗的頁不記入 loadedPages。新增 Backlog：信眾維護要不要跟進。npm 266 綠／ng build 綠〕。同日先前 2026-09-02 (**決策 12 追記＋六報表辦公室篩檢**〔用 PrintSim 把六張在正式設定（1:1＋laser）下跑過：全部 100%、rotate=0、錨在紙角。**但量到一件必須處理的事**：1:1 拿掉了 fit 原本順便提供的安全內縮（薦牌上緣 fit 1.30cm vs 1:1 0.41cm，那 0.9cm 沒有任何文件記載）⇒ 薦牌墨跡最靠紙緣 4.1mm vs 典型雷射機邊界 4.2mm，只剩 0.1mm。實測六報表內縮寫進 `MinInkInsetMm`，新增 `CheckMargin` → `marginRisk` 在送印當下警告。**刻意不自動改座標**（業務決定）。新增 B28。dotnet 443/147/78 綠／npm 264 綠〕。同日先前 (**決策 12：S2~S5 一次做完——1:1 ＋ 每台校正 ＋ 自訂紙張寬高 ＋ 單一路徑**〔使用者指定「一次修改好」。① 送印基準改 **1:1**（`ScaleMode.ActualSize`）——fit 的倍率是每台印表機可列印區的函數，實測薦牌 92.7%／資料卡 94.3%／普桌 96.0%／文牒 96.8%，薦牌那 7.3% 在 25.5cm 上＝容許值的 19 倍 ⇒ 舊基準下「在某一台驗收」證明不了別台。模擬顯示 1:1 之下黑字直接落在樣板同名欄位上，**座標一行未動** ② 每台印表機一組**校正偏移**（±10mm、只有位移沒有縮放）＋ 校正頁 endpoint（**兩個十字**：一個量位移、兩個之間的距離驗縮放） ③ 表單名選不到**退到自訂寬高**（`DMPAPER_USER`）⇒ 換新電腦不必再建六張表單、不必做紙匣指派；驗證看 `GetDeviceCaps` 的實體紙不是回讀 DEVMODE ④ 對話框成為**唯一正式路徑**，換新 key `printViaViewer`、刪 `resetPrintPathOnce`、**helper 缺檔自動退回檢視器**。⚠️ 三個幾何變數同時動，靠六個 log 欄位事後分得開。⚠️ A1~A10 要重跑（使用者已接受）。dotnet 659 綠／npm 264 綠〕。同日先前 (**列印通道方向定案 ＋ S1 幾何等價修法完成**〔使用者確認客戶可接受重新檢視列印位置 ⇒ 目標架構改為**對話框路徑（唯一）＋ 1:1 實體錨定 ＋ 自訂紙張尺寸 ＋ 每台印表機校正偏移**，即業界做精密套印的標準做法。關鍵理由：`fit` 的倍率取決於**每台印表機的可列印區** ⇒ 座標本質上不可攜。B9 從 Blocked 移出——根因①（helper 少 autorotate）已修並鎖 36 條 Domain 測試；另兩個候選轉為 log 欄位，同一次現場列印就分得出來。⚠️ 記下「對話框路徑**不能**保證自動選紙，且 `not-listed` 在它身上更容易發生」。dotnet 609 綠／npm 248 綠〕。先前 2026-08-31 (**報名／信眾搜尋改為捲到底自動續載**〔法會三台同時卡 8 秒的另一半：`SearchAsync` 無 TOP 無 OFFSET，撈全部再排序。使用者定案不做分頁列，續載保留「一次看到全部」的體感。三個連帶修正缺一不可：匯出改走無上限的 `SearchAllAsync`、批次列印加 `searchQuery` 選取模式、信眾搜尋改用後端 `sortDesc`〈原寫法加分頁會拿到最舊的 200 筆〉。順手修掉 `SearchByIdsAsync` 的 2100 參數上限。P1「搜尋沒有分頁」結案；新增 Backlog：bulk delete endpoint、keyset+索引〈條件寫明〉。dotnet 365/145/78 綠 / npm 248 綠。⚠️ 三項行為變更待現場複驗，升版排非法會時段〕。先前 last_updated: 2026-08-29 (**發版 v2.6.0**〔MINOR：收 3 筆——列印方式鈕下架＋歸位、自動選紙 `not-listed`、Signups 複合索引 migration 0005。屬 MINOR 的理由：DB schema 變更＋新契約值＋config 新欄位＋移除一個使用者可見開關，且順帶補回 v2.5.3 欠的那次。⚠️ 升版要避開法會時段〈建索引短暫鎖表〉。待現場 B18/B19/B20〕。同日先前 2026-08-29 (**法會三台同時卡 8 秒的根因＋migration 0005**〔不是網路：三台各跑自己的 sidecar、只共用 DB。配號的 `MAX(Number) WITH (UPDLOCK,HOLDLOCK)` 在無索引的表上掃全表 ⇒ 鎖升級成表鎖 ⇒ 擋住所有查詢；舊系統不會是因為它的配號沒有這把鎖。加 `(Year,Cat,Type,Number)` 複合索引。⚠️ 升版要避開法會時段〈建索引會短暫鎖表〉；搜尋無分頁與 RCSI 兩項進 Backlog。待現場 B20〕。同日先前 2026-08-29 (**自動選紙分出 `not-listed`**〔現場：表單建了六張、喜好設定下拉都看得到，程式只讀得到兩張且會隨「當前選中哪張」而變。根因是 `DC_PAPERNAMES` 與列印伺服器表單是兩份清單；加 `EnumForms` 把「沒建」與「建了但驅動沒列出」分開，訊息改指向紙匣指派。⚠️ 只把話講對、沒解決問題〈紙匣數量是硬限制〉，根本解法進 Backlog P1。dotnet 347/145/75 綠 / npm 234 綠。待現場 B19〕。同日先前 2026-08-29 (**「列印方式」切換鈕下架**〔使用者要求「只留正確的那一條路」；移除鈕與整條寫入路徑，唯一入口改 `config.json`，加開機一次性歸位把已被切過的機器拉回檢視器。helper 與止血鍵全部保留〈PA2000 走檢視器根本印不出來〉。npm 234 綠 / ng build 綠 / electron:compile 0 err。待現場 B18〕。同日先前 2026-08-29 (**B9 對照組現場回報：兩條列印路徑幾何不等價**〔薦牌整份縮小／位置偏／要改橫印；定案**不分開調座標**，主嫌是對話框路徑缺 autorotate；等現場 `print-*.log` 分辨三個候選根因。已進 Blocked〕。同日先前 2026-08-29 (**報名維護欄寬兩則**〔欄寬拖把感應區 3px→14px：`.vgrid-th` 的 `overflow: hidden` 把欄界右半邊裁掉才是元凶；「編號」欄每次搜尋依結果自動調整＝舊 `AllCells`，只做這一欄、且會蓋掉手動寬。npm 234 綠 / ng build 綠〕。同日先前 2026-08-29 (**修掉「載入預繳之後整個 App 打不進字」**〔客訴：載入預繳後回報名維護，能手動輸入的欄位卡住、重開系統才恢復。根因是 `prepay-page` 是全站唯一用瀏覽器原生 `confirm()` 的頁，Electron 的原生 JS 對話框關掉後鍵盤焦點不保證回到 web contents ⇒ 症狀跨頁且比路由活得久；改走 `ConfirmDialogService.ask()`。npm 227 綠 / ng build 綠。待現場 B16〕。先前 2026-08-21 (**發版 v2.5.3**〔收 `a7cc3bc` 一筆；⚠️ 依 SemVer 規則本應是 MINOR `v2.6.0`〔新 endpoint〕，經使用者指定發 PATCH，偏離已記在該條目內〕。同日先前 (**報名編號「移動插入至…」**〔列表右鍵移位並讓中間遞補；現場回報「在此前插入」不適用於移位——插到目標位後得刪掉原本那筆、中間必留空號。新 `POST /signups/{id}/move-number`；三項定案：超出群組 MIN..MAX 擋下不 clamp、完全不寫 SignupLog、只做單筆。dotnet 562 綠 / npm 224 綠 / ng build 綠。待現場 B15〕；同輪順手修掉「刪除」的成功訊息被自己的重查清掉、從未顯示過的既有 bug〔npm 225 綠〕。先前 2026-08-18 (**發版 v2.5.2**〔PATCH；收 `58a3ece` 對話框路徑自動選紙的回饋補強 + pDevMode 為 NULL 不再靜默放棄。dotnet 554 綠 / npm 209 綠 / ng build 綠 / electron:compile 0 err。待現場 B14〕。同日先前 (**對話框路徑的自動選紙：機制有跑但選不到時不出聲**〔使用者問「選對話框時也會自動選紙嗎？開著卻不行」：會，但改的是我們帶進對話框那份 copy、時機在按下列印當下、而選不到時**原本完全沒有回饋**〈舊路徑會寫進預覽視窗標題〉。改成在 dialog-shown 當下就把警語推到預覽頁。同輪修掉真 bug：`PRINTER_INFO_2.pDevMode` 允許為 NULL，拿不到就放棄 ⇒ 自動選紙靜默失效且退回要繞開的舊機制〕。同日先前 (**v2.5.1 現場確認：印表機可以了**〔B12 通過 ⇒ STA 就是根因，決策 11 送印路徑第一次真的印出東西；B9 六報表對照組解除阻塞，它是把 `printViaDialog` 翻成預設開的唯一前置條件〕。同日先前 (**發版 v2.5.1**〔PATCH；收 `a477855` closed handler、`e8fcbef` 送印結果事後回報 + job id、`d8d6a47` STA 根因 + 止血鍵。dotnet 554 綠 / npm 203 綠 / ng build 綠 / electron:compile 0 err。待實機 B12〈要先做〉、B13、B10、B11〕。同日先前 (**決策 11 送印路徑的根因：`print` 子命令跑在 MTA ⇒ 按下「列印」就再也不回來**〔現場續報補上「對話框卡住關不掉」「其他台印表機也一樣」兩句，與「對話框顯示得出來」合起來就是診斷：卡的是我們自己那條執行緒。comdlg32 與驅動設定元件是 COM／要求 STA，而 top-level statements 的 console app 主執行緒預設 MTA ⇒ 視窗畫得出來、按下確定後的 COM 呼叫回不來。修法 `StaRunner`；CI 綠是因為 selftest 走 PD_RETURNDEFAULT〈不畫 UI、沒人按確定〉。同輪加「中止列印視窗」止血鍵〈9d 的例外不是推翻〉。待實機 B12／B13〕。同日先前 (**PA2000「按了列印，印表機沒有反應」——先把失敗變成看得見的**〔決策 11 路徑在 dialog-shown 就 resolve UI，導致對話框之後的四種結局〈printed／driver-rejected／render-failed／error〉在畫面上完全沒有差別、只進診斷紀錄 ⇒ 現場只講得出「沒有反應」。加 onFinal 回呼把結果推回預覽頁〈成功也講，措辭是「已送出到印表機佇列」不是「已列印」〉＋ helper 記 spooler job id。等現場回傳 log 與佇列狀態，見 pending-verification B11〕。同日先前 (**修 v2.5.0 客訴「列印還是不行」**〔`reference/print_error.png`：關掉預覽視窗跳主行程錯誤框 `Object has been destroyed`。根因是 `print.ts` closed handler 讀已銷毀的 `win.webContents.id`〈`41b3046` 引入，兩條送印路徑共用故與 `printViaDialog` 開關無關〉；例外把同一個 handler 後面的清理整條吃掉〈temp PDF 沒刪、`releaseReportForm()` 沒跑〉。修法是開窗當下抄 `wcId`。記入 gotchas + pending-verification B10〕。先前 2026-08-17 (**待複驗清單獨立成檔** [workflows/pending-verification.md]〔A. 實體套印 10 項／B. Windows 實機 9 項，含每項樣張路徑與「要看什麼」〕：這串最早從 **v2.4.5** 就標「待複驗」，之後每版都在自己的 Recently Done 內文寫「已跨 N 版」——但那是**散在內文的一句話**，沒有地方能回答「總共欠幾項」，到 v2.5.0 已跨**六個版本**。樣張在 HEAD 重產於 `reference/output/verify-v2.5.0/`〈76 張；⚠️ 同目錄 153 個舊檔是 08-06 產的，早於三輪座標改動、不可對位〉。清單另點名**兩處「不要當成 bug 回報」**的刻意取捨〈往者不縮字造成的越界、堂號只補 0.2cm〉。同步 Blocked 一條 + CLAUDE.md 索引。同日先前 2026-08-17 (**發版 v2.5.0**〔MINOR——本版區間含新功能 `41b3046` 決策 11 Phase 1「自帶 DEVMODE 的列印對話框送印路徑」〈新送印路徑 + per-machine 開關 `printViaDialog`，向後相容且**預設關閉**〉；另收 `ebf5130` CI-only、`e65c5bb` 資料卡 3+ 位不縮字、`c642991` 文牒 2 位置中 + 堂號上移。dotnet 554 綠〈335+145+74〉/ npm 194 綠 / ng build 綠 / electron:compile 0 err。**順帶補正**：v2.4.10 那輪漏做 conventions 發版規則 (b)，status 標頭還停在 v2.4.9，本次一併補到 v2.5.0——發版三件事要一起做完，漏掉標頭不會有任何東西報錯。⏳ 實體套印與決策 11 對照組已跨多版順延，複驗時一併清〕。同日先前 2026-08-17 (**文牒堂號 ≥2 字格上移 0.2cm**〔同輪順帶；薦牌 08-08 修過、文牒漏掉的同一個 bug，堂號格完全同型。`TextRenderer.HallTopOf`，單字格 2.6／≥2 字格 2.4。補償量沿用薦牌**客戶認可過的 0.2cm**、非幾何 0.3，回歸鎖斷言兩報表相等。4 字堂號「江蘇阜寧」回掃兩格各 2 列都印出來、墨跡塊中心 3.591→3.391。dotnet 335/145/74 綠〕。同日先前 2026-08-17 (**文牒 2 位往生者置中於兩邊堂號之間**〔客訴「名字要往右一點」〕：Two 變體原把最左欄硬錨在 `DeadLeftX`、兩欄相對距又只有 1.16299 ⇒ 整組中心偏左 0.337cm；改為 `TextRenderer.DeadTwoColumnsX(fontCm)` 以堂號中軸回推〈排在 `MatrixLayout` 之後，不寫死位移量〉，Left 11.707/12.870 → 12.04427/13.20726。Base 變體本來就在同軸上〈差 ≤0.006cm〉故零改動——本輪是把 Two 拉回同一條線、不是新規則。⚠️ 副作用刻意：Two 最左欄離預印字 0.5→0.837cm〈0.5 是下界不是等式，往右是遠離〉，不要收斂回去。dotnet 335/144/74 綠、200DPI 回掃三組中心 13.011／13.005／12.992 落差 ≤0.02cm、新增反鎖 `Text_TwoDeadNames_AreCenteredBetweenHallNames`。待實體複驗。同日先前 (**資料卡往者 3+ 位也不縮字**〔使用者指定「跟薦牌規則一樣」〕：`DrawDeadNamesInWindow` 依 `SlotTier` 分流——3+ 位改 `MatrixLayoutNoShrink`〈恆 0.6cm〉、1／2 位維持會縮〈薦牌本來就只有 3+ 位矩陣退出防線〉。代價已量化〈鏈高 ≥10 單位越過「靈」上緣，6 位×5 字約 0.90cm〉，典型姓名逐位元不變。dotnet 335/143/74 綠、舊測試改寫成反向鎖 + 新增不對稱鎖、200DPI 回掃列距 0.495→0.6cm。待實體複驗。同日先前 (**決策 11 Phase 1 實作完成**〔Domain 三支純函式〈PrintScalePolicy／PrintPageRange／PrintDialogResults〉＋ helper 的 `print` 子命令〈comdlg32!PrintDlgW ＋ PDFium FPDF_RenderPage(HDC)，**零 SetPrinter／零 journal／零預檢／零黑名單**〉＋ Electron 的 print-dialog{,-core}.ts／viewer-page.ts／viewer-preload.ts ＋ 排障列第 4 顆「列印方式」。開關 `printViaDialog` per-machine 走 mergeConfig，開著時 applyReportForm 一律回新的 `skipped-dialog-path`〈互斥不變式〉。**預設仍走舊路徑**，等六報表對照組驗收全綠才翻。dotnet 551 綠／npm 194 綠。**實作中抓到的真 bug**：`ceremony()?.getPrintPath()` 在 bridge 缺方法時是**同步** TypeError，`.catch()` 掛不上 ⇒ 整個 ngOnInit 炸掉，已改 `?.getPrintPath?.()`；是既有那個「只 stub 用得到的方法」的測試先叫的。**兩處與計畫不同**：publish 不必改資料夾發布〈PublishSingleFile 只打包 managed，native pdfium.dll 本來就留在 exe 旁〉；「再列印一次」自動落在 Phase 1〈預覽頁那顆鈕就是它〉〕。先前 2026-08-15 (**發版 v2.4.10**〔PATCH；收錄 v2.4.9 之後**唯一一筆產品變更**——報名維護右鍵兩張資料卡依報名類型互斥停用〈`a7914a9`，純前端〉。同區間另兩筆〈探針 + CI self-test〉不影響安裝檔，`Ceremony.PrintProbe` 不進 `extraResources`。dotnet 521 綠 / npm 161 綠 / ng build 綠 / electron:compile 0 err。⚠️ 待實機複驗互斥停用態與 tooltip，且 v2.4.6～v2.4.9 順延的項目**已跨五版仍未驗**〕。同日先前 (**Phase 0 探針的 CI self-test**〔開發機是 macOS，`PrintDlgW` 這類 P/Invoke 最典型的失敗是「編譯沒問題、一執行就崩」，而這支要寄給客戶做現場診斷 ⇒ 新增 `printprobe.yml` 在 `windows-latest` 上**實際執行** `--selftest`〈驗 PRINTDLG 的 x64 struct 版面、PrintDlgW 進入點〈PD_RETURNDEFAULT，不畫 UI〉、GetPrinterDriver 的 cVersion、GDI StartDoc→EndDoc 全鏈路〉並上傳 exe artifact。首跑全綠。**意外收穫**：runner 的 Microsoft Print to PDF 本身就是 v4 驅動而這條路完全正常 ⇒ 壞的不是「v4 世代」而是**那份轉換是誰寫的**；連帶讓「其他印表機是 v3 所以沒事」這個推論變得不可靠〕。同日先前 (**決策 11 起案：把列印工作拿回來（復刻舊系統的列印對話框），Phase 0 探針完成**〔PA2000 GX 排障 ①③④ 全走完仍**完全印不出來**〈列印鈕呈灰色，先前以為「會噴但還能印」是錯的〉；現場證據排除我們的寫入 ⇒ 判給驅動側。方向：C# helper 直接 P/Invoke `comdlg32!PrintDlgW` 自帶 hDevMode，繞開 v4 驅動的 DEVMODE→PrintTicket 轉換，連帶拿掉決策 9a~9d 整個系列。已定案三項：縮放複製現行 Chromium 的 fit-to-printable-area〈座標表不作廢但對照組仍要做〉、終局完全取代、操作流程照舊系統〈預覽窗 + 自己的列印鈕，不自動跳對話框〉。新增 `backend/src/Ceremony.PrintProbe/`〈一次性、不出貨〉：單一可雙擊 exe，回答驅動 cVersion／對話框行為／列印鈕狀態／能否出紙，並 dump GetDeviceCaps。**下一步是阻斷性的**：客戶先重開機〈唯一沒驗過的假設：spooler 卡在 9d 那次 SIGKILL 的壞狀態〉再跑探針〕。同日先前 (**報名維護右鍵：兩張資料卡依報名類型互斥停用**〔使用者提問定案：全普桌選取鎖「列印資料卡」、全非普桌鎖「列印普桌資料卡」、**混選兩者皆可**；「列印普桌」牌位與列印預覽頁下拉都不套。開工前先攤開它部分推翻 §16 的 2026-07-18 客訴解鎖——差別在當年單向鎖會走到「什麼都印不了」，本版互斥永遠有一張可印。實作只在 `signup-list-page.ts` 加純函式 `dataCardGate`，shared 元件與後端零改動；npm 161 綠〔+5，全前端第一組 context-menu 測試〕、ng build 綠、electron:compile 0 err。⚠️ 純前端、尚未發版〕。先前 2026-08-14 (**薦牌往者字級／間距兩項調整**〔使用者指定：3~6 位往者固定 0.6cm 不再因字數縮小〈新增 `MatrixLayoutNoShrink`，`MatrixLayout` 與其餘 3 個呼叫端不動〉；2 位欄距 0.1→0.3cm、長名門檻 8→7 字素〈1 位維持 8，刻意不同〉。⚠️ 3+ 位的溢出防線就此拿掉是使用者在量化代價後〈6 位×5 字 → 越過「靈」約 1.0cm〉明確選的，已用**反向鎖**而非刪斷言釘住。典型 3~4 字姓名逐位元未變。dotnet 521 綠，待實體套印複驗。**可轉移教訓：刻意的洞要用反向鎖＋共用工具分岔＋常數旁註記三件套釘住，否則會被「好心修正」掉**〕。同日先前 (**資料卡右側窗框補印堂號**〔客訴「資料卡右邊的列印沒有印到堂號，參考一下薦牌」。根因不在座標而在管線——2026-07-03 判定「資料卡沒有堂號欄」把 `HallName` 從 Model／DTO／Builder／Renderer 轉接四層整條移除；已四層接回，版面比照薦牌〈拆兩半分列窗框內「故」字左右〉，可用帶下界＝往者矩陣上緣、與往者共用同一常數。dotnet test 515 綠，待實機套印複驗。**可轉移教訓：判定「這張表沒這欄位」要保留欄位只是不畫，不要從 model 整條移除**〕。先前 2026-08-12 (**新增報名「列印資料卡」依報名類型自動挑卡**〔使用者提問定案：普桌 SignupType=4 → 普桌資料卡 `worshipcard`、其餘 → `datacard`，按鈕文字同步變。只改前端一顆按鈕，後端/Electron 全鏈路本就支援；判斷用**存檔當下的類型快照**而非下拉即時值〔存完表單不關閉，改了下拉沒再存檔會印錯版面〕，快照入跨路由草稿、按取消歸零。與 §16「普桌不檢查 SignupType」不衝突——那是**明示選擇**入口不得被否決，這是**系統代選**時要選對，已補 §16 適用範圍 + 新增 §16.1。順帶修三處 2026-07-18 解鎖後的文件殘句 + 補 glossary 缺漏的「普桌資料卡」詞條。npm 156 綠〔+1〕、ng build 綠。⚠️ 尚未發版、待實機複驗自動選紙是否套到「普桌資料卡」form〕。先前 2026-08-11 (**發版 v2.4.8**〔PATCH；收錄 v2.4.7 後三筆：`mergeConfig` per-key merge〔自動選紙開關活過重開機〕、批次列印表單編號起訖重疊、移除「單筆列印」分頁。**移除分頁移掉的是 UI 入口不是能力**，故仍屬 PATCH。npm 155 綠 / dotnet 295-138-74 綠。⚠️ 待實機複驗，且 v2.4.6／v2.4.7 順延的項目**已跨三版仍未驗**，複驗時一次清掉〕。同日先前 (**移除列印預覽的「單筆列印」分頁**〔使用者：「客人根本不知道 Signup ID 是什麼」。先確認能力不會消失——單筆／多筆的正式入口是報名維護右鍵選單，本頁批次把起迄填同一個編號就印一筆——才移除 mode tabs 與整個 singleForm；副標補一句指路。新判準：**要使用者輸入的識別碼，必須是他在畫面上看得到的那一個**。npm 155 綠（+1）。⚠️ 純前端、**尚未發版**〕。同日先前 (**修「批次列印表單編號起訖重疊」**〔用 Playwright 掃 380–1100px 量矩形，**推翻了客訴附帶的「寬度不夠才會」前提——每個寬度都重疊**：`.field` 是 grid、子項 min-width 預設 auto ＝ input 固有寬 190px，`width:100px` 只縮到 label 的盒子。修法：窄欄位 `min-width:0`（不做全域）＋新增 `.field-group` 讓成對欄位一起換行＋checkbox `nowrap`。八個寬度零交疊、零水平溢出，npm 154 綠（+3）。⚠️ 純前端版面、**尚未發版**〕。同日先前 (**修「自動選紙開關活不過重開機」**〔現場 `print-*.log` 連著三行 `form-preselect-toggled {enabled:false}` 反推：bootstrap 的種子覆寫是整包 assign，`printFormPreselect` 每次開機被清掉 → 新增 `electron/config-merge.ts` 的 `mergeConfig` per-key merge，`/setup` 存檔同步；另補 `app-start` log 行。npm 151 綠（+5）。⚠️ 待實機複驗、**尚未發版**〕。同日先前 (**發版 v2.4.7**〔PATCH；收錄決策 9e〔排障鈕搬出預覽工具列，改成一開頁就在〕與登入頁 logo 相對路徑。**v2.4.6 的現場 SOP 第二步在實際故障時走不到**，本版才真的成立。npm 146 綠 / dotnet 295-138-74 綠。⚠️ 待 Windows 安裝版實機複驗，v2.4.6 的待驗項目一併順延〕。同日先前 2026-08-11 (**修兩件使用者回報**〔① 「工具列沒看到」＝ v2.4.6 的三顆排障鈕掛在 `@if (previewUrl())` 之內的預覽工具列，**要先產出 PDF 才看得到**，而它們要救的正是產不出 PDF 的情況 → 獨立成頁面上方永遠在的 `.trouble-bar`（決策 9e，判準：復位鍵的可見性不得依賴任何會被故障本身破壞的前提）；② 登入頁 logo 破圖＝`src="/logo.png"` 絕對路徑不吃 base href，桌面版 `file://` 下解成磁碟根目錄 → 改相對路徑，全 repo 唯一一處。ng build 綠、npm 146 綠（+5 回歸鎖），**兩項皆待安裝版實機複驗**〕。先前 2026-08-10 (**發版 v2.4.6**〔PATCH；收錄 v2.4.5 後三筆：決策 9d〔出過一次事就永遠不碰那台驅動〕、決策 10〔關掉預覽後把焦點交還主視窗〕、排障 ④ 的「印表機設定」按鈕。現場新 SOP：卡住 → 「自動選紙：關」→ 「印表機設定」改一次紙 → 再印，**全程不必找檔案**。⚠️ 整版待 Windows 實機複驗——**發版是為了讓這些能在現場驗，不是已驗完**〕。同日先前 (**排障 ④ 做成「印表機設定」按鈕、否決「安裝時刪檔」**〔使用者回報「客戶找不到那些檔案」〕：新增工具列按鈕叫 `rundll32 printui.dll,PrintUIEntry /e /n "<預設印表機>"`——覆寫壞掉 DEVMODE 的是 Windows 自己的 UI 不是我們；否決安裝時刪檔的三個理由〔提權帳號的 `$APPDATA` 可能是別的 profile、真正要復位的不是檔案、還原快照刪掉比留著糟〕；並寫死「現場的復位動作一律要有 UI 入口」。npm 141 綠。同日先前 (**決策 10：關掉列印預覽後把焦點交還主視窗**〔客訴「列印完把預覽關掉，系統畫面會自動跳到後面」；根因是 Windows 關窗把焦點交給 z-order 的下一個視窗，`parent`（owner）不保證焦點回到 owner。新增 `electron/window-focus.ts`，兩個開窗點都掛，且只在「預覽關閉當下持有焦點＋主視窗未 destroy／未最小化」才搶。npm 139 綠，**Windows 實機待複驗**〕。同日先前 (**PA2000 客訴第四輪 → 決策 9d「出過一次事就永遠不碰那台驅動」**〔症狀從噴 `0x80010105` 變成**按下列印鈕整個 app 卡死、只能重啟**；推理：9c 是 fail-closed ⇒ 早就不寫入 ⇒ 只剩**接觸本身**——COM 呼叫被 3 秒 `SIGKILL` 殺在半路，之後 modal 的 PrintDlgEx 等不到 provider 就 disable 掉 owner 視窗。處置：失敗印表機黑名單＋逾時只停止等待不強制終止（`--budget-ms`/`onLate`/`skipped-helper-busy`）＋使用者按得到的「自動選紙」開關。dotnet 295 綠 / npm 134 綠；**Windows 實機待複驗、尚未發版**〕。先前 2026-08-08 (**發版 v2.4.5**〔PATCH；收錄 v2.4.4 後三筆：薦牌位置三項調整、PrintTicket 預檢〔決策 9c〕、移除對位校正選單項。⚠️ 薦牌待客戶實體套印、PrintTicket 待 Windows 實機——**發版是為了讓這兩件在現場驗，不是已驗完**〕。同日先前 (**薦牌列印位置三項調整**〔使用者指定〕：陽上 1/2 位左移 0.1＋下移 0.2cm〔可用高維持 5.5＝**整塊下移**，下界 19.70389 刻意比 3-6 位矩陣框底低 0.2、不再重合〕；堂號該格 ≥2 字時 Top 6.3→6.1〔根因是橫排欄位換行成兩列、但 vMiddle 只用單字高算置中〕；往者 ≥8 字素 → ParaFontSize 起點 0.6cm ＝**回復舊系統原始規則**，但語意是**起點**、字數改以**字素計含空格**。⚠️ 08-06「字數門檻擋不住溢出」的判斷**仍成立**——溢出防線 DeadTextBottom 未動，現為兩層並存〔可用高＝溢出防線、字數門檻＝美觀上限〕；資料卡同源一併回復〔使用者確認〕。驗證：dotnet 284/138 綠 + 200DPI 回掃**對比 HEAD 基準**〔陽上 Δx −0.102/Δy +0.191、往者 8 字下緣 13.157→12.370、編號逐位元未變〕；新增三道回歸鎖含**首次鎖薦牌 X**與 4 字堂號**丟字鎖**。**待實體套印複驗、尚未發版**。先前 2026-08-08 (**列印紙張預選加 PrintTicket 預檢（決策 9c）**：客訴 KYOCERA PA2000 在 v2.4.2 後仍噴 `0x80010105` → `SetPrinter` 前先自己呼 `PTConvertDevModeToPrintTicket`〔＝列印 UI 開設定頁走的同一條轉換〕，過了才寫；判定進平台中立的 `PrintTicketPreflight`，新增兩個 `formResult`、**fail-closed**、還原路徑刻意不預檢。順帶修掉排障 runbook 那條方向錯誤的「記事本也噴 ⇒ 與本程式無關」。回歸鎖 `PrintTicketPreflightTests` 4 案 + electron spec 2 案；Domain 117 綠 + npm 119 綠 + PrintForm build 0 warning + electron:compile 0 err；**Windows 實機待複驗、尚未發版**。可轉移教訓：**「我沒違反我知道的規則」≠「對方會接受」——能問就不要猜**。另記下但未動工：〈待評估：回到 WinForms PrintDialog〉。先前 2026-08-08 (**客訴復發：`0x80010105` 在 KYOCERA PA2000 上、v2.4.2 之後仍發生** → 進 Blocked，等現場三筆資料〔app 版本／`print-*.log` 的 `formResult`／`Get-PrinterDriver` 的 `MajorVersion`〕。同時修掉一條我們自己寫錯的排障判準：「記事本也噴 ⇒ 與本程式無關」**方向是錯的**〔每使用者預設 DEVMODE 共用且持久化，我們寫壞了記事本一樣噴 ⇒ 會把自己留下的殘留穩定誤判成驅動問題〕，gotchas.md 與 infrastructure.md 步驟 ① 均已改；候選解法記於 gotchas：`SetPrinter` 前用 `PTConvertDevModeToPrintTicket` 預檢、轉不過就不寫。先前 2026-08-08 (**移除「列印薦牌（對位校正）」右鍵選單項**〔使用者要求「不給客人用」〕：量測工具不該佔客戶日常操作面的一格，且 08-06 客訴已結案、當下沒有現場需求。**只拿掉 UI 入口，能力完整保留**〔後端 `debugGrid`、`PrintService`／`ReportApi` 的參數與四道回歸鎖全不動；要用就遠端打 `GET /reports/tablet?signupId=&debugGrid=true` 或把選單項加回去，`signup-list-page.ts` 留了指回 blueprint 的註解〕。教訓：「現場量測工具不能 dev-gate」是**能不能在客戶機器上跑**，不等於**要不要放進客戶 UI**。npm test 116 綠。先前 2026-08-06 (**發版 v2.4.4**〔PATCH：薦牌往者壓到「靈位」的客訴修復 + 現場對位校正版；版號取 PATCH 為使用者指定——嚴格照 conventions 字面，新增 query 參數與選單項算 MINOR，但那是現場量測工具不是產品功能、且無契約破壞。使用者看得到的變更：長名往生者字級變大、往者不再壓到「靈位」、右鍵多一項「列印薦牌（對位校正）」；⚠️ 資料卡往者字級同源會一起變大〕。同日先前 (**薦牌「往者壓到預印靈位」客訴結案**：客戶實印照片逐像素重現後確認——那筆**不是四位往生者，而是 2 位、每格用全形空格塞兩個人名**〔8／7 字素〕走 2 位分支；根因是該分支可用高用 RDLC 遺留值 6.31〔比實際空隙大 0.43cm，保護上限設在真實邊界外〕，8 字素吃滿後下緣 13.89 壓進「靈位」，**與送印路徑無關**。07-21 的「>7 真字→0.5cm」門檻擋不住〔RealCharCount 不算空格，那格只有 6 真字〕。改動：(1) 三種排法下界收斂成單一 `DeadTextBottom=13.1946`〔＝矩陣沿用至今、生產無客訴的框底；1/2 位收齊過來，矩陣不動〕；(2) 字級改**自動縮到剛好**〔撤 0.5cm 門檻，8 字素→0.7cm 比舊的大且不溢出；刪 RealCharCount；⚠️ 資料卡同源需複驗〕。客戶那筆修正後 13.818→13.132。回歸鎖 2 支 + PrintTemplateSelectorTests 3 案改斷言；dotnet 277/136/74 綠 + npm 116 綠、待實體複驗。⚠️ 方法論教訓進 gotchas：「畫面上有幾個名字」≠「資料填了幾格」〔反推要用字級判分支、用與內容無關的預印特徵定標〕、「用字數當門檻擋不住版面溢出」。同日先前 (**薦牌現場對位校正版（Phase 1）**：客訴「往生者 8 字以上會超出」，追問確認是**四位往生者實印壓到預印的靈位**。查證卻與客訴矛盾——縮字規則 07-21 就有，四位走的 3+ 位矩陣 `MatrixLayout` 保證有界、下緣最遠 13.1946cm，離樣板量到的「靈」上緣 13.462 還有 0.27cm，回掃 13.144 吻合 ⇒ **問題在座標的參考基準或送印路徑，不是值調一調就好**，所以先做量測工具、不動任何座標：把既有的 `debugGrid`〔1cm 刻度格線〕接出成現場入口〔`GET /reports/tablet?debugGrid=true` + 右鍵「列印薦牌（對位校正）」，限 1 筆、檔名帶 `-calibration`〕。⚠️ **刻意不 dev-gate**——與 debugOverlay 相反，它要在客戶的 Windows 機器與實體牌位座上用。回歸鎖 GenerateTabletHandlerTests 2 案 + GET_tablet_debugGrid_returns_calibration_PDF + print.service.spec 2 案；dotnet 277/135/74 綠 + npm test 116 綠 + ng build 0 warning + electron:compile 0 err。順便補建這支長期缺的 forward 藍圖 get-reports-tablet.md。同日追加（使用者提議「有透過 template 印看看嗎」→「所有狀況輸出讓我看看」）：用 `debugOverlay` 掃過 **21 種情況**〔`reference/output/ALL_CASES_overlay.pdf` 21 頁合併版 + 加刻度版 + 單張〕。(1) **客訴的四位重現不出來**——最壞 13.170、距真實「靈」上緣 13.373 還有 0.20cm；(2) **但 2 位長名真的會壓字**〔12 字 −0.17、16 字 −0.50〕，根因即 `avail=6.31`，先前只是推算現在有回掃佐證；(3) **⚠️ 最關鍵：常見情況全擠在 13.14~13.34 這 0.2cm 帶內**〔1 位 7 字 13.157／2 位 7 字 13.144／4-6 位 13.170／1 位 12 字 13.335〕，離邊界只剩 0.03~0.23cm ⇒ **整份下移約 0.2cm 就同時全部壓字**，正好解釋「算不出重疊卻實印壓到」，也把「先用格線版排除整份縮放／位移」從保險步驟升級為**最可能的根因**。陽上全部安全〔最大 19.456 < 拜薦 20.49〕。同一輪抓到**量測基準有 0.089cm 系統性偏差**〔樣板照片 11.519×25.692cm 含紙外留白、紙緣線在 y=0.089，但 §3 座標從照片 y=0 量〕，真實「靈」上緣是 13.373 不是 13.462；**這個 bug 一直被疊圖工具自己遮住**〔`FitUnproportionally()` 把 25.692 拉伸進 25.5 剛好近似抵消〕；⚠️ 不可直接平移座標，歷次實體微調已吸收一部分。**Phase 2〔重訂往者可用區下界 + 縮字改自動縮到剛好 + 修 2 位那個 6.31 的越界 bug〕已轉 Blocked，等現場刻度回報**。同日先前 (**薦牌欄位級微調三項**：使用者指定編號右移 0.3／陽上右移 0.2／堂號右移 0.5＋下移 0.2cm，動各欄來源 `Left`/`Top`〔編號 0.5→0.8、堂號 3.9/5.9→4.4/6.4 且 Top 6.1→6.3、陽上 1 位 1.33528→1.53528／2 位 1.7825/0.80611→1.9825/1.00611／矩陣 `LivingMatrixColLeft` 0.5→0.7〕而**不動** `GlobalShiftX = -0.25`〔這三項是欄間相對位置問題，併進全域會把往者一起帶走〕；往者本輪不動。附帶解除同日稍早標記的「編號與陽上矩陣左欄落到 0.25cm、低於不可列印邊界 0.5cm 下界」風險〔現為 0.55／0.45〕。200DPI 回掃：編號 x 0.584~2.223、陽上矩陣 x 0.470~2.451 三欄都在、往者 x 4.267~6.668 未動；Infrastructure 135 綠，**未加回歸鎖**、**實體套印待複驗**。同日先前 (**格線 tooltip 改為每一格都冒**：使用者指定推翻同日「只有文字被欄寬截斷才冒」的舊系統對齊，`isTruncated()` 移除，其餘（500ms delay、表頭同規則、捲動即收、外觀）不變，空白格仍不冒；npm test 114 綠 + ng build 0 warning。同日先前 **發版 v2.4.3**〔PATCH：收緊紙張預選的寫入條件，無 API 契約變更；使用者看得到的行為變更只有「尺寸不符的表單不再被自動選用」〕。同日先前 **列印紙張預選縮小爆炸半徑**：起點是使用者對 `0x80010105` 的觀察「這問題在舊系統不會出現」——查證成立且是結構性的〔舊系統寫 process-local 的 `PrintDocument.DefaultPageSettings`、值取自驅動現成物件；我們寫全域持久化的每使用者預設 DEVMODE、位元自己組，失敗代價差一個數量級，成因是 v2.3.9 改走 Chromium 檢視器後沒有 `PrintDocument` 可綁〕。代價不對稱 ⇒ 門檻不對稱：判斷抽成平台中立的 `PrinterFormPolicy.Decide`，**只有「同名表單＋尺寸相符＋實體印表機」才寫入**——`SizeMismatch` 改成不寫〔推翻 08-04 的「仍選它」：不寫 ≠ 停在 A4 而是停在使用者目前的紙＋標題請他手動選，最壞多按幾下不是印壞〕、虛擬印表機改明確跳過。順帶修掉還原洩漏〔寫 journal 的條件從 `viewerCount === 0` 改成「journal 在不在」，舊條件下「第一個視窗 not-found ＋第二個視窗寫入成功」會寫進 DEVMODE 卻不留還原紀錄〕。⚠️ **現場影響：舊系統留下的資料卡／薦牌／文牒三張表單沒重建之前，那三種報表變成每次手動選紙**。`PrinterFormPolicyTests` 9 案〔核心：掃過所有組合、會寫入的恰好只有一格〕+ Application.Tests 275 綠 + npm test 114 綠 + PrintForm build 0 warning + electron:compile 0 err；**Windows 實機待複驗**。同日先前 (**電話欄輸入即轉半形**：使用者指定「不管全形半形輸入，結果都是半形」——後端 `ToNarrow` 早就在存檔時做，補的是前端 `appNarrowInput` directive〔三處電話欄，IME 組字結束才轉、還原游標〕與 `SearchBelieversHandler` 的 Phone 條件轉半形〔寫入存半形、條件留全形永遠撈不到〕；兩條刻意邊界：只轉電話〔姓名/地址的全形空格是直書排版資料〕、載入時不轉顯示值〔會讓 DOM 與 control 不一致、又不能在 writeValue 回呼 onChange 否則表單誤標 dirty〕；npm test 110 綠 + Application.Tests 266 綠。先前 2026-08-06 (**格線儲存格截斷 tooltip**：確認舊系統 hover 冒完整內容＝WinForms `DataGridView.ShowCellToolTips` 內建行為（只在文字被欄寬截斷時冒，舊專案零 tooltip 程式碼），使用者指定補做——新增 shared/cell-tooltip（directive 事件委派掛 .vgrid-zone，報名維護與信眾清單共用、表頭同規則、delay 500ms＝ToolTip.InitialDelay），順手修掉 `.vgrid-td` 是 flex 容器導致 `text-overflow: ellipsis` 對裸文字節點失效（長內容一直是硬切沒有 `…`）的老 bug；npm test 102 綠 + ng build 0 warning。先前 2026-08-06 (**薦牌整體左移量定案 0.25cm，08-05 的 Blocked 解除**：使用者把一度指定的 2.5cm 收回為 **0.25cm**，`TabletRenderer.GlobalShiftX = -2.5 → -0.25`〔機制不變：套在 DrawText 的單一常數、9 變體全欄位共用、欄間相對關係不變〕；200DPI 回掃 5 亡 5 陽三個帶都印得出來——編號 x 0.279~1.956、往者矩陣 x 4.267~6.693、陽上矩陣 x 0.267~2.273，全部為正＝都在 MediaBox 內〔−2.5 時編號整帶空白、陽上只剩頁緣殘影〕。⚠️ 兩處餘裕很薄、只有實體套印能判：編號與陽上矩陣左欄落到 X=0.25cm〔低於 07-05 為避開印表機不可列印邊界刻意設的 0.5cm 下界，當時客訴正是「郵」左半被裁〕；往者 3+ 矩陣左緣 4.267cm 距樣板雕花窗框內緣 4.191cm 僅剩 0.076cm。Infrastructure 135 綠，**未加回歸鎖**〔等實體套印確認 0.25 是終值再鎖 X〕。**實體套印待複驗**。先前 2026-08-05 (**發版 v2.4.2**〔PATCH：修 v2.4.0 決策 9 帶進來的 DEVMODE 一致性 bug，無契約變更；順帶補正 package-lock.json 漏改一版的 root 版號〕。同日先前 **列印客訴 `0x80010105` 已修**：「選了印表機卻跳『您的印表機已發生未預期的設定問題』」＝`RPC_E_SERVERFAULT`，根因在 v2.4.0 決策 9 自己——`WritePaperSize` 清了 `DM_PAPERWIDTH`/`DM_PAPERLENGTH` 旗標卻沒把欄位歸零、`WriteSnapshot` 還原時整包蓋回 `dmFields`〔會抹掉使用者在檢視器開著時改的雙面／方向旗標卻留著值〕，兩處都留下自相矛盾的 DEVMODE，v4 驅動做 DEVMODE⇄PrintTicket 轉換時丟例外。不變式抽成平台中立的 `DevModePaperFields`〔ForFormSelection／ForRestore／AlreadySelected〕＋ merge 後 `NormalizeUnusedPaperFields`，`AlreadySelected` 順帶補上「DM_PAPERSIZE 有設」條件；`DevModePaperFieldsTests` 12 案含雙向不變式，Application.Tests 過濾 31 綠 + PrintForm build 0 warning + electron:compile 0 err；**Windows 實機待複驗**。元教訓：`Ceremony.PrintForm` 是 net10.0-windows exe，macOS 與 CI 都跑不到 → **Windows-only 專案裡任何不需要 Win32 handle 的邏輯都該住在 Domain**〔決策 9 拆了「比對」卻沒拆「位元運算」〕。另把 `CEREMONY_PRINTFORM_EXE` 指向不存在路徑寫成受文件保證的現場止血開關，排障 runbook 進 infrastructure.md。同日先前 **薦牌整體左移 2.5cm 已實作但轉 Blocked**：`TabletRenderer.GlobalShiftX = -2.5` 套在 DrawText〔9 變體全欄位共用、欄間相對關係不變、單一改點〕，Infrastructure 135 綠；但頁面 Margin 0、內容原自 Left 0.5 起排，左移後編號與全部陽上欄位 X 變負值 → 落在 PDF 頁面外**整組不印**〔200DPI 回掃只剩往者 x 2.02~4.42cm〕，往者也移出樣板窗框。超出 MediaBox 的內容補不回來，等使用者決定位移量／是否改查送印端驅動表單尺寸。同日先前 **「新增報名」兩個入口對齊舊系統**：比對後發現舊 `SignupForm` 的工具列「新增」與右鍵「新增」是逐行重複的同一段〔有選取列就代入該列〕，新版卻把代入只留在右鍵、工具列寫死空白新增；且舊 `btnNextStep_Click:97-111` 的「//代入新增」段〔姓名填進搜尋框→跑 LoadBelievers→找到來源列選中〕先前跟著兩步驟流程一起被誤判為「故意捨棄」，導致代入新增開啟後搜尋框空白、結果表不渲染、無法就地改選同信眾別筆。修法：`openCreateOverlay` 恰選 1 筆時轉呼叫 `actionAddFrom`〔⚠️ 偏離舊 `selectedcount > 0 → SelectedRows[0]`，新系統多選是常態〕；`prefillFromSignup` 改為自動搜尋 + 選中來源列，並與「使用者點結果列」共用 `applyBelieverRow(row, { markDirty })`，順帶補回代入路徑漏帶的**預繳**與地址主檔 fallback；代入後維持 pristine〔系統帶的不算使用者輸入〕；三層 in-flight guard `prefillToken`/`believerSearchToken`/`pickToken`；來源列被 200 列上限切掉時 pin 到最前。取捨：選 1 筆按工具列新增自此不還原跨路由草稿〔草稿不被覆寫，清掉選取即可拿回〕。npm test 94 綠〔+12 案回歸鎖〕+ ng build 0 warning + electron:compile 0 err；**實機動線待複驗**。先前 2026-08-04 (**列印造字亂碼已修**：現場罕用字是 Unicode 增補平面字〔CJK Ext-B，非 Big5 造字區〕，直書路徑逐 `char` 走訪把 surrogate pair 拆成孤兒碼位 → 薦牌／文牒／普桌／超薦卡／資料卡往者全亂碼，收據與資料卡陽上因為是唯一全橫書欄位而倖存；VerticalText 改以字素為單位、SkiaSharp 垂直地址補缺字 fallback，pdftotext 實測 0 個 U+FFFD，dotnet 253/135/73 綠 + 7 條回歸鎖；**含造字的實體樣張待複驗**〔列數變少→字級變大〕。同日先前 **列印：依報表預選驅動自訂表單**——客訴「舊系統送出列印會自動找到印表機的設定，新系統不行」〔對話框有跳、列印 OK，只是紙張每次都要手動選〕；根因是 v2.3.9 決策 2 劃錯界線，舊系統除了「不記送印偏好」還會在跳 PrintDialog 前用中文表單名比對驅動紙張清單〔SignupForm.cs:1770-1787〕，少了這段就變成「一台印表機只有一個預設紙張、六種報表最多一種會對」；注入點在 Win32 的 SetPrinter Level 9〔每使用者預設 DEVMODE ＝ PrintDlgEx 初值來源，不需 admin〕，落點是新的獨立 exe Ceremony.PrintForm〔~2MB；不塞 sidecar 因為 System.Drawing.Common 的 TFM 會傳染到 IntegrationTests 讓 macOS 測不了〕；表單名 SSoT 進 ReportPageSizes.FormName、比對與 ±0.5mm 容差在 PrinterFormMatcher；尺寸不符仍選它但視窗標題掛 ⚠、not-found 同樣警告；refcount + journal 還原每使用者 DEVMODE 的副作用；helper 失敗一律不影響列印成敗、exit code 永遠 0。dotnet 253/125/73 綠 + npm test 82 綠 + ng build 0 warning + electron:compile 0 err；**Windows 實機阻斷性 spike 未做：PrintDlgEx 是否取每使用者預設 DEVMODE 當初值，不通過則本次白做**。版號 2.3.9→2.4.0。先前 2026-08-02 (發版 v2.3.9〔PATCH：使用者指定，刻意偏離 conventions 字面的 MAJOR——移除的兩支 endpoint 前端本來就沒在呼叫、API 無外部消費者；**Windows 實機 spike 未做**〕。同日先前**列印流程回歸舊系統形狀**：自建列印對話框 + silent 送印整條拆掉，改為「開 PDF 檢視器視窗 → 使用者按工具列列印鈕 → Windows 原生 PrintDlgEx」〔＝舊系統 PrintPreviewDialog → PrintDialog〕；關鍵論證是使用者指出的「舊系統 RDLC 只是排版、真正尺寸由 DeviceInfo 決定」→ 新系統對應 ReportPageSizes，紙張在產 PDF 時定案，送印端不該二次指定 → 三軸/paper.ts/print-settings 全刪；大量列印取消分段改合併成一份〔續印由原生「頁面範圍」承接〕、後端合併改串流落檔解除 PdfSharp 2GB 上限、移除 POST /reports/batch 與 batch/plan；PDF 改由主行程 streamApiToFile 取檔不經 renderer；順帶修掉「列印完卡在列印中」〔webContents.print callback 不回來 → printing signal 不解除〕。dotnet 233/124/73 綠 + npm test 56 綠 + ng build 0 warning；**Windows 實機 spike 未做：檢視器工具列列印鈕是否真的落到原生 PrintDlgEx 是單一致命未知數，不通過整個方案作廢**。先前 2026-08-01 (發版 v2.3.8〔PATCH：把 v2.3.7 弄壞的列印位置修回來；**Windows 實機對照組未做**，發版是為了讓現場拿到能跑對照組的建置〕。客訴「列印格式全部跑掉＋進不去印表機設定」：根因是 v2.3.7 把送印改成 margins:'none'+scaleFactor:100+自訂 pageSize，而 positions 那套 ±0.05cm 座標全是在改版前基準下驗收的〔座標表沒記錄驗收前提〕→ 送印基準改回「什麼都不指定」，新增 print-options.ts〔預設什麼都不傳〕並把送印攤成 scale/orientation/paper 三個獨立軸供使用者選〔預設全 driver；刻意不釘死單一基準，因為無法在開發機證明等價、現場機器各異〕、print-settings v1→v2 read 端就地遷移〔舊 scaleMode 一律重設 driver〕〔「記住」預設勾選故現場已落地舊值，只改預設值等於沒改〕、對話框加診斷區〔「用 PDF 檢視器列印」＝改版前路徑有原生「內容」按鈕，兼作對照組基準線〕、新增送印診斷紀錄 print-log.ts；ng test 131 綠、prod build 0 warning、electron:compile 0 err；**Windows 實機 V/D/A 三路對照組未做，尚未發版**；Phase 2 的 printui.dll「印表機內容」按鈕未做)；先前 2026-07-31 (大量列印分段：客訴「1000–5000 筆印到一半卡紙要整批重印」→ 新增 POST /reports/batch/plan，前端切成 200 筆一段逐段建 job 送印，峰值記憶體與總筆數無關〔PdfSharp 2GB 上限碰不到，後端串流化合併因此不必要〕，並附分段面板可暫停／單段重印；順帶修掉 SearchByIdsAsync 的 SQL Server 2100 參數上限，以及移除因分段而成死碼的 main 串流取檔路徑；dotnet 230/124/80 綠 + ng test 95 綠，Windows 實機待驗。同日先前修客訴「列印跳操作失敗請稍後再試、且沒有預覽列印」：根因是 streamApiToFile 沒建父目錄〔乾淨機器必 ENOENT〕＋ toMessage 複製 13 份把所有列印錯誤吞成通用句；同時把預覽做進列印對話框〔左 iframe 右設定，瀏覽器 preview-only〕、批次依 job.total 分流大檔略過預覽、X-Report-Page-Size 一路帶到主行程、移除無用的 ceremony:printReport IPC；ng build 0 warning + electron:compile 0 err + ng test 85 綠，Windows 實機列印待驗。同日先前修客訴「既有的寄件/文牒地址與堂號刪不掉」：信眾表單移除遺留的 mailAddress required、報名三個 handler 移除「文牒欄留空就抄寄件段」的隱性 fallback、報名堂號清空改存空字串以避開 SignupView 的 COALESCE 回退；dotnet 230/124/77 綠 + ng test 53 綠，含跑真 DB 的端到端清空驗證。同日先前搜尋「編號」改起~迄區間、批次列印起迄改為只需填一端〔只填一端＝只查/只印那一筆〕；`GET /signups` 參數 number → numberStart/numberEnd；dotnet 225 綠 + ng test 47 綠，版面待實機複驗。同日先前修客訴「報名維護切到其他功能再回來，勾的『範圍』與『顯示完整表格』被重置」：條件快照改由 `form.valueChanges` 驅動〔不必先按搜尋〕、`SignupSearchState` 新增 `showAll` 一格；仍只存記憶體故不違反 07-29「開軟體不記憶完整表格」；ng test 47 綠。同日先前修客訴「法會的預繳被錯帶到普桌」：`pickBeliever` 的預繳改取該列自身值、刪 `prefillPrepayHistory`，`GET /prepay?believerId&year` 保留但無呼叫端；新增 business-rules-implicit §19 標刻意偏離 legacy；ng test 46 綠、實機待驗。同日先前發版 v2.3.6：自 v2.3.5 起累積的 6 項客訴修復；同日先前新增報名「員工類型」下拉寬度改為＝右欄「費用」欄寬〔`.grid.basic-side` 沿用費用那組三等分軌道〕；同日先前列印通道大改：Electron 主行程接管送印〔plugins:true + setWindowOpenHandler + 自建列印對話框 + silent print + 紙張 SSoT/X-Report-Page-Size〕，修掉「有的印表機可以、有的要手動調、有的讀不到印表機」客訴，待 Windows 實機驗收；同日先前報名維護 toolbar RWD 改用 container query 三層斷點；同日先前資料卡往者 2 位左右相反修正))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))))


---

> 本檔由 Claude **自動維護**。任務開始/完成/卡住都必須更新。新增項目也要寫入。詳細規則見 [../CLAUDE.md](../CLAUDE.md) 「狀態追蹤規則」。

**Current Version**: `v2.7.1`（SemVer；版號單一真實來源為 `frontend/package.json`，UI 自動連動；規範見 [conventions.md](conventions.md) 「軟體版本規範」）

## 🔄 In Progress

> 正在進行中的任務（一次最多 3–5 項，避免並行過載）

- 🔄 **列印通道改為「自繪送印 + 1:1 + 每台校正」（S1~S5）** — Started 2026-09-02
  - Plan: `~/.claude/plans/pa2000-frolicking-cosmos.md`；Blueprint: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 11 的 2026-09-02 段
  - **起因**：KYOCERA PA2000 走檢視器路徑完全印不出來（🖨 是灰的），但對話框路徑的幾何在 B9 對照組不過（薦牌整份縮小、要改橫印）。使用者 2026-09-02 確認**客戶可以接受重新檢視與調整列印位置** ⇒ 有預算做結構性修正，而不是把座標往另一台印表機再綁一次。
  - **決定（本輪討論）**：目標架構＝**對話框路徑（唯一）＋ 1:1 實體錨定 ＋ 自訂紙張尺寸 ＋ 每台印表機校正偏移**。這是業界做精密套印（發票／支票／標籤）的標準做法。
    - **關鍵理由**：`fit` 的倍率是 `min(可列印區 / 內容)`，而可列印區是**每台印表機的硬體特性** ⇒ 「在某一台驗收 ±0.05cm」證明不了別台也對。這是「換一台印表機位置又跑掉」的結構性根因，也是 `TabletRenderer.GlobalShiftX`／`DataCardRenderer.FrameShiftX` 那些補償常數的來源。
    - **⚠️ 對話框路徑不能保證自動選紙成功**——它的紙張清單來源同樣是 `DC_PAPERNAMES`，而且它是純讀取（零 `SetPrinter`）⇒ **`not-listed` 在對話框路徑比檢視器路徑更容易發生**（檢視器那條寫過一次預設之後，那張表單就自己出現在清單裡）。它真正的優勢是「印得出來」＋「選不到時當下就講」＋「失敗會留在 log 裡」。這是 D3（自訂紙張寬高）必須做的理由。
  - **✅ S1 完成（2026-09-02）**：幾何等價修法。`DestRect` 加 `Rotate`（不留舊多載）、`ShouldRotate()` 逐字複製 Chromium `CalculatePosition()`、旋轉時長寬互換後才 fit、`DialogPrinter`／`SelfTest` 傳 `dest.Rotate`；新增 `ScaleMode.FitPhysical`（只產診斷）與 `ScalePercent()`；診斷欄位補 `scalePct`／`rotate`／`pagePt`／`paperMm`／`destRectPhysical`，`technology` 改一律記。dotnet **609 綠**（386＋145＋78）／PrintForm 建置綠／npm **248 綠**。
  - **✅ 同日新增 `Ceremony.PrintSim`（送印套版模擬）**：`backend/src/Ceremony.PrintSim/`，跨平台不出貨（比照 `Ceremony.PrintProbe`）。吃報表 PDF ＋ 假想印表機 profile，用**正式送印的那一份 `PrintScalePolicy`** 算目標矩形，畫到「實體紙」畫布上再墊 `reference/template/` 的樣板掃描件。補的是既有 `debugOverlay`（驗 PDF 內容）與實體套印（驗真實硬體）之間**沒人驗的那一層**——而 B9 壞的正是那一層。**B9 已在辦公室重現**：薦牌 `--profile swapped --legacy` 縮放 41.8%、修正後 92.7%（與 `laser` 相同）。⚠️ 不能取代 A1~A10：掃描件只準到 ±0.3~2%、profile 的可列印區是合成的。
  - **🔴 同日量到一件會影響 S2 前提的事**：`laser`（紙張完全正確、四邊 4.2mm）下六報表的縮放是 **92.7%（薦牌）～96.8%（文牒）**，不是 100%。薦牌 7.3% 在 25.5cm 上＝ **1.9cm**、兩端各偏約 0.95cm ＝ **±0.05cm 容許值的 19 倍**。這與「現行輸出被客戶接受」互相矛盾 ⇒ **現行出貨路徑（Chromium）很可能根本不是 fit-to-printable-area**。獨立佐證：gotchas 2026-07-17「不可列印邊界**整欄吃掉** Left<0.5cm」——真正的 fit 不可能讓任何東西被硬體邊界裁掉。**若成立，S2 的 1:1 不是改變行為而是修正，且可能完全不需要重調座標。** 判定很便宜：拿一張現行路徑印出來的薦牌，量兩個已知地標的間距，是 100% 還是 92~93% 一次就分得出來。在此之前 `Fit` 維持不動（S1 只修方向、不動基準）。
  - **✅ S2~S5 完成（2026-09-02，使用者指定「一次修改好」）**：
    - **S2 1:1**：新增 `ScaleMode.ActualSize`（錨定實體紙左上角、不夾可列印區、紙比內容小也不縮）＋ `PrintCalibration`（±10mm、只有位移沒有縮放、每台一組）＋ `PrintCalibrationStore`（C#）／`print-calibration-core.ts`（TS）同一份格式契約兩個實作。helper 的 `--scale` 預設改為 `actual`
    - **S3 自訂紙張寬高**：`DevModePaperFields.ForCustomSize` ＋ `PrinterFormPolicy.DecideCustomSize`（`not-found`／`not-listed`／`mismatch` 三格走退路）。**驗證靠對話框回來後 `GetDeviceCaps` 量到的實體紙**（新欄位 `paperMatch`），不是回讀 DEVMODE；`printFormNoticeForDialog` 改成 `paperMatch` 優先於 `formResult`
    - **S4 單一路徑**：換新 key `printViaViewer`（舊 key 有 `resetPrintPathOnce` 寫下的顯式 false）、刪 `resetPrintPathOnce`、**helper 缺檔在開窗當下自動退回檢視器**、`path` 一律寫並加 `fallback`、`viewerTitle` 補 `skipped-dialog-path`（原本叫使用者按一顆被藏起來的鈕）
    - **S5 校正 UI ＋ 校正頁**：`GET /api/v1/reports/calibration`（A4，**兩個十字**：一個量位移、兩個之間的距離驗縮放）＋ 排障列「列印校正」面板
    - 驗證：dotnet **659 綠**（434＋147＋78）／全解決方案建置綠／npm **264 綠**／ng build 綠／electron:compile 0 err
  - **🔴 併版風險（使用者已知並指定）**：三個幾何變數同時動 ⇒ 對照組若不過分不出是哪一個。緩解是六個判別欄位全留在 log：`rotate`（S1）／`scalePct`（S2，應為 100）／`paperMatch`＋`paperMm`（S3）／`customSize`／`calMm`／`path`＋`fallback`（S4）
  - **🔴 同日再發現：1:1 拿掉了 fit 原本順便提供的安全內縮**。量「墨跡離紙緣」：薦牌上緣 fit **1.30cm** vs 1:1 **0.41cm**——那 0.9cm 是縮放送的，沒有任何文件記載。實測六報表內縮（薦牌 4.1mm／普桌 6.2／資料卡・普桌資料卡 7.5／收據 27.3／文牒 30.2）寫進 `ReportPageSizes.MinInkInsetMm`，新增 `CheckMargin` 在送印當下比對 → `marginRisk`／`marginMm`，`clipped` 當場警告。**典型雷射機邊界 4.2mm ⇒ 薦牌只剩 0.1mm**，而「整欄被吃掉」2026-07-17 真的發生過。⚠️ **刻意不自動改座標**：薦牌編號與陽上位置是使用者逐次指定的，往內縮是業務決定，等現場那台的實際邊界回來再談
  - **⏳ 下一步**：現場驗收 **B24~B28**（**B28 最重要**：薦牌最外側的內容有沒有被吃掉）（見 [pending-verification.md](workflows/pending-verification.md)）。最重要的一句話是 B24：「**印出來的位置，跟你以前印的一樣嗎？**」——六張都要問，套印那三張（薦牌／文牒／收據）優先
  - ~~**⏳ 下一步**：S1 的現場 gate —— **印一張薦牌**（六張裡最窄長、唯一套印在預印紙上的，方向錯的訊號最大）。一句話問法：「**這張薦牌印在薦牌紙上，字有沒有落在該落的格子裡？**」~~（已併入 B24）
  - **原規劃的後續階段（已全部完成）**：S2 切 1:1 ＋ 校正層骨架（**座標重審主場**：把因 fit 而長出來的補償常數清掉，殘留偏差歸校正值）→ S3 自訂紙張寬高（`DevModePaperFields.ForCustomSize` ＋ 寫入後回讀驗證）→ S4 翻成唯一路徑（刪 `resetPrintPathOnce()`、換 key 為 `printViaViewer`、**helper 缺檔要自動退回檢視器**）→ S5 校正 UI 與校正報表
  - **⚠️ 三個動幾何的階段不得併版**（S1／S2／S3），否則對照組不過時分不出是哪一個

- 🔄 **決策 11：把列印工作拿回來（復刻舊系統的列印對話框）** — Started 2026-08-15
  - Blueprint: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 11
  - **起因**：KYOCERA PA2000 GX 排障 ①③④ 全走完仍**完全印不出來**（列印鈕呈灰色）。
    現場證據（`reference/print-20260815.log` / `print.mov` / `print.png`）已排除我們的寫入：
    兩次列印皆 `skipped-disabled`、無殘留還原檔、最後寫那份 DEVMODE 的是 Windows 自己
  - **方向**：由 C# helper 直接 P/Invoke `comdlg32!PrintDlgW`（**不是** WinForms `PrintDialog`，
    也**不是** `PrintDlgExW`），自帶 hDevMode ⇒ 繞開 v4 驅動的 DEVMODE→PrintTicket 轉換。
    這條路一次拿掉 `SetPrinter`、還原 journal、黑名單、`prntvpt` 預檢（決策 9a~9d 整個系列）
  - ⚠️ **2026-09-02 部分改寫**：「縮放複製 Chromium 的 fit」是 S1 的目標（讓 D ≡ V 先成立），**不是終局**。終局改為 **1:1 實體錨定 ＋ 每台印表機校正偏移**，見上方 S1~S5 那一項。
  - **已定案**：縮放**複製現行 Chromium 的 fit-to-printable-area**（⇒ 座標表不作廢，但對照組仍要做）；
    終局**完全取代** Chromium 檢視器送印；操作流程**照舊系統**（預覽窗 + 自己的列印鈕，不自動跳對話框）
  - **✅ Phase 0 探針已完成（2026-08-15）**：`backend/src/Ceremony.PrintProbe/`（一次性，不出貨）。
    單一可雙擊 exe，全中文有問有答、自動寫紀錄檔；一次回答四件事——
    **驅動類型 cVersion（v3/v4，目前最大的推論缺口）**、舊版對話框叫不叫得出來、
    列印鈕是不是灰的、GDI 工作能不能落到紙上；另 dump `GetDeviceCaps` 的可列印區／實體紙／
    不可列印邊界（今天「印歪」只能土法對照，有了這些才能在辦公室算偏移量）。
    macOS 上 `dotnet build` / `publish -r win-x64` 皆綠
  - **✅ 2026-08-15 現場分流有結果了（探針還沒跑就先答出來）**：客戶回報
    (a) **用 Chrome 開同一份 PDF 列印 → 一樣噴**；(b) **用 Adobe Reader 開 → 印得出來**。
    (a) 不是獨立證據（Chrome 與 Electron 同為 Chromium，共用同一套 Windows 列印後端），
    但 (b) **是**——它證明這台印表機與驅動**本身沒壞**，壞的是「讀每使用者預設 DEVMODE →
    轉 PrintTicket」那條路。⇒ **決策 11 的前提由現場證實，停損條件 3 反向出局，計畫成立。**
    ⚠️ 仍未驗的一小格：Adobe 用的是**它自己的**列印對話框，不是 `comdlg32!PrintDlgW`，
    所以「自帶 DEVMODE ＋ GDI 送印可行」已證，「`PrintDlgW` 本身可行」仍待探針。
    ⚠️ 連帶更正先前給現場的暫時解：**Edge 也是 Chromium，不能用**，只有 Adobe Reader 那條有效。
  - **✅ Phase 1 實作完成（2026-08-17，預設仍走舊路徑）**：Domain 三支純函式 ＋ helper 的 `print`
    子命令（`comdlg32!PrintDlgW` ＋ PDFium `FPDF_RenderPage(HDC)`）＋ Electron 的
    `print-dialog{,-core}.ts` / `viewer-page.ts` / `viewer-preload.ts` ＋ 排障列第 4 顆
    「列印方式」。開關是 `config.json` 的 `printViaDialog`（per-machine，走 `mergeConfig`）；
    開著時 `applyReportForm()` 一律回新的 `skipped-dialog-path`（互斥不變式）。
    dotnet **551 綠**（335＋142＋74）／npm **194 綠**／ng build 綠／electron tsc 0 err。
    - **實作中抓到的真 bug**：`ceremony()?.getPrintPath()` 在 bridge **缺方法**時是**同步**
      TypeError，`.catch()` 掛不上去 ⇒ 整個 `ngOnInit` 炸掉、排障列整條不見。已改 `?.getPrintPath?.()`。
      **是既有的 stub-only-what-you-use 測試先叫的**——那個刻意不補齊的 stub 是有價值的哨兵。
    - **兩處與計畫不同**：(a) publish **不必**改資料夾發布（`PublishSingleFile` 只打包 managed，
      native `pdfium.dll` 本來就留在 exe 旁邊）；(b)「再列印一次」自動落在 Phase 1
      （預覽頁那顆列印鈕就是它，對同一份 temp PDF 再叫一次 helper），原排 Phase 2。
  - **⏳ 下一步（阻斷性）**：客戶端**先重開機**（唯一沒驗過的假設：spooler／`PrintIsolationHost`
    卡在 9d 那次 SIGKILL 的壞狀態）→ 跑探針 → 回傳紀錄檔。
    **停損條件**：探針仍噴 `0x80010105` 或列印鈕仍灰 ⇒ 前提不成立，改走換驅動（Kyocera KX v3）

- 🔄 **Electron 包裝（Windows-only, Sidecar）+ 軟體偵測 + 備份下載 + DB 連線設定** — Started 2026-06-02
  - Blueprint: [electron-packaging.md](blueprints/electron-packaging.md)
  - Plan: 骨架 → 可打包 NSIS installer 全做完（使用者確認全範圍）
  - **新需求 3 項**：(1) 開機偵測 VC++ Redistributable + .NET 10 ASP.NET Core Runtime，缺了引導安裝；(2) 備份「下載 .bak 到 client 另存」（新後端 streaming endpoint + Electron 原生另存對話框）；(3) 首次啟動引導頁設定 DB 連線字串 → 寫 `%APPDATA%/Ceremony/config.json`
  - **架構決策（2026-06-02，取代舊敘述）**：sidecar 改 **framework-dependent .NET 10**（不再 .NET 8 self-contained）。理由：使用者要求偵測 .NET 10 runtime → 內包 runtime 偵測就無意義；framework-dependent 省去 .NET runtime（~80MB），但因列印用 SkiaSharp 原生庫，`Ceremony.Api.exe` 實測仍 ~64MB（非 ~10MB），靠 client 機器上的 .NET 10 ASP.NET Core Runtime（缺則由 prereq 偵測引導安裝）。已改寫 [infrastructure.md](design/infrastructure.md) 打包段
  - 桌面 icon：用 [reference/icons/logo.png](../reference/icons/logo.png)（1254×1254 方形現成 app icon）→ electron-builder 產 Windows .ico
  - **已完成（2026-06-02）**：
    - 後端 `GET /api/v1/backup/{file}/download`（traversal guard + 18 單元測試）、`/health` `[AllowAnonymous]`、[backend/publish.sh](../backend/publish.sh)/`.ps1`（framework-dependent .NET 10，移除 pdb）
    - Electron 殼 [frontend/electron/](../frontend/electron/)：`main`/`preload`/`config`/`prereq`/`sidecar`/`download` + `tsconfig.electron.json`
    - 前端：`src/main.ts` apiBase 覆寫、`core/platform/electron.ts`+guard、`features/prereq`、`features/setup`、備份頁下載 UI、`BackupApi` download
    - 打包：[electron-builder.yml](../frontend/electron-builder.yml)、package.json scripts/deps、icon from logo.png
    - **dev 驗證（macOS）**：dotnet build + 168+63 單元測試綠；`ng build` 0 warning；`electron:compile` 0 err；`publish.sh` 產 `Ceremony.Api.exe`(64M，無 runtime)；**`electron-builder --win --dir` 成功**（sidecar 入 resources/api、icon.ico 產出、無 pdb 洩漏）；prereq 偵測模組 mac→skip 正常
  - **✅ Windows 機打包成功（2026-06-02，本機 win32 10.0.26200）**：實機環境 node v24.13 / npm 11.6 / dotnet SDK 10.0.102；步驟（因 `dist` script 含 bash 語法，改 Windows 原生分步）：`npm install` → `pwsh backend/publish.ps1`（產 `Ceremony.Api.exe` 65MB、無 pdb）→ `npm run electron:build`（ng build 0 warning + tsc 0 err）→ `npx electron-builder --win`。產出 **`frontend/release/寶覺寺法會報名系統-2.0.0-setup.exe`（145MB，NSIS perMachine）**；sidecar 正確嵌入 `resources/api/Ceremony.Api.exe`、icon 由 logo.png 產出。code signing 跳過（無憑證，預期）。
    - **踩雷**：`backend/global.json` 指定 SDK `10.0.103`，本機只有 `10.0.102` → `dotnet publish` 起初印 SDK-not-found 警告但靠 rollForward 仍完成；建議把 global.json 降到 10.0.102 或設 `rollForward` 避免誤判
  - **✅ 寺方四項調整（2026-06-02，已重新打包）**：
    1. **安裝資料夾固定英文 `Ceremony`**：新增 [frontend/build/installer.nsh](../frontend/build/installer.nsh)（NSIS `preInit` macro 覆寫 InstallLocation 為 `$PROGRAMFILES64\Ceremony`）+ electron-builder.yml `nsis.include`；保留中文 productName/捷徑名
    2. **出廠預寫 DB 連線、跳過 /setup（連線權威 = default-config.json）**：bootstrap **每次啟動**讀打包種子 [frontend/build/default-config.json](../frontend/build/default-config.example.json) 以其連線覆寫 config.json（保留每機隨機 jwtKey）→ 改種子後立即生效、也清掉殘留舊測試連線。種子 dbHost = `192.168.1.151`（**同機部署**，程式裝在 DB 主機上 → 連自身 IP；安裝檔已帶此值）。種子含 sa 密碼 → **gitignore 不入 repo**（範例 `default-config.example.json`）；缺種子才退回 /setup。`config.ts` `readDefaultConfig`、electron-builder.yml extraResources 加 `default-config.json`
    3. **視窗移除選單列**：`main.ts` `Menu.setApplicationMenu(null)` + `autoHideMenuBar: true`（保留標題列）
    4. **立即備份直接寫 D:\Backup（不選資料夾）**：同機部署，.bak 由 SQL Server 寫本機 `Backup:Directory`（D:\Backup）即可；`backup-page.onBackup` 為單純「備份→顯示結果」（先前「先選位置再備份」已**撤回**，相關 download 另存改回備用、UI 移除）
  - **🔴 修掉「資料備份必失敗」真因**：`sidecar.ts` spawn 未設 `cwd` → single-file exe 的 ContentRoot 跑掉（變 repo root/安裝目錄）→ **appsettings.json 沒載入** → `Backup:Directory` null → 備份回 500 `BACKUP_NOT_CONFIGURED`。修：spawn 帶 `cwd = resources/api`。另 `D:\Backup` 須存在且 SQL 服務帳號可寫（dev 機已 `icacls` 授權 `NT Service\MSSQLSERVER`）
  - **✅ 實測（打包後 win-unpacked bundle，連本機 SQL；192.168.1.151 從 dev 機連不到故以 localhost 驗後端路徑）**：cwd 修好後 ContentRoot = `resources/api`、appsettings 載入、`POST /backup` **200** 寫出 ~108MB `.bak`；**`clearLog:true` 亦 200**（FULL recovery → 產 `.trn` log backup + SHRINKFILE、`logCleared=true`、`logClearError=null`）；`electron:build` 0 warning/0 err；`electron-builder --win` 成功、bundled 種子 = `192.168.1.151`
  - **⚠ 仍待實機驗證（需安裝執行）**：安裝精靈預設路徑 = `Program Files\Ceremony`、首次啟動不出現 setup 直接連線（config.json = 種子連線）、視窗無選單列、立即備份成功寫 D:\Backup、registry VC++ / .NET 10 偵測、實機列印
  - **⚠ 寺方 DB 主機需求**：`D:\Backup` 存在且 `NT Service\MSSQLSERVER`（或實際 SQL 服務帳號）可寫（舊系統已用此路徑，多半已具備）
  - **✅ prereq installers 已內建（2026-07-01）**：`frontend/build/prereqs/` 放妥 `vc_redist.x64.exe` + `aspnetcore-runtime-10-win-x64.exe`（gitignore 不進 repo，來源見 [infrastructure.md](design/infrastructure.md) 「軟體相依偵測」）；client 現場常無網路，改固定內建離線安裝檔，`launchInstaller` 不再落到 `openExternal`
  - **後續（不阻當前）**：auto-update（需內網 update server）

## 📋 Backlog

> 待辦清單，依優先級排序（P0 最高）

### P0 — 必做且急

- [ ] **回填 DB 技術數據** — 連本機 Ceremony DB 跑 8 段 SQL，把結果回填到 docs/
  - Why P0: 阻擋實作開工；其他都靠這些數據估算
  - Detail: 見 [pending-business-input.md](pending-business-input.md) §A
  - Output: 更新 [database-design.md](design/database-design.md)、[performance.md](design/performance.md)

- [ ] **召開業務需求確認會議** — 把 12 個業務問題集中問完
  - Why P0: 列印需求、訓練排程、合規策略都卡在這
  - Detail: 見 [pending-business-input.md](pending-business-input.md) §B
  - Output: 答案回填對應 blueprint / design doc

### P1 — 重要

- [ ] **信眾維護要不要也改稀疏視窗** — 2026-09-02
  - **為什麼**：報名維護已於 2026-09-02 改為稀疏視窗（捲軸代表整份結果），信眾維護仍是「只能往後接一批」的續載 ⇒ 那裡的捲軸一樣只代表已載入的部分。
  - **為什麼還沒做**：客訴不在那裡，而且信眾維護用的是**原生捲軸、沒有右鍵「底部」選單**，症狀不像報名維護那麼直接（無限捲動在網頁上是常見樣式）。
  - **要決定的**：現場有沒有「跳到最後一筆」的動線。有就照搬報名維護那一套（`rows` 稀疏陣列 + 佔位列 + debounce + 索引 trackBy）；沒有就維持現狀並在文件寫明兩頁策略不同。

- [ ] **bulk delete endpoint（取代逐筆 `api.remove` 迴圈）** — 2026-08-31
  - **為什麼**：`signup-list-page.actionDelete` 是 `for (const item of items) await this.api.remove(item.id)`——序列 HTTP、無交易、無進度、無取消，中途失敗會留下半刪狀態。勾幾百筆刪還撐得住，上萬筆不行。
  - 目前的處置是**在「選取符合條件的全部 N 筆」模式下停用刪除**（既有的勾選刪除不變），把問題擋在門外而不是解決它。
  - **要決定的**：一次交易刪 N 筆的上限、以及 SignupLog 要不要寫（移動插入至…當初定案是不寫）。

- [ ] **keyset pagination + 支撐它的索引** — 2026-08-31
  - **為什麼**：目前 `GET /signups` 走 OFFSET/FETCH。**現階段這是對的**——ORDER BY 排在 7 表 join 的 view 上、WHERE 是 `LIKE '%key%'`，keyset 買不到掃描節省（見 [get-signups.md](blueprints/api-endpoints/get-signups.md)）。
  - **觸發條件**（都滿足才做，不要提前）：① 「同一次搜尋的深捲」變成常態 ② 資料量到 50k+ ③ **索引/indexed view 已到位**。順序不能顛倒：索引不到位，keyset 只是換個寫法。
  - 屆時游標是 `(Year, CeremonySort, NumberTitle, Number, SignupID)`，要先把 `CeremonySort` 投影出來（目前刻意不放進 DTO）。

- [ ] **評估：開啟 READ COMMITTED SNAPSHOT（RCSI）** — 2026-08-29
  - **為什麼**：讓查詢完全不需要共享鎖 ⇒ 寫入永遠不擋讀。對「讀多寫少 + 偶爾長交易」是標準解，也是 migration 0005 之外的第二道保險（索引縮小了鎖範圍，RCSI 則讓讀根本不進鎖佇列）。
  - **前置條件**：需要 DBA 執行一次 `ALTER DATABASE … SET READ_COMMITTED_SNAPSHOT ON`（需獨占連線），並評估 tempdb 空間。**會改變並發語意**（讀到的是交易開始時的快照），要確認沒有依賴「讀到未提交的最新值」的地方。
  - ⚠️ 並行期舊 WinForms 系統也讀寫同一個 DB，這個設定對它同樣生效 ⇒ 要一起評估。

- [ ] **評估：自動選紙改用 DEVMODE 自訂寬高，不再依賴驅動表單 ID** — 2026-08-29
  - **為什麼**：現行做法要求每張報表都在驅動的可選紙張清單裡有同名表單，而那份清單只含「驅動內建 ＋ 已做紙匣指派 ＋ 當前選中」（決策 9f）。紙匣數量是硬限制（通常 1 紙匣 + 1 手送 vs 我們六張表單）⇒ **紙匣指派這條路治標治不完**。改寫 `dmPaperWidth`/`dmPaperLength` 則六張全都不必建表單、也不必指派紙匣。
  - **衝突點**：`DevModePaperFields.ForFormSelection` 的註解把「自訂寬高」判定成 v2.3.7 那次三報表同時失準的形狀。值得重新檢視——**v2.3.7 壞的是 Chromium 的送印參數，不是 DEVMODE 這一格**，兩者不是同一件事。
  - **前置條件**：現場實測一輪（驅動可能不吃自訂寬高，或會正規化成別的尺寸）。定案前不動 code。


- [ ] **建立 `Ceremony.Migrations`（DbUp）骨架** — DB 解除凍結後的 migration 管道
  - Why P1: 後續任何 schema 變更（密碼雜湊/索引/新表）都依賴此管道；先把骨架與部署整合做好
  - Detail: DbUp console/library 專案 + 版本化 `.sql` 嵌入資源 + 部署時冪等執行 + migration 專用高權限連線（與 runtime 帳號分離）
  - 原則: 變更須向後相容（並行運行期不破壞舊系統）；見 [data-migration.md](blueprints/data-migration.md)

- [ ] **待評估：DB 解禁後的具體 schema 變更**（各自獨立決策，非綁定）
  - `Admins.Password` 雜湊化（擴欄 + PBKDF2/Argon2）— 見 [security.md](design/security.md) #1
  - 大表搜尋索引（`Signups` 熱點欄位）— 先確認應用層手段不足，見 [performance.md](design/performance.md)
  - `audit_logs` / `login_attempts` 表、`Admins.Role`（RBAC）— 見 [security.md](design/security.md)
  - Why P1: 解凍主因多半是想做這些；但需逐項評估效益/相容性後才實作

- [ ] **列印精修：剩餘 variant 座標 + 實機驗收**（**2026-05-29 完成 4 項，見 Recently Done**）
  - ✅ 已完成：(a) Tablet 9 variant 各自 layout（座標權威抽自 9 個 .rdlc XML）(b) Text 2 variant 切換 + DeadName 座標 (c) worship2.png 背景嵌入（EmbeddedResource）(d) Text PhotoAddress 25×605px PNG（`SkiaImageHelpers.VerticalAddress`，移植 Library.cs）(e) DataCard dashed line（`SkiaImageHelpers.DashedLine`，SkiaSharp 自繪）
  - ✅ **(2026-07-04 完成) Worship 6 variant 各自座標 layout**（見 Recently Done「普桌列印修正」）→ 本項僅剩實機驗收（下方獨立項）

- [ ] **客戶實機列印驗收**（需印表機環境）— 客戶實際印 1 張 datacard / tablet / text / worship / **worshipcard（普桌資料卡，2026-07-04 新增；2026-07-18 起 template 全印白紙直印）** 對位後決定 variant 精修優先序
  - **2026-07-31 起範圍擴大**：同時要驗 Electron 列印通道（`silent:true` 能否穩定印出、自訂 `pageSize` 在有／無驅動 form 兩種機器的實測尺寸、文牒橫式會不會被轉直向），以及 actual vs fit 的三張對照組。清單見 [print-channel-electron.md](blueprints/print-channel-electron.md)「待驗證」
  - **前置**：每台 client 需在印表機驅動建 6 種自訂紙張（[infrastructure.md](design/infrastructure.md)）；並量一張現場預印的資料卡與文牒確認實體尺寸

- [ ] **列印對位 CI 自動量測（±0.05cm）**：把 PDF 渲染出的欄位座標自動量測比對 RDLC ground truth，避免人工目視驗收

- [ ] **列印模組可行性 PoC**（驗證 RDLC 直接重用 vs QuestPDF 重畫）
  - Why P1: 列印對位是最大風險；2026-05-27 新決策：先評估 RDLC 直接重用，不行才走 QuestPDF
  - 驗證項目：
    - (1) .NET Core RDLC 渲染套件評估（AspNetCore.Reporting trial / FastReport trial / Stimulsoft trial，含商用授權成本確認）
    - (2) 部署機（Windows Server）標楷體 / DFKai-SB 字型相依測試
    - (3) 印表機實機輸出對位（1 個薦牌變體）
    - (4) PDF byte stream 可否走 PDF.js 預覽 + 後端合併
  - 若全部通過 → 走 RDLC（19 個 .rdlc 直接 copy 到 backend project）
  - 若任一不通過 → 改 QuestPDF（用既有 [printing-reports-positions.md](blueprints/printing-reports-positions.md) 規範）
  - Output: PoC 報告 + 1 份對齊舊系統的 PDF + 實體列印對比照 + 技術選型決策回填 [printing-reports.md](blueprints/printing-reports.md)

### P3 — 後階段（Angular SPA 完成後再做）

- [ ] **Electron 包裝（Windows-only，Sidecar Pattern）** — Angular SPA + .NET API self-contained exe 打成單一 NSIS installer
  - Why P3: 桌面殼是最後一步；前期完全在瀏覽器開發
  - **架構決定 2026-05-28**：採 sidecar pattern；每台 client 含自己的 API instance，連集中 MSSQL 主機。詳見 [infrastructure.md 部署型態](design/infrastructure.md#部署型態2026-05-28-改為-sidecar-架構)
  - **DB 認證 = 方案 C（純文字 JSON config 存 `%APPDATA%/Ceremony/config.json`）**，trade-off 已記錄於 [security.md Sidecar 模式 DB 認證決策](design/security.md#sidecar-模式-db-認證決策2026-05-28)
  - 前置條件:
    - 客戶提供舊系統 .ico 放 [reference/icons/ceremony.ico](../reference/icons/)
    - DB 主機 IP / 帳密 / 防火牆規則確認（[pending-business-input §A](pending-business-input.md)）
    - `Backup:Directory` 改 UNC path（避免各 client 各自 .bak 散落）
  - 實作項目（預估 3–5 天）:
    - `electron/main.ts` spawn sidecar + 動態 port + ready check + before-quit kill
    - `electron/config.ts` 讀寫 `%APPDATA%/Ceremony/config.json` + 首次啟動引導頁
    - 後端加 `--urls` 動態 port 接收 + `/health` 端點（已有）
    - `electron-builder.yml` 含 `extraResources` 引入 `Ceremony.Api.exe`
    - Angular `main.ts` 從 `?apiBase=...` query string 覆寫 `environment.apiBaseUrl`
    - CORS 加 `null` / `file://` origin
    - **備份「選擇儲存位置」**（2026-05-29 延後到此）：browser SPA 無法選伺服器路徑/做原生資料夾對話框；待 Electron 殼以原生 dialog 選位置（或加 `GET /backup/{file}/download` 串流 .bak → 瀏覽器另存）。目前備份直接寫 `Backup:Directory`，前端不提供選位置 UI
  - Output: `寶覺寺法會報名系統-{version}-setup.exe`（約 180–220 MB）

### P2 — 想做

- [ ] **環境部署 4 項** — 部署位置/IP、update server、Code Signing、Sentry — 見 [pending §C](pending-business-input.md)
- [ ] **訓練導入 3 項** — 排程、並行期、緊急聯絡 — 見 [pending §D](pending-business-input.md)
- [ ] **Harness 自身**：Observability / HITL 章節化 / Iteration meta-rule / Cost tracking / doc-lint skill / PostToolUse hook
- [ ] **32 位元 Windows client 支援評估** — 2026-07-01 實測某台寺方機器為 32 位元，裝 x64-only 安裝包報「不是正確的 Win32 應用程式」
  - Why P2（先擱置）：工程量不小（後端多一條 `win-x86` publish、electron-builder 加 `ia32` target、另備 32 位元版 runtime 安裝檔、且 SkiaSharp/QuestPDF 原生庫是否有 win-x86 版未確認），且 32 位元 Windows 已停產多年，優先建議該 client 換 64 位元機器
  - Detail: 根因與決策見 [gotchas.md](gotchas.md)「安裝包是 x64-only」條目
  - 若之後真的有多台 32 位元機器（換機不可行）才評估重啟此項

## 🚧 Blocked

> 卡住中，需要外部資訊或決策才能繼續

- 🚧 **待複驗清單：19 項已完成的改動還沒被真人在紙上／實機上看過** — 2026-08-17
  - **清單在 [workflows/pending-verification.md](workflows/pending-verification.md)**（A. 實體套印 10 項／B. Windows 實機 9 項），含每項對應的樣張路徑與「要看什麼」。
  - **為什麼獨立成檔**：這些項目最早從 **v2.4.5** 就標了「待複驗」，之後每一版都在自己的 Recently Done 條目裡寫「順延未驗的項目已跨 N 版」——但那是**散在內文的一句話**，沒有任何地方能回答「現在總共欠幾項」。v2.5.0 發版時已跨**六個版本**，才做這份集中清單。
  - **樣張已在 HEAD 重產**於 `reference/output/verify-v2.5.0/`（76 張）。⚠️ 同目錄下沒有 `verify-` 前綴的 153 個舊檔是 2026-08-06 產的，**早於 08-08／08-14／08-17 三輪座標改動，不可拿來對位**。
  - ⚠️ 清單裡點名了**兩處「不要當成 bug 回報」**的刻意取捨（往者不縮字造成的越界、堂號只補 0.2cm），避免實印時白跑一輪。
  - **Waiting on**：一次實體套印場次（A 全部）＋ 一台 Windows 實機（B1~B6）＋ 客戶端重開機與那台 KYOCERA PA2000（B7/B8）。B9 決策 11 對照組是 `printViaDialog` 翻預設的前置條件。

- 🚧 **`0x80010105`（KYOCERA PA2000）— 修法已完成，等 Windows 實機複驗** — 2026-08-08
  - **已做（決策 9c，見 Recently Done）**：寫入前先跑 `PTConvertDevModeToPrintTicket` 預檢，轉不過就不寫
  - **仍待現場回報**（決定要不要再往下走）：① app 版本 ② `print-*.log` 的 `formResult`/`formError` ③ `Get-PrinterDriver -Name "*PA2000*" | fl Name,MajorVersion`
    - 若版本 < v2.4.2 → 純粹是沒更新，裝新版即可
    - 若新版仍噴 → 表示連預檢都放行了，那就得往「待評估：回到 WinForms PrintDialog」走
  - **現場止血隨時可用**：`CEREMONY_PRINTFORM_EXE` 指到不存在路徑 + 列印喜好設定覆寫一次 + 刪 `print-form-restore.json`
  - **Waiting on**：現場裝上含 9c 的建置並回報

- 🚧 **薦牌送印端整份縮放／位移的確認（降級為非阻塞）** — 2026-08-06
  - 原本的 Blocked（往者可用區下界）**已解除**：客戶實印照片確認根因是 2 位分支的 `avail=6.31`，與送印路徑無關，已修（見 Recently Done）。
  - 剩下這一項仍值得量：21 種情況掃描顯示常見情況的往者下緣普遍只離邊界 **0.18~0.23cm**，若送印端有整份位移就會整批壓字。用**對位校正版**印一張、量相鄰刻度是否為 1.00cm 即可判定。
  - ⚠️ **2026-08-08 起對位校正版沒有 UI 入口**（右鍵選單那項已移除，見 Recently Done）。要量就遠端協助直接打 `GET /api/v1/reports/tablet?signupId=...&debugGrid=true`；後端能力未動。
  - **Waiting on**：使用者現場列印回報（不阻塞任何開發）

## 📍 目前文件化進度（會話開始先讀這份）

**文件化階段：✅ 完整**。所有可由 code / 分析文件反推的內容已寫入。剩餘缺口集中於 [pending-business-input.md](pending-business-input.md)（30 項，需業務 / DBA / 客戶提供）。

**下一階段：實作期**。建議流程：
1. 業務確認會議（解鎖 [pending §B](pending-business-input.md)）+ DBA 跑 SQL（解鎖 [§A](pending-business-input.md)）
2. 啟動實作骨架（**Angular SPA 先**：純瀏覽器版 + 後端 Dapper API）
3. 列印模組 PoC 先做（風險最高）
4. 主流程一個一個搬：登入 → 信眾 → 報名 → 預繳 → 列印 → 報表（皆在瀏覽器測試）
5. **最後階段才包 Electron（僅 Windows）**：套用舊系統 .ico
6. 並行運行 → 全切換 → 舊系統下架

### 已產出文件清單（46 份）

| 類別 | 檔案 | 狀態 |
|---|---|---|
| 入口 | [CLAUDE.md](../CLAUDE.md) | ✅ |
| 路由 | [docs/status.md](status.md) / [glossary.md](glossary.md) / [business-rules-implicit.md](business-rules-implicit.md) / [pending-business-input.md](pending-business-input.md) | ✅ |
| Design × 8 | visual / frontend / backend / api / database / performance / security / infrastructure | ✅ |
| Blueprints × 7 | auth-and-admin / believer / category / signup / prepay / printing / printing-positions / data-migration | ✅ |
| Workflows | qa-testing / user-training / RPEV / feature-dev / bug-fix / code-review | ✅ |
| Reference 探索報告 × 7 | scratch/explore/01..07.md | ✅ |
| RDLC 資源 | reference/extracted-images/（worship2.png 等）| ✅ |

## ✅ Recently Done

> 最近完成的項目（保留最近 10 項或 30 天，滿了搬到 Archive）

- [x] **發版 v2.7.1** — Done 2026-09-04
  - **收錄 v2.7.0 之後 5 筆**：`5fcf3cb` 資料卡改 210×150（解掉「無法自動選紙」）／`b90abd9` 普桌 105×150 結案（那張表單根本沒被用到）／`bd0e8df` 普桌改印 10.5×15cm 半張紙、內容整組等比縮 0.5／`4bbd64b` 收錄 2026-09-03 現場診斷紀錄（三個尺寸修正都被 `paperMm` 證實）／`4068429` 載入預繳改為原封搬來源那一季的資料（見下一條目）
  - **這一版對現場的可見變化有三個**：① **資料卡／普桌資料卡改 21×15cm** —— 差的那 2mm 就是「無法自動選紙」的根因（超過 ±0.5mm 容差 ⇒ `mismatch` ⇒ 不寫入每使用者預設 DEVMODE ⇒ 退回手動選紙）；座標一行未動 ② **普桌改印在 10.5×15cm 半張紙上**，內容整組等比縮 50% ③ **載入預繳帶過來的電話／堂號／地址是來源那一季的值**，不再被信眾主檔的舊值蓋掉
  - **為什麼是 PATCH**：五筆全是修既有行為的缺陷（自動選紙選不到、印錯紙張尺寸、載入預繳丟資料），無新 endpoint／新頁面／新欄位。⚠️ `bd0e8df` 標了 `feat(print)!`——那個 `!` 指的是**普桌的頁面尺寸與內容縮放基準**，屬列印幾何的破壞性變更，**不是對外 API／資料結構**；同 v2.7.0 的 `76cea0f` 前例，依 [conventions.md](conventions.md) 仍不升 MINOR。偏離記在此。
  - 驗證：dotnet **445/151/78** 綠（整合測試跑真實 MSSQL）／npm **266** 綠／ng build 綠／electron:compile 0 err。本輪**無 migration**（DB schema 未動）⇒ 升版不建索引、不鎖表。
  - ⏳ **待現場**：[pending-verification.md](workflows/pending-verification.md) **A11~A15**（⚠️ **A15 是這一版最需要看的一張**——普桌改半張紙後 §14–§19 的實體套印驗收整組作廢要重跑；普桌送印會跳 `marginRisk=clipped`，**不是誤報**）、**B29**（載入預繳的電話／堂號是不是那一季的）。另仍欠 v2.7.0 的 **B24~B28** 與 **B21**。

- [x] **載入預繳改為「原封搬來源那一季的資料」** — Done 2026-09-04
  - **客訴**：「載入 115 年中元資料至秋季，但電話卻不是 115 年中元的電話，而是載入到更早的；其他資料也一樣，就是要載入我選的那一季留的一樣的資料。」
  - **根因**：`PrepayLoadHandler.BuildCandidate` 依 2026-07-04 對齊稽核，把新報名的 `Name`/`Phone` 一律寫 null，2026-07-21 新增的三個 per-signup 覆寫欄（堂號／員工類型／固定編號）也一律 null。null 在 `SignupView` 會 `COALESCE` 回退**信眾主檔**——使用者在 115 中元那筆報名上改過的電話存在 `Signups.Phone`，載入後卻被主檔那個更早、沒同步更新的號碼取代。**舊系統時代 `Signups` 根本沒有這些自有欄**，把「留 null」照搬到新版資料模型等於丟資料——這是一個對齊得太徹底、反而複製不出正確結果的例子。
  - **修法**：來源查詢改帶三組值——per-signup 原始值（原封寫進新報名，含 null＝「那一季本來就沒有自有值」，新報名同樣留 null 讓 view 照常回退）／信眾主檔值（算 log 快照用）／有效值 `COALESCE(s.X, b.X)`。`InsertPrepayBatchAsync` 的 INSERT 補上 `HallName, EmployeeType, IsFixedNumber` 三欄。SignupLog 是純快照、無 view 回退 ⇒ Name/Phone/HallName 寫**有效值**，MailCity/MailZone/TextCity/TextZone 由 source 查詢 join `Zipcodes` 帶入（原先一律 null）。
  - **使用者定案（AskUserQuestion）**：分組篩選（員工類型）與配號保號（固定編號）也「全部都看那一季的值」⇒ 改讀 `COALESCE(s.X, b.X)`。**推翻 2026-07-21「預繳保號維持讀信眾主檔」**（[signup-hallname-isolation.md](blueprints/signup-hallname-isolation.md)、[business-rules-implicit.md](business-rules-implicit.md) §3.1 已改寫，不留矛盾敘述）。
  - **空字串哨兵保住**：那一季明確清空的堂號（`HallName = ''`）原封帶過去 ⇒ 載入後仍是空白，不會被主檔堂號長回來（回歸鎖 1 支）。
  - 驗證：`dotnet build` 0 warning；`PrepayLoadHandlerTests` 改寫＋新增共 3 案（複製來源值／來源無覆寫時保持 null 讓 view 回退／空字串堂號），整合測試 `POST_load_withRealSource…` 補上「來源報名電話/堂號 ≠ 信眾主檔」的回歸鎖。**445 unit / 151 infra / 78 integration 全綠**（整合測試跑真實 MSSQL）。
  - 文件：[prepay-loading.md](blueprints/prepay-loading.md)（§複製欄位改寫＋歷史脈絡保留）、[post-prepay-load.md](blueprints/api-endpoints/post-prepay-load.md)（step 4 SQL、forward 對照表該列改標「刻意偏離」）、[load-prepay-form.md](blueprints/legacy-coverage/load-prepay-form.md)（本 form 自此有一項有意識的行為差異）。
  - ⏳ **待現場複驗**：實際拿 115 年中元 → 秋季跑一次，確認電話/堂號與那一季一致。

- [x] **現場實測紙張尺寸 ＋ 列印位置客訴四項** — Done 2026-09-04
  - **起點是「無法自動選紙」**：現場推斷「設定的紙張尺寸與系統內的紙張尺寸不完全相同」，回報實體尺寸為資料卡／普桌資料卡 **210×150**、普桌 105×150、薦牌 115×255。查證後——薦牌本來就是 115×255（相符）；資料卡／普桌資料卡程式裡寫的是 A5 的 **210×148**，差 2mm ⇒ 超過 `PrinterFormMatcher` 的 ±0.5mm 容差 ⇒ `formResult` = `mismatch` ⇒ 依決策 9b 不寫入每使用者預設 DEVMODE ⇒ **退回手動選紙**。這正是現場症狀的根因，已改為 `15.0`（`ReportPageSizes` + 兩個 renderer）。
  - **普桌改成 10.5×15cm，內容整組等比縮 0.5**（使用者確認實體紋飾紙尺寸後指定「普桌要改 105x150」）。做法：頁面改 10.5×15，**§14–§19 的座標／字級／格高字面值一行未動**，改在 `DrawName`／`DrawNumber`／背景圖三個出口統一乘 `WorshipRenderer.Scale = 0.5` ＋ `OffsetYCm = 0.1`（等比縮後 14.8 高垂直置中於 15.0）。等比而非分軸拉滿（葫蘆是圖，非等比會變形）；字級同乘 Scale ⇒ 排版邏輯零改動、座標表仍是權威。
  - ⚠️ **普桌 §14–§19 的實體套印驗收整組作廢，要重跑**（[A15](workflows/pending-verification.md)，本輪最需要看的一張）。另一個連帶：墨跡最靠紙緣 6.2 → **4.2mm**（PrintSim 六變體實測）＝典型雷射機不可列印邊界 ⇒ 送印會跳 `marginRisk = clipped`，**不是誤報**。
  - **2026-09-03 現場診斷紀錄（v2.7.0）事後佐證了全部三個尺寸**：`paperMm` 量到 薦牌 115×254.9（`formResult: exact`，本來就好）／資料卡 **210×149.9**／普桌 **105×149.9** ⇒ 兩個尺寸修正都對。且四筆都有 `formTarget`、**沒有 `not-listed`** ⇒ 這台機器不存在「表單至紙匣指派」問題，尺寸對上就會跳 `exact`。log 同時證明 v2.7.0 的普桌**只印出左上四分之一**（`destRect 4960x6992` 畫在 `physicalPx 2480x3542` 上），「普桌只要調字級」那個回饋來自前一版 **2.5.3 的 fit 模式**。⚠️ **唯一未解**：普桌資料卡量到 **210×144.9**，與回報的 210×150 差 5mm，待現場確認那張表單／實體卡紙（見 [pending-verification](workflows/pending-verification.md)）。另 `marginRisk: clipped` 在薦牌上已是實機事實（`marginMm 4.2x4.2`）⇒ 普桌改半張紙後必然也會跳，不是誤報。
  - ⚠️ **中途下錯過一次結論，教訓已寫進 [gotchas.md](gotchas.md)**：一度把「普桌現在印得出來」推論成「105×150 是建錯的、改回 A4 就好」。錯在——尺寸不合時程式會**忽略那張表單**、退回 `DMPAPER_USER` ＋ 我們自己的尺寸，所以**印得對只證明兩邊沒對上，不證明哪一邊對**。當時誤用的兩個佐證也一併記下：`paperMatch` 在退路生效時只是在確認我們的自我一致；舊系統寫死值在**拉伸式列印**下是設計稿尺寸、與實體紙無關。要判斷哪一邊錯，只能去量那張紙。
  - **座標一行未動**（資料卡／普桌資料卡）：1:1 錨定紙的左上角，頁高變大只是在下緣補 2mm。`debugOverlay` 另用 `TemplateScanHeightCm` 保住「照片＝座標系統」。
  - **客訴三項已實作**：① 薦牌堂號右移 0.1、往者 1 位下移 0.1＋右移 0.1、2 位下移 0.1（⚠️ 下界 `DeadTextBottom` **刻意不跟著下移**，代價是 7 字素以上的長名字縮 1.8%——已明碼標價） ② 文牒地址左移 0.2（鎖的是嵌入帶**右緣**，折兩欄時 Left 會變） ③ 普桌 4~6 位字級固定 2cm（根因：整組共用一個字級，有人 5 字名就把 4~6 位一起縮到 1.70cm；**Four 一起固定是刻意的**，否則 4 位遇長名字反而比 5 位小。同型前例＝薦牌 08-14）
  - 新增回歸鎖 3 支（普桌那支是**反向鎖**）。驗證：dotnet 443/150/78 綠 / npm 266 綠。
  - 文件：[printing-reports-positions.md](blueprints/printing-reports-positions.md) §紙張尺寸總覽／§3／§12／§14、[infrastructure.md](design/infrastructure.md) 自訂表單 runbook、[pending-verification.md](workflows/pending-verification.md) **新增 A11~A14**。
  - ⏳ **四項全部待實體套印複驗**；另待現場回答普桌尺寸。

- [x] **發版 v2.7.0** — Done 2026-09-02
  - **收錄 v2.6.0 之後 4 筆**：`7adf244` helper 補 autorotate（Chromium 縮放語意少一半，薦牌只剩四成）／`76cea0f` **決策 12**：1:1 送印 + 每台印表機校正 + 自訂紙張寬高 + 單一路徑／`e1f264b` 補上 1:1 拿掉的安全內縮（`marginRisk` 送印前警告）／`40ad0d0` 報名維護捲動改稀疏視窗（見下一條目）
  - **為什麼是 MINOR**：`frontend/package.json` 的 `2.7.0` 其實在 `76cea0f` 就已經改好（決策 12 那批），本次發版是把 tag 與 status 標頭補上。⚠️ 該 commit 標了 `feat(print)!`——那個 `!` 指的是**送印基準改成 1:1、config key 換成 `printViaViewer`、刪掉 `resetPrintPathOnce`**，屬於內部設定與列印幾何的破壞性變更，**不是對外 API / 資料結構**，故依 [conventions.md](conventions.md) 仍歸 MINOR。偏離記在此。
  - **這一版對現場的可見變化有三個**：① **列印一律 1:1 送印**（不再依印表機可列印區縮放）＋ 每台印表機一組校正偏移與校正頁 ② 表單名選不到會**退到自訂紙張寬高**（換新電腦不必再建六張表單） ③ 報名維護的捲軸現在代表**整份搜尋結果**，滑桿與右鍵「底部」拉得到真正的最後一筆（捲動途中會看到「載入中…」佔位列）
  - 驗證：dotnet 443/147/78 綠 / npm 266 綠 / ng build 綠 / electron:compile 0 err。本輪**無 migration**（DB schema 未動）。
  - ⏳ **待現場**：[pending-verification.md](workflows/pending-verification.md) **B24~B28**（決策 12 的四項驗收 ＋ 薦牌最外側會不會被印表機吃掉）與 **B21**（滑桿／「底部」拉不拉得到最後一筆）。⚠️ B24 是這一版最需要看的一批——三個幾何變數同時動過。

- [x] **報名維護捲動改為稀疏視窗（總高度虛擬化）** — Done 2026-09-02
  - **客訴原話**：「報名維護捲頁功能跑掉了，按『底部』無法跳至頁面最底部，滑桿也無法一次拉到最底部。」
  - **根因**：8/31 改成「捲到底自動續載」之後，捲軸與捲軸右鍵選單都只認**已載入**的那幾批（每批 200 筆）⇒ 「底部」只跳到已載入的最後一列（順便觸發下一批），滑桿同理。這正是當時就寫進藍圖、標為「需現場複驗」的那條取捨（B21）。
  - **使用者定案**：在「① 載完為止再跳（改動小、21,607 筆要等一百多趟）」與「② 真總高度虛擬視窗（改動大、拉到底只要 1 趟）」之間選了 **②**。
  - **做法**：`rows` 改成長度＝真總數的**稀疏陣列**（未載入的槽是 `null`，畫成「載入中…」整列佔位），捲到哪就補哪一頁；捲軸幾何（thumb 長度／`maxScrollOffset`）改吃真總長度 ⇒ 「底部」與拖曳到底都到真正的最後一筆。後端不必改：`ORDER BY` 末尾已有 `SignupID` tiebreaker ⇒ 全序成立、任意頁隨機存取是安全的。
  - **四個連帶決定**：① **捲動 debounce 120ms**（滑桿一次拖到底會掃過中間所有區段，不 debounce 就是一次拖曳打數十個請求，法會期間三台共用一台 DB）② **`trackBy` 改索引**（佔位列沒有 id）並因此**移除跨批去重**（重複最多是某列短暫出現兩次，不再是丟例外炸掉列表）③ **shift 範圍跨未載入區段先補頁再選**，超過 1000 列先問一次（少選比多選危險，列印與刪除都吃這個集合）④ 失敗的頁不記入 `loadedPages` ⇒ 捲回去自動再試。
  - **沒有跟著改的**：信眾維護仍是「只能往後接」的續載——它用原生捲軸、沒有「底部」選單，客訴也不在那裡；要不要一起改進 Backlog。
  - ⚠️ **待現場複驗**：捲動途中會看到「載入中…」的佔位列（舊版是直接沒有那些列）；表頭全選的「已載入」語意變成「使用者捲過的那幾段」。詳見 [pending-verification.md](workflows/pending-verification.md) B21。
  - 驗證：npm 266 綠（新增稀疏視窗 9 案，含「底部跳到真正最後一筆」的回歸鎖）/ ng build 綠。後端未動。
  - 文件：[signup-management.md](blueprints/signup-management.md)、[frontend-design.md](design/frontend-design.md)、[gotchas.md](gotchas.md)（新增「捲軸只代表已載入的部分」一條）、[performance.md](design/performance.md)

- [x] **報名／信眾搜尋改為捲到底自動續載（分頁）** — Done 2026-08-31
  - **解掉的是什麼**：法會期間三台同時搜尋一起卡 8 秒的**另一半**。鎖的那一半已由 migration 0005 處理；這一半是 `SearchAsync` 沒有 `TOP` 也沒有 `OFFSET`，撈出所有符合條件的列（近 40 欄）再 `ORDER BY`——實測模糊字「陳」命中 21,607 列，三台同時搜尋＝三份全表掃描 + 全量排序。
  - **選了哪條路與為什麼**：使用者定案 **不做分頁列**，改「捲到底自動續載」。舊 WinForms 無分頁、現場長年習慣一次看到全部；續載保留這個體感（往下捲就有），同時讓每次請求變小、變快、可取消。真正買到的是 **Top-N Sort**（`FETCH NEXT` 讓 Full Sort 換成只維持 N 列的堆積），而不是省掉掃描。
  - **誠實的代價**：捲到底＝一百多次請求，總 DB 工作量比一次全撈**更多**。接受它是因為使用者實務上會縮條件而不是捲完兩萬列，而且不會再有一次把三台一起卡住 8 秒。根治重複掃描的正解是 RCSI + 索引（見 Backlog），不是 keyset。
  - **三個必須一起做的連帶修正**（否則會靜默壞掉）：① 匯出 Excel 改直接注入 repository 走無上限的 `SearchAllAsync`（原本共用 `SearchSignupsHandler`，分頁後會被截成一頁）② 批次列印新增第三種選取模式 `searchQuery`（前端手上不再有完整 id 集合）③ 代入新增的信眾搜尋改用後端 `sortDesc`（原本靠「回全部、前端 reverse 取尾端 200 筆」，加 TOP N 會剛好拿到**最舊**的 200 筆）
  - **順手修掉的既有 bug**：`SearchByIdsAsync` 的 SQL 2100 參數硬上限（勾超過 2100 筆列印會炸）改 chunk 分批；`get-believers.md` 寫著 `SELECT TOP 200`「安全上限」但實作從來沒有 TOP。
  - **UI 決定**：表頭全選只選已載入的列，要選全部得再按一次「選取符合條件的全部 N 筆」（Gmail 式兩段動作）；全選模式下**停用刪除**（逐筆迴圈刪上萬筆不是可行的動作，正解進 Backlog）。
  - ⚠️ **待現場複驗**：捲軸右鍵「底部」從「跳到第 21,607 筆」變成「跳到已載入的最後一筆並觸發下一批」；同鍵值列的顯示順序因 `SignupID` tiebreaker 而固定下來；依條件列印的輸出順序用列表順序而非 `ORDER BY Number`。詳見 [pending-verification.md](workflows/pending-verification.md)。
  - 本次**不動 DB schema**（無 migration），但行為變更集中在最常用的畫面 ⇒ 比照 0005 的原則排在非法會時段上線。
  - 驗證：dotnet 365/145/78 綠（含真實 MSSQL 的分頁全序、total 語意、匯出不截斷、依條件列印涵蓋全部、同名信眾分頁）/ npm 248 綠 / ng build 綠
  - 文件：[get-signups.md](blueprints/api-endpoints/get-signups.md)、[get-believers.md](blueprints/api-endpoints/get-believers.md)、[post-reports-batch-jobs.md](blueprints/api-endpoints/post-reports-batch-jobs.md)、[signup-management.md](blueprints/signup-management.md)、[performance.md](design/performance.md)、[api-design.md](design/api-design.md)、[gotchas.md](gotchas.md)（新增三條分頁陷阱）

- [x] **發版 v2.6.0** — Done 2026-08-29，**2026-08-31 重切**
  - ⚠️ **2026-08-31 這個 tag 被移到搜尋分頁那一批之後**（使用者指定覆蓋 v2.6.0，不另開 v2.7.0）。
    依 [conventions.md](conventions.md) 本批屬 MINOR（新 query 參數 `page`/`pageSize`/`sortDesc`、
    `POST /reports/batch/jobs` 新增 `searchQuery` 選取模式、`total` 語意變更）⇒ 規則上應是 `v2.7.0`，
    **偏離已記在此**。版號維持 `2.6.0`（`frontend/package.json` 未動，UI 顯示不變）。
    ⚠️ tag 是 force-push 覆蓋已公開的指標——已抓過舊 v2.6.0 的機器要 `git fetch --tags -f` 才會更新。
  - **實際收錄 4 筆**：下方 3 筆 ＋ 搜尋改為捲到底自動續載（見上一條目）
  - **收錄 v2.5.3 之後 3 筆**：`37df57e` 列印方式切換鈕下架＋開機一次性歸位／`74a8e17` 自動選紙分出 `not-listed`／`8e46131` Signups 複合索引（migration 0005）
  - **為什麼是 MINOR 而不是 PATCH**：本輪有 **DB schema 變更**（新增索引，migration 0005）、**新的契約值**（`formResult` 多一格 `not-listed`，helper 與 Electron 兩端的 `HELPER_RESULTS` 同步）、**config 新欄位**（`printPathResetV1`），並**移除了一個使用者可見的開關**（列印方式）。全部向後相容 ⇒ 依 [conventions.md](conventions.md) 屬 MINOR。
  - **順帶補回 v2.5.3 欠的那一次**：上一版新增 `POST /signups/{id}/move-number` 按規則本應是 MINOR，經使用者指定發了 PATCH（偏離已記在該條目）。本次回到規則上。
  - ⚠️ **升版時機**：migration 在 sidecar 啟動時自動執行，建索引會短暫鎖表 ⇒ **不要在法會進行中升版**。
  - ⚠️ **這一版對現場的可見變化有兩個**：① 報表頁排障列少一顆「列印方式」，且被切成「對話框」的機器會自動拉回「檢視器」（若有機器是**刻意**要走對話框的，要重新改 `config.json`）② 自動選紙選不到紙時的訊息改了措辭
  - 驗證：dotnet 347/145/75 綠 / `Ceremony.PrintForm` 建置綠 / npm 234 綠 / ng build 綠 / electron:compile 0 err
  - ⏳ **待現場**：[pending-verification.md](workflows/pending-verification.md) B18（那顆鈕不見了、薦牌印回原位）、B19（`not-listed` 新文案）、B20（多台同時查詢還會不會一起卡）

- [x] **法會期間三台筆電同時卡 8 秒：配號的範圍鎖在無索引的表上鎖了整張 Signups** — Done 2026-08-29
  - **現場回報**：法會期間會場三台筆電同用一個 wifi，**同一時間查詢會三台一起卡住**（8 秒以上才出結果），有線無線都一樣；**舊系統不會**——一台卡住時另外兩台還能正常查詢。使用者問「這是網路的問題嗎」。
  - **不是網路**：三台各跑自己的 sidecar，唯一共用的是那台 MSSQL ⇒ 「三台同時卡」在架構上只可能來自 DB 端競爭。網路問題也不會有線無線表現一致。
  - **根因**：`Signups` 除主鍵外沒有任何索引，而所有配號路徑跑的是 `SELECT MAX(Number) … WITH (UPDLOCK, HOLDLOCK) WHERE Year/Cat/Type`。無索引 ⇒ 掃全表才算得出 MAX，`HOLDLOCK` 把掃過的每一列鎖到 commit ⇒ 鎖升級成表鎖 ⇒ INSERT 再升成排他鎖 ⇒ **那筆交易結束前所有人的查詢都在排隊**。法會期間正是新增報名最密集的時候。
  - **舊系統不會不是因為它比較好**：搜尋 SQL 幾乎一樣（同一個 `SignupView`、同樣 `LIKE '%key%'`、同樣沒分頁），差別在**它的配號沒有這把範圍鎖**。我們為了修掉搶號競態加了鎖，卻沒補上讓那把鎖能收斂的索引。
  - **處置**：migration `0005_AddSignupNumberIndex.sql` 加 `(Year, CeremonyCategoryID, SignupType, Number)` 複合索引 —— 配號改走 seek，鎖範圍縮回該群組那幾列；附帶讓搜尋的年度/法會/類型條件走索引。刻意不加 INCLUDE（搜尋要選近 40 欄，全帶進來會拖累每次寫入，而本次要解的是鎖範圍）。
  - ⚠️ **升版時機**：migration 在 sidecar 啟動時自動執行，建索引期間會短暫鎖表（未用 `ONLINE=ON`，那是 Enterprise 限定而版本未確認）⇒ **升版動作要排在非法會時段**。
  - ⚠️ **尚未做的**：① 現場鎖等待證據（`sys.dm_exec_requests`）還沒拿到，診斷是從 code 與 schema 推的 ② 搜尋仍**完全沒有分頁/筆數上限**（SLA 寫「單頁 50 筆」，實作是撈全部再排序）③ 姓名/電話的 `LIKE '%key%'` 永遠用不到索引 ④ RCSI 未開。②③④ 見 Backlog。
  - 驗證：dotnet build 綠（migration 以 EmbeddedResource 打包，csproj 用 wildcard 不必改）。**待現場 B20**
  - 根因與教訓：[gotchas.md](gotchas.md)「沒有索引的 `WITH (UPDLOCK, HOLDLOCK)`…」條（2026-08-29 追記）

- [x] **自動選紙讀不到表單：分出 `not-listed`，訊息改指向「表單至紙匣指派」** — Done 2026-08-29
  - **現場回報（使用者自己歸納出規律，這是最有價值的部分）**：六張表單都建了、「列印喜好設定」下拉六張全看得到，程式卻只讀得到兩張——而且**會隨「喜好設定目前選哪張紙」而變**（設資料卡→讀到資料卡＋普桌資料卡；設薦牌→再多讀到薦牌；設普桌→再多讀到普桌）。規律是「一組固定的 ＋ 目前被選中的那一張」。
  - **根因**：兩份清單。我們比對的是 `DeviceCapabilities(DC_PAPERNAMES)`＝**驅動內建 ＋ 已做表單至紙匣指派 ＋ 目前選中的那一張**；「列印伺服器內容 → 表單」只是登記到 spooler，不會讓驅動列出它。而喜好設定的下拉是驅動自己的 UI，走另一條路 ⇒ 使用者看得到、程式讀不到。
  - **做法（只做診斷分類，不改任何寫入行為）**：Domain 加 `ServerForm` / `FormMatch.NotListed` / `Refine()`、`PrinterFormPolicy.SkipNotListed`；helper 加 `EnumForms` + `ReadServerForms()`；`Apply` 與 `DialogPrinter.SelectForm` 兩條路徑都在 `NotFound` 時 Refine 一次（同一台機器不能因為走哪條路而得到兩種說法）；Electron 兩處文案。
  - **為什麼值得做**：`not-found` 的舊文案是「這台印表機沒有『薦牌』紙張設定」，會把現場推去**重建一張已經建對的表單**，重建幾次都一樣。`Refine` 不會讓那張紙變得選得到（伺服器表單沒有 `Kind`），它只是讓訊息指向真正該做的動作。
  - ⚠️ **沒有解決的部分**：紙匣指派受紙匣數量限制（通常 1 紙匣 + 1 手送，我們有六張表單）⇒ **這一輪是把話講對，不是把問題解決**。根本解法（改用 DEVMODE 自訂寬高，不依賴表單 ID）已登記為待評估，見 Backlog。
  - 驗證：dotnet 347/145/75 綠 / `Ceremony.PrintForm` 建置綠（macOS 上要單獨建那個 csproj，solution 不含它）/ npm 234 綠 / electron:compile 0 err。**待現場 B19**
  - Blueprint: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9f

- [x] **「列印方式：檢視器／對話框」切換鈕下架，只留正確的那一條路** — Done 2026-08-29
  - **起因**：B9 六報表對照組跑出結果且**不過**——同機同印表機同設定下，對話框路徑的方向／欄位位置／縮放比例與檢視器都不同，薦牌整份縮小、位置偏、原設直印的要改橫印才對（資料卡／文牒／收據「比較沒關係」是因為不是套印，**不代表沒縮**）。
  - **問題不只是幾何**：那顆鈕是 **per-machine 持久化**的，現場按一次之後每一張都用歪掉的幾何印，而且沒人知道自己按過。使用者要求「不要讓使用者進入對話框方式，只有正確的那一條路就好」。
  - **做法（使用者選定：拿掉畫面入口、保留設定檔後路）**：移除切換鈕與 `togglePrintPath()`，連同整條寫入路徑（IPC `setPrintPath` → preload → `electron.ts` 型別 → `print.service.ts` → `setDialogPathEnabled`）一起刪掉，避免留下沒有呼叫端的死碼；`getPrintPath` **唯讀保留**（「中止列印視窗」止血鍵只在對話框路徑顯示，要靠它判斷）。
  - **一次性歸位 `resetPrintPathOnce()`**（`bootstrap()` 呼叫一次）：拿掉入口救不了**已經被切過**的機器——那個值寫在 `config.json`、活過重開機，入口沒了就再也切不回來。無條件寫一次 `printViaDialog: false`，並用新欄位 `printPathResetV1` 確保只做一次，否則日後為 PA2000 手動打開的 `true` 會被自己清掉。
  - **刻意不刪的**：helper 的 `print` 子命令、`PdfiumNative`、`PrintScalePolicy`、止血鍵全部留著。決策 11 的起因是 KYOCERA PA2000 走檢視器路徑**完全印不出來**（列印鈕是灰的，B12 已確認對話框路徑是那台唯一能印的路）。現在的形狀是「預設所有人走檢視器＝正確幾何；印不出來的機器由我們改 config.json 打開＝先印得出來但位置偏」。
  - **回歸鎖**：`reports-preview-page.spec.ts` 兩條排障列按鈕清單斷言就是下架鎖（檢視器路徑三顆、對話框路徑四顆，都不含「列印方式」）。
  - 驗證：npm 234 綠 / ng build 綠 / electron:compile 0 err。**待現場 B18**
  - Blueprint: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 11（2026-08-29 段）

- [x] **報名維護欄寬兩則：拖曳感應區太窄 + 「編號」欄依搜尋結果自動調整** — Done 2026-08-29
  - **現場回報（原話）**：「維護報名中欄寬調整的箭頭滑鼠很難對中，可否調整感應範圍？編號的那一欄可否像舊系統一樣，在每次搜尋依結果讓系統自動調整合適欄寬」
  - **感應區根因**：`.vgrid-resize` 是 `right: -3px; width: 6px`（欄界左右各 3px），但 `.vgrid-th` 有 `overflow: hidden` → **右半邊整個被裁掉**，實際可按只有 3px。修法：`.vgrid-th` 拿掉 `overflow: hidden`（標題裁切本來就由 `.vgrid-th-label` 負責），拖把改 `right: -7px; width: 14px`，hover 高亮改畫 `::after` 中間 3px（免得 14px 變粗色塊），並補 `setPointerCapture`。
  - **自動欄寬**：對齊舊 `SignupForm.Designer.cs` 的 `DataGridViewAutoSizeColumnMode.AllCells`——每次搜尋後把「編號」欄重算為「表頭字 + 該次所有資料列」的最大內容寬 + 15px，套同一組 clamp 32–600px。量測走 canvas `measureText`（新增 `shared/util/text-width.ts`，不塞暫時元素故不觸發 reflow）、排在 `afterNextRender`（`loading()` 期間表格不在 DOM 上，當下量不到字型）。
  - **兩個取捨**：(1) 舊系統十幾欄都是 AllCells，新版**只做使用者點名的「編號」**（`SIGNUP_AUTO_FIT_COLUMNS`）——文字欄套 AllCells 會被單一長備註撐爆、每次搜尋版面都在跳；(2) 自動寬**會蓋掉手動拖過的編號欄寬**（舊系統 AllCells 欄同樣不吃手動寬），其他欄照常記憶。
  - **回歸鎖**：新增 `signup-columns.spec.ts` 7 案（把量測函式抽成參數 `computeAutoFitWidth(col, items, measure)` 才測得動——jsdom 沒有 canvas）：表頭寬 vs 資料列寬誰贏、避四的 `-1` 尾巴、換一批結果會變窄、clamp 上下限、量不到回 null、自動欄寬只掛「編號」。
  - **驗證**：npm test **234 綠**；ng build 綠。
  - **文件**：[blueprints/signup-management.md](blueprints/signup-management.md) 新增〈欄寬：拖曳感應區與「編號」自動欄寬〉；[design/visual-design.md](design/visual-design.md) 欄寬段改寫 + 新增自動欄寬段；[design/frontend-design.md](design/frontend-design.md) vgrid 功能表兩則。
  - ⏳ 待現場：[workflows/pending-verification.md](workflows/pending-verification.md) **B17**（一句話問法：「欄寬的箭頭好按了嗎？搜尋之後編號欄的寬度有沒有自己剛好？」）。

- [x] **載入預繳之後整個 App 打不進字 — 原生 `confirm()` 吃掉鍵盤焦點** — Done 2026-08-29
  - **現場回報（原話）**：「載入預繳之後回到報名維護要查詢資料，但是能手動輸入的欄位會卡住不能輸入，重開系統才會恢復。」
  - **根因**：`prepay-page.load()` 的二次確認用了瀏覽器原生 `confirm()`，是**全站唯一**沒走 `ConfirmDialogService` 的頁。桌面版跑在 Electron，原生 JS 對話框是**掛在 BrowserWindow 上的系統 modal**；關掉之後焦點交還給視窗、**不保證交還給 web contents** ⇒ 之後打的字沒有人收。壞的是**視窗**不是那一頁，所以換路由、重新查詢都沒用，只有重開軟體才會好——症狀因此出現在完全無關的報名維護頁。
  - **修法**：改成 `ConfirmDialogService.ask()`（CDK overlay ＝ 純 DOM，焦點從沒離開網頁），文案／確認鈕標籤沿用（「是否載入…？」／「執行載入」）。行為差異只有對話框長相，載入邏輯一行沒動。
  - **回歸鎖**：新增 `prepay-page.spec.ts` 2 案（`vi.spyOn(window, 'confirm')` 斷言**沒被呼叫過** + 取消時不送 `POST /prepay/load`）。照慣例先把測試跑在**未修正**版本確認會紅（2 紅），修正後 npm test **227 綠**；ng build 綠。
  - **文件**：[gotchas.md](gotchas.md) 新增〈Electron 裡的原生 `confirm()`／`alert()` 會把鍵盤焦點吃掉〉；[design/frontend-design.md](design/frontend-design.md) 新增〈桌面版禁用原生 `confirm()` / `alert()` / `prompt()`〉並更正 prepay-page 條目；[blueprints/prepay-loading.md](blueprints/prepay-loading.md) UI 對齊表那列改寫。
  - ⏳ 待現場：[workflows/pending-verification.md](workflows/pending-verification.md) **B16**（一句話問法：「載入預繳按過確認之後，回報名維護打得出字了嗎？」）。

- [x] **發版 v2.5.3** — Done 2026-08-21
  - **收錄 `v2.5.2` 之後 1 筆**：
    - `a7cc3bc` 報名編號「移動插入至…」——移位並讓中間編號自動遞補（含順手修掉「刪除」的成功訊息從未顯示過的既有 bug）
  - **這一版要解的現場回報**：「『在此前插入』用於新增一筆是可以的，但不適用於移位——把 5 號移到 2 號後只能刪掉原來的 5 號，中間就會空著一個編號。」
  - ⚠️ **版號刻意偏離 [conventions.md](conventions.md) 的 SemVer 規則**：本輪新增了 endpoint `POST /signups/{id}/move-number` 與一個右鍵功能，按規則屬 MINOR（應為 `v2.6.0`），**經使用者指定仍發 PATCH `v2.5.3`**。記在這裡是為了讓日後翻版本歷史的人知道「2.5.2 → 2.5.3 之間其實多了一支 endpoint」，不要以為只是修 bug。
  - **驗證**：dotnet **562 綠**（342+145+75，整合測試打真實 MSSQL）；npm test **225 綠**；ng build 綠。
  - ⏳ 待現場：[workflows/pending-verification.md](workflows/pending-verification.md) **B15**（一句話問法：「選一筆報名按右鍵『移動插入至…』，輸入另一個編號，中間的編號有沒有自動接上？」）。

- [x] **報名編號「移動插入至…」— 列表右鍵移位並讓中間遞補（新版增強，legacy 無）** — Done 2026-08-21
  - **現場回報（原話）**：「『在此前插入』的功能，若是用於新增一筆資料是可以的，但不適用於移位——現有 1-10 號，我想把 5 號移至 2 號，5 號插至 2 號後，我只能將原來的 5 號那一筆刪除，但中間就會空著一個編號。」要的是第二種插入方式：選 5 號 → 右鍵「移動插入至…」→ 輸入 2 → 原 2-4 自動 +1；反向選 2 號輸入 5 → 原 3-5 自動 -1 補上前面的空號。
  - **語意**：兩個方向對稱＝**該筆佔據目標編號、中間區段整體讓位**。上移 `[to, from-1]` +1、下移 `(from, to]` -1、同號 no-op、總筆數不變、不留空號。
  - **三項定案（使用者拍板）**：① 目標超出該群組現有 MIN..MAX → **擋下並提示「目前 N–M」**（不 clamp，照字面搬會留空號、與需求相反）② **完全不寫 SignupLog**（移動那筆與被讓位的列都不寫；代價：歷程看不出被移過，已明寫進文件以免日後誤判為 bug）③ **只做單筆**。
  - **後端**：`POST /api/v1/signups/{id}/move-number`（`MoveSignupNumberHandler` → `SignupRepository.MoveNumberAsync`）。單一交易：先 `SELECT ... WITH (UPDLOCK, HOLDLOCK)` 讀該列（applock 的 resource 名要用到 year/cat/type，非先讀不可）→ `sp_getapplock`（與 insert-shift／預繳載入共用 `signup-number:`）→ **鎖內**取 MIN/MAX 驗範圍 → 一句 set-based ±1 UPDATE（排除自己，DB 允許重號）→ 佔位。新錯誤碼 `VALIDATION_NUMBER_RANGE`（走 `VALIDATION_` 前綴自動對到 400，不必動 middleware）。
  - **前端**：列表右鍵「移動插入至…」（`actionMoveNumber`，新 icon `move-vertical`），**恰好選 1 筆且有編號**才啟用；不開報名表單，改用 confirm-dialog 新擴充的 `askNumber()`（`numberInput` 一格數字輸入、預填目前編號、非正整數停用確認鈕、Enter 送出）。範圍檢查刻意留給後端（前端只有搜尋結果、不等於整個群組）；成功訊息設在 `search()` 之後（search 開頭會清 successMessage）。
  - **驗證**：dotnet **562 綠**（342 unit + 145 infra + 75 integration，含真實 MSSQL 的上移/下移/同號/超範圍 rollback/他 SignupType 隔離/不寫歷程）；npm test **224 綠**（新增右鍵 7 案 + confirm-dialog 數字格 6 案）；ng build 綠。
  - **文件**：新增 [blueprints/api-endpoints/post-signups-move-number.md](blueprints/api-endpoints/post-signups-move-number.md)；同步 api-design（endpoint 表 + 錯誤碼表）、backend-design（新增「報名編號的群組互斥鎖」段）、frontend-design、signup-management（選項表 row 1c + 「移動並重排」段）、business-rules-implicit **§1.6**、legacy-coverage/new-signup-form 加值清單。順手更正兩處腐化計數：api-endpoints/README「35 個 endpoint」→ 實際 43（並補上長期漏列的 insert-shift 列）、根 README「29 endpoints」與測試數。
  - **順手修掉的既有 bug**：報名維護「刪除」的成功訊息「已刪除 N 筆報名資料」設在 `await this.search()` **之前** ⇒ 被 `search()` 開頭的 `successMessage.set(null)` 清掉，**自寫下來就從未真的顯示過**。改為先重查、後設訊息（同 `actionMoveNumber`），並把「先重查、後設訊息」升格為報名維護頁的通則寫進 frontend-design。回歸鎖 1 案（先驗證它在修正前確實會紅）。npm test 由 224 → **225 綠**。
  - ⏳ 待現場：[workflows/pending-verification.md](workflows/pending-verification.md) **B15**。

- [x] **發版 v2.5.2** — Done 2026-08-18
  - **PATCH**：一筆修復 + 一筆回饋補強，無新契約、無新頁面。
  - 收錄 `v2.5.1` 之後 1 筆：
    - `58a3ece` 對話框路徑的自動選紙——選不到時要出聲 + `pDevMode` 為 NULL 不再靜默放棄
  - **這一版要解的疑問**：使用者問「選『對話框』時也會自動選紙嗎？（開著但測試不行）」。答案是**會**，問題出在**選不到時完全沒有回饋**（舊路徑有寫進視窗標題，新路徑只進診斷紀錄）；同輪修掉 `PRINTER_INFO_2.pDevMode` 為 NULL 時靜默放棄的真 bug（會讓整條路退回決策 11 要繞開的舊機制）。
  - **驗證**：dotnet **554 綠**（335+145+74）；npm test **209 綠**；ng build 綠；electron:compile 0 err。
  - ⏳ 待現場：[workflows/pending-verification.md](workflows/pending-verification.md) **B14**（一句話問法：「開著自動選紙印一張，列印視窗裡的紙張有沒有自動變成『資料卡』？」）。⚠️ **驅動裡沒建那張表單的話本來就選不到，那不是 bug**——差別是現在它會講出來是哪一種。

- [x] **對話框路徑的自動選紙：機制有跑但選不到時完全不出聲 + 一個會讓它靜默失效的真 bug** — Done 2026-08-18
  - **起點是使用者的一個問題**：「選『對話框』的時候，系統也是會自動選紙嗎？（自動選紙：開，目前測試是不行）」
  - **答案是會**，但三件事不同，而使用者只感覺得到第三件：改的是**我們自己帶進對話框那份 copy**（不是每使用者預設）、時機在**按下列印當下**（不是開預覽前）、**選不到時原本完全沒有回饋**（舊路徑會寫進預覽視窗標題）。第三件就是「開著卻沒作用」的來源。
  - **處置**：`printFormNoticeForDialog()` 在 `dialog-shown` **當下**把警語推到預覽頁（那是使用者唯一能自己補救的時機——在對話框裡選紙），成功訊息尾巴也帶上「⚠ 但紙沒自動選到」。
  - **同輪的真 bug**：`PRINTER_INFO_2.pDevMode` **允許是 NULL**（文件明說），原本拿不到就直接放棄 ⇒ ①自動選紙靜默失效 ②**整條路退回「對話框自己去讀每使用者預設」**，正是決策 11 要繞開的那一條。改為 fallback 到 `DocumentProperties` 那一份（仍是我們手上的 copy，不寫回系統），來源與失敗原因寫進診斷紀錄。
  - 驗證：dotnet build 0 err、npm test **209 綠**、electron:compile 0 err。→ 待現場 [workflows/pending-verification.md](workflows/pending-verification.md) **B14**（一句話問法）。

- [x] **發版 v2.5.1** — Done 2026-08-18
  - **PATCH**：三筆全是 bug 修復，無新契約、無新頁面（「中止列印視窗」是排障鍵，掛在既有排障列，不算新功能面）。
  - 收錄 `v2.5.0` 之後 3 筆：
    - `a477855` closed handler 不再讀已銷毀的 `webContents`（客訴「列印還是不行」＝關掉預覽跳主行程錯誤框）
    - `e8fcbef` 決策 11 送印結果事後回報到預覽頁 + 記 spooler job id
    - `d8d6a47` 決策 11 的 `print` 子命令跑在 STA 執行緒（**本輪真正的根因**）+「中止列印視窗」止血鍵
  - **這一版要解的客訴**：PA2000 走對話框路徑「按下列印印表機沒反應、對話框卡住關不掉、換其他印表機也一樣、只能關掉整個程式、關掉後跳一個 Error 對話框」——三個 commit 分別對應最後那個 Error、失敗看不見、以及卡住本身。
  - **驗證**：dotnet **554 綠**（335+145+74）；npm test **203 綠**；ng build 綠；electron:compile 0 err。
  - ✅ **2026-08-18 現場確認：印表機可以了**（B12 通過）⇒ **STA 就是根因**，決策 11 的送印路徑第一次真的印出東西；連帶證實先前把線索押在 PA2000 驅動上是錯的方向。
  - **解除阻塞**：B9（決策 11 六報表對照組）現在做得下去了——它是把 `printViaDialog` 翻成**預設開**的唯一前置條件。
  - ⏳ 仍待現場順手回報：B13（中止列印視窗）、B10（關預覽不再跳錯誤框）、B11（送印結果訊息）。三項都是「有沒有看到」等級，不必單獨排場次。
  - 安裝檔：GitHub Release `v2.5.1`（release.yml 在 windows-latest 產出，4m3s success）。

- [x] **決策 11 送印路徑的根因：`print` 子命令跑在 MTA ⇒ 按下「列印」就再也不回來** — Done 2026-08-18
  - **現場續報補上決定性的兩句**：「對話框也會**卡住關不掉**」「**其他台印表機測試也是同樣反應**」。加上「對話框顯示得出來」，三個症狀合起來就是診斷：進入點與 struct 版面都對、與特定驅動無關、卡住的是**我們自己那條執行緒**（對話框沒被銷毀、owner 一直 `EnableWindow(FALSE)` ⇒ 現場只能關掉整個程式）。
  - **真因**：`comdlg32` 的對話框與驅動的設定元件是 COM、**要求 STA**（WinForms `PrintDialog` 因此規定 `[STAThread]`，舊系統走的就是那條）；而 **top-level statements 的 console app 主執行緒預設是 MTA**。建視窗不需要 STA ⇒ 對話框照樣出現；按下確定後 comdlg32 去問驅動（v4 的 DEVMODE⇄PrintTicket 整條都是 COM），跨 apartment 呼叫要靠訊息幫浦轉手，MTA 沒有 ⇒ **停住不回來**。
  - **修法**：`StaRunner`——`print` 子命令丟到 `ApartmentState.STA` 的執行緒跑。`apply` / `restore` 不動（走 `DocumentProperties` / `SetPrinter`，現場已有大量成功紀錄）。
  - **CI 為什麼是綠的**：selftest 走 `PD_RETURNDEFAULT`，不畫 UI、沒有人按確定 ⇒ **只證明「進得去」，不證明「回得來」**。已補一格 apartment 回歸鎖（windows-latest 驗得到）。
  - **同輪加止血鍵「中止列印視窗」**（主視窗排障列，只在對話框路徑顯示）：這是決策 9d「逾時絕不 kill」的**例外不是推翻**——(1) 使用者主動按，替代方案是關掉整個程式；(2) 這條路徑零共用狀態寫入，9d 擔心的殘留不存在。放主視窗是因為預覽視窗正是被 modal disable 的那一個。
  - 驗證：dotnet **554 綠**、npm test **203 綠**、ng build 綠、electron:compile 0 err。
  - ⏳ 待 Windows 實機：[workflows/pending-verification.md](workflows/pending-verification.md) **B12（要先做）** 與 **B13**。⚠️ B12 任何一台印表機都驗得到，不必等 PA2000。
  - 記入 [gotchas.md](gotchas.md)〈console app 的主執行緒是 MTA…〉與 [blueprints/print-channel-electron.md](blueprints/print-channel-electron.md) 決策 11。

- [x] **PA2000「按了列印，印表機沒有反應」→ 先把失敗變成看得見的** — Done 2026-08-18
  - **現場條件**：自動選紙開／關都試過、列印方式選「對話框」（決策 11 路徑）、先進印表機設定選一次「資料卡」按確定，回報名維護列印 → 我們的舊版列印對話框有出現、按下列印**印表機無動作**。
  - **查到的結構問題（先修這個）**：這條路徑在 `dialog-shown` 就 resolve UI（決策 8 的守法），所以**對話框之後的四種結局在畫面上完全沒有差別**——`printed` / `driver-rejected` / `render-failed` / `error` 全都只寫進診斷紀錄。現場講得出來的因此只有「沒有反應」，而這四種的下一步完全不同 ⇒ **在拿到證據之前，任何猜測都是在賭**。
  - **處置**（不違反決策 8，只顯示訊息、不把 UI 綁回 spooler）：`printViaDialog` 加 `onFinal` 回呼 → 主行程把結果 `send` 給預覽視窗 → wrapper 頁顯示在列印鈕旁；**成功也講**，措辭是「已送出 N 頁到印表機佇列（工作編號 X）」而非「已列印」；helper 把 `StartDoc` 回傳值（＝ spooler job id）寫進紀錄與訊息。
  - **為什麼 job id 是關鍵**：有它＝工作確實進了 Windows 佇列（之後沒吐紙就不在本程式範圍）；沒有它＝連 spooler 都沒收到。這是排障的第一個分岔點。
  - 已排除的假設：helper 打包缺 `pdfium.dll`（本機重跑 publish 確認 exe 旁邊有 7.26MB 的 `pdfium.dll`）。
  - ⏳ **等現場回傳**：`%APPDATA%\Ceremony\logs\print-YYYYMMDD.log` 的 `printResult` / `win32` / `jobId`，以及 Windows 列印佇列裡有沒有那筆工作。→ [workflows/pending-verification.md](workflows/pending-verification.md) **B11**
  - 驗證：npm test **201 綠**、electron:compile 0 err、dotnet build 0 err。

- [x] **修 v2.5.0 客訴「列印還是不行」——關掉預覽視窗跳主行程錯誤框** — Done 2026-08-18
  - **症狀**：`reference/print_error.png`——「A JavaScript error occurred in the main process / TypeError: Object has been destroyed at BrowserWindow.<anonymous> (…/print.js:149:32)」。錯誤框在**關掉預覽之後**才跳，所以使用者讀成「列印失敗」，實際上 PDF 早就送出去了。
  - **根因**：`electron/print.ts` 的 `win.on('closed')` 第一行 `viewers.delete(win.webContents.id)`——`closed` 觸發時 `webContents` 已銷毀，讀它就丟 TypeError。這行是 `41b3046`（決策 11 Phase 1）引入的，**與 `printViaDialog` 開關無關**：closed handler 兩條路徑共用，所以預設關的使用者照樣中。
  - **真正的代價不是那個對話框**：例外從 handler 拋出 ⇒ 後面三行全部沒跑——temp PDF 沒刪、`releaseReportForm()` 沒呼叫（`viewerCount` 只增不減 ⇒ 紙張還原 journal **整個 session 都不會執行**，要等下次開機的 `recoverPendingFormRestore()` 收）。
  - **修法**：建立視窗當下就抄 `const wcId = win.webContents.id`，closed handler 只碰抄本（`viewers` 的 set/delete 都改用它）。
  - **為什麼沒被測到**：`print.ts` 直接 `import { BrowserWindow } from 'electron'`，karma 的 unit-test builder 載不動 ⇒ 這條路徑零單元測試；同檔的純函式（`print-form-core` / `print-dialog-core` / `viewer-page` / `window-focus`）都有 spec，剛好補滿「有測試」的錯覺。
  - 已記入 [gotchas.md](gotchas.md)〈`closed` 事件裡碰 `win.webContents`〉與 [workflows/pending-verification.md](workflows/pending-verification.md) **B10**。
  - ⏳ **待 Windows 實機驗**（B10）：開預覽 → 關掉 → 不該再跳錯誤框；連開連關三次後再印一次，紙張仍要正確。

- [x] **發版 v2.5.0** — Done 2026-08-17
  - **MINOR**（不是 PATCH）：本版區間含**新功能**——`41b3046` 決策 11 Phase 1 的「自帶 DEVMODE 的列印對話框送印路徑」是一條新的送印路徑 + 新的 per-machine 開關 `printViaDialog`，向後相容且**預設關閉**（仍走舊路徑，等六報表對照組驗收全綠才翻）。
  - 收錄 `v2.4.10` 之後 4 筆：
    - `41b3046` 決策 11 Phase 1 —— 自帶 DEVMODE 的列印對話框送印路徑（新功能，預設關）
    - `ebf5130` helper 送印全鏈路交給 windows-latest 實際執行（CI only，不影響安裝檔）
    - `e65c5bb` 資料卡往者 3+ 位不縮字，字級規則對齊薦牌
    - `c642991` 文牒 2 位往生者置中於堂號中軸 + 堂號 ≥2 字格上移
  - **驗證**：dotnet **554 綠**（335 + 145 + 74）；npm test **194 綠**；ng build 綠；electron:compile 0 err。
  - **順帶補正**：`v2.4.10` 那輪漏做 [conventions.md](conventions.md) 發版規則 **(b)**——status.md 標頭的 Current Version 還停在 `v2.4.9`，本次一併補到 `v2.5.0`。⚠️ 發版三件事（package.json / status 標頭 / Recently Done）要一起做完，漏掉標頭不會有任何東西報錯。
  - ⏳ **待實機/實體複驗**：已全部集中到 [workflows/pending-verification.md](workflows/pending-verification.md)（A. 實體套印 10 項／B. Windows 實機 9 項，含樣張路徑）。發版當下這串已從 v2.4.5 順延**六個版本**——本版起不再散寫在各版條目內文。

- [x] **文牒 2 位往生者置中於兩邊堂號之間** — Done 2026-08-17
  - **起因**：客訴（附截圖 [reference/文牒.png](../reference/文牒.png)）「文牒往生者 2 位時，名字要往右一點，可以在兩邊堂號的置中位置」。
  - **根因（Two 變體是唯一離群值）**：2026-07-27 把最左欄硬錨到 `DeadLeftX`（那輪「離左側預印字 0.5cm」的錨點），而 Two 變體兩欄相對距只有 RDLC 的 1.16299（比 Base 三欄的 2×0.91251 窄）。兩件事疊起來 → 整組墨跡中心 12.6885，比堂號中軸 13.0258 **偏左 0.337cm**。查證後確認 **Base 變體本來就在中軸上**（1 位 13.020／3~6 位 13.0195，差 ≤0.006cm）⇒ 本輪是把 Two 拉回同一條線，不是新規則，**Base 零改動**。
  - **改法**：`TextRenderer` 新增 `HallFontCm`／`HallCenterX`（堂號是橫排欄位、`SplitHallName` 每格 1~2 字且 2 字會換行 ⇒ 墨跡寬恆 0.6cm、**中軸與字數無關**）／`DeadTwoColOffset`，移除常數 `DeadTwoRightX`，改為 helper `DeadTwoColumnsX(fontCm)` = 中軸 − (欄距 + 字寬)/2。0.8cm 時 Left 11.707/12.870 → **12.04427/13.20726**。Top、字級、`MatrixLayout` 呼叫全不動。
  - **依實際字級回推、不寫死位移量**：呼叫排在 `MatrixLayout` 之後，對齊 [gotchas.md](gotchas.md)「套印置中不可用固定位移量」那條（＝資料卡 07-27「1／2 位沒置中」二度客訴的結論），與 `DataCardRenderer.DeadColumnsX` 同一套做法。
  - ⚠️ **副作用（刻意，已回報取捨）**：Two 變體最左欄離預印字自 0.5 → **0.837cm**。0.5 是**下界不是等式**、往右是遠離預印字，**不是**退回 07-21 被推翻的 `DeadShiftX`；`DeadLeftX` 本身未動（Base 三欄與堂號左字仍靠它）。右緣 14.007 < Base 的 14.332 < 硬界限 14.5。
  - **驗證**：dotnet **335/144/74 綠**。200DPI 回掃：Two 往者墨跡中心 **13.011**、Base 6 位 **13.005**、堂號純黑墨跡 **12.992**（「甲」字身窄造成的字型側距差，非版面誤差）——三者落差 ≤0.02cm，遠小於 ±0.2cm 容差。回歸鎖 `Text_TwoDeadNames_AreCenteredBetweenHallNames`（0.8/0.7/0.6 三種字級都要置中＝**反鎖**寫死位移量的實作，並一併鎖 Base 同軸）。
  - **同輪一併補上（使用者核可「好，改」）**：文牒堂號 ≥2 字格上移 0.2cm（`TextRenderer.HallTopOf`）——薦牌 2026-08-08 修過、文牒漏掉的**同一個 bug**（兩張報表堂號格完全同型：0.7×1.3825cm、0.6cm 字、橫排 + `vMiddle`；只用單字高算置中 ⇒ 換行後重心下沉，也比 RDLC 的 `VerticalAlign=Middle` 低 0.3cm）。⚠️ 補償量沿用薦牌那個**客戶認可過的 0.2cm**、非幾何全補的 0.3cm——格子同型時客戶眼睛看過的值比新算一個安全，回歸鎖直接斷言兩報表補償量相等。截圖那筆正是 4 字堂號「江蘇阜寧」，回掃確認兩格各 2 列**都真的印出來**（此前文牒對「窄欄靜默丟字」這個形狀零覆蓋），墨跡塊中心 3.591 → **3.391**。回歸鎖 `Text_HallName_MultiCharCell_ShiftsUp`。
  - 文件：[printing-reports-positions.md](blueprints/printing-reports-positions.md) §13 的 08-17 專節 + §12 交叉註記。⏳ **待客戶實體套印複驗。**

- [x] **資料卡往者 3+ 位也不縮字（跟薦牌規則一樣）** — Done 2026-08-17
  - **起因**：使用者先問「資料卡的列印往生者跟薦牌列印往生者的字體大小規則有沒有一樣」。查證結果：**起點字級同源**（兩者都取 `PrintTemplateSelector.ChooseTablet` 的 `ParaFontSize`），但**縮放不同**——薦牌 3+ 位自 2026-08-14 起走 `MatrixLayoutNoShrink` 不縮字，資料卡仍一律 `MatrixLayout` 會縮。使用者據此指定「現在資料卡也不縮字 跟薦牌規則一樣」。
  - **「跟薦牌規則一樣」＝依槽位分流，不是全部不縮**：薦牌的規則本來就只有 3+ 位矩陣退出防線，1／2 位仍受可用高節制（2026-08-06「往者壓到預印靈位」客訴的實際路徑正是 2 位分支）。因此資料卡 `DrawDeadNamesInWindow` 改為 `SlotTier > 2 ? MatrixLayoutNoShrink : MatrixLayout`，**1／2 位的防線完整保留**。
  - ⚠️ **代價（使用者明確選的取捨，已量化並回報）**：窗框可用高 5.5039 ÷ 0.6 ≈ 9.17 ⇒ 鏈高 ≥10 單位越過「靈」上緣，6 位 × 5 字壓約 **0.90cm**（薦牌同組輸入約 1.0cm）。典型 3~4 字姓名（含 6 位滿版，鏈高 ≤9）**逐位元不變**。
  - **防「好心修正」**：舊測試 `DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow` 改寫成**反向鎖** `DataCard_ThreePlusDead_KeepsBaseFontSize_EvenWhenOverflowing`（斷言字級真的沒縮 + 舊公式在同組輸入下會縮 + 典型姓名兩公式逐位元相同），另加配對的不對稱鎖 `DataCard_1and2Dead_StillShrinkToFitWindow_MatrixDeliberatelyExempt`——沿用 08-14 薦牌那輪的處置原則（斷言它真的不縮，而不是把斷言刪掉）。
  - **驗證**：dotnet **335/143/74 綠**。200 DPI 回掃對比改動前基準（6 位 × 5 字）：列距 0.495 → 0.584~0.635、字高 0.44~0.46 → 0.50~0.56、下排起點 8.750 → 9.385，與公式吻合。
  - **未同步**：`FewDeadColumnGap` 維持 0.1cm（薦牌 08-14 加寬到 0.3cm，那次指示範圍只有薦牌、資料卡窗框較窄）。
  - 文件：[printing-reports.md](blueprints/printing-reports.md)「資料卡往者 3+ 位不縮字」段、[printing-reports-positions.md](blueprints/printing-reports-positions.md) §1 的 08-17 條 + 字級總表。⏳ **待客戶實體套印複驗。**

- [x] **發版 v2.4.10** — Done 2026-08-15
  - **PATCH**：收錄 v2.4.9 之後**唯一一筆產品變更**——報名維護右鍵兩張資料卡依報名類型互斥停用（`a7914a9`）。純前端，無契約與資料結構變更。
  - 同區間另兩筆（`eb5fa58` 探針 + 決策 11、`4a08a58` CI self-test）**不影響安裝檔**：`Ceremony.PrintProbe` 不進 `extraResources`、docs 與 workflow 也不進包。列在這裡只為讓版本區間可追溯。
  - **驗證**：dotnet test **521 綠**（305 + 142 + 74）；npm test **161 綠**；`ng build` 綠；`electron:compile` 0 err。
  - ⚠️ **待實機複驗**：互斥停用態與 tooltip。v2.4.6～v2.4.9 順延未驗的項目**已跨五版**，複驗時一併清掉。

- [x] **Phase 0 探針：列印診斷工具（決策 11）** — Done 2026-08-15
  - **起因**：PA2000 GX 排障 ①③④ 全走完仍**完全印不出來**（列印鈕呈灰色——先前認知的「會噴錯但還能印」是錯的）。現場證據排除我們的寫入 ⇒ 判給驅動側，方向改為「把列印工作拿回來」。
  - **產出**：`backend/src/Ceremony.PrintProbe/`（一次性、不隨產品出貨）。單一可雙擊 exe，全中文有問有答、自動寫紀錄檔；回答驅動 `cVersion`、舊版對話框叫不叫得出來、列印鈕是不是灰的、GDI 能不能出紙，並 dump `GetDeviceCaps`。刻意用具名匯出的 `comdlg32!PrintDlgW` 而非 WinForms `PrintDialog`（後者的對話框選擇是框架內部分支）。
  - **開發機是 macOS ⇒ 用 CI 當 Windows 機器**：[.github/workflows/printprobe.yml](../.github/workflows/printprobe.yml) 在 `windows-latest` 上**實際執行** `--selftest`，並把 exe 上傳成 artifact。首跑全綠（`PRINTDLG` 120 bytes ✓、`PrintDlgW(PD_RETURNDEFAULT)` ✓、GDI 鏈路 ✓ 產出 71KB）。
  - **意外收穫（修正了一個推論）**：runner 的 Microsoft Print to PDF **本身就是 v4 驅動（cVersion=4）而這條路完全正常** ⇒ 壞的不是「v4 世代」，是**那份 DEVMODE→PrintTicket 轉換是誰寫的**（微軟自己的 vs Kyocera 的）。連帶讓「其他印表機是 v3 所以沒事」這個推論變得不可靠，現場探針會直接答。
  - ⏳ **下一步（阻斷性）**：客戶先重開機 → 跑探針 → 回傳紀錄檔。停損條件見 In Progress。

- [x] **報名維護右鍵：兩張資料卡依報名類型互斥停用** — Done 2026-08-15
  - **使用者提問定案**：「那筆是普桌 → 列印資料卡反白 disabled；其他 → 列印普桌資料卡反白 disabled」，＝把 §16.1（新增報名那顆鈕）的判斷延伸到列表右鍵。用 AskUserQuestion 釐清三個邊界：**混選兩項都保持啟用**、**「列印普桌」（牌位）不套**、**列印預覽頁下拉不套**。
  - **開工前先攤開衝突**：這部分推翻 §16 的 2026-07-18 解鎖（當年因客訴「右鍵常被鎖」撤回全部 type-4 限制）。差別在當年是**單向鎖**、使用者會走到「什麼都印不了」的死路；本版是**互斥**，任何選取狀態下永遠至少有一張資料卡可印，且停用項附 tooltip 指路。使用者知情後定案要做。
  - **改動**：`signup-list-page.ts` 新增純函式 `dataCardGate`，掛在既有 `buildPrintItem` 的 `enabledWhen`；條件刻意用 `every` / `!some`（而非 `some` / `!every`）才能讓混選兩項皆啟用。重用既有 `SIGNUP_TYPE_WORSHIP`、`SignupListItem.signupType`、shared context-menu 的 `{enabled:false, reason}` tooltip 機制——**shared 元件與後端零改動**。右鍵與工具列「對選取項目」kebab 共用同一份 menu，故兩處自動一致。
  - **驗證**：npm test **161 綠**（原 156 + 新增 5 案，含「混選皆可」與「牌位/收據/薦牌/文牒不受影響」兩道回歸鎖）；`ng build` 綠；`electron:compile` 0 err。全前端原本**沒有任何 context-menu 測試**，這是第一組（用 `resolveItems` 純函式 + probe 轉型，免 TestBed 渲染）。
  - ⚠️ **純前端、尚未發版**；待實機複驗停用態與 tooltip。
  - 文件：[business-rules-implicit.md §16／§16.2](business-rules-implicit.md)、[blueprints/signup-management.md](blueprints/signup-management.md)、[blueprints/printing-reports.md](blueprints/printing-reports.md)、[blueprints/api-endpoints/get-reports-worshipcard.md](blueprints/api-endpoints/get-reports-worshipcard.md)。

- [x] **發版 v2.4.9** — Done 2026-08-14
  - **PATCH**：收錄 v2.4.8 之後三筆，全為列印版面修復／微調，無契約與資料結構變更。
    1. 新增報名「列印資料卡」依報名類型自動挑卡（`6a3ffb9`，v2.4.8 後已 commit 未發版）
    2. 資料卡右側窗框補印堂號（客訴）
    3. 薦牌往者 3~6 位固定 0.6cm 不再縮字、2 位欄距 +0.2cm 且長名門檻 8→7 字素（使用者指定）
  - **驗證**：`dotnet test` **521 綠**（305 Application + 142 Infrastructure + 74 Api）。前端未動（本版三筆有兩筆純後端 renderer，一筆為 v2.4.8 前已測的前端改動）。
  - ⚠️ **待實機／實體套印複驗**：資料卡堂號位置、薦牌 2 位間距與 5/6 位字級。另 v2.4.6～v2.4.8 順延未驗的項目**已跨四版**，這次實機複驗時應一併清掉。

- [x] **薦牌往者字級／間距兩項調整（3~6 位不縮字、2 位加寬間距＋門檻 8→7）** — Done 2026-08-14
  - **使用者指定**：①「往生名字 3, 4, 5, 6 位時，字體大小都跟目前 4 位的字體一樣大，不用因為字數再縮小」②「往生名字 2 位時，名字間距多 0.2cm，如果 7 個字以上就縮小跟 4 位時的字體大小一樣」。開工前先用 AskUserQuestion 釐清四件事：「位」＝**人數**不是字數、3~6 位要**完全不縮**（不保留最後防線）、「名字間距」＝**左右兩欄水平間距**、門檻**只改 2 位**（1 位維持 8 字）。
  - **改動 1（3~6 位固定 0.6cm）**：新增 `VerticalText.MatrixLayoutNoShrink`（字級原樣回傳、只算動態下排起點），薦牌**往者**矩陣改用它。`MatrixLayout` 本體與其餘 3 個呼叫端（薦牌陽上／資料卡／文牒）一行不動——只有往生被指定。原本的縮字條件是「上排最長 +1 間距 + 下排最長 > 9 單位」，典型 3~4 字姓名（含 6 位滿版）本來就不觸發，會縮的是 5 字名上下配對（→ 0.49cm），正是使用者看到「5、6 位比 4 位小」的來源。
  - **⚠️ 已量化並回報的取捨**：`DeadTextBottom` 溢出防線自此**只約束 1 位／2 位**。6 位 × 5 字 → 鏈高 6.6cm（方框 5.4）→ 越過「靈」上緣約 1.0cm。使用者在「保留最後防線」與「完全不縮」之間**明確選了後者**。已用**反向鎖**（斷言字級真的沒縮）而非刪斷言的方式釘住，並在三處 code 註解＋doc 標明「刻意，不要修正回去」。
  - **改動 2（2 位）**：`DeadColumnGap` 0.1 → **0.3cm**；長名門檻拆成 `LongDeadNameThresholdOne = 8`（1 位，不變）／`LongDeadNameThresholdTwo = 7`（2 位，新）。邊界複核含 `GlobalShiftX`：右緣 6.435 < 7.163、左緣 4.535 > 4.191，兩側安全。
  - **資料卡連動**：`ReportModelBuilders.DataCard` 取同一個 `ParaFontSize` ⇒ 2 位 7 字素也會降到 0.6cm（07-21 既有決策下的預期行為，已加同步鎖）。但資料卡的 `MatrixLayout` 縮放與 `FewDeadColumnGap = 0.1` **刻意不同步**（窗框較窄、使用者只指定薦牌），已在 code 標明。
  - **驗證**：`dotnet test` **521 綠**（305 + 142 + 74）。樣張回掃：典型 5 位 3~4 字姓名字級與位置**與改動前逐位元相同**（以 `MatrixLayout == MatrixLayoutNoShrink` 斷言鎖住）；新樣張 `tablet_2dead_widened_gap`（兩欄都印得出來、未被 QuestPDF 丟字）、`tablet_autoshrink_2dead7`（7 字素 → 0.6cm）、`tablet_6dead_longnames_overflow_overlay`（疊圖目視上述取捨）。⚠️ **待客戶實體套印複驗**（2 位間距、5/6 位字級）。
  - **可轉移教訓**：使用者可以選擇拿掉安全防線；這種「刻意的洞」要先量化代價再回問，選定後完整執行，並用反向鎖 + 共用工具分岔（而非改本體）+ 常數旁註記三件套釘住，否則下一個人會「好心修正」掉。已記入 [gotchas.md](gotchas.md)。
  - 文件：[blueprints/printing-reports-positions.md](blueprints/printing-reports-positions.md) §3／§模板選擇邏輯、[gotchas.md](gotchas.md)。

- [x] **資料卡右側窗框補印堂號（比照薦牌）** — Done 2026-08-14
  - **客訴**：「資料卡列印 右邊的列印沒有印到堂號　參考一下薦牌的列印方式」。
  - **根因不在座標，在管線**：2026-07-03 那次改版依樣板量測判定「資料卡印刷紙張沒有堂號欄」，把 `HallName` **整條移除**——`DataCardModel` / `DataCardData` / `ReportModelBuilders.DataCard` / `QuestPdfReportRenderer.RenderDataCard` 四層都沒有這個欄位，renderer 自然沒有任何一行畫它。薦牌／文牒則一直都有。修法是四層一起接回，不是調座標。
  - **版面（使用者選定）**：比照薦牌——堂號拆兩半、分列窗框內「故」字左右（右＝`First`、左＝`Second`，直書右起）。資料卡窗框頂到「故」字頂只有 0.19cm，塞不下堂號，左右是唯一可行也與薦牌一致的位置。可用帶 4.494~5.7388（下界＝往者矩陣上緣 `DeadTopRowY`，**與往者共用同一個常數**）；左欄 15.9505 / 右欄 18.0055 @0.6cm，各自在「框內緣↔故字邊」空白帶置中；3 字堂號自動縮到 0.415cm。
  - **繪製手法刻意與薦牌不同**：用 `DrawVerticalName`（直書每字一行）而非薦牌的橫排 + 窄欄換行，因此**不需要** `TabletRenderer.HallTopOf` 那個「≥2 字上移 0.2cm」的補償。已在 code 與 doc 標明不要為了「跟薦牌統一」改回橫排。
  - **驗證**：`dotnet test` **515 綠**（301 Application + 140 Infrastructure + 74 Api）；2/4/3 字三種堂號長度落地純列印樣張目視複驗，兩半確實分列「故」左右、在往者上方、不出框。⚠️ **待實機套印複驗**（本專案慣例：使用者看實印後給「右移 0.3cm」這類指示，所有位移都已收在具名常數）。
  - **可轉移教訓**：判定「這張表沒有這個欄位」時要**保留欄位、只是不畫**，不要從 model 整條移除——回加是跨 4 層的改動，且症狀「沒印到」會誤導人查座標。已記入 [gotchas.md](gotchas.md)。同型風險：`WorshipCardModel`（普桌資料卡）目前同樣沒有 `HallName`。
  - 文件：[blueprints/printing-reports.md](blueprints/printing-reports.md)「資料卡補印堂號」、[blueprints/printing-reports-positions.md](blueprints/printing-reports-positions.md) §1、[gotchas.md](gotchas.md)。

- [x] **新增報名「列印資料卡」依報名類型自動挑卡** — Done 2026-08-12
  - **使用者提問**：「新增報名有一個列印資料卡的按鈕，但資料卡目前分資料卡跟普桌資料卡兩種，這邊能否依照報名類型來判斷要印哪一種呢」→ 定案：**普桌（SignupType=4）印普桌資料卡 `worshipcard`、其餘印一般資料卡 `datacard`**，且**按鈕文字跟著變**（「列印普桌資料卡」／「列印資料卡」）。
  - **改動只在前端一顆按鈕**：後端／Electron 全鏈路本來就支援 `worshipcard`（endpoint、頁面尺寸、驅動 form 名、批次組版皆已存在），此前只有列表右鍵與列印預覽頁能印到，新增表單這顆寫死 `'datacard'`。新增 `lastCreatedSignupType` 快照 + `dataCardReportType` / `dataCardLabel` 兩個 computed，兩個宿主樣板（overlay 與 `/signups/new` 路由頁）改綁 label。
  - **判斷來源是「存檔當下的類型快照」而非下拉即時值**：存檔後表單不關閉、資料留在畫面上（既有行為），使用者可能改了「報名類型」卻沒再按確認——這顆鈕印的是**已存的那一筆**，用即時值會印出與該筆記錄不符的版面。快照隨跨路由草稿一起保存（`SignupDraft` 加一欄），按「取消」歸零。
  - **與「普桌不檢查 SignupType」的既有規則不衝突**（[business-rules-implicit §16](business-rules-implicit.md)）：那條管的是**使用者明示選擇**的入口（右鍵 menu、預覽頁下拉）不得被系統否決；這顆鈕沒給使用者選卡別，屬**系統代選**，沒得選時就要選對。已在 §16 補適用範圍、新增 §16.1 記錄本規則。
  - **舊系統無此規則**：舊 `btnPrintDataCard_Click`（NewSignupForm.cs:371-398）永遠 `tmpDataCard.rdlc`，因為舊系統根本沒有「普桌資料卡」這張報表（2026-07-04 新增的複合報表，`legacy_form: N/A`）→ 列為**新版加值**、非反推規則。
  - **順帶修掉三處文件矛盾**（2026-07-18 解鎖後的殘句）：`get-reports-worshipcard.md` 的「signupId 須為 SignupType == 4」與批次段「ids 模式過濾非 type-4、區間模式強制 signupType=4」（實作 `BatchReportHandler` 明確不限型別）、`signup-management.md` 批次面板的「普桌強制 SignupType=4」。另補上 glossary 缺漏的「普桌資料卡」詞條。
  - **驗證**：npm **156 綠**（+1 回歸鎖：普桌→ `/reports/worshipcard`、按鈕文字、存檔後改下拉不影響卡別、取消歸零）、`ng build` 綠。⚠️ 純前端、無契約變更，**尚未發版**；⚠️ **待實機複驗**——普桌那筆實際印一張，確認自動選紙套到驅動 form「普桌資料卡」而非「資料卡」（兩者同為 21×14.8cm 但 form 名不可互換）。
  - 文件：[business-rules-implicit.md](business-rules-implicit.md) §16／§16.1、[blueprints/signup-management.md](blueprints/signup-management.md)、[blueprints/printing-reports.md](blueprints/printing-reports.md) §1／§6、[blueprints/api-endpoints/get-reports-worshipcard.md](blueprints/api-endpoints/get-reports-worshipcard.md)、[glossary.md](glossary.md)。

- [x] **發版 v2.4.8** — Done 2026-08-11
  - **PATCH**：三筆都是向後相容的修復，無新 endpoint、無契約破壞（對照 [conventions.md](conventions.md) 版本規範）。唯一需要判斷的是「移除單筆列印分頁」——**移掉的是 UI 入口不是能力**（單筆／多筆列印的正式入口一直是報名維護的右鍵選單，`ReportApi.single()` 原封不動），故仍屬 PATCH。
  - **本版收錄 v2.4.7 之後三筆 commit**：
    1. `1be7741` **出廠種子改 per-key merge** — 「自動選紙」開關不再被開機重設。現場診斷紀錄裡連著三行 `form-preselect-toggled {enabled:false}` 反推出來的：bootstrap 每次啟動整包 assign 覆寫 `config.json`，只手動撿回 `jwtKey`。
    2. `d8843c1` **批次列印表單編號起訖不再重疊** — `.field` 是 grid、子項 `min-width` 預設 auto ＝ input 固有寬 190px，`width:100px` 只縮到 label 的盒子。順帶修掉窄視窗下的水平溢出、成對欄位被拆到不同列。
    3. `35fb0c0` **列印預覽移除「單筆列印」分頁** — 使用者：「客人根本不知道 Signup ID 是什麼」。
  - **使用者看得到的變更**：關掉「自動選紙」之後重開程式仍然是關的（這正是它要救的情境）；列印預覽的批次表單欄位不再互相重疊；列印預覽頁不再要求輸入 Signup ID，副標改為指路到報名維護。
  - **驗證**：npm **155 綠**（+9 回歸鎖）、dotnet **295/138/74 綠**、`electron:compile` 0 err、`ng build --base-href ./` 綠。
  - ⚠️ **待 Windows 安裝版實機複驗**：① 本版的 `mergeConfig`（關掉自動選紙 → 重開程式 → 應仍是「關」）；② v2.4.6／v2.4.7 順延下來、**至今仍未實機驗過**的項目——決策 9d 黑名單、決策 10 焦點交還、`printui.dll`「印表機設定」按鈕、登入頁 logo 破圖。這串順延已經跨三個版本，複驗時請一次清掉。

- [x] **移除列印預覽頁的「單筆列印」分頁** — Done 2026-08-11
  - **使用者指定**：「列印預覽中的單筆列印使用 Signup ID 很難用，客人根本不知道 Signup ID 是什麼，我覺得單筆列印可以拿掉」。
  - **確認過能力不會消失才動手**：單筆／多筆列印的正式入口是**報名維護清單的右鍵選單**（`actionPrint` → `PrintService.printSingle` / `printBatch`），六種報表全都有，按的是使用者看得懂的資料列；本頁的「依編號區間」批次把起迄填同一個編號就是印一筆。所以移除的只是「讓使用者手打 GUID」這個 UI。
  - **改動**：mode tabs 整組移除（本頁只剩一種表單）、`singleForm` / `generateSingle` / `setMode` / `Mode` 與只給單筆用的 `.flex-1` `.flex-3` `.min-260` `.mode-tab*` 樣式一併刪；`.form-row` 不再需要 `.wrap` 修飾子（永遠 wrap）；`ReportApi` 在本元件已無用途，注入移除（**`ReportApi.single()` 本身保留**——右鍵單筆那條路徑仍在用）。副標補一句「單筆列印請到『報名維護』，選取該筆後按右鍵」，原本用那格的人才知道去哪。
  - **判準（新寫死）**：**要使用者輸入的識別碼，必須是他在畫面上看得到的那一個。** 內部 GUID 可以當程式間的 key，不該出現在要使用者填的欄位裡。
  - **驗證**：`ng build --base-href ./` 綠、npm **155 綠（+1 回歸鎖：整頁文字不得出現 Signup ID、`.mode-tab` 必須不存在、且要指出單筆去哪按）**。⚠️ 純前端、無契約變更，**尚未發版**。
  - 文件：[design/frontend-design.md](design/frontend-design.md) 新增〈本頁不收 Signup ID〉、[design/visual-design.md](design/visual-design.md)〈為何拿掉「單筆列印」分頁〉、[blueprints/print-channel-electron.md](blueprints/print-channel-electron.md) 排障列位置敘述校正。

- [x] **批次列印表單版面：編號起訖重疊、含後續年份 checkbox 被壓** — Done 2026-08-11
  - **回報**：「預覽列印的批次列印中，如果寬度不夠，表單的編號起訖會重疊，含後續年份的 checkbox 也有被壓到」。
  - **量測先於推測**：用 Playwright 掃 380–1100px 八個寬度，抓每個欄位的矩形與 `document.scrollWidth`。結果推翻了「寬度不夠」這個前提——**每個寬度都重疊**，`.field.w-100` 的 `scrollWidth=190` vs `clientWidth=100`，1100px 寬時「編號起」的輸入框（x=766，實寬 190）直接壓在「編號迄」（x=878）上。
  - **根因**：`.field` 是 `display: grid`，**grid 子項的 `min-width` 預設 `auto` ＝ 內容 min-content**；`<input>` 沒設 `size` 時 UA 給 20 字元寬（Chrome 約 190px）⇒ `width: 100px` 只縮到 label 的盒子，input 完全不縮、往右溢出 90px 蓋住隔壁欄位（「民國年」壓到「含後續年份」的 checkbox 也是同一件事）。順帶造成 900/620/540/380px 時整份文件水平溢出。
  - **修法**：(1) `.form-row .field > input, > select { min-width: 0 }`——**刻意不做成全域** `.field`，其他頁的欄位正是靠 input 的固有寬撐出合理大小；(2) 新增 `.field-group` 把「民國年＋含後續年份」「編號起＋編號迄」各綁成一組，`flex-wrap` 時整組一起換行（原本 900px 時「起」在上一列、「迄」被擠到下一列）；(3) inline checkbox 補 `white-space: nowrap`——中文可在任意字間斷行，不鎖住會被壓成直排。
  - **可轉移教訓**：**版面溢出不會被裁掉、不報錯、不進 console，只是被 DOM 後面的元素蓋住**——讀 code 與 code review 都看不出來，只能實際量測。以及：客訴附帶的因果推測（「寬度不夠才會」）要先驗證，否則會往斷點的方向修錯地方。
  - **驗證**：Playwright 重測八個寬度 → 零矩形交疊、零裁切、`scrollWidth == viewport`（修正前 900px 時是 956）。npm **154 綠（+3 結構回歸鎖）**——jsdom 不做版面，鎖得住的只有「起訖是否還在同一個 `.field-group`」。⚠️ **僅前端版面，無契約變更；尚未發版**。
  - 文件：[gotchas.md](gotchas.md) 新增〈grid／flex 子項的 `min-width: auto`…〉、[design/frontend-design.md](design/frontend-design.md) 新增〈窄欄位必須解除 input 的最小寬度〉與〈語意相依的欄位用 `.field-group` 綁成一組〉。

- [x] **「自動選紙」開關活不過重開機（現場診斷紀錄反推）** — Done 2026-08-11
  - **現場證據**：使用者回傳的 `print-*.log` 裡連著三行 `form-preselect-toggled {"enabled":false}`（05:33 / 05:37 / 05:44），每行後面各跟一次 `formResult: "skipped-disabled"` 的列印。**關掉當次確實生效**，所以三次都關「同一個方向」只有一種解釋：中間被重設回「開」，使用者只好再關一次。
  - **根因不在列印模組**：`bootstrap()` 每次啟動用出廠種子覆寫 `config.json`，寫法是 `writeConfig({ ...seed, jwtKey: config?.jwtKey })`——**整包 assign、只手動撿回 `jwtKey`**；種子只有連線五欄 ⇒ `printFormPreselect`（還有 `apiPort`）每次開機被清成預設值。`/setup` 存檔（`saveConfigAndConnect`）同一個寫法、同一個問題。
  - **修法**：新增純函式 [frontend/electron/config-merge.ts](../frontend/electron/config-merge.ts) `mergeConfig(prev, incoming)` — `undefined` ＝這份來源沒有意見 → 保留既有值；種子有寫的照樣覆蓋（「改種子立即生效、清掉殘留舊測試連線」不受影響）。bootstrap 與 `saveConfigAndConnect` 都改走它。
  - **順帶兩件**：(1) 診斷紀錄新增 `app-start` 一行（記 `formPreselect` 當下值）——原本的紀錄**看不出重開過**，而這類「設定自己跑掉」的第一個問題就是「是不是重開之後」；(2) `setPrintFormEnabled` 在沒有 config（寫不進去）時，把 `error: 'no config; not persisted'` 記進同一行 log——按鈕靜靜地沒作用最難查。
  - **可轉移教訓**：**止血鍵必須活得比故障久。** 一個要重開程式才生效、卻在重開時被重設的開關，剛好在最需要它的時候失效。以及：權威來源與本機偏好混住同一個檔時，覆寫必須 per-key merge，不能整包 assign。
  - **驗證**：`electron:compile` 0 err、npm 151 綠（+5 回歸鎖 `electron-config-merge.spec.ts`，兩個方向都鎖：種子講的一定覆蓋、種子沒講的一定留著）。⚠️ **待 Windows 安裝版實機複驗**（關掉 → 重開程式 → 應仍是「關」）、**尚未發版**。
  - 文件：[gotchas.md](gotchas.md)、[design/infrastructure.md](design/infrastructure.md)、[blueprints/electron-packaging.md](blueprints/electron-packaging.md) 第 2 點、[blueprints/print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9d 補記

- [x] **發版 v2.4.7** — Done 2026-08-11
  - **PATCH**：兩筆都是向後相容的修復（一顆按鈕的位置、一條資源路徑），無新 endpoint、無契約破壞（對照 [conventions.md](conventions.md) 版本規範）。
  - **本版收錄 v2.4.6 之後的一筆 commit `5a81f32`**：(1) **決策 9e — 排障鈕搬出預覽工具列**；(2) **登入頁 logo 改相對路徑**。
  - **使用者看得到的變更**：進「列印預覽」頁**一開頁**就看得到「印表機設定 / 自動選紙 / 診斷紀錄」那一列（v2.4.6 要先產出 PDF 才會出現，等於列印壞掉時反而按不到）；登入頁的 logo 不再破圖。
  - **現場 SOP 因此才真的成立**：列印卡住 → 開「列印預覽」→ 按「自動選紙：關」→ 按「印表機設定」改一次紙按確定 → 再印。v2.4.6 的 SOP 第二步在實際故障時走不到。
  - **驗證**：npm 146 綠（+5 回歸鎖）、dotnet 295/138/74 綠、`electron:compile` 0 err、`ng build --base-href ./` 綠。
  - ⚠️ **待 Windows 安裝版實機複驗**：logo 破圖與 `file://` 路徑問題在 `ng serve` 上本來就看不到，只有裝起來才驗得到。v2.4.6 那些「待實機複驗」的項目（9d 黑名單、決策 10 焦點交還、`printui.dll` 按鈕）**一併順延到本版**。

- [x] **修兩件使用者回報：排障鈕看不到、登入頁 logo 破圖** — Done 2026-08-11
  - **① 「工具列沒看到」**：v2.4.6 加的三顆排障鈕（診斷紀錄／印表機設定／自動選紙）放在 `.preview-toolbar`，而那條 toolbar 整段在 `@if (previewUrl())` 之內——**要先成功產出一份 PDF 才會出現**。可是它們要救的故障情境正好是「按下列印鈕整個卡死／印不出來」，那時根本產不出預覽 ⇒ **復位鍵在唯一需要它的情況下必定不可見**。改成 `/reports/preview` 頁面上方獨立的 `.trouble-bar`（page-header 之下、mode tabs 之上），只受 `isDesktop` 一個條件管；預覽工具列裡的重複按鈕移除。左側選單本來就有「列印預覽」，主流程整條壞掉也走得到。新判準寫死：**復位鍵的可見性不得依賴任何會被故障本身破壞的前提**（決策 9e）。
  - **② 「登入頁的 logo 圖破了」**：`login-page.html` 寫 `src="/logo.png"`，**絕對路徑不吃 base href**。桌面版是 `loadFile()` ＝ `file:` protocol、打包用 `--base-href ./`，於是解成 `file:///logo.png`（磁碟根目錄）→ 破圖。改成相對路徑 `logo.png`，dev（base `/`）與桌面版（base `./`）都對。全 repo 掃過，這是**唯一**一處絕對路徑資源。
  - **驗證**：`ng build --base-href ./` 綠、`electron:compile` 0 err、**npm 146 綠（+5 回歸鎖）**——新增 `reports-preview-page.spec.ts`（沒有預覽時排障列就要在、排障鈕不重複、非桌面版整條不顯示）與 `login-page.spec.ts`（logo 走相對路徑、整頁沒有以 `/` 開頭的資源）。**⚠️ 兩項都待 Windows 實機／安裝版複驗**——破圖與桌面版路徑問題在 `ng serve` 上本來就看不到。
  - 文件：[print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9e、[frontend-design.md](design/frontend-design.md)、[visual-design.md](design/visual-design.md)、[infrastructure.md](design/infrastructure.md) 排障表、[gotchas.md](gotchas.md) 新增〈桌面版走 `file://`，絕對路徑一定破圖〉。

- [x] **發版 v2.4.6** — Done 2026-08-10
  - **PATCH**：三筆變更都是向後相容的修復／排障入口，無新 endpoint、無契約破壞（對照 [conventions.md](conventions.md) 版本規範）。
  - **本版收錄 v2.4.5 之後的三筆**：(1) **決策 9d — 出過一次事就永遠不碰那台驅動**（PA2000 卡死客訴，commit `5aae2c3`）；(2) **決策 10 — 關掉預覽後把焦點交還主視窗**（同 commit）；(3) **排障 ④ 做成「印表機設定」按鈕、否決安裝時刪檔**（commit `cb8c7af`）。
  - **使用者看得到的變更**：報表預覽頁工具列多出「印表機設定」與「自動選紙：開／關」兩顆鈕；列印預覽關掉後畫面不再跳到其他程式後面；曾經出事的印表機不再自動選紙（標題會說明並請使用者手動選）。
  - **現場新 SOP**：列印卡住 → 按「自動選紙：關」→ 按「印表機設定」改一次紙按確定 → 再印一次。**全程不需要找任何檔案**。
  - ⚠️ **整版待 Windows 實機複驗**：9d 的黑名單與「逾時不 kill」、決策 10 的焦點交還、`printui.dll` 那顆按鈕，在 macOS 上都驗不到（只有單元測試覆蓋）。**發版是為了讓這些能在現場驗，不是已驗完**；若仍卡死 ⇒ 指向殘留的每使用者預設 DEVMODE 或純驅動問題，下一步是〈待評估：回到 WinForms PrintDialog〉。

- [x] **排障 ④ 做成「印表機設定」按鈕；否決「安裝時刪檔」** — Done 2026-08-10
  - **起因**：使用者回報「**客戶找不到那些檔案**」——排障步驟寫成「請到 `%APPDATA%\Ceremony` 刪 `print-form-restore.json`」在現場等於做不到，於是問「有辦法安裝的時候刪除嗎」。
  - **否決安裝時刪檔**（三個理由）：`perMachine` 的 NSIS 跑在提權帳號下 → `$APPDATA` 可能指到別的 profile（一台多使用者也只清得到一個）；真正該復位的東西是**驅動的每使用者預設 DEVMODE**，根本不是檔案；而 `print-form-restore.json` **刪掉比留著糟**（它是還原使用者原本紙張設定的唯一憑證，正解是啟動時 `recoverPendingFormRestore()` 還原後再刪）。黑名單 `print-form-printers.json` 更不能刪（等於抵銷 9d 的防護）。
  - **改做**：報表預覽頁工具列新增「**印表機設定**」鈕 → `rundll32 printui.dll,PrintUIEntry /e /n "<預設印表機>"`，叫出 Windows 自己的列印喜好設定。**覆寫壞掉 DEVMODE 的是 Windows 的 UI 不是我們**（要修它就得先讀它，而讀就是一次接觸——9d 剛決定不做的事），順便完成排障 ① 的分流（連那個視窗都開不起來 ⇒ 與本程式無關）。
  - **安全**：印表機名稱只從 `getPrintersAsync().isDefault` 取、走參數陣列、**不得 `shell: true`**（現場名稱常是 `\\PC-王小明\HP LaserJet 1020`）。純函式 `printerPrefsArgs` 由 spec 鎖住 2 條。
  - **規則寫進文件**：凡是要現場執行的復位動作**都必須在 UI 上有入口**，`%APPDATA%` 路徑只寫給遠端協助的人看。
  - **驗證**：npm 141 綠（+7）、`electron:compile` 0 err、`ng build` 綠。**Windows 實機待複驗**。

- [x] **關掉列印預覽後系統沉到別的程式後面 → 決策 10：焦點交還主視窗** — Done 2026-08-10
  - **客訴**：「系統與其他應用程式同時開啟，系統列印完、把預覽關掉時，系統畫面會自動跳到後面（變成其他應用程式在前面）」。
  - **根因**：Windows 關窗時焦點交給 **z-order 的下一個視窗**；`BrowserWindow` 的 `parent`（owner）只保證子視窗壓在主視窗上面，**不保證關掉後焦點回到 owner**，中間又隔了一個 modal 的 PrintDlgEx 再轉一次焦點。＝決策 1「預覽做成獨立子視窗」的連帶代價，沒有人負責把焦點接回來。
  - **處置**：新增 `electron/window-focus.ts` 的 `returnFocusOnClose`，掛在**兩個**開窗點——`print.ts` 的檢視器視窗、`main.ts` 的 `did-create-window`（報表預覽頁自己 `window.open` 的那個不經過 `print.ts`）。**刻意只在「預覽關閉當下自己持有焦點 ＋ 主視窗未 destroy ＋ 未最小化」三者同時成立時才搶焦點**（搶過頭會在使用者刻意切去別的程式時把畫面拉回來）；「問焦點」在 `close`、「交還焦點」在 `closed`。
  - **驗證**：`electron:compile` 0 err + npm 139 綠（新增 `electron-window-focus.spec.ts` 5 條，三個「不搶」分支各一條）。
  - **⚠️ Windows 實機待複驗、尚未發版**：macOS 焦點是 app 層而非視窗層，這條只有現場算數。
  - 文件：[print-channel-electron.md](blueprints/print-channel-electron.md) 決策 10、[gotchas.md](gotchas.md)〈`parent` 只保證子視窗壓在上面…〉。

- [x] **PA2000 客訴第四輪：從「噴 0x80010105」變成「按列印鈕整個卡死」→ 決策 9d 不再接觸出過事的驅動** — Done 2026-08-10
  - **客訴**：「PA2000 印表機的問題還是存在，會直接卡住不能選其他印表機，也關不掉預覽，只能重新啟動法會系統」。現場確認卡住點在**按下檢視器的 🖨 之後**（預覽視窗本身開得起來）；診斷紀錄現場拿不到，故走防禦性修正。
  - **關鍵推理**：9c 的預檢是 **fail-closed**，那台機器上我們**早就不寫入**了 ⇒ 剩下能怪的只有**接觸本身**。9c 新增的 `PTOpenProvider` / `PTConvertDevModeToPrintTicket` 是 COM 呼叫（叫醒 v4 驅動的設定模組），而 Electron 端逾時是 `SIGKILL` ⇒ **把 COM client 殺在半路** ⇒ 之後 PrintDlgEx 問同一個 provider 等不到回應，而它是 modal 的、會 disable owner 視窗 ＝「關不掉預覽、不能選別台」。
  - **處置三件**（決策 9d）：(1) **失敗印表機黑名單** `print-form-printers.json`——出過一次事就在任何驅動呼叫之前結束；逾時／helper 壞掉判斷不出是哪台 → 整台停用；(2) **逾時不再 kill**——只停止等待，配 `--budget-ms`（helper 自己守「不等了就不寫」）＋ `onLate` 補還原 journal ＋ `skipped-helper-busy`；(3) **使用者按得到的止血鍵**——報表預覽頁「自動選紙：開／關」（`config.json` 的 `printFormPreselect`），按回「開」同時清黑名單。
  - **驗證**：dotnet 295 綠（新增 `PrinterContactPolicyTests` 11 案）+ npm 134 綠（新增 `blockScope`/`applyArgs`/4 條標題）+ `PrintForm` build 0 warning + `electron:compile` 0 err + `ng build` 綠。
  - **⚠️ Windows 實機待複驗、尚未發版**：黑名單效果與「不 kill 之後不再卡死」只有現場答得出來。仍卡死 ⇒ 指向殘留的每使用者預設 DEVMODE（排障 ④）或純驅動問題 → 下一步是〈待評估：回到 WinForms PrintDialog〉。
  - 文件：[print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9d、[gotchas.md](gotchas.md)〈逾時把子行程 SIGKILL 掉…〉、[infrastructure.md](design/infrastructure.md) 排障 ③/⑤ 與 `formResult` 表。

- [x] **發版 v2.4.5** — Done 2026-08-08
  - **PATCH**：三項變更都是向後相容的修復／版面微調，無新 endpoint、無契約破壞（對照 [conventions.md](conventions.md) 版本規範）。
  - **本版收錄 v2.4.4 之後的三筆**：(1) 薦牌列印位置三項調整（本清單下一項）；(2) 列印紙張預選加 PrintTicket 預檢（決策 9c，commit `4f5df74`）；(3) 移除「列印薦牌（對位校正）」右鍵選單項（commit `1e02f2c`）。
  - **使用者看得到的變更**：陽上 1／2 位位置微調；兩字堂號不再偏低；8 字以上往生者字級縮小到與三位往者同級（⚠️ **資料卡同源會一起變小**）；右鍵少一項「列印薦牌（對位校正）」。
  - ⚠️ **兩項待現場複驗**：薦牌三項調整**待客戶實體套印**；PrintTicket 預檢**待 Windows 實機**（macOS 呼不到該 API，只有單元測試覆蓋）。發版是為了讓這兩件事能在現場驗，不是已驗完。

- [x] **薦牌列印位置三項調整（陽上 1/2 位、堂號多字格、往者長名字級）** — Done 2026-08-08
  - **使用者指定三項**：(1) 陽上 1 位及兩位左移 0.1cm、下移 0.2cm；(2) 堂號一邊有兩個字時上移 0.2cm；(3) 往者 8 字以上時字級與三位的一樣。
  - **(1) 陽上**：`Left 1.53528→1.43528`、`1.9825/1.00611→1.8825/0.90611`、`Top 14.00389→14.20389`；3-6 位矩陣不動。可用高維持 5.5＝**整塊下移**（使用者在「守住下界 19.504、縮可用高成 5.3」之外明確選的），故 1/2 位下界 19.70389 **刻意**比矩陣框底低約 0.2cm、兩者不再重合——⚠️ 別比照 `DeadTextBottom` 那次收斂回同一條線，那次是散落 bug、這次是選擇。順手把 5 個裸字面值收成具名常數。
  - **(2) 堂號**：該格 ≥2 字時 `Top 6.3→6.1`。**根因不是座標寫錯**——堂號是橫排欄位、0.6cm 字塞 0.7cm 欄寬會換行成兩列，但 `vMiddle` 只用單字高算置中位移，不知道實際渲染兩列 → 重心下沉。以 Top 補回、不動 vMiddle 公式（改公式會波及編號欄）。逐格獨立判斷、以**字素**計。
  - **(3) 往者**：≥8 字素 → `ParaFontSize` 起點 0.6cm ＝**回復舊系統原始規則**（`.Length > 7`，07-21 誤調成 0.5cm、08-06 整條撤除）。**08-06「字數門檻擋不住溢出」的判斷仍成立且未被推翻**——溢出防線 `DeadTextBottom` 本輪完全不動；現為兩層並存：**可用高＝溢出防線、字數門檻＝美觀上限**，所以門檻是「起點」不是固定值。字數改以**字素計、含空格**（對齊直書實際列數；08-06 客訴那筆「施　棟　施郭秀鑾」現在會觸發）。⚠️ **資料卡同源一併回復**（使用者在「只改薦牌」與「兩份一起」之間選了後者）。
  - **驗證**：dotnet **284/138** 綠。200DPI 回掃**與 `HEAD` 基準逐項對比**（開臨時 worktree 產基準 PDF）：陽上 Δx **−0.102**／Δy **+0.191**（掃描解析度 ±0.0127cm/px）、往者 8 字素下緣 **13.157→12.370**（離「靈位」更遠）、**編號逐位元未變**、3-6 位矩陣與往者矩陣與 08-06 記錄值一致。
  - **回歸鎖**：`Tablet_OneAndTwoLiving_Coordinates_StayWithinPhysicalBounds`（**首次鎖薦牌 X 座標**，含三條實體邊界與「刻意不與矩陣同線」那條）、`Tablet_HallName_MultiCharCell_ShiftsUp`（含**丟字鎖**——4 字堂號是 gotchas 第 1 條的高風險組合，先前零覆蓋，本次首度證實沒被 QuestPDF 靜默丟字）、`TabletAndDataCard_ParaFontSize_StayInSync_ForLongDeadNames`。
  - ⚠️ **待客戶實體套印複驗**、**尚未發版**。細節見 [printing-reports-positions.md](blueprints/printing-reports-positions.md) §3 的 2026-08-08 段。

- [x] **列印紙張預選加 PrintTicket 預檢（決策 9c）** — Done 2026-08-08
  - **起點**：客訴 **KYOCERA PA2000 在 v2.4.2 之後仍噴 `0x80010105`**。查證後確認 9a 修的旗標一致性是真 bug 也真的修好了，但**不是唯一的失敗方式**——`DevModePaperFields` 只能保證「沒違反**已知的**不變式」，驅動吃不吃我們手工組的 DEVMODE 始終是**猜的**（v4 驅動的使用者預設本體是 PrintTicket，DEVMODE 只是要即時轉換的相容介面）。
  - **改動**：`DocumentProperties` merge 之後、`SetPrinter` 之前，自己呼一次 `prntvpt.dll` 的 `PTConvertDevModeToPrintTicket`（**＝列印 UI 開設定頁走的同一條轉換**），過了才寫。判定收進平台中立的 `PrintTicketPreflight`；新增 `skipped-printticket-reject` / `skipped-printticket-unavailable` 兩個 `formResult`（分兩格是為了診斷分得出來，兩者都不寫入）；**刻意 fail-closed**（檢查跑不起來也不寫，理由同 9b）；**還原路徑刻意不預檢**（否則我們選的表單會永遠留在使用者機器上）。檢視器標題新增對應提示。
  - **順帶修掉的文件錯誤**：排障 runbook 的「記事本也噴 ⇒ 與本程式無關」**方向是錯的**——每使用者預設 DEVMODE 共用且持久化，我們寫壞了記事本一樣噴，照原句判會把自己留下的殘留誤判成驅動問題。[gotchas.md](gotchas.md) 與 [infrastructure.md](design/infrastructure.md) 步驟 ① 均已改。
  - **回歸鎖**：`PrintTicketPreflightTests` 4 案（核心：掃過 HRESULT 組合，`MayWrite` 為真的只有兩段都成功）+ `electron-print-form.spec.ts` 2 案。Application.Tests Domain 過濾 117 綠 + npm test 119 綠 + PrintForm build 0 warning + electron:compile 0 err。
  - ⚠️ **Windows 實機待複驗**（macOS 呼不到這支 API），**尚未發版**。細節見 [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9c。
  - **可轉移教訓（已進 gotchas）**：**「我沒違反我知道的規則」不等於「對方會接受」**——當寫入的失敗代價是留下壞掉的共用狀態，就不要用不變式去*推論*安全，去呼叫對方真正會執行的那個 API 問一次。
  - **同時記下但未動工**：〈待評估：回到 WinForms PrintDialog（＝舊系統的形狀）〉——查證舊系統後發現 2026-08-02 放棄程式送印的理由（沒有「印表機內容」按鈕）**在那個方案上不成立**，當時是三選一漏了一個；入場費是整份座標表再次作廢＋向量變點陣，見 blueprint。

- [x] **移除「列印薦牌（對位校正）」右鍵選單項** — Done 2026-08-08
  - **使用者要求：不給客人用**。它是**現場量測工具不是報表**，出現在報名維護的日常右鍵選單裡只會讓客戶困惑或誤按（按下去印出的是滿版桃紅格線）。08-06 那次客訴的根因（2 位分支 `avail=6.31`）已結案且**與量測基準無關**，這個工具當下沒有現場需求撐住它佔一格選單。
  - **只拿掉 UI 入口，能力完整保留**：後端 `debugGrid` 參數、`PrintService.printSingle(..., { debugGrid })`、`ReportApi.single(..., { debugGrid })` 與四道回歸鎖全部不動。要用的兩條路：①遠端協助直接打 `GET /api/v1/reports/tablet?signupId=...&debugGrid=true`；②把選單項加回 [signup-list-page.ts](../frontend/src/app/features/signups/signup-list-page.ts)（該處留了指回 blueprint 的註解）。
  - **可轉移教訓**：blueprint 那條「現場量測工具不能 dev-gate」講的是**能不能在客戶機器上跑**，不等於**要不要放進客戶的 UI**——能力留在 API 層、入口需要時才開，兩件事分開處置。
  - 順帶把 `signup-list-page.printSingle` 的 `opts` 參數收掉（沒有呼叫端了），service 層以上不動。npm test 116 綠。細節見 [printing-reports.md](blueprints/printing-reports.md)「現場對位校正版」。

- [x] **發版 v2.4.4** — Done 2026-08-06（PATCH：薦牌往者壓到「靈位」的客訴修復 + 現場對位校正版）
  - 內容：(a) 薦牌三種排法的往者下界收斂成單一 `DeadTextBottom`，修掉 2 位分支 `avail=6.31` 的越界 bug（客訴根因）；(b) 往者字級改「自動縮到剛好」，撤掉 `>7 真字 → 0.5cm` 門檻；(c) 新增 `GET /reports/tablet?debugGrid=true` 現場對位校正版與右鍵入口。
  - **版號取 PATCH 是使用者指定**。嚴格照 [conventions.md](conventions.md) 字面，(c) 新增 query 參數 + 新選單項算「向後相容的新功能」→ MINOR；但它是**現場量測工具**不是產品功能，且無契約破壞，故從使用者指定。
  - 使用者看得到的行為變更：長名往生者字級變大（自動縮到剛好，8 字素 0.7cm vs 舊 0.5cm）、往者不再壓到預印「靈位」、右鍵多一項「列印薦牌（對位校正）」。⚠️ **資料卡往者字級同源會一起變大**。
  - **實體套印待複驗**（薦牌 + 資料卡）。

- [x] **薦牌往者壓到預印「靈位」客訴結案：2 位分支可用高修正 + 字級改自動縮到剛好** — Done 2026-08-06
  - **客戶實印照片逐像素重現後確認根因**：那筆**不是四位往生者**，而是 **2 位往生者、每一格用全形空格把兩個人名塞成上下兩段**（`往生者一`＝「施　棟　施郭秀鑾」8 個字素、`往生者二`＝「施裕源　施林鳳」7 個字素）→ 走 **2 位分支**。該分支可用高用 RDLC 遺留值 **6.31**，比實際空隙大 0.43cm，等於把 `GroupFontPt` 的保護上限設在真實邊界**外面**；8 字素 × (6.31/8) 剛好吃滿，下緣落到 13.89（回掃 13.818）壓進「靈位」。**與送印路徑無關。使用者最初那句「一行 8 個字以上會超出」精準命中門檻。**
  - **07-21 的「>7 真字 → 0.5cm」門檻擋不住它**——`RealCharCount` 不算空格，客戶那格只有 6 真字、門檻沒觸發。字數門檻與真正決定溢出的量隔了一層，永遠有縫。
  - **改動 1**：三種排法的下界收斂成單一 `TabletRenderer.DeadTextBottom = 13.1946`（＝3+ 位矩陣沿用至今的框底，**生產跑過且沒有客訴**，是唯一有實務背書的下界）。1 位／2 位收齊過來（2 位 Top 7.5825 也對齊 `DeadGapTop` 7.5946），**矩陣本身數值不變＝零風險**。距實體紙「靈」上緣 13.373 尚有 0.18cm；日後要再收只動這一個常數。
  - **改動 2**（使用者定案）：字級改**自動縮到剛好**——撤掉 0.5cm 門檻，1/2 位一律 0.8cm 起點交給可用高等比縮（8 字素 → 0.7cm，比舊的固定 0.5cm **更大**且保證不溢出）；連帶刪掉 `RealCharCount`。⚠️ **資料卡同源需一併實體複驗**。
  - 驗證：客戶那筆修正後下緣 **13.132**（原 13.818），疊圖目視有明顯間隙。回歸鎖 `Tablet_AllLayouts_DeadNames_NeverCrossDeadTextBottom`（三種排法 × 極端字數 + 客戶原始資料，並斷言三者收斂到同一條線）、`Tablet_1and2Dead_LongNames_AutoShrinkToFit_DumpOverlays`；`PrintTemplateSelectorTests` 三案改斷言 0.8cm。dotnet **277/136/74** 綠 + npm test 116 綠。**待客戶實體套印複驗。**
  - ⚠️ **方法論教訓已進 [gotchas.md](gotchas.md)**：(a)「畫面上有幾個名字」≠「資料填了幾格」，從照片反推要先用**字級**判分支、用**與內容無關的預印特徵**定標；(b) 用「字數」當門檻擋不住版面溢出。

- [x] **薦牌現場對位校正版（Phase 1）：把 debugGrid 接出到現場** — Done 2026-08-06
  - **起點**：客訴「往生者一行 8 個字以上會超出」，追問後確認是**四位往生者實際列印時壓到預印的「靈位」**。
  - **查證結果與客訴矛盾**：縮字規則**早就有**（07-21：1/2 位 >7 真字 → 0.8→0.5cm），`GroupFontPt`/`MatrixLayout` 也會再自動縮。四位走的 3+ 位矩陣**在數學上有界**——下緣最遠 13.1946cm，離樣板 200DPI 量到的「靈」上緣 13.462 還有 0.27cm；回掃 `tablet_base_long_dead_name.pdf` 墨跡止於 **13.144**，完全吻合。**算得出來的餘裕與實印結果矛盾 ⇒ 問題在座標的參考基準（或送印路徑），不是值調一調就好** → 先做量測工具，不動任何座標。
  - **交付**：`TabletRenderer.debugGrid`（1cm 桃紅刻度格線，07-03 就寫好但只有測試在用）接出成現場入口——`GET /reports/tablet?signupId=&debugGrid=true` + 報名維護右鍵「**列印薦牌（對位校正）**」（限 1 筆、不進批次），印的是那筆真實資料 + 刻度尺，檔名帶 `-calibration`。
  - **⚠️ 刻意不 dev-gate**：與 `debugOverlay`／`tablet/sample` 兩個 dev-only 工具相反。它要在客戶的 Windows 機器、實體薦牌紙、實體牌位座上用，擋在 Development 等於這個工具不存在。
  - 回歸鎖 `GenerateTabletHandlerTests`（2 案：參數有傳到 renderer、檔名尾綴）+ `GET_tablet_debugGrid_returns_calibration_PDF`（格線版位元組必須大於正式版，相等＝參數沒接到）+ `print.service.spec.ts` 2 案；dotnet **277/135/74** 綠 + npm test **116** 綠 + ng build 0 warning + electron:compile 0 err。
  - 文件：[printing-reports.md](blueprints/printing-reports.md)「現場對位校正版」（含現場量測三步驟）、新建 [get-reports-tablet.md](blueprints/api-endpoints/get-reports-tablet.md)（順便補上這支長期缺的 forward 藍圖）、[api-design.md](design/api-design.md)、[frontend-design.md](design/frontend-design.md)、[gotchas.md](gotchas.md) 新增「量測到的邊界 ≠ 實印能用的邊界」。
  - **Phase 2 已轉 Blocked**（等現場刻度回報），要做的三件事已寫死在 Blocked 條目裡。

- [x] **薦牌列印位置：編號／陽上／堂號三組欄位級微調** — Done 2026-08-06
  - **起點**：使用者指定三項——編號右移 0.3cm、陽上右移 0.2cm、堂號右移 0.5cm 且下移 0.2cm。
  - **做法**：動各欄的來源 `Left`／`Top` 常數，**不動同日稍早定案的 `GlobalShiftX = -0.25`**。理由是這三項屬「欄位之間的相對位置」而非整體偏移；併進全域常數會把往者一起帶走。往者（`DeadCenterX`／`DeadMatrix*`）本輪完全不動。實作 [TabletRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)。
  - **新值**：編號 `Left 0.5 → 0.8`；堂號 `Left 3.9/5.9 → 4.4/6.4`、`Top 6.1 → 6.3`；陽上 1 位 `1.33528 → 1.53528`、2 位 `1.7825/0.80611 → 1.9825/1.00611`、3-6 位矩陣 `LivingMatrixColLeft 0.5 → 0.7`（欄距 0.727 不變）。**「陽上」三種排法一起移**，變體之間不會出現落差。
  - **附帶效果**：同日稍早那條標記的風險 (1) 解除——編號與陽上矩陣左欄從 X=0.25cm 回到 0.55／0.45，重新回到（或逼近）07-05 為避開印表機不可列印邊界設的 0.5cm 下界之上。風險 (2)（往者矩陣左緣距窗框內緣僅 0.061cm）未變，因為本輪不動往者。
  - 200DPI 回掃 `tablet_5dead_5living_plain.pdf`：編號 x **0.584~2.223**（前 0.279~1.956）、陽上矩陣 x **0.470~2.451** 三欄墨跡都在、往者 x **4.267~6.668** 未動。Infrastructure 135 綠，**未加回歸鎖**（同前，等實體套印確認才鎖 X）。**實體套印待複驗**。文件：[printing-reports-positions.md §3](blueprints/printing-reports-positions.md)。

- [x] **格線 tooltip 改為每一格都冒（推翻同日「只有截斷才冒」）** — Done 2026-08-06
  - **起點**：使用者確認 hover 有 tip 後指定「改成每一格都會有」。原本刻意對齊舊 `DataGridView.ShowCellToolTips` 的截斷條件，這次**以使用者指定為準**：拿掉 `isTruncated()`，[cell-tooltip.directive.ts](../frontend/src/app/shared/cell-tooltip/cell-tooltip.directive.ts) 只剩「有文字就冒」。
  - **保留不動**：delay 500ms、表頭欄名同規則、事件委派掛 `.vgrid-zone`、捲動/點擊/滾輪即收、overlay `pointer-events: none`、外觀規格。
  - **唯一例外**：空白格不冒（沒有內容可顯示）。`.vgrid-td-text` 那層 span 仍要留——`…` 的 `text-overflow` 與 tooltip 定位錨點都靠它，只是不再拿它量 `scrollWidth`/`clientWidth`。
  - npm test 114 綠（行為鎖 8 案改寫：「沒截斷不顯示」翻成「沒截斷也顯示」）+ ng build 0 warning。文件：[frontend-design.md DataGrid 規格](design/frontend-design.md)、[visual-design.md](design/visual-design.md)。

- [x] **電話欄輸入即轉半形（不管用全形或半形輸入法）** — Done 2026-08-06
  - **起點**：使用者指定「電話的輸入，不管用全形或半形輸入，結果都是半形」。查證後確認**後端早就在做**（`ToNarrow`：`BelieverWriteValidator` / `CreateSignupHandler` / `UpdateSignupHandler` / `InsertShiftSignupHandler`，對齊舊 `Strings.StrConv(VbStrConv.Narrow)`），缺的是**輸入當下的即時轉換**與**搜尋條件的轉換**。
  - 前端新增 [narrow-input.directive.ts](../frontend/src/app/shared/directives/narrow-input.directive.ts)（`appNarrowInput`，CVA，與 `appNumericInput` 同一套 IME 處理：組字中不清洗、`compositionend` 才轉），套在**信眾表單電話 / 報名表單電話 / 信眾搜尋電話**三處。轉換後**還原游標位置**（全/半形 1:1 對應、長度不變）。
  - 後端 [SearchBelieversHandler](../backend/src/Ceremony.Application/Believers/SearchBelieversHandler.cs) 的 `Phone` 條件補 `ToNarrow`：寫入端一律存半形，條件留全形永遠撈不到（前端已擋，但 API 直接被呼叫時仍會踩）。
  - **兩條刻意的邊界**：(1) **只轉電話**——姓名／堂號／地址／名單不轉，全形空格是使用者刻意的直書排版資料（見 gotchas「姓名中間空格」）；(2) **載入既有資料不轉顯示值**——`writeValue` 原樣顯示，轉了會讓 DOM 與 control 值不一致，而在 `writeValue` 內回呼 `onChange` 會把剛載入的表單誤標 dirty（觸發「未儲存」提示）。舊資料殘留全形時，使用者一動就轉、沒動也有後端兜底。
  - 電話**不能**改用 `appNumericInput`（會濾掉 `-` `(` `)` `#` 等合法分隔符）。
  - npm test 110 綠（+8 案 directive 行為鎖）+ dotnet Application.Tests 266 綠（+2 案：phone 轉半形、name 保留全形）。文件：[business-rules-implicit §10](business-rules-implicit.md)、[frontend-coding-style.md](design/frontend-coding-style.md)、[get-believers.md](blueprints/api-endpoints/get-believers.md)。

- [x] **格線儲存格截斷 tooltip（補回舊 `ShowCellToolTips`）** — Done 2026-08-06
  - **起點**：使用者問「舊系統報名維護 grid，hover 每個欄位會冒出該欄全部內容對不對」。查證後確認**是真的、但不是舊系統寫的功能**——舊專案全域搜不到任何 tooltip 程式碼（[SignupForm.Designer.cs:209-211](../reference/old/Ceremony/SignupForm.Designer.cs#L209-L211) 只掛 `CellClick`/`DataBindingComplete`/`RowHeaderMouseClick`），那是 WinForms `DataGridView.ShowCellToolTips` 預設 true 的內建行為：**只有文字被欄寬截斷時才冒**。使用者指定要做。
  - 新增 [shared/cell-tooltip/](../frontend/src/app/shared/cell-tooltip/)（directive + panel），掛 `.vgrid-zone` 事件委派（虛擬捲動下逐格綁定會隨捲動反覆建/銷毀監聽器），**報名維護與信眾清單共用**，表頭欄名同規則；delay 500ms ＝ `ToolTip.InitialDelay` 預設值。
  - **順手修掉一個一直沒人發現的樣式 bug**：`.vgrid-td` 是 flex 容器，掛在它身上的 `text-overflow: ellipsis` 對裸文字節點（匿名 flex item）根本不生效——長內容一直是**硬切沒有 `…`**。文字改包 `.vgrid-td-text` 後 `…` 才出現，截斷偵測（`scrollWidth > clientWidth`）也才量得到。
  - 另兩個要點：捲動一律關 tooltip（虛擬捲動會把該格拿去畫別列，留著會指到錯資料）；overlay pane `pointer-events: none`（否則蓋住格線時吃掉選列與右鍵）。
  - npm test 102 綠（+8 案行為鎖：截斷才顯示／沒截斷不顯示／空格不顯示／表頭／離開・捲動・點擊收起／換格換內容）+ ng build 0 warning。文件：[frontend-design.md DataGrid 規格](design/frontend-design.md#datagrid-規格)、[visual-design.md DataGrid 配色規範](design/visual-design.md)。

- [x] **發版 v2.4.3** — Done 2026-08-06（PATCH：收緊紙張預選的寫入條件，無 API 契約變更）
  - 內容＝下一項。行為變更只有一項使用者看得到：**尺寸不符的表單不再被自動選用**（改為標題提示手動選紙）。
  - **⚠️ 發版前要先告知現場**：舊系統留下的資料卡／薦牌／文牒三張表單沒重建之前，那三種報表變成每次手動選紙。重建步驟見 [infrastructure.md](design/infrastructure.md) 自訂紙張 runbook。
  - 與 v2.4.2 同樣**押在 Windows 實機複驗**上：改的是 apply 路徑的判斷，實機才看得到 `formResult` 實際落在哪一格（對照表已進 runbook）。

- [x] **列印紙張預選「縮小爆炸半徑」** — Done 2026-08-06（**Windows 實機待複驗**）
  - **由來**：使用者針對 `0x80010105` 的一句觀察——「**這問題在舊系統不會出現**」。查證後成立，而且不是運氣是結構：舊系統把比對到的 `PaperSize` 塞進**自己那份** `PrintDocument.DefaultPageSettings`（process-local、關掉就沒了、值是驅動給的現成物件），我們寫的是**每使用者預設 DEVMODE**（全域、持久化、位元自己組）。同一個「自動選對紙」的功能，失敗代價差一個數量級。成因是 v2.3.9 改走 Chromium 檢視器後手上**沒有 `PrintDocument` 可綁**，唯一注入點只剩那份共用狀態——**那次決策的連帶代價，當時沒被算進去**。
  - **處置（代價不對稱 ⇒ 門檻不對稱）**：判斷抽成平台中立的 `Ceremony.Domain.Reports.PrinterFormPolicy.Decide`，**只有「找到同名表單＋尺寸相符＋實體印表機」才寫入**。
    - `SizeMismatch` **改成不寫**（推翻 2026-08-04 的「仍選它」）：原本的比較漏了第三個選項——不寫 ≠ 停在 A4，而是停在使用者目前的紙且標題請他手動選（他仍選得到那張表單），最壞是多按幾下不是印壞；且尺寸不符幾乎都代表現場表單建錯，靜默套一張已知不對的紙只會讓它更晚被發現。
    - 虛擬印表機從「靠 `NotFound` 間接擋住」改成**明確跳過**（`skipped-virtual`）：那是推論不是保證，賭錯就改掉使用者的 PDF 輸出設定。
  - **順帶修掉一個還原洩漏**：寫還原 journal 的條件原本是 `viewerCount === 0`，於是「第一個視窗 `not-found`（沒寫入）＋第二個視窗寫入成功」會**寫進 DEVMODE 卻不留還原紀錄**，那張紙就永遠留在使用者的 Word/Excel。判準改成「**journal 在不在**」（＝共用狀態被動過了沒），連帶得到「已有 journal 就完全不呼叫 helper」（`skipped-viewer-open`，不會換掉前一個視窗正在等按列印的紙）。教訓：**用代理指標當條件，代理與本體脫鉤的那條路徑就是 bug**。
  - **⚠️ 現場影響（要先告知）**：舊系統留下的資料卡／薦牌／文牒三張表單**沒重建之前，那三種報表變成每次手動選紙**（先前是自動選一張尺寸錯的）。重建步驟見 [infrastructure.md](design/infrastructure.md) 自訂紙張 runbook；`formResult` 對照表也在同一份。
  - **驗證**：`PrinterFormPolicyTests` 9 案（核心一條：掃過所有 `FormMatch` × 虛擬與否的組合，**會寫入的恰好只有一格**——動全域共用狀態的入口只能有一個）；Application.Tests 275 綠、npm test 114 綠、PrintForm build 0 warning、`electron:compile` 0 err。承 08-05 元教訓：這次的新邏輯一行都沒留在 Windows-only 專案裡。
  - Docs: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9b、[gotchas.md](gotchas.md)、[infrastructure.md](design/infrastructure.md)

- [x] **薦牌整體左移量定案為 0.25cm（解除 08-05 的 Blocked）** — Done 2026-08-06（**實體套印待複驗**）
  - Blueprint: [printing-reports-positions.md](blueprints/printing-reports-positions.md) §3「2026-08-06」條
  - 使用者把 08-05 一度指定的 2.5cm 收回為 **0.25cm**：[TabletRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) `GlobalShiftX = -2.5 → -0.25`，位移機制不變（套在 `DrawText`，9 變體全欄位共用、欄間相對關係不變、單一改點）。
  - **200DPI 回掃複驗（5 亡 5 陽）**：三個帶都印得出來——編號帶 x 0.279~1.956、往者矩陣 x 4.267~6.693、陽上矩陣 x 0.267~2.273，全部為正＝都在 MediaBox 內（−2.5 時編號整帶空白、陽上只剩頁緣殘影）。
  - **⚠️ 兩處餘裕很薄，實體套印要專門看**：(1) 編號與陽上矩陣左欄落到 X=0.25cm，低於 2026-07-05 為避開印表機不可列印邊界而刻意設的 0.5cm 下界（當時客訴就是「郵」左半被裁、陽上最左欄整欄消失）；(2) 往者 3+ 矩陣左緣 4.267cm 距樣板雕花窗框內緣 4.191cm 只剩 0.076cm。
  - **未加回歸鎖**：等實體套印確認 0.25 是終值再鎖 X。Infrastructure 135 綠。

- [x] **發版 v2.4.2** — Done 2026-08-05（PATCH：修 v2.4.0 決策 9 帶進來的 DEVMODE 一致性 bug，無契約變更）
  - 內容＝下一項。順帶把 `frontend/package-lock.json` 的 root 版號從 `2.4.0` 補正（v2.4.1 發版時漏改，已與 `package.json` 失聯一版）。
  - **⚠️ 這個版本的價值完全押在 Windows 實機複驗上**：改的是純 Win32 路徑，macOS 與 CI 都驗不到——正是這個 bug 的成因。現場請先照 [infrastructure.md](design/infrastructure.md)「列印排障」的①用記事本分流：記事本也噴 `0x80010105` 就是純驅動問題，本版不會有幫助。

- [x] **列印客訴 `0x80010105`：DEVMODE 旗標與值不同步** — Done 2026-08-05（**Windows 實機待複驗**）
  - **客訴**：「選了印表機，卻出現**您的印表機已發生未預期的設定問題．0x80010105**。」`RPC_E_SERVERFAULT`——Windows 列印 UI 讀每使用者預設 DEVMODE、轉 PrintTicket、開驅動設定頁時失敗。**全 repo 搜不到這串**（很容易誤判成無關的驅動問題），但寫那份 DEVMODE 的正是 v2.4.0 決策 9。
  - **根因（兩處，同一個不變式）**：`dmFields` 的旗標沒設 ⇒ 對應欄位「未使用」⇒ 唯一合法值是 0。(a) `WritePaperSize` 清了 `DM_PAPERWIDTH`/`DM_PAPERLENGTH` **旗標**卻沒動欄位 → 結構裡躺著上一張紙的寬高；(b) `WriteSnapshot` 還原時把快照的 `dmFields` **整包 32 位元**蓋回去 → 使用者在檢視器開著時按「內容」改的雙面／方向，旗標被清掉、值還在。v4 驅動做 DEVMODE⇄PrintTicket 轉換時被這種矛盾狀態絆倒。
  - **修法**：規則抽成平台中立的 `Ceremony.Domain.Reports.DevModePaperFields`——`ForFormSelection`（呼叫端同時把兩個欄位寫 0）／`ForRestore`（只換三個紙張位元，其餘保留現況）／`AlreadySelected`（順帶補上「`DM_PAPERSIZE` 有設」的條件：旗標沒設時 `dmPaperSize` 只是被忽略的殘值，比對相等會誤判成「不必寫入」而讓該修的機器修不到）。`DocumentProperties` merge 之後另加 `NormalizeUnusedPaperFields`，驅動的正規化結果也守同一條規則——**刻意選「歸零」而非 `driver-rejected`**，整個放棄預選等於把 2026-08-04 那則客訴原封不動退回去。
  - **元教訓**：`Ceremony.PrintForm` 是 `net10.0-windows` 的 exe，macOS 開發機連跑都跑不了、CI 也不印東西 → 這段在所有自動化驗證裡完全隱形。決策 9 當初拆出 `PrinterFormMatcher` 的理由完全正確，只是**只拆了「比對」沒拆「位元運算」**。→ **Windows-only 專案裡任何不需要 Win32 handle 的邏輯都應該住在 Domain**。
  - **驗證**：`DevModePaperFieldsTests` 12 案（含一條雙向不變式：`ForFormSelection` 的輸出必然被 `AlreadySelected` 判為 true——兩個函式是同一條規則的兩面，任一邊被單獨改動就會炸）；Application.Tests 過濾跑 31 綠、`dotnet build` PrintForm 0 warning、`electron:compile` 0 err。
  - **現場止血**（已寫成受文件保證的行為）：`CEREMONY_PRINTFORM_EXE` 指到不存在的路徑 → `helper-missing` → 整段紙張預選跳過，列印不受影響。排障 runbook 進 [infrastructure.md](design/infrastructure.md)「列印排障」段，含「用記事本開印表機內容」的三十秒分流法。
  - Docs: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9a、[gotchas.md](gotchas.md)、[infrastructure.md](design/infrastructure.md)

- [x] **「新增報名」兩個入口對齊舊系統（代入新增）** — Done 2026-08-05（**實機動線待複驗**）
  - **由來**：比對舊系統後發現兩項實質落差。舊 `SignupForm` 的工具列「新增」（`btnNew_Click:76-90`）與右鍵「新增」（`tsmiAdd_Click:151-166`）是**逐行重複的同一段程式**——有選取列就把 `SignupID` + `Name` 帶進 `NewSignupForm`（＝代入新增，同一位信眾續報下一場的主要動線）；新版把代入只留在右鍵，工具列寫死空白新增，現場照舊習慣操作會拿到空表單。
  - **落差 2**：舊 `btnNextStep_Click:97-111` 的「//代入新增」段會把姓名填進搜尋框 → 跑 `LoadBelievers()` → 走訪找 `ColSignupID == ParamSignupID` → 選中並跑 `BelieverSelected`。新版 `prefillFromSignup` 只做 `patchValue`，四個信眾搜尋 signal 全沒碰 → 搜尋框空白、結果表不渲染、無高亮列，**使用者無法就地改選同信眾的別筆報名**。這段先前被歸在 legacy-coverage row 2「❌ 故意捨棄（兩步驟流程）」底下，但該捨棄的只有 `btnNextStep` 事件本身。
  - **修法 A**：`openCreateOverlay()` 在**恰好選 1 筆**時轉呼叫 `actionAddFrom(rows[0])`（與右鍵「代入新增」共用同一條路徑），沒選或選多筆才空白新增。⚠️ 刻意偏離舊 `selectedcount > 0 → SelectedRows[0]`——新系統多選是常態（批次列印動輒數百列），沿用等於隨機拿第一列代入。用 `selectedRows()`（以 `results()` 過濾）故搜尋換過後殘留的 id 自動失效。
  - **修法 B**：`prefillFromSignup` 改為「取來源報名 → 姓名填進搜尋框 → `searchBelievers(term, signupId)` → 在結果中找到來源列 → `applyBelieverRow(source, { markDirty: false })`」。姓名為空完全不發搜尋（同舊 `if(ParamName != string.Empty)`），改走 fallback `applyPrefillItem`。`runBelieverSearch` 改回傳結果（不讓呼叫端讀 signal——stale 時那裡可能已是使用者自己搜的結果），並收 `pinSignupId` 把被 200 列上限切掉的來源列 pin 到最前（舊 grid 無列數上限，屬加值偏離）。
  - **順帶修掉內部不一致**：`pickBeliever` 拆成 `applyBelieverRow(row, { markDirty })`，代入與使用者點列共用同一段 → 代入路徑補回**預繳**（先前只有 `pickBeliever` 有帶）、地址整段為空時退回信眾主檔、`selectedBeliever` 取主檔而非 stub。
  - **代入後維持 pristine**：內容 100% 來自系統、使用者一個字沒打，關 overlay 不該被「未儲存的變更」攔（`pickBeliever` 標髒的理由是為了讓草稿存得下來，代入模式本來就不存草稿）。用參數化而非事後 `markAsPristine()`，避免 `dirtyChange` 先 emit 一次 true。
  - **三層 in-flight guard**：`prefillToken`（input 又變則整條放棄）／`believerSearchToken`（使用者搶先按搜尋 → 不選列）／`pickToken`（使用者搶先點別列 → 連 fallback 都不跑；`!row.believerId` 的 early return 必須留在 `++pickToken` 之前，fallback 的判斷依賴它）。
  - **已知取捨**：「選 1 筆按工具列新增」自此非 `isPlainCreate` → 該次不還原跨路由草稿。草稿**不會遺失**（`saveDraft()` 同樣被擋掉），逃生口是既有的「取消選取」鈕。不採用「代入也還原草稿再蓋上代入值」——兩份資料來源混在一起，是 `signup-draft-state` 已排除的做法。
  - **驗證**：`npm test` **94 綠**（新增 12 案回歸鎖：list-page 4 案〔未選／選 1／選多／選取列已不在結果內〕、edit-form 8 案〔搜尋+高亮、pristine、預繳、姓名為空、結果不含來源列、年/法會/類型不代入、代入後改選標髒、不存草稿〕）＋ `ng build` 0 warning ＋ `electron:compile` 0 err。**實機動線待複驗**（選列→按新增→看到搜尋結果與高亮）
  - Docs: [signup-management.md](blueprints/signup-management.md)「新增報名的兩個入口與代入規則」段（新）、[business-rules-implicit.md §20](business-rules-implicit.md)（新）＋ §19 補記、[legacy-coverage/new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md) row 2 改判（❌→✅ 部分，✅ 28→29／❌ 6→5）、[legacy-coverage/signup-form.md](blueprints/legacy-coverage/signup-form.md) row 3 改標刻意偏離、[legacy-coverage/README.md](blueprints/legacy-coverage/README.md)、[frontend-design.md](design/frontend-design.md)

- [x] **列印「造字」印成亂碼修復（Unicode 增補平面字）** — Done 2026-08-04（**含造字的實體樣張待複驗**）
  - **客訴**：「舊系統有中文造字，列印可以正確印出；新系統只有收據、資料卡陽上正常，其他都印出亂碼。」
  - **根因（不是字型問題）**：現場那些字不是 Big5 造字區（PUA），而是 **CJK Ext-B（U+20000 以上）**
    罕用字（`𡍼`／`𤆬`／`𣸸`／`𥰁`…），`nvarchar` 裡佔兩個 UTF-16 code unit。所有直書欄位都逐 `char`
    走訪 → surrogate pair 被拆成兩個孤兒碼位（QuestPDF 印成兩格豆腐、SkiaSharp 整字消失），列數還多
    算一列連帶把整組字級縮錯。收據與資料卡陽上是**唯一整串橫書交給 QuestPDF** 的欄位故倖存——
    同一張資料卡上「陽上正常、往者亂碼」就是這件事的直接證據。
  - **實查 dev DB**：`Signups.Name` 7 筆、`Believers.DeadNameOne` 7 筆含增補平面字；PUA 區 0 筆
  - **修正**：`VerticalText` 新增 `Elements()`／`ElementCount()`（字素 SSoT），`Stack`／`GroupFontPt`／
    `MatrixLayout`／`SkiaImageHelpers.VerticalAddress`／`AddressColumns`／`ReceiptRenderer.CoverAddressLineCount`
    全改字素單位；Skia 另補 `SKFontManager.MatchCharacter` 缺字 fallback（`canvas.DrawText` 單一 typeface
    **沒有** fallback，缺字是留空白不是豆腐；版面 metrics 仍取標楷體，只換字形不換版面）
  - **驗證**：薦牌／文牒／資料卡以 `𡍼家歷代祖先` 產 PDF，`pdftotext` 皆 **0 個 U+FFFD** 且找得到該字
    （修正前薦牌為兩個 U+FFFD）；垂直地址 PNG 像素掃描確認該字有墨（修正前是兩格空白）。
    dotnet 253/135/73 全綠，新增 7 條回歸鎖
  - **待辦**：含造字的姓名列數變少 → 字級變大、下排起點變（`MatrixLayout`），屬
    [printing-reports-positions.md](blueprints/printing-reports-positions.md) 零容忍範圍，**實體樣張需重新複驗**
  - Doc: [blueprints/printing-reports.md](blueprints/printing-reports.md) 造字段、[gotchas.md](gotchas.md)

- [x] **列印：依報表預選驅動自訂表單（補回舊系統的名稱比對）** — Done 2026-08-04（**待 Windows 實機驗收**）
  - Blueprint: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 9
  - **客訴**：「使用者在印表機設定好，舊系統送出列印會自動找到印表機的設定，新系統不行。」
    確認症狀：原生對話框有跳、列印也 OK，只是**紙張停在 A4／驅動預設，每次都要手動選**。
  - **根因**：v2.3.9 的決策 2 劃錯界線。舊系統除了「不記送印偏好」之外，還會在跳 `PrintDialog` 前
    用中文表單名比對驅動的紙張清單（`SignupForm.cs:1770-1787`，註解原文「取得印表機尺寸設定」），
    命中的 `PaperSize` 帶著驅動的 `RawKind`（dmPaperSize 表單 ID）。少了這段，
    **一台印表機只有一個預設紙張、六種報表最多一種會對**。
  - **修法**：注入點在 Win32（JS 層兩條路都已實證做不到）——`SetPrinter` Level 9 的每使用者預設
    DEVMODE 就是 PrintDlgEx 的初值來源，且只需 `PRINTER_ACCESS_USE`（Level 8 才要 admin）。
    - 新增 `backend/src/Ceremony.PrintForm/`（`net10.0-windows` 獨立 exe，~2 MB）：
      `PrinterSettings.PaperSizes` 名稱比對 + `OpenPrinter → DocumentProperties → SetPrinter(9)` + `restore`。
      **刻意不塞進 sidecar**：`System.Drawing.Common` 的 TFM 會傳染到 IntegrationTests → macOS 測不了；
      且 `DocumentProperties` 卡住時只有獨立子行程砍得掉。
    - 表單名 SSoT 收進 `ReportPageSizes.FormName`（與尺寸相鄰），比對與 **±0.5mm 容差**在
      `PrinterFormMatcher`（平台中立、macOS 測得到）
    - `electron/print-form.ts`（子行程、refcount、還原 journal）+ `print-form-core.ts`（純函式）
    - **尺寸不符仍選它**（比停在 A4 好得多）但視窗標題掛 ⚠ + 診斷紀錄記 `formMismatchMm`；
      `not-found` 同樣警告。診斷紀錄新增 7 個欄位，**印表機原始名稱不入 log**（`logFields` 是白名單，有測試鎖）
    - 副作用還原：每使用者 DEVMODE 是工作階段共用的（Word/Excel 也吃得到）→ 最後一個檢視器視窗
      關掉才還原，崩潰時由下次啟動的 `recoverPendingFormRestore()` 撿回
    - **不可退步**：helper 失敗（非 Windows／缺檔／逾時／驅動拒絕）一律略過，絕不影響列印成敗；
      helper 的 exit code 永遠 0，成敗只看 stdout 的 `result`
  - **驗證**：dotnet 253/124→**253/125/73 綠**（+20 matcher、+1 表單名）、`npm test` **82 綠**（+26）、
    `ng build` 0 warning、`electron:compile` 0 err、macOS 上 cross-publish 出 2.0 MB 的 exe
  - **⚠️ 阻斷性未驗（Windows 實機，2 分鐘零程式碼實驗）**：手動把「列印喜好設定」的紙張改成資料卡
    → 檢視器按 🖨 → 對話框紙張是否已是資料卡。**不通過則決策 9 作廢**（helper 白寫），
    退路是 `printui.dll` 幫使用者開列印喜好設定。其餘 10 項驗收清單見 blueprint「待驗證」段
  - **順帶修掉既有破口**：`backend/publish.sh|ps1` 的 `--self-contained false` 在 SDK 10.0.103 傳不到
    被參考的 `Ceremony.Migrations`（Exe）→ publish 第一段就死在 NETSDK1150，等於**做不出 installer**。
    改用 `-p:SelfContained=false`。把本次改動 stash 掉照樣重現，是既有問題；`dotnet build` 綠燈不構成證據
  - 文件同步：blueprint 決策 2 改寫 + 新增決策 9 + 「不做什麼」的「依名稱指定驅動自訂 form」條刪除；
    [infrastructure.md](design/infrastructure.md) runbook **表單名稱從建議升級為契約**；
    [gotchas.md](gotchas.md) 修正兩條既有條目（舊系統「不用調」有兩個成因；「JS 層沒有注入點」≠「沒有注入點」）
    + 新增 1/100 吋容差條；[printing-reports-positions.md](blueprints/printing-reports-positions.md)
    檔頭註明**本次未作廢座標表**（送印路徑逐位元未變）

- [x] **發版 v2.3.9** — Done 2026-08-02（單一項目：列印流程回歸舊系統形狀）
  - `frontend/package.json` version 2.3.8→2.3.9（`package-lock.json` root 同步）、status.md 標頭同步、tag `v2.3.9`
  - 內容：見下一筆
  - **版號選擇說明**：照 [conventions.md](conventions.md) 字面，移除 `POST /reports/batch` 與 `/batch/plan`
    屬「不相容 API 變更」、列印通道換掉屬「重大架構翻新」，兩條都命中 **MAJOR**。
    **使用者指定用 PATCH v2.3.9**——理由是這兩支 endpoint 前端本來就沒在呼叫，API 只有本專案自己用
    （Electron + sidecar 同機部署，無外部消費者），對使用者而言這是「把列印改回舊系統的用法」而非新功能。
    此為刻意偏離 conventions.md 字面規則，與 v2.3.3 那次同類（該次新增 4 個 endpoint 仍發 PATCH）
  - **⚠️ 這一版尚未經 Windows 實機驗證**——`Chromium PDF 檢視器工具列的列印鈕是否真的落到原生 PrintDlgEx`
    是整個方案的單一致命未知數（不通過則方案作廢、退路是 `printui.dll`）。
    發版是為了讓現場拿得到可驗證的建置，**不是宣告驗過了**

- [x] **列印流程回歸舊系統：預覽視窗 + Windows 原生列印對話框（大改）** — Done 2026-08-02（**Windows 實機 spike 未做，見下方 gate**）
  - **起點**：使用者問「列印流程可以仿照舊系統嗎？也都是呼叫 Windows 原生的 dialog，不要像現在自己做 form？」
    → 盤完舊系統 `SignupForm.cs` 後確認可行，且 v2.3.8 診斷區的「用 PDF 檢視器列印」本來就是這條路
  - **關鍵論證（使用者提出）**：舊系統「RDLC 只是排版，真正的列印尺寸透過 `DeviceInfo`」
    → 新系統對應的是 `ReportPageSizes.cs` → QuestPDF `page.Size()`，**紙張在產 PDF 那一刻就定案**
    → 送印端不該再有任何紙張參數 → 證成把三軸／`paper.ts`／`X-Report-Page-Size` 送印用途整組拆掉
  - **四個定案**：(1) 單筆與批次都走「開 PDF 檢視器視窗 → 使用者按工具列列印鈕 → 原生 PrintDlgEx」；
    (2) 大量列印**取消分段**，合併成一份（＝舊 `CombinePDFs`），卡紙續印改由原生對話框的「頁面範圍」承接；
    (3) 後端合併改**串流落檔**解除 PdfSharp 2 GB 上限；(4) 列印設定（印表機／份數／三軸／記住）**整組移除**
  - **順帶修掉客訴「列印完畫面卡在列印中，要跳到其他功能再回來」**：根因是
    `await printPdfBuffer` 在等 `webContents.print` 的 callback（紙已印出但 callback 沒回來），
    唯一出口是 10 分鐘保險絲 → `printing` signal 不解除。改版後 `openReportInViewer` 在視窗載入完就 resolve，
    **由架構消失**（使用者定案：不另做 hotfix）
  - **後端**：`IPdfMerger` 改吃檔案路徑 + `Save(FileStream)`；`BatchReportComposer` 逐筆落檔 + work dir 生命週期；
    `BatchPrintJob.PdfPath`；`BatchPrintJobService` 管 `%TEMP%/ceremony-batch/` + 啟動殘檔掃描；
    `/file` 用 `FileOptions.DeleteOnClose` 串流；**移除 `POST /reports/batch`、`POST /reports/batch/plan`、`HandleAsync`**
  - **Electron**：新增 `ceremony:openReportInViewer`（`streamApiToFile` 串流取檔，PDF 不經 renderer）；
    **刪除** `print-options.ts` / `print-config.ts` / `print-settings-migrate.ts` / `paper.ts` 與
    `listPrinters` / `getPrintSettings` / `savePrintSetting` / `printPdfBuffer` 四條 IPC
  - **前端**：`PrintService` 重寫（約 110 行）；`BatchPrintService.render()` 只等渲染不取檔；
    **刪除** `shared/print-dialog/`、`shared/batch-print-panel/`、`core/reports/chunked-print.*`；
    診斷紀錄入口移到 `/reports/preview` 工具列
  - **驗證**：`dotnet test` 233 + 124 + 73 綠、`npm test` 56 綠、`ng build` 0 warning、`electron:compile` 0 err
  - **🔴 上線 gate（Windows 實機，macOS 驗不了）**：Chromium PDF 檢視器工具列的列印鈕按下去是否真的落到
    原生 `PrintDlgEx`（有「內容」「頁面範圍」）。**這是單一致命未知數，不通過整個方案作廢**
    （退路：`printui.dll`）。其餘待驗項見 blueprint
  - Docs: [print-channel-electron.md](blueprints/print-channel-electron.md)（全面改寫）、
    [chunked-batch-printing.md](blueprints/chunked-batch-printing.md)（superseded）、
    [printing-reports-positions.md](blueprints/printing-reports-positions.md)（驗收前提與實際路徑重合）、
    [api-design.md](design/api-design.md)、[frontend-design.md](design/frontend-design.md)、
    [visual-design.md](design/visual-design.md)、[infrastructure.md](design/infrastructure.md)、
    [performance.md](design/performance.md)、[gotchas.md](gotchas.md)、
    [legacy-coverage/signup-form.md](blueprints/legacy-coverage/signup-form.md) rows 16/36/37

- [x] **發版 v2.3.8** — Done 2026-08-01（單一項目：列印送印基準回退）
  - `frontend/package.json` version 2.3.7→2.3.8（`package-lock.json` root 同步）、status.md 標頭同步、tag `v2.3.8`
  - 內容：見下一筆。**PATCH 版**：對使用者而言是「把 v2.3.7 弄壞的列印位置修回來」，新增的三軸下拉與診斷區都是為了這件事服務，不是獨立新功能
  - **⚠️ 這一版尚未經 Windows 實機對照組驗證**——發版是為了讓現場能拿到可跑對照組的建置，不是宣告修好了。對照組通過前不要當成結案

- [x] **客訴：列印格式全部跑掉 + 進不去印表機設定 → 送印基準改回改版前** — Done 2026-08-01（**Windows 實機對照組未做**）
  - **客訴**：「可以選印表機，但無法進去印表機裡面的設定；直接列印格式也不對，**跟之前我們調好的位置都跑掉了**」。資料卡／薦牌／文牒全部不對，而客戶原本已經確認得差不多了
  - **根因**：v2.3.7 的 `9264a23` 把送印從「什麼都不指定」改成 `margins:'none'` + `scaleFactor:100` + 強制自訂 `pageSize`，**一次改了三件事**。而 [printing-reports-positions.md](blueprints/printing-reports-positions.md) 那套 ±0.05cm 座標，全部是在改版前的基準（PDF 檢視器按列印 → 原生 PrintDlgEx → 驅動當前紙張 + fit-to-printable-area）下實機驗收的——**座標表沒記錄驗收前提，送印路徑一換整份就作廢**。`margins:'none'` 把版面推到實體紙緣，而印表機有 0.3–0.5cm 不可列印邊界
  - **「進不去印表機設定」不是漏做**：那是 [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 1 白紙黑字寫下的代價（自建對話框沒有「印表機內容」按鈕）。改版前之所以有，是因為那條路會落到原生 PrintDlgEx
  - **修法（使用者定案：只改送印基準，對話框維持現狀，`actual` 整個移除）**
    - 新增 `electron/print-options.ts`：**預設**只送 `{silent, printBackground, copies, deviceName}`，沒有別的 key
    - 對話框把送印攤成 **scale / orientation / paper 三個獨立軸**（預設全部「印表機預設」）。**刻意保留選項而非釘死單一基準**——我們無法在開發機證明 driver 等價於改版前（Electron 可能無條件寫入 `landscape:false`），現場印表機又各不相同，任何一台需要別的組合時使用者要能自救。v2.3.7 的「實際大小」= `scale:'actual'+paper:'report'`，仍可選回來
    - **v1→v2 就地遷移**（`print-settings-migrate.ts`）：對話框「記住」預設勾選，現場設定檔幾乎都已落地 `scaleMode:'actual'`，**只改程式預設值等於沒改** → 遷移必須做在 read 端，保留 deviceName/copies、舊 scaleMode 一律重設為 driver（重設後三個下拉都還在，需要的人自己調回去）
    - **診斷區**（對話框底部）：「用 PDF 檢視器列印」把 PDF 開在可見的檢視器視窗讓使用者自己按工具列列印鈕 → 落到原生 PrintDlgEx（**有「內容」按鈕**），這就是改版前那條路逐位元，同時是現場對照組的基準線與逃生門；「開啟診斷紀錄」→ `shell.showItemInFolder`
    - **送印診斷紀錄**（`print-log.ts`）：`%APPDATA%/Ceremony/logs/print-YYYYMMDD.log`，每次送印一行 JSON（含**真正丟給 `webContents.print` 的完整 options**、`pageSizeSource`、result、耗時）。上一輪查不出症狀細節就是因為 packaged 版沒有 console
  - **未證明等價**：Electron 33 的 `.d.ts` 為 `landscape`(false)/`color`(true) 標了明文預設值，暗示是無條件寫入（省略 ≠ 不送）→ 文牒（36.5×26.2 橫向）仍可能被強制直向。**只能實機對照判定**
  - 驗證：`ng test` **131 綠**（新增 `electron-print-options.spec` 鎖「三軸皆 driver → key 集合**恰好**只有四個」＋各軸分支、`electron-print-settings-migrate.spec` 鎖 v1→v2 與白名單、`print.service.spec` 診斷區接線、對話框三軸預設）、`ng build --configuration production` 0 warning、`electron:compile` 0 err
  - **🚧 上線前必做**：Windows 實機 V／D／A 三路對照組（3 報表 × 2 印表機，用真預印紙），通過標準與證據清單見 [print-channel-electron.md](blueprints/print-channel-electron.md)「待驗證」
  - **Phase 2（未做）**：對話框加「印表機內容…」按鈕（`rundll32 printui.dll,PrintUIEntry`），唯一能「設一次、之後每次送印都吃到」的入口
  - Docs: [print-channel-electron.md](blueprints/print-channel-electron.md)（決策 2 推翻改寫 + 新增決策 8/9/10 + Phase 2）、[gotchas.md](gotchas.md)（新增最重要的元教訓一條）、[printing-reports-positions.md](blueprints/printing-reports-positions.md)（檔頭新增「驗收前提：送印基準」）

- [x] **發版 v2.3.7** — Done 2026-07-31（自 v2.3.6 起累積 2 項，都圍繞列印客訴）
  - `frontend/package.json` version 2.3.6→2.3.7（`package-lock.json` root 同步）、status.md 標頭同步、tag `v2.3.7`
  - 內容：(1) 列印跳「操作失敗，請稍後再試」＋沒有預覽列印 → 修 `streamApiToFile` 未建父目錄的 ENOENT、`toMessage` 收斂成單一實作、blob 錯誤 body 解析，並把預覽做進列印對話框；(2) 大量列印分段（新增 `POST /reports/batch/plan`，200 筆一段逐段送印，附可暫停／單段重印的分段面板）
  - **版號註記**：本版含新 endpoint 與新 UI 面板，依 [conventions.md](conventions.md) 的 SemVer 規則（「MINOR：向後相容的新功能（新 endpoint、新頁面…）」）本應是 `v2.4.0`；使用者指定發 `v2.3.7`，視為列印客訴修復的延續。日後若要回到規則，下一版直接跳 `v2.4.0`
  - 驗證：dotnet 230/124/80 綠、ng build 0 warning、electron:compile 0 err、ng test 95 綠。**Windows 實機列印仍待驗**（見下方兩筆的待驗清單）

- [x] **大量列印分段：1000–5000 筆不再爆記憶體，卡紙只需重印那一段** — Done 2026-07-31
  - **需求**：使用者實際一次印 1000–5000 筆，「印到一半卡紙就要整批重印，很痛苦」
  - **診斷**：整條管線每段都是 O(N) 一次性 —— `List<byte[]>` 累積全部單筆 PDF → `PdfSharpMerger` 再複製 3–4 份（實測 799 筆 = 107 MB、19018 筆爆 PdfSharp 的 2 GB `MemoryStream`）→ 成品常駐 job → Electron 整份載進隱藏視窗 → **一個 spooler job**。技術天花板是 2 GB，但真痛的是最後一項：那是操作問題不是效能問題
  - **解法：前端分段**（每段 `SEGMENT_SIZE = 200` 筆）。後端只加 [`POST /reports/batch/plan`](blueprints/api-endpoints/post-reports-batch-plan.md)（複用 `ResolveAsync` 回有序 `{id, number}` 清單，不渲染，選取權威仍在後端）；前端切段後逐段建 job 送印
    - 峰值記憶體變成 **O(段) 固定值**（≈27 MB 成品、~100 MB 峰值），與總筆數無關 → 2 GB 上限碰不到
    - **後端串流化合併因此變成不必要的工作**（每段才 27 MB），省下一整項
    - 順帶修掉既有潛在缺陷：`SearchByIdsAsync` 的 `WHERE SignupID IN @Ids` 經 Dapper 展開受 **SQL Server 2100 參數上限**，勾選 3000 筆列印原本必炸
  - **續印 UI**（`shared/batch-print-panel/`）：每段狀態獨立可見（待印／準備中／送印中／已送印／失敗）、總進度以「**已送印**筆數」計、可暫停（送完當前段就停，已進 spooler 的停不了）、**任一段可單獨重印**、跑完不自動關閉等使用者對照實體紙張
    - 狀態刻意叫「已送印」不是「完成」：`webContents.print` 的 callback 只代表交給 spooler，紙上有沒有字是之後的事 → 重印鈕永遠保留
  - **列印設定只問一次**（第 1 段，含該段預覽），其餘段沿用；在對話框取消＝整批不印
  - **≤200 筆維持現況**（單一 job + ProgressOverlay + 列印對話框），體驗不變
  - **連帶移除死碼**：分段後每次送印最多一段，「main 自己串流取檔」不再有存在理由 → 拿掉 `electron/print.ts` 的 `printReport`/`printBatchJob`、`ceremony:printBatchJob` IPC、`BatchPrintService.takeFile`/`BatchPrintJobHandle`/`isJobHandle`。`printPdfBuffer` 成為唯一送印通道
  - **物理現實（已與使用者說明）**：5000 張以 30ppm 算約 2.8 小時，分段解決的是「中途出事不用從頭」，不會變快。`AccessTokenMinutes=600` > 列印時長，token 不會中途過期
  - 驗證：`dotnet build` 0 warning、Application **230** / Infrastructure **124** / Integration **80** 綠（新增 3 個 plan endpoint 測試，跑真 DB）；`ng build` 0 warning、`ng test` **95** 綠（新增 `chunked-print.service.spec` 11 案：切段／編號範圍／單段失敗不拖垮整批／暫停停在段邊界／單段重印／running 時 reprint 不動作／系統層取消與例外的區別）。**Windows 實機待驗**：200 筆門檻是否要調、連續 25 段的 spooler 行為、暫停／重印體感
  - Docs: [chunked-batch-printing.md](blueprints/chunked-batch-printing.md)（新）、[post-reports-batch-plan.md](blueprints/api-endpoints/post-reports-batch-plan.md)（新）、[performance.md §8](design/performance.md)、[api-design.md](design/api-design.md)、[frontend-design.md](design/frontend-design.md)、[print-channel-electron.md](blueprints/print-channel-electron.md)

- [x] **客訴：列印跳「操作失敗，請稍後再試」，而且沒有預覽列印** — Done 2026-07-31
  - **根因 1（列印必失敗）**：`electron/api-stream.ts` 的 `streamApiToFile` 直接 `createWriteStream`，**沒建父目錄**；而列印通道寫的是 `os.tmpdir()/ceremony-print/`（本程式自造的目錄）→ 乾淨機器上單筆／批次列印**每次都 ENOENT**。`printPdfBuffer` 那條路徑有 mkdir，這條沒有。開發機因殘留目錄而長期看不到；`download.ts` 共用同一函式但 destPath 來自 SaveDialog（目錄必存在）故未暴露。修在 `streamApiToFile` 自己裡面（那是它的前置條件，不該由呼叫端各自記住）
  - **根因 2（訊息被吞掉）**：`toMessage()` 這三行在 13 個 feature 各複製一份、只認 `ApiError`，而列印通道丟原生 `Error` → 主行程回的 ENOENT、「列印逾時（印表機無回應）」、「尚未連線」、sidecar 的「找不到報名」全被蓋成通用句，使用者與工程師都看不到線索。收斂成 `core/errors/to-message.ts` + `UserFacingError` marker（刻意不無條件透出 `Error.message`，也不偽造 ApiError）
  - **根因 3（blob 端點的中文訊息出不來）**：`responseType:'blob'` 時 `HttpErrorResponse.error` 是 `Blob`，`errorCode` 判斷全部失效 → 顯示 Angular 的英文字串。新增 `ApiError.fromHttpAsync`（Blob → text → JSON），interceptor 只在 `err.error instanceof Blob` 時轉非同步
  - **需求（沒有預覽）**：`silent:true` 是列印通道的必然代價，舊系統的 `PrintPreviewDialog` 等價物只剩 `/reports/preview`（要手貼 GUID，等於沒有）。**預覽做進既有的列印對話框**：左 PDF iframe（`#toolbar=0` 擋掉會繞過通道的內建列印鈕）、右 印表機/份數/紙張/縮放；瀏覽器走 `preview-only` 模式（主鈕＝在新分頁開啟）。object URL 生命週期綁 `overlayRef` 由 service 管，取消/確認/例外三條路都成對 revoke
  - **大檔門檻**：預覽要 bytes 在 renderer，故單筆與 ≤200 筆批次改由前端取檔；>200 筆維持主行程串流（顯示「資料量大，略過預覽」）。`BatchPrintService.takeFile` 從 `boolean` 擴充為 `boolean | (total)=>boolean`；門檻用 `job.total` 判斷而非 `blob.size`——`/file` 是 one-shot，取了不能退回。附帶好處：小批次在 completed 當下就消耗掉 job，對話框開多久都不怕 10 分鐘 TTL
  - **順帶修掉**：`printPdfBuffer` 原本一律傳 `null` 當 pageSize header → 報表預覽頁送印的紙張尺寸靜默退化成 fallback 表。現在 `ReportPdf.pageSizeHeader` 一路從 `X-Report-Page-Size` 帶到主行程。另移除已無呼叫端的 `ceremony:printReport` IPC
  - 驗證：`ng build` 0 warning、`electron:compile` 0 err、`ng test` **85 綠**（新增 5 支 spec 41 個案：to-message / report.api〔含 blob 錯誤解析〕/ print.service〔預覽 blob、pageSizeHeader 傳遞、UserFacingError 保留訊息、批次大小分流〕/ print-dialog.component〔版面與 preview-only〕/ print-dialog.service〔防 leak〕；batch-print.service 補函式版 takeFile 兩案）。**Windows 實機仍待驗**：實際印出、`#toolbar=0` 是否必要、200 筆門檻是否要調
  - Docs: [print-channel-electron.md](blueprints/print-channel-electron.md) 決策 6/7 + 資料流重畫、[gotchas.md](gotchas.md) 四條新陷阱、[frontend-design.md](design/frontend-design.md) 送印路徑改寫 + 錯誤訊息段、[visual-design.md](design/visual-design.md) 列印對話框規格、[frontend-coding-style.md](design/frontend-coding-style.md) 錯誤處理規則

- [x] **客訴：既有的寄件／文牒地址與堂號要能整段刪掉** — Done 2026-07-31
  - 需求（使用者指定）：新增或修改資料時可以取消原資料已有的寄件地址與文牒地址（**連城市、郵遞區號都能刪，也就是可不留地址**），堂號同理要能刪
  - 三個各自獨立的障礙，全部拆掉：
    1. **信眾表單寄件地址必填**：`believer-edit-form` 的 `mailAddress` 遺留 `Validators.required`（2026-07-21 放寬只做了報名表單與後端）→ 表單 invalid 靜默不送出。已移除 required 與 placeholder 的 `*`
    2. **文牒地址的隱性 fallback**：`Create/Update/InsertShiftSignupHandler` 沿用舊 `NewSignupForm.cs:244-251` / `EditSignupForm.cs:255-267`「文牒欄為空就抄寄件地址與區號」→ 清空存檔後又長回來。已移除，空就是空（存 `null`）；「印疏文用同寄件地址」改由「同寄件地址」checkbox 承擔（實際填值，所見即所存）
    3. **報名堂號存 null 被 COALESCE 回退**：`SignupView.HallName = COALESCE(S.HallName, B.HallName)`，清空存 null → 顯示信眾堂號。改以**空字串**當「明確清空」哨兵（`SignupHallName.Normalize`，Create/Update/InsertShift 共用；前端一律送 `""`），view 與並行期舊系統皆不動
  - 城市/區域本來就跟著區號 FK 走（下拉選回「請選擇…」→ FK null → view 的 City/Zone 與郵遞區號文字快照一併消失），不需另外改
  - 驗證：`dotnet build` 0 warning、Application **230 綠** / Infrastructure **124 綠** / Integration **77 綠**（新增 3 個單元 + 2 個端到端清空測試，端到端跑真 DB 確認清完 GET 回來真的是空）；`ng build` 0 warning、`ng test` **53 綠**（新增「清空堂號送空字串」spec）
  - Docs: [business-rules-implicit §12.1](business-rules-implicit.md)、[gotchas.md](gotchas.md)「有 COALESCE 回退的欄位不能用 null 表示清空」、[signup-hallname-isolation.md](blueprints/signup-hallname-isolation.md) 補丁段、[database-design.md](design/database-design.md)、[post-signups.md](blueprints/api-endpoints/post-signups.md) §4/§4c、[put-signup.md](blueprints/api-endpoints/put-signup.md) §4c、[put-believer.md](blueprints/api-endpoints/put-believer.md)、[post-believers.md](blueprints/api-endpoints/post-believers.md)、legacy-coverage ×3、[pending-business-input.md](pending-business-input.md) B15 結案

- [x] **搜尋「編號」改起迄區間 + 批次列印起迄只需填一端** — Done 2026-07-31
  - 需求（使用者指定）：報名維護搜尋的「編號」也要能用起~迄範圍查；只輸入起**或**只輸入迄時＝只查那一筆；批次列印同理
  - 前端：搜尋 form `number` → `numberStart`/`numberEnd`（各自 ▲▼ stepper，共用 `.number-field` 均分寬度、RWD 兩層斷點跟著縮）；`buildQuery()` 補同值；`search()` 在起 > 迄時擋下並顯示「編號錯誤」（與批次列印同一句）。批次列印 `batchForm` 兩格改非必填、改用 group validator `atLeastOneNumber`，`submitBatchPrint()` 補同值，單筆時成功訊息只顯示一個編號
  - 後端：`SignupSearchQuery.Number` → `NumberStart`/`NumberEnd`（`GET /signups` query 參數同步改名）；`SearchSignupsHandler.Normalize` 做「0 視為未填 + 只給一端補同值」；`SignupRepository.SearchAsync` 改 `Number >= @NumberStart AND Number <= @NumberEnd`（只給一端時退化成等值＝舊行為）。`BatchReportHandler.ResolveAsync` 同樣補同值，兩端皆空才回 400「編號錯誤」；起 > 迄仍 400（既有測試不變）
  - 驗證：`dotnet build` 0 warning、Application 單元測試 **225 綠**（Search normalize 新增 3 案：只給起 / 只給迄 / 區間保留）；`tsc` 0 err、`ng build` 0 warning、`ng test` **47 綠**。**版面待實機複驗**（搜尋面板編號欄由 1 格變 2 格）
  - Docs: [signup-management.md](blueprints/signup-management.md)「編號改起迄區間」、[get-signups.md](blueprints/api-endpoints/get-signups.md)、[post-reports-batch.md](blueprints/api-endpoints/post-reports-batch.md)、[post-reports-batch-jobs.md](blueprints/api-endpoints/post-reports-batch-jobs.md)、[api-design.md](design/api-design.md)、[legacy-coverage/signup-form.md](blueprints/legacy-coverage/signup-form.md) rows 16/24

- [x] **客訴：報名維護切到其他功能再回來被重置** — Done 2026-07-31
  - 症狀：勾了「範圍」、勾了「顯示完整表格」，切去別的功能再切回報名維護，兩者都變回沒勾
  - 真因兩條：(1) `SignupSearchState` 的條件快照**只在 `search()` 成功後才寫** → 勾了條件但還沒按搜尋就切走，回來還原的是上次搜尋當下的條件；(2)「顯示完整表格」是 `showAll` signal、不在快照介面內，**根本沒被保存**（2026-07-29 取消 localStorage 記憶時連帶讓它變成「元件銷毀就沒了」）
  - 修法：`bindFormSnapshot()` 訂閱 `form.valueChanges` 無條件寫回 `state.form`（結果/總數/選取仍只在 `search()` 存，回來不會憑空重打 API）；`SignupSearchState` 新增 `showAll` 一格，`toggleShowAll()` 同步、元件建構時取回。仍**只存記憶體**，關掉 App 即回預設 → 與 07-29「開軟體不要預設 32 欄」不衝突
  - 驗證：`tsc` 0 err、`ng test` **47 綠**（新增回歸鎖「跨路由保留搜尋條件 / 檢視設定」，並以還原原始碼 → 該案轉紅驗證有效）
  - Docs: [signup-management.md](blueprints/signup-management.md)、[frontend-design.md](design/frontend-design.md)「搜尋條件的跨路由快照」、[visual-design.md](design/visual-design.md)

- [x] **客訴：法會的預繳被錯帶到普桌（同一次搜尋改選報名時）** — Done 2026-07-31
  - 症狀：搜尋後先點一筆有預繳的**法會**報名，再點同一位信眾另一筆沒預繳的**普桌**（`SignupType` 4）→ 普桌卻顯示法會的預繳。法會與普桌是分開報名的兩件事，預繳不互通
  - 真因：`pickBeliever` 尾端呼叫 `GET /api/v1/prepay?believerId&year`，該查詢 `WHERE BelieverID AND Year <= @Year` **完全不分 `SignupType`**、`TOP 1` 永遠回同一筆（最新那筆＝法會）。舊 `NewSignupForm.cs:1102-1115` 同樣沒有類型過濾 → legacy 缺陷
  - 修法（使用者選定）：預繳改取**點到那一列自身**的 `row.prepayYear` / `row.prepayCeremonyCategoryId`，與 `pickBeliever` 其他所有欄位（姓名/電話/地址/名單/備註/堂號/員工類型，2026-07-27 起）的「帶該筆報名自身快照」規則一致；刪除 `prefillPrepayHistory` 與 `PrepayApi` 注入。**後端零改動**，`GET /prepay` endpoint 保留備用但已無呼叫端（另一選項「後端加 SignupType 過濾」未採用）
  - 驗證：`tsc` 0 err、`ng test` **46 綠**（新增回歸鎖「改選：法會列的預繳不會殘留到普桌列」，並以「暫時改回 `prepayYear: null` → 2 案轉紅」驗證有效）。**實機待驗**
  - 文件：[business-rules-implicit §19](business-rules-implicit.md)（新增，標刻意偏離 legacy）、[signup-management.md](blueprints/signup-management.md)、[get-prepay-believer-latest.md](blueprints/api-endpoints/get-prepay-believer-latest.md)、[legacy-coverage/new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md) row 34、[gotchas.md](gotchas.md)

- [x] **發版 v2.3.6** — Done 2026-07-31（自 v2.3.5 起累積 6 項：報名表單客訴第四輪、薦牌往者左移 0.05cm、資料卡往者 2 位左右相反、報名維護 toolbar RWD container query、Electron 主行程接管列印、員工類型下拉寬度）
  - `frontend/package.json` version 2.3.5→2.3.6（順手把 `package-lock.json` 的 root version 由殘留的 2.3.2 補齊）、status.md 標頭同步、tag `v2.3.6`
  - **版號選擇**：本區間全是 UI 版面／列印座標／列印通道實作調整，無 API 契約變更、無資料結構變更、無新頁面 → 照 [conventions.md](conventions.md) 為 PATCH
  - ⚠ 本區間多項標「待實機複驗」，其中 **Electron 列印通道改由主行程接管（silent print + 紙張 SSoT）風險最高**，發版後請優先在 Windows 實機驗收列印；清單見 [print-channel-electron.md](blueprints/print-channel-electron.md)

- [x] **新增報名：員工類型下拉寬度＝費用欄寬** — Done 2026-07-31
  - `.grid.basic-side` 由 `minmax(0,1fr) auto` 改 `repeat(3, minmax(0,1fr))`＝與費用所在的右欄 `.grid.three` 同一組軌道（兩個 `.col` 等寬、`.bare-block` 內距相同 → 逐像素相等），下拉佔第一格；固定編號勾選框改 `grid-column: 2 / -1` 吃剩下兩格（原 `auto` 會讓下拉去撐剩餘寬度）
  - 斷點同步：760px `.basic-side` 跟著 `.three` 降兩欄；480px 單欄要把 `.field-check` 的 `grid-column` 還原 `auto`，否則 `2 / -1` 會撐出隱含欄
  - 延續 07-31 第四輪第 3 項的「同構而非寫死欄寬」原則。`ng build` 綠；**版面待實機複驗**
  - docs 同步：[frontend-design](design/frontend-design.md)、[signup-management](blueprints/signup-management.md)

- [x] **列印客訴：新系統有的印表機可以、有的要手動調、有的讀不到印表機** — Done 2026-07-31
  - Blueprint: [print-channel-electron.md](blueprints/print-channel-electron.md)
  - **根因三層**：(1) 新系統根本沒有列印路徑——`pdf.ts` 只做 `window.open(blob:)` 就結束，紙張／縮放全交給不知名的 PDF 檢視器 (2) `main.ts` 沒有 `plugins: true`（Electron 預設 false）→ Chromium 內建 PDF viewer 未啟用 → `window.open(blob:)` 變下載、預覽 iframe 空白，體感就是「叫不出印表機」 (3) 舊系統「不用調」是因為它 `DrawImage(點陣圖, PageBounds)` **拉滿整張紙**，不是設定得準
  - **做法**：Electron 主行程接管列印。`plugins: true` + `setWindowOpenHandler`；新增 6 個 IPC（列印表機清單／讀寫設定／單筆／批次 job／buffer）；主行程用 `net.request` 串流取 PDF（大檔不經 IPC）→ 隱藏視窗載入 → `print({ silent:true, deviceName, pageSize, marginType:'none', scaleFactor:100 })`
  - **對話框自建**（`shared/print-dialog/`）：Electron `print({silent:false})` 在 Windows 走原生 `PrintDlgEx`，`hDevMode`/`hDevNames` 為 null → 傳入的 `pageSize`/`deviceName` 沒有注入點，做不到「跳系統對話框但預設值帶好」
  - **紙張 SSoT**：新增 `Ceremony.Domain.Reports.ReportPageSizes` + `ReportPageSizeConsistencyTests`（鎖住它與 6 個 renderer 的 const 一致）+ 7 個 endpoint 掛 `X-Report-Page-Size`（微米）+ CORS expose
  - **設定**：`%APPDATA%/Ceremony/print-settings.json`（每種報表記住印表機／份數／縮放）。刻意與 `config.json` 分家——bootstrap 每次啟動用出廠種子覆寫 config，放進去會被吃掉
  - **瀏覽器 fallback 保留**：`PrintService` 以 `isElectron()` 分流，`ng serve` 與單元測試行為完全不變
  - 驗證：後端 421 測試綠（含新增的一致性測試）、前端 45 測試綠（新增 `takeFile:false` 行為鎖 + `paper.ts` 純函式測試）、`ng build` / `tsc -p tsconfig.electron.json` 綠
  - ⚠️ **待 Windows 實機驗收**（macOS 開發機驗不了）：見 blueprint「待驗證」5 項，其中最關鍵的是「同一份 PDF × 現行檢視器／新通道 actual／新通道 fit 各印一張疊起來比」——歷次對位客訴是在檢視器預設縮放下驗收的，改 1:1 有機會讓已驗收座標跑掉。另現場每台 client 需在驅動建 6 種自訂紙張（runbook 見 [infrastructure.md](design/infrastructure.md)），且**舊系統留下的同名 form 尺寸是錯的要重建**
  - docs 同步：新 blueprint、[gotchas.md](gotchas.md)（4 條）、[infrastructure.md](design/infrastructure.md)、[security.md](design/security.md)、[frontend-design.md](design/frontend-design.md)、[api-design.md](design/api-design.md)、[backend-design.md](design/backend-design.md)、[printing-reports.md](blueprints/printing-reports.md)、[legacy-coverage/signup-form.md](blueprints/legacy-coverage/signup-form.md)

- [x] **報名維護頁 toolbar RWD 客訴：窄寬時批次列印/動作區變 100% 寬** — Done 2026-07-31
  - 症狀（使用者截圖）：視窗一窄，`@media (max-width:1100px)` 把 `.toolbar` 改成單欄 grid，三個 pane 各自 100% 寬，`.print-btn` 與 `.action-stack` 吸收多餘寬度 → 列印／新增報名／修改報名鈕被拉成滿版
  - 改法（[signup-list-page.scss](../frontend/src/app/features/signups/signup-list-page.scss)，**只動 SCSS、template 未動**）：`.toolbar` 改 `flex-wrap` + `container-type: inline-size`，斷點改 `@container` 分三層 >1100 / ≤1100 / ≤700；tier 2 搜尋獨佔一列、批次列印吃剩餘寬（`.print-grid { justify-content: start }` 讓按鈕不撐大）、動作維持自然寬；tier 3 依使用者指定讓批次列印與動作**維持同一列**（`.print-pane` basis 收到 240px、起迄欄改 `minmax(52px,86px)` 可壓縮；flex 斷行看 basis 不看 min-content）、搜尋勾選列換行＋編號 stepper 縮到 72px＋「匯出 Excel」鎖單行
  - **順手修掉既有問題**：斷點改量容器寬後，Electron 預設 1280px 視窗（容器僅 1028px）不再硬排三欄——原本會讓搜尋鈕壓在「備註」勾選框上；側欄收合（220→64px）也能即時反應版面
  - 驗證：`ng build` 綠；用 Electron + 編譯後 CSS 做離線 harness 截圖比對 1500/1280/1280-收合/1150/1000/860/720 七種寬度，容器 ≥520px 均無溢出。docs 同步 [visual-design.md](design/visual-design.md)、[frontend-design.md](design/frontend-design.md)、[gotchas.md](gotchas.md)（新增兩條 RWD 陷阱）

- [x] **資料卡列印客訴：往者 2 位時左右相反** — Done 2026-07-31
  - `DataCardRenderer.DeadColumnsX` tier ≤2 分支對調兩欄 X：往者一 `d[0]` 改在**右**（`FrameCenterX + 0.05`）、往者二 `d[1]` 改在**左**（`FrameCenterX − 0.05 − fontCm`）。直書由右往左讀，薦牌 `TabletRenderer` 2 位分支本來就是 One 右／Two 左，資料卡是 07-27 置中改版時寫反的那個
  - 整組仍對稱置中於框中軸 17.278、兩欄間隙仍 `FewDeadColumnGap=0.1cm`；字級、Top、窗框、3+ 位 2×3 矩陣、1 位置中**全部不動**
  - 回歸鎖 `DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame` 的置中斷言改以新順序表述並補 `CenterX > RightX`；Renderer smoke 81 全綠。docs 同步 [printing-reports §1](blueprints/printing-reports.md)、[printing-reports-positions §1](blueprints/printing-reports-positions.md)。**待實體複驗**

- [x] **薦牌列印客訴：往者整體左移 0.05cm** — Done 2026-07-31
  - 排版中心線 `DeadCenterX 5.785 → 5.735`（[TabletRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs)）。這是 07-21「右移 0.1cm」的**回收微調**，相對 2026-07-05 樣板量測基準 `5.685` 為淨右移 0.05cm
  - 9 個變體的往者（1 位置中／2 位左右分居／3+ 位 2×3 矩陣）都由這一個常數推算，移一處即整體位移、欄間相對關係不變；往者 Top、字級規則（`ParaFontSize` tier）、陽上、編號、其他報表（資料卡／文牒／普桌）**皆不動**
  - 200 DPI 回掃驗證：3+ 矩陣三欄墨跡中心 4.794／5.721／6.661、1 位 5.721、2 位對稱中心 5.734、14 字長名 5.734（與常數差 ≤0.014cm＝字面中心對字身框的固定偏移）；墨跡橫向範圍 4.521~6.934 仍在窗框內緣 4.191~7.163 之內
  - 既有回歸測試只鎖垂直邊界與字級、不鎖 X，無須改斷言：Infrastructure 113／Application 222 全綠。docs 同步 [printing-reports-positions §3](blueprints/printing-reports-positions.md)。**待客戶實體套印複驗**

- [x] **新增報名表單客訴第四輪（5 項）** — Done 2026-07-31
  - **版面 3 項**（部分反轉 07-29 的「全部拿掉外框」——使用者要的其實是「框回來、欄位標題拿掉」）：
    1. 地址拆成「寄件地址」「文牒地址」兩個 `fieldset.block`，**框內欄位標題全部拿掉改 placeholder**；「同寄件地址」勾選移進**文牒框內**最上方（靠右）
    2. 往生名單 / 陽上名單各自恢復外框與 legend → 解掉 07-29 記錄的「填字後失去往生/陽上標示」取捨
    3. 基本資料改序 **堂號→姓名→電話→員工類型→固定編號**，前三欄與地址框**逐像素等寬**——走與 `.form-cols` 相同的巢狀達成，不寫死欄寬（`.grid.basic-row` 移除、新增 `.grid.basic-side`）
  - **行為 2 項**：
    4. **勾了「指定編號」不再被改選信眾清掉**（勾選與數字都留）：`pickBeliever` 移除 `keepNumber/customNumber` 的 patch。與費用同一取捨，**也回到舊系統**——舊 `BelieverSelected` 沒碰 `cbKeepNumber`/`txtNumber`，只有 `PanelFormEmpty()`（＝`resetBelow`）才清，故按「取消」仍清
    5. **「同寄件地址」放寬**為「寄件的城市/區域/地址**三者全空**才擋」，提示改「請先填寫寄件地址（城市／區域或地址）」。**刻意偏離舊系統**（舊硬性要求地址文字非空）——地址自 07-21 起非必填，只選城市/區域是合法狀態
  - **信眾表單同步** 1、5 兩項（使用者指定）；往生/陽上本來就有框，基本資料排序與指定編號是報名表單獨有
  - 順帶發現：`believer-edit-form` 的 `mailAddress` 仍掛 `Validators.required`，與報名表單/後端 07-21 的放寬不一致 → **未動**，列 [B15 待確認](pending-business-input.md)
  - `ng build` 0 warning、`ng test` **31 綠**（新增 3 案回歸鎖：改選信眾不清編號、只選城市+區域可同步、三者全空才彈回）；**版面待實機複驗**
  - docs 同步：[frontend-design](design/frontend-design.md)（新增「報名表單版面（2026-07-31 客訴第四輪）」段）、[visual-design](design/visual-design.md)（版面圖改繪）、[signup-management](blueprints/signup-management.md)、[believer-management](blueprints/believer-management.md)、[business-rules-implicit §12](business-rules-implicit.md)、3 份 legacy-coverage（同寄件地址改標「刻意偏離」）、[get-zipcodes](blueprints/api-endpoints/get-zipcodes.md)、[pending-business-input](pending-business-input.md) B7/B15

- [x] **發版 v2.3.5** — Done 2026-07-29（郵遞區號寫入修復 + DbUp 0004 回填）
  - `frontend/package.json` version 2.3.4→2.3.5、status.md 標頭同步、tag `v2.3.5`
  - **版號選擇**：資料正確性 bug 修復，無契約變更（request/response 欄位不動）→ PATCH。含一支 DML migration（`0004`），正式機由 sidecar 啟動自動套用，**部署後請確認 API 有正常起來**（migration fail-fast 會擋啟動）
  - 上線後可抽查：新建一筆報名 → 印收據，第 2 頁郵寄封面應印得出郵遞區號

- [x] **修復：新增/編輯報名的郵遞區號沒寫進 DB** — Done 2026-07-29
  - 客訴：「新增報名資料時，郵遞區號都沒有帶到」
  - **根因**：`dbo.Signups` 的郵遞區號有**兩欄**——`MailZipcodeID`（FK→Zipcodes）與 `MailZipcode`（nvarchar(10) 文字快照），Text 同。**`SignupView` 曝出去的 `MailZipcode` 讀的是文字欄**（City/Zone 才是 join 來的），而新版寫入端一直只寫 FK → 新系統建立的報名，API 回的郵遞區號、收據郵寄封面、舊系統編輯畫面全部空白。表單上看得到號碼（前端自己從區域下拉算），所以一直沒被發現。UPDATE 漏寫更毒：改了區域仍留舊文字 → 印出**錯的**號碼
  - **修法**：三個寫入點（`SignupRepository` insert/update、`PrepayRepository` 載入預繳 insert）改由 FK **現查**寫入 `(SELECT Zipcode FROM dbo.Zipcodes WHERE ZipcodeID=@...)`——不由 client 傳，杜絕漂移
  - **資料回填**：DbUp `0004_BackfillSignupZipcodeText`（本機已套，prod 隨 sidecar 啟動自動跑）補「FK 有值但文字為空」的 164 筆（寄件/文牒各）。**刻意不動**「文字與 FK 對應號碼不同」的 277/275 筆歷史列——文字欄的用途正是保存當年印出去的號碼，是否對齊列入 [B14 待確認](pending-business-input.md)
  - 回歸鎖 `SignupsEndpointsTests.Signup_zipcode_text_is_written_and_follows_area_changes`（新增有值 + 改區域後跟著變）；Application 222／Infrastructure 113／Integration 75 全綠
  - Doc: [gotchas.md](gotchas.md)「Signups 的郵遞區號有兩欄」、[database-design.md](design/database-design.md) §Signups、[post-signups.md](blueprints/api-endpoints/post-signups.md) §4b、[put-signup.md](blueprints/api-endpoints/put-signup.md) §4b、[data-migration.md](blueprints/data-migration.md) 腳本清單

- [x] **發版 v2.3.4** — Done 2026-07-29（自 v2.3.3 起累積：全站互動字級 +1px ＋ Electron 啟動最大化 ＋ 報名表單版面客訴第三輪 ＋ 報名維護清單客訴 3 項）
  - `frontend/package.json` version 2.3.3→2.3.4、status.md 標頭同步、tag `v2.3.4`
  - **版號選擇**：本區間全是 UI 樣式/版面/預設值調整，無 API 契約、無資料結構、無新頁面 → 照 [conventions.md](conventions.md) 字面即 PATCH，無爭議
  - ⚠ 本區間 4 項皆標「待實機複驗」，發版後請在實機一併驗收

- [x] **報名維護清單客訴（3 項）** — Done 2026-07-29
  - 需求：①法會欄預設寬度顯示三個字即可 ②「顯示完整表格」不用預設勾選 ③「全部」只鎖住原本選的年份/法會/類型，其餘條件仍要能搜尋；取消勾選回到原本的範圍
  - **做法**：①[signup-columns.ts](../frontend/src/app/features/signups/signup-columns.ts) `ceremonyTitle` width 100→**64**（17px CJK ×3 ＋ padding/框線；不夠看可拖寬且欄寬會記住）②`showAll` 拿掉 localStorage（`LS_SHOW_ALL` 常數 / 寫入 effect / `loadShowAll()` 全刪，初值固定 `false`）——原本會記憶，勾過一次就每次開軟體都是 32 欄；**欄寬持久化不動** ③`CONDITION_CONTROLS` 由 12 項收斂為 `year / isScope / ceremonyCategoryId / signupType`（`isScope` 是年份的修飾條件 `Year >=`，年份鎖住時無作用故一併停用），`buildQuery()` 由「isAll 短路回空物件」改成「isAll 時把這三個欄位送 null/-1、其餘條件照送」，`.all-mode` 淡化範圍由整區收斂為這四者的 label；`applyAllMode` 不再碰 `searchKey`（它的啟用只由 scope* 決定），離開模式的補救碼一併移除
  - **取捨**：原設計把「全部」當成純比對快照（條件全鎖、只看全部資料），實際使用是「拿掉年份/法會/類型的框、再到全部資料裡找人」——條件全鎖等於逼使用者取消勾選才能搜、搜完又要重勾
  - `ng build` 綠、`ng test` 28 passed；待實機複驗
  - Doc: [signup-management.md](blueprints/signup-management.md) §「全部」checkbox、[visual-design.md](design/visual-design.md) DataGrid 欄寬/ShowAll 段、[frontend-design.md](design/frontend-design.md) DataGrid 規格

- [x] **新增/修改報名版面客訴（第三輪，4 項）** — Done 2026-07-29
  - 需求：①基本資料不要分兩行、排成一整列並把「編號/費用/備註/預繳」往下推 ②按鈕列靠左、「確認」加寬一倍 ③地址區外框不要 ④「新增報名成功」訊息 20px、「確定」加寬一倍
  - **做法**：①「基本資料」fieldset 移出 `.form-cols` 左欄，改為其上方的**全寬單列**（`.grid.basic-row`＝`1fr auto 1fr 1fr 1fr`，勾選框給 `--control-height` 才與同列 input 底部齊）——五欄擠半寬左欄會爛，上提後右欄自然從它下方開始 ②`.form-actions-slot` `flex-end`→`flex-start`，並補 `padding-left: var(--space-sm)` 讓最左按鈕切齊正上方「備註」欄左緣（按鈕列是 `.bare-block` 的兄弟節點、不吃區塊 padding，不補會凸出 8px）；新增全域 `.btn-wide { min-width: 112px }`（兩字鈕自然寬 56px 的 ×2，用 min-width 讓長字鈕仍能撐開），兩個 host 的「確認」各加 class（按鈕由 host 投影，表單 scoped 樣式吃不到） ③**五個區塊（基本資料/地址/往生名單/陽上名單/編號·費用·備註·預繳）的 `<fieldset class="block">`+legend 全改無框 `<div class="bare-block">`**（左右內距沿用 `.block` 讓欄位左緣與唯一保留外框的「法會資料」對齊；名單的 `formArrayName` 搬到 div 上等效）——先只做地址，同日使用者追加其餘四區；已知取捨：名單填字後 placeholder 消失即無往生/陽上標示 ④`ConfirmDialogConfig` 加 `emphasis` 旗標（訊息 20px + 確認鈕 `.btn-wide`），只給「新增報名成功」用——2026-07-28 已把**全站** dialog 字級放大過一次，這次不再動共用值
  - `ng build` 綠、`ng test` 28 passed；**版面待實機複驗**
  - Doc: [frontend-design.md](design/frontend-design.md) 「報名表單版面（2026-07-29 客訴第三輪）」/「ConfirmDialog 強調變體」、[visual-design.md](design/visual-design.md) Button 表 `.btn-wide` + MessageBox 段 + NewSignupForm 版面圖

- [x] **Electron 視窗啟動即最大化** — Done 2026-07-29
  - 需求：「軟體開啟時，Electron 的視窗設定是最大化」
  - **做法**：[main.ts](../frontend/electron/main.ts) `ready-to-show` 內先 `maximize()` 再 `show()`（`show: false` 已在，故不會看到 1280×860 閃一下再撐開）；BrowserWindow 的 `width/height` 保留為使用者按「還原」後的尺寸
  - **未用 `fullscreen`**：全螢幕會吃掉標題列與最小化鈕，與「保留標題列」的既有決策（`Menu.setApplicationMenu(null)` + `autoHideMenuBar`）衝突
  - `tsc -p tsconfig.electron.json` 0 error，待實機複驗
  - Doc: [electron-packaging.md](blueprints/electron-packaging.md) §寺方部署調整 第 3 點

- [x] **輸入欄位／搜尋結果清單／按鈕字級 +1px（標題不動）** — Done 2026-07-29
  - 需求：「所有的輸入欄位、搜尋結果 list、按鈕的字體都加大 1px，標題不用」
  - **做法**：基礎 `--font-size-*` 是標題與內文共用的，直接調會連標題一起變大 → 另開一組平行 token `--font-size-{xs,sm,base,md}-plus`（各 +1px），只給互動元素用；標題／`legend`／欄位 label／提示文字維持原級距
  - **套用點**：全域 `.btn` / `.btn-sm` / `.data-table` / `.vgrid-header` / `.vgrid-row` / `.vgrid-td.meta-date` / `.field` 控件 / `.dense-controls` 控件（`font: inherit` 拆成 family + size 才改得動）；page-scoped 的報名維護 vgrid（md→md-plus）、報名與信眾表單的名單欄／搜尋框／搜尋結果表、登入頁輸入框＋主按鈕＋placeholder、報表 mode-tab、setup 頁輸入框
  - **未動**：清單列高（vgrid `ROW_HEIGHT=26px`、信眾搜尋結果 `$result-row-h=25px`）——17px 字仍在 padding 後的內容高度內；報表工具列檔名/badge、tag、dup-list 等標注文字
  - `ng build` 綠（0 warning），待實機複驗
  - Doc: [visual-design.md](design/visual-design.md) 新增「互動元素 +1px 級距」段（含兩組 token 必須同步的規則）

- [x] **發版 v2.3.3** — Done 2026-07-28（自 v2.3.2 起累積：批次列印進度 overlay ＋ 收據郵寄封面客訴 ＋ 報名彈窗/搜尋 UI 調整）
  - `frontend/package.json` version 2.3.2→2.3.3、status.md 標頭同步、tag `v2.3.3`
  - **版號選擇說明**：批次列印新增 4 個 endpoint，照 SemVer 字面屬 MINOR（v2.4.0）；**使用者指定用 PATCH v2.3.3**。理由成立——新端點是既有 `POST /reports/batch` 的內部替代路徑（同步版契約與行為完全保留、前端行為對使用者是同一個功能加了進度條），對外並非新增功能面。此為刻意偏離 [conventions.md](conventions.md)「MINOR＝新 endpoint」的字面規則，日後遇到同類情境可援引

- [x] **批次列印進度 overlay（真實 i/N 百分比 + 可取消）** — Done 2026-07-28
  - 需求：「批次列印時畫面產生一個 overlay，正中間有一個處理的百分比進度 bar，當批次檔案完成後 overlay 消失」
  - **需求釐清（AskUserQuestion）**：使用者選擇「進度要真實、不要估算動畫」＋「可取消」＋套用三個批次入口（編號區間 / 多選 / 列印預覽頁），單筆列印不套
  - **傳輸方式二次確認**：原選 SSE，但查證後發現 `Program.cs` 是純 JWT Bearer，瀏覽器 `EventSource` 帶不了 `Authorization`，唯一繞法（token 進 query）會被 `UseSerilogRequestLogging()` 把 JWT 寫進 log。改採 **250ms 輪詢**（使用者確認），job 資源模型與 SSE 相容可日後升級。決策記入 [security.md](design/security.md)
  - **後端**：`BatchReportHandler` 拆成 `ResolveAsync`（驗證＋查詢，**同步**→錯誤碼/訊息完全不變）與 static `BatchReportComposer.Render`（渲染＋合併，可回報進度／可取消）；`HandleAsync` 簽章與行為刻意不動，既有 6 個測試與同步版 endpoint 零改動。新增 singleton `BatchPrintJobService`（`ConcurrentDictionary` job store、背景 `Task.Run`、CTS 取消、TTL 10 分＋one-shot 取檔＋上限 4）與 4 個端點（POST jobs / GET 進度 / GET file / DELETE 取消），`ExceptionMiddleware` 不需修改（新錯誤碼命中既有 fallback）
  - **前端**：新增 `shared/progress-overlay/`（CDK Overlay，比照 `ConfirmDialogService`；z-index 1100）＋ `core/reports/batch-print.service.ts`（`run()` 回 `ReportPdf | null`，`null`＝取消）；三個呼叫點改成 `batchPrint.run(...)` + `if (!resp) return;`，各頁 `printing()`/`loading()` signal 與 HTML 皆不動；`ReportApi.batch()` 移除
  - **順手修一個既有 bug**：CORS 缺 `WithExposedHeaders` → 前端一直讀不到 `Content-Disposition` / `X-Signup-Count`（有 fallback 檔名所以靜默失效很久），單筆列印檔名也一併修好
  - 測試：Application **222 綠**（+15）、Integration **74 綠**（+7）、Infrastructure 113 綠、前端 **28 綠**（+5）；`dotnet build` / `ng build` 皆 0 warning
  - **端對端實測**（Playwright + 真實 API/DB）：508 筆 datacard 進度 0%→100% 真實遞增、100% 時顯示「合併 PDF…」、完成後 overlay 消失並開新分頁；取消於 40/799 立即生效（後端渲染停止、不產生 PDF、不開分頁）；失敗路徑顯示錯誤橫幅且按鈕恢復
  - **發現既有規模上限**：19018 筆時 PdfSharp 合併觸發 `System.IO.IOException: Stream was too long`（`MemoryStream` 2 GB）。同步版一樣會爆，job 化只是讓它從「凍結數分鐘後無聲失敗」變成可見錯誤。已記入 [performance.md](design/performance.md) 與 blueprint 風險段，**未處理**
  - Blueprint: [post-reports-batch-jobs.md](blueprints/api-endpoints/post-reports-batch-jobs.md)；docs 同步 api-design / backend-design / frontend-design / visual-design（新增「進度 Overlay」規格＋z-index 層級表）/ performance / security / infrastructure / printing-reports / post-reports-batch / legacy-coverage rows 16,33 / gotchas（+4 條）

- [x] **收據郵寄封面客訴：姓名對齊預印「大德」列 + 地址過長自動換行** — Done 2026-07-28
  - 客戶提供實印信封回掃（存入 [reference/template/收據封面.jpg](../reference/template/收據封面.jpg)），指出「收件人姓名的位置要對齊右邊大德」＋「地址太長的可以印到下一行」
  - **需求釐清（AskUserQuestion）**：客戶確認是「**只下移**到預印「大德　法啟」那一列」，姓名左緣仍與郵遞區號／地址同一直線；**不是**移到大德左側緊貼成「林美鳳 大德 法啟」
  - 姓名 `Top 5.44111 → 6.13`（Left／字級不動）。錨值由回掃圖 200DPI 量測：預印「大德」墨跡下緣 464px、原姓名下緣 417px（CJK 無下伸部→墨跡下緣≈基線），差 47px；同圖以三個已知 Top 線性回歸得 68.79px/cm（地址字寬反推 67.3px/cm）→ 位移 0.683~0.698，取 0.689
  - 地址換行：本來就會斷行，但**第 2 行往下長會壓在姓名列上**；姓名改錨在預印字後不能再被地址推走，故改地址端負責——新增 `ReceiptRenderer.CoverAddressFontPt()` / `CoverAddressLineCount()`，以「地址列頂→姓名列頂」1.459cm 為可用高、字級梯 `[16,14,13,12,11,10]` 取塞得下的最大值。一般地址（16pt ≤2 行 ≈37 全形字）**維持 RDLC 原始 16pt 不縮字**
  - 回掃驗證（pdftoppm 200DPI）：11 字 1 行、20 字 2 行皆 16pt；極端 80 全形字降 11pt 排 3 行、墨跡止於 5.715cm，均未觸及姓名列 6.147cm
  - **封面頁 `debugOverlay` 一併補上**（原本只有收據本體頁有樣板）：客戶回掃圖裁成 1441×665 灰階 PNG 進 EmbeddedResource，依量測擺 Left 0.05 / Top 0 / 20.93×9.66cm；疊圖回掃驗證新姓名對預印「大德」**中心差 0.000cm、基線差 0.017cm**。踩到 QuestPDF `Image` 兩個雷（負位移／超出頁寬 → 整張靜默消失，且 PDF 變大不代表畫出來了）已入 [gotchas.md](gotchas.md)
  - 疊圖／樣張 PDF 已落地 `reference/output/`：`receipt_cover_name_row.pdf`、`receipt_cover_name_row_overlay.pdf`、`receipt_cover_long_address.pdf`、`receipt_cover_extreme_address.pdf`
  - 回歸鎖 `Receipt_CoverName_SitsOnPrePrintedDaDeRow_AndAddressWrapsAboveIt`；Infrastructure 113 綠；docs 同步 [printing-reports-positions.md](blueprints/printing-reports-positions.md) §2「郵寄標籤區」／[printing-reports.md](blueprints/printing-reports.md)／[gotchas.md](gotchas.md)；**待客戶實印複驗**

- [x] **報名維護：搜尋範圍 5 個 checkbox 預設全勾** — Done 2026-07-28
  - 使用者指定「姓名 / 陽上 / 往生 / 電話 / 備註 的 checkbox 預設是勾起的」。改 [signup-list-page.ts](../frontend/src/app/features/signups/signup-list-page.ts) 三處：form 預設值 `[false]`→`[true]`、`resetForm()` 的 reset 值同步、`searchKey` 不再以 `{disabled:true}` 起手且 `keyEnabled` 初值改 `true`（否則預設全勾卻打不了關鍵字）
  - **刻意偏離舊系統**：舊 `SignupForm.Designer.cs` 這 5 個 `cbSearch*` 都沒設 `Checked`（全不勾、要先勾欄位才能打字）。理由：實務上多數操作就是「打個名字或電話找人」，先勾欄位是多一道手續；要縮小範圍再自己取消勾選
  - 連動規則沒動：勾選全部取消時關鍵字欄照樣停用並清空；「全部」模式下條件一律停用；跨路由還原讀快照值不受預設影響
  - 回歸鎖 `signup-list-page.spec.ts`「搜尋範圍預設」2 案（預設全勾 + resetForm 後仍全勾）；`ng build` 綠、`ng test` 23 綠；docs 同步 [signup-management.md](blueprints/signup-management.md) / [legacy-coverage/signup-form.md](blueprints/legacy-coverage/signup-form.md) row 18；待實機複驗

- [x] **新增/編輯報名彈窗只能用 × 或取消關** — Done 2026-07-28
  - 使用者指定：「報名維護的新增報名跟編輯報名的彈出視窗，要點 X 或是取消才會關起來」——原本點 backdrop（panel 以外任何地方）或按 `Esc` 都會關掉，這張表單很長（法會資料＋信眾搜尋＋地址＋名單＋預繳），輸入途中手滑或想用 Esc 取消輸入法組字就整張收掉
  - 修法：[form-overlay.component.ts](../frontend/src/app/shared/form-overlay/form-overlay.component.ts) 新增 `dismissible` input（預設 `true`），backdrop click 抽出 `onBackdropClick()`、與 `document:keydown.escape` 兩個入口各自 early-return；**不動 `tryClose()`**，× 與 host 的取消鈕走原路（dirty 時照樣跳「未儲存的變更」確認）。[signup-list-page.html](../frontend/src/app/features/signups/signup-list-page.html) 的 overlay 給 `[dismissible]="false"`
  - **只改報名維護**：信眾／法會分類／管理者三個 overlay 維持可點外面關（表單短、誤關成本低）。注意「取消」在新增模式仍是「清成新的一筆、不關閉」（2026-07-21 使用者指定），要關新增視窗走 ×；編輯模式的「取消」才是關閉
  - `ng build` 綠；docs 同步 [signup-management.md](blueprints/signup-management.md) / [frontend-design.md](design/frontend-design.md) / [visual-design.md](design/visual-design.md)；待實機複驗

- [x] **新增報名草稿改「一律快照」：回來就是離開前的畫面** — Done 2026-07-28
  - 使用者定案：「填到一半跳到別的功能，回來時資料要是離開之前的狀態」。原本兩道門檻造成破口——`saveDraft()` 要 `form.dirty` 才存、`submit()` 成功與 `resetBelow()` 會 `clear()`，而這兩個時機畫面上都還有東西（存完的那筆／取消後保留的法會資料＋費用）且表單為 pristine → 看得到卻帶不回來
  - 修法：離開時無條件快照（純新增模式），移除兩處 `clear()` 與 `SignupDraftState.clear()`；草稿加存 `lastCreatedSignupId`（「列印資料卡」啟用狀態）與 `dirty` 旗標，還原時照原樣還原髒/乾淨（原本一律 markAsDirty）
  - **唯一清除時機＝系統關閉／重載**（草稿只存記憶體，維持 07-27 決策）。⚠ 連帶取捨：存檔成功那筆會跟著帶回、「確認」仍可按 → 重按會再新增一筆（與「存完不關閉」本來就有的風險同一個，舊系統亦然），要開乾淨的下一筆按「取消」
  - `ng test` 21 綠、`ng build` 綠；docs 同步 [signup-management.md](blueprints/signup-management.md)

- [x] **新增報名：按「取消」不再清空「費用」** — Done 2026-07-28
  - `resetBelow()`（＝清成新的一筆）的 `patchValue` 拿掉 `fee: null`：同一場法會連續輸入時金額多半固定，每按一次取消就要重打。保留範圍由「年/法會/類型」擴為「年/法會/類型＋費用」，其餘（信眾/基本資料/地址/名單/編號/備註/預繳）照舊清空
  - 與 2026-07-27「改選信眾不清費用」同一取捨——費用不從任何來源帶入，唯一來源是使用者手打，任何路徑清掉都等於吃掉已打好的金額（舊系統亦無任何路徑碰 `txtFee`）
  - 回歸鎖 `signup-edit-form.component.spec.ts`「按『取消』保留法會資料與費用」；`ng test` 21 綠、`ng build` 綠；docs 同步 [signup-management.md](blueprints/signup-management.md)

- [x] **新增報名：Enter 不送出 + 成功提示字放大** — Done 2026-07-28
  - **① 「確認」只能用滑鼠點**：移除表單內 `<button type="submit" hidden>` 與 `(ngSubmit)`——那顆隱藏鈕正是 HTML **隱含送出**的來源（任一單行輸入框按 Enter → submit）；另在 `<form>` 加 `onFormKeydown` 攔 Enter `preventDefault()` 當第二道（按鈕列已投影進 form 內，焦點停在「確認」上按 Enter 也會啟動原生 button）。**備註 textarea 放行**（要能換行）；信眾搜尋框 Enter＝觸發搜尋不受影響。回歸鎖 `signup-edit-form.component.spec.ts`「按 Enter 不送出表單」。其他三個 edit-form 維持原行為，未無差別跟進；踩雷入 [gotchas.md](gotchas.md)
  - **② 「編號X，新增報名成功」字級放大**：共用 `.confirm-body` 由 `--font-size-base`(15px) 改 `--font-size-md`(16px)＝側欄選單 `.nav-label` 同級；全站 confirm/alert dialog 一起放大（dialog 是要人停下來讀的文字，沒理由比選單小）
  - `ng build` 綠 0 warning、`ng test` 20 綠；docs 同步 signup-management / visual-design / gotchas；待實機複驗

- [x] **新增報名版面客訴第二輪（地址三調 + 按鈕列移位）** — Done 2026-07-28
  - **① 「同寄件地址」夾在寄件段與文牒段中間、靠右對齊**：自成一列（`.same-mail-row`，`justify-content: flex-end`），語意就是「下面這段＝上面這段」，放兩段之間最直覺；同日稍早那版「放在文牒郵遞區號正上方」客訴後撤掉
  - **② 文牒郵遞區號回到文牒區域右邊**：文牒段回到與寄件段完全對稱的 城市→區域→郵遞區號 一列
  - **③ 文牒地址加寬**：`.span-2` → `.span-row`（佔滿三欄，與寄件地址同寬）
  - **④ 「列印資料卡 / 取消 / 確認」移到備註下方**：表單新增 `<ng-content select="[form-actions]">` slot（`.form-actions-slot`，右對齊），**按鈕仍由 host 提供**（handler / disabled 條件都在 host，投影內容沿用 host context）；overlay 端 `form-overlay` 新增 `showActions` input，報名 overlay 給 `false` 收掉底部 footer（否則會留一條只有 padding + 上框線的空灰帶；不靠 `:empty` 賭 Angular 的註解錨點）；路由頁 `/signups/new` 的 `.form-actions` 區塊與樣式一併移除
  - `ng build` 綠 0 warning、`ng test` 19 綠；docs 同步 [signup-management.md](blueprints/signup-management.md)、[frontend-design.md](design/frontend-design.md)；待實機複驗

- [x] **新增報名版面客訴四項** — Done 2026-07-28
  - **① 信眾搜尋框字級對齊地址欄**：`.search-input` 補 `font-size: var(--font-size-base)`——它不在 `.field` 內，原本只寫 `font-family: inherit`，字級落回 UA 預設 13.33px（與 07-21 名單/結果表同一個老坑，見 [frontend-design.md](design/frontend-design.md) §「.field 外自刻 form control」）
  - **② 往生/陽上名單移到左欄「地址」下方**：兩個 `names` fieldset 由右欄搬到左欄（左欄＝基本資料→地址→往生→陽上，右欄只剩「編號/費用/備註/預繳」）；DOM 順序＝tab 順序不變（左欄由上到下再右欄）
  - **③「同寄件地址」移到文牒郵遞區號正上方**：勾選框改放文牒 grid 第一列第三欄（城市/區域右側），郵遞區號下移到文牒地址同列（`.span-2` + `.zip`）→ 勾選框確實落在郵遞區號正上方且**不多佔一列高度**
  - **④ 備註加兩行**：`rows=1`→`rows=4`（全域 `.field textarea` 為 `height:auto; min-height:60px`，rows 直接生效；原本 60px≈2 行 → 約 90px≈4 行）
  - `ng build` 綠、0 warning；docs 同步 [signup-management.md](blueprints/signup-management.md)、[frontend-design.md](design/frontend-design.md)；待實機複驗

- [x] **發版 v2.3.2** — Done 2026-07-27（PATCH：自 v2.3.1 起累積的列印客訴修正與報名維護 UI 調整——文牒字級/間距、資料卡往者置中、報名表單草稿與搜尋、信眾 searchKey、NU1903 相依修補，皆向後相容 bug 修復/樣式微調）
  - `frontend/package.json` version 2.3.1→2.3.2、status.md 標頭同步、tag `v2.3.2`

- [x] **文牒列印客訴兩項：姓名字級不隨人數縮小＋往者/堂號離左側預印字 0.5cm** — Done 2026-07-27
  - **① 「陽上跟往者不管幾位，字體大小都跟一位一樣」** — 根因是 07-21 那輪的「固定列距 + `WithBottomGap` 補全形空格 + `GroupFontPt` 以列距當可用高」：同欄上下排都有名字時，可用高被限在列距（往者 2.06375cm／陽上 1.98436cm），3 字名 +1 列間距＝4 列 → 字級掉到 ≈0.50cm。改用 `VerticalText.MatrixLayout`（與薦牌 07-17 同一套）：字級固定 `NameBaseFontCm`＝0.8cm，**下排起點動態＝「上排（有配對者）最長字數 +1 個字高間距」**，只有整欄鏈超出**整欄高**（往者 10.50374／陽上 6.72806cm）才整組等比縮 → 1~6 位一律 0.8cm，上下姓名間距仍恰好一個字高
  - **② 「往者要跟左邊文牒本來的文字距離 0.5 公分」是間距、不是位移** — 07-21 照字面做成 `DeadShiftX=0.5`（整組右移），RDLC 原本就有 0.293cm 間距 → 實際變成 **0.793cm**，客戶再度回報。改**絕對錨點**：量測 [reference/template/文牒.jpg](../reference/template/文牒.jpg)（2866×2023px ↔ 36.5×26.2cm，姓名帶 y 3.6~14cm 逐欄墨跡掃描）左側預印字欄「鳴呼既追攀之無從…」x 10.558~11.207 → `DeadLeftX = 11.207 + 0.5 = 11.707`。**Base / Two 兩變體都以「自己的最左欄」對齊此錨點**，欄間相對距離維持 RDLC（Base 欄距 0.91251、Two 兩高欄 1.16299）
  - **③ 堂號「同樣對齊」**：`HallNameSecond` 左緣同錨 11.707、`HallNameFirst` 維持 RDLC 相對距 2.03753 → 13.744。縱向 `DeadShiftY=0.5`、陽上 `LivingShift` 1cm 不動
  - 200 DPI 回掃驗證：預印欄墨跡右緣 **11.198**（與量測 11.207 吻合）／最左往者欄墨跡 **11.756**（框 11.707＋字身邊距）／堂號「堂」**11.769**（與往者差 0.013cm）；Two 變體最左欄同為 11.756；6 位滿版字高 **0.685cm**（＝0.8cm 字級的墨跡高）、上下排間隔 ~1 個字高、未超框
  - 回歸鎖 `Text_NameFontSize_StaysAtBase_RegardlessOfNameCount`（1~6 位 × 往者/陽上兩個方框）、`Text_DeadNamesAndHallName_KeepHalfCentimeterFromPrePrintedText`；`CEREMONY_PDF_DUMP` 另落地 `text_debug_overlay_six.pdf`／`text_debug_overlay_two.pdf` 供實體比對。Application 207／Infrastructure 112／Integration 67 **全綠**
  - docs 同步 [printing-reports-positions §12/§13](blueprints/printing-reports-positions.md)、[gotchas](gotchas.md)（新增「客訴的『距離 X 公分』是間距不是位移」）；**待客戶實體套印複驗**

- [x] **資料卡列印：往者 1 位／2 位姓名在窗框中置中（客訴，兩輪）** — Done 2026-07-27
  - 第一輪照客戶原話做「整組左移 0.3cm」（`FewDeadShiftX`），客戶回報**還是沒置中**；量測後確認固定位移量本來就救不了：1 位組寬＝`fontCm`、2 位＝`2×fontCm+0.1`，0.3cm 讓 1 位偏左 0.19cm、2 位偏右 0.18cm（**方向相反**）
  - 第二輪改**依實際字級動態置中於框中軸 `FrameCenterX=17.278`**（＝故／靈位所在線）：1 位左緣＝中軸−`fontCm`/2；2 位對稱分居中軸左右、中間留 `FewDeadColumnGap=0.1cm`（比照薦牌 2 位分支，順帶解掉 0.8cm 字級塞 0.75cm 欄距會貼住的問題）。X 必須在 `MatrixLayout` 算完字級之後才決定
  - **框（矩形＋故／靈位）與 3+ 位 2×3 矩陣位置完全不動**；「1／2 位」判定共用 `PrintTemplateSelector.SlotTier`（private→public）維持 **slot-based** 語意，不可改用 Count（有空洞資料會誤判——正是 07-18 文牒「往生者沒印」客訴根因）
  - 200 DPI 回掃驗證：框直線 15.761~18.796（中軸 17.278）／1 位墨跡中心 **17.266**／2 位整組中心 **17.272**，誤差 ≤0.012cm
  - 回歸鎖 `DataCard_OneOrTwoDeadNames_AreCenteredInWindowFrame`（0.8/0.5 兩種字級 × 1 位／只填第 2 格／2 位＋空洞資料走矩陣）；Application 207／Infrastructure 110／Integration 67 **全綠**
  - docs 同步 [printing-reports](blueprints/printing-reports.md)（含「固定位移量無法置中」踩雷）、[printing-reports-positions §1](blueprints/printing-reports-positions.md)、[gotchas](gotchas.md)；**待客戶實體套印複驗**

- [x] **報名維護列選取補齊 shift 範圍選取（使用者指定）** — Done 2026-07-27
  - **根因**：`toggleRow` 本來就有 shift 分支，但列首 checkbox 綁的是 `(change)` 並傳 `null` 當 event——**`change` 事件不帶 `shiftKey`**，所以從 checkbox（最自然的多選入口）點選永遠吃不到 shift，只有點列身才有效。改綁 `(click)` + `preventDefault()`（勾選狀態一律由 `selectedIds` 經 `[checked]` 決定，避免 DOM 自行翻轉不同步）+ `stopPropagation()`
  - **範圍語意改為錨點式**：一般點擊 toggle 並設錨點；shift 點擊以「錨點成立當下的選取集合」(`anchorSelection`) 為基準**重算** `[錨點..本列]`，且**錨點在 shift 期間不移動**。原本的寫法把錨點跟著移到終點又只做 `add`，導致 `1→5` 後再 shift 點 3 會變成 `1~5 ∪ 3~5`＝範圍只能變大、**縮不回來**；改法同時保住錨點之前既有的選取
  - 錨點失效點補齊：新搜尋、`clearSelection()`、header 全選/全不選都清錨點（index 對不上新資料）；右鍵選中未選列時同步設錨點
  - **shift 點列會整片反白**（瀏覽器文字範圍選取，`.vgrid-td` 沒有 `user-select: none`）→ 列 `(mousedown)` 對 shift `preventDefault()` 擋掉，click 階段照常選列。不用 CSS 全域關 user-select，否則儲存格文字不能複製
  - 新增 [signup-list-page.spec.ts](../frontend/src/app/features/signups/signup-list-page.spec.ts) 7 案回歸鎖（含「從 checkbox 點也吃得到 shift」與「連續 shift 可縮小範圍」）；`ng test` **19 綠**、`ng build` 0 warning
  - docs 同步 [frontend-design](design/frontend-design.md)（新增 §shift 範圍選取，含兩個坑）、[signup-management](blueprints/signup-management.md)（使用者流程 6 + 驗收標準）

- [x] **報名維護新增「全部」checkbox（顯示全部資料供比對，使用者指定）** — Done 2026-07-27
  - **需求**：「報名維護有沒有什麼方法可以額外顯示全部的資料，提供比對用」。使用者指定做法：**在 checkbox「範圍」上方加一個 checkbox「全部」**，勾選後**原本的搜尋條件不能清掉**、只是這時 grid 顯示全部資料；拿掉勾選就恢復原條件下的資料
  - **舊系統的等價做法**是從主選單再 `Show()` 一個 `SignupForm` 視窗並排比對（[MainForm.cs:60-70](../reference/old/Ceremony/MainForm.cs#L60-L70)）；新版是 SPA 單一 `/signups` 路由，改用同頁模式切換達成
  - **實作**：`form` 加 `isAll` control → `valueChanges` 驅動，**切換即重查不必按搜尋**。勾選 → `buildQuery()` 短路回 `{}`（後端 `WHERE 1=1`，**後端零改動**）＋條件控制項全部 `disable({emitEvent:false})`（值保留於 `getRawValue()`）；取消 → 以保留的條件重查還原。短路點放在 `buildQuery()` 而非各呼叫點，**「匯出 Excel」自動跟著模式走**
  - `searchedBeforeAll` 記住進模式前是否搜尋過：沒搜尋過就取消勾選 → 回到「請設定搜尋條件後點搜尋」空狀態，不憑空跑一次無條件查詢。`isAll` + `searchedBeforeAll` 併入 `SignupSearchState` → 進 edit/logs 頁再回來模式與條件一併還原
  - **版面**：沿用既有三列 grid，col 1 checkbox 欄變成 `全部`／`範圍`／`顯示完整表格`（原 `範圍`、`顯示完整表格` 各下移一列，新增 `.r3c1`）——**面板不加高**，不壓縮下方 grid 可視列數。代價：`範圍` 不再與 `年份` 同列相鄰。全部模式另加 `.all-mode` 把條件 label / `範圍` / `固定編號` 文字淡化 `opacity:.5`（原生 disabled 只灰化控制項、不會灰化 `<label>` 文字）
  - 驗證：`ng build` 0 warning、`ng test` 12 綠（既有測試無回歸；本功能無新增單元測試）
  - docs 同步 [signup-management](blueprints/signup-management.md)（新增§「全部」checkbox）、[frontend-design](design/frontend-design.md)（DataGrid 規格加「條件旁路 toggle」規範）、[visual-design](design/visual-design.md)（版面圖 + col 1 說明）、[get-signups](blueprints/api-endpoints/get-signups.md)、[legacy-coverage row 42](blueprints/legacy-coverage/signup-form.md)
  - ⚠ **待實機複驗**：全部模式無筆數上限（拉整張 `SignupView`，與舊系統一致、`SearchAsync` 無 TOP）。正式資料量下若過慢，處理方向是 server-side 分頁（[performance.md](design/performance.md) §2），**不要**改成靜默截斷

- [x] **補回「列印資料卡」＋表單不要那麼寬（使用者指定）** — Done 2026-07-27
  - **列印資料卡**：新增類在 **overlay 底部 actions 列、「取消」左邊**（使用者指定位置；路由頁 `/signups/new` 同步），**存檔前 disabled**（不加提示文字）、**新增成功後啟用**，印的是剛新增那筆——1:1 對齊舊 `NewSignupForm.btnPrintDataCard`（進 Step2 `Enabled=false`:95 → btnConfirm 成功 `=true`:361 → `btnPrintDataCard_Click:371` 以 `CurrentSignupID` 送印）。新版存 `lastCreatedSignupId` signal，打既有 `GET /reports/datacard?signupId=`，PDF 開新分頁；按「取消」（清成新的一筆）重新 disable；編輯模式不顯示（既有報名走報名維護右鍵列印）
  - host 端改用 `viewChild()` signal query 取表單實例（`@ViewChild` 非 reactive，OnPush + zoneless 下按鈕 disabled 不會即時更新）；表單的 `lastCreatedSignupId` / `printingDataCard` / `printDataCard()` 改為 public
  - 順手把 `openPdfInNewTab` 從 signup-list-page 抽到 [shared/util/pdf.ts](../frontend/src/app/shared/util/pdf.ts)（表單也要用；順便丟掉沒在用的 fileName 參數）
  - **報名維護的新增/編輯 overlay 固定 1100px**（使用者澄清：太寬的是**彈跳視窗**；寬度值取自新增報名頁 `.page { max-width: 1100px }`，使兩者一致）：真因是 panel 為 content-adaptive（`max-width: 92vw`），信眾搜尋結果表有 **19 欄**，其 max-content 直接把整個視窗撐滿。修法＝`<app-form-overlay>` 新增 `width` input（`[style.width]` 綁 panel），報名維護傳 `1100px`（＝新增報名頁 .page max-width）；全域 `max-width: 92vw` 仍在，小視窗自動縮
  - **走過的彎路（已改掉，寫下來免得再犯）**：先改在 `signup-edit-form` 的 `:host` 設 `width: min(920px, 88vw)` → panel 仍被表格撐寬，變成「表單縮了、panel 沒縮」，底部『取消／確認』落單在右下角（使用者當場回報）。**限制 overlay 內層的表單無效，要限制 panel 本身**
  - 驗證：`ng build` 0 warning、`ng test` **12 綠**（新增 1 case：存檔前 `lastCreatedSignupId` 為 null → 存檔後為新 id → 列印打的是 `/reports/datacard?signupId=` 該 id → resetBelow 後回 null）
  - docs 同步 [signup-management](blueprints/signup-management.md)、[legacy-coverage row 8](blueprints/legacy-coverage/new-signup-form.md)
  - 待實機複驗（實際印一張資料卡確認內容正確；920px 寬度是否合適、結果表橫捲會不會不好用）

- [x] **新增報名版面續調三項（使用者指定）** — Done 2026-07-27
  - **重複報名警示移到左欄「法會資料」下方**（原本在信眾 fieldset 內）：它講的正是「這位信眾在這個年份/法會曾經報過什麼」，貼著法會資料最直覺，也把左欄下方空白用起來、不再把右側主體往下推。結構改 `.form-shell > .form-side（法會資料＋警示）+ .form-main`；左欄僅 176px 故警示行高收緊、清單縮排由 `--space-lg` 收為 `--space-md`
  - **編號 disabled 要看得出來**：真因是全域 `.field input` 無條件設 `background: var(--c-surface)` + `color: var(--c-text-primary)`，**把瀏覽器預設的 disabled 外觀整個蓋掉** → disabled 與可輸入欄位長得一樣。全域補 `.field input/select/textarea:disabled { background: var(--c-bg-darker); color: var(--c-text-secondary); cursor: not-allowed; }`（**全站 disabled 欄位一起受惠**）。文字刻意不用 `--c-text-disabled`（與灰底對比僅約 1.6:1，欄位有值時看不清）
  - **信眾搜尋結果高度改表頭 + 4 列**（`25px × 5`，同日先前為 3 列）
  - 驗證：`ng build` 0 warning、`ng test` 11 綠；docs 同步 [visual-design](design/visual-design.md)（新增「表單控件 disabled 樣式」段）、[signup-management](blueprints/signup-management.md)、[frontend-design](design/frontend-design.md)
  - 待實機目視複驗（警示在 176px 窄欄的折行是否可讀、disabled 灰底深淺、結果表是否剛好 4 列）

- [x] **新增報名版面三項調整（使用者指定）** — Done 2026-07-27
  - **法會資料改放左側直立窄欄**（176px，`.form-shell` 兩欄 grid：左法會資料／右主體；≤900px 收回上下堆疊）——回到舊 `plStep1`（Location 11,85 / Size 175×470 的最左側窄長面板，年份→法會→類型由上到下），取代 2026-07-17 的「提到表單最上方全寬」
  - **信眾搜尋結果高度縮為「表頭 + 3 列」**（`max-height: 25px × 4`）；另把 cell `line-height` 寫死成 `25px - padding×2`，否則列高靠字型推估、「剛好 3 列」不成立（原 140px ≈ 5 列）
  - **編號欄改成恆顯示 + disabled/enabled**（取代「勾了才出現」）：未勾「指定編號」＝看得到但不能改，勾了才可編輯——**1:1 對齊舊 `cbKeepNumber_CheckedChanged:139-149`**（`txtNumber.Enabled = cbKeepNumber.Checked`）；編輯模式編號恆可改、插入模式因 `keepNumber` 鎖 true 故可編輯。disabled control 不進 `form.value`，submit 走 `getRawValue()` 不受影響
  - 驗證：`ng build` 0 warning、`ng test` **11 綠**（新增 2 case：新增模式預設 disabled→勾選 enabled→取消勾回 disabled、編輯模式恆 enabled）；測試檔更名 `signup-edit-form.draft.spec.ts` → `signup-edit-form.component.spec.ts`（已不只涵蓋草稿）
  - docs 同步 [signup-management](blueprints/signup-management.md)（版面圖 + 客訴 5 改寫）、[legacy-coverage row 5](blueprints/legacy-coverage/new-signup-form.md)（改標為 1:1 對齊）、[frontend-design](design/frontend-design.md)
  - 待實機目視複驗（左欄寬度是否夠放法會分類長標題、結果表是否剛好 3 列、編號欄 disabled 樣式）

- [x] **往生/陽上名單 input 的字比地址欄黑（客訴）** — Done 2026-07-27
  - 真因：全域只有 `.field input` 設 `color: var(--c-text-primary)`（#2C2A26 暖色深灰）；`.names .name-grid input` 不在 `.field` 內 → 落回 UA 樣式表 `input { color: fieldtext }`＝**純黑 #000**（直接設在元素上、不是繼承 body）。2026-07-21 只補了 `font-size`，顏色沒補到
  - 修法：`.names .name-grid input` 補 `color: var(--c-text-primary)` + `background: var(--c-surface)`；**報名表單與新增信眾表單兩份同步**（自 2026-07-18 起刻意保持一致）
  - 已知殘留（未改，等指示）：這些 input 仍是瀏覽器預設 focus ring，非全域 `.field input:focus` 的 2px primary outline
  - 驗證：`ng build` 0 warning、`ng test` 9 綠；docs 同步 [gotchas](gotchas.md)（`.field` 外自刻 input 要補齊 color/background）、[frontend-design](design/frontend-design.md)、[signup-management](blueprints/signup-management.md) 客訴 4
  - 待實機目視複驗（名單欄與寄件地址欄並排比對）

- [x] **新增報名填到一半切走不能被清掉（跨路由草稿）** — Done 2026-07-27
  - 症狀：新增報名填到一半，切到其他功能頁再回來，資料全空。根因：新增報名是 overlay（backdrop `fixed; inset:0` 蓋住側欄），要切頁**一定得先關掉 overlay** → 表單元件被銷毀 → 內容連同「未儲存的變更」確認一起被丟掉
  - 修法：新增 root singleton [`SignupDraftState`](../frontend/src/app/features/signups/signup-draft-state.ts)（比照既有 `SignupSearchState`）；表單 `destroyRef.onDestroy` 存草稿（純新增模式且 dirty 才存）、`ngOnInit` 靜默還原（`patchValue` + 重跑 `applyAddress` 把城市/區域下拉選項補回來 + `markAsDirty`）
  - 使用者定案三項：(1) **只存記憶體**（等同舊 WinForm「Form 還開著」，系統重開即消失，避免隔天跑出舊草稿）(2) **靜默還原**（不加提示列/清除鈕，清空走既有「取消」＝清成新的一筆）(3) **純新增模式關閉 overlay 不再跳「未儲存的變更」確認**（資料會保留，攔人與行為矛盾）；編輯／代入新增（fromSignupId）／插入（insertAt）三模式**不做草稿**、維持原確認
  - 清除時機：儲存成功、按「取消」；乾淨表單不覆蓋既有草稿
  - 檔案：新增 `signup-draft-state.ts` + `signup-edit-form.draft.spec.ts`；改 [signup-edit-form.component.ts](../frontend/src/app/features/signups/signup-edit-form.component.ts)、[signup-list-page.ts](../frontend/src/app/features/signups/signup-list-page.ts)/`.html`（`overlayGuardsDirty()`）
  - **同日追加（使用者問「切換信眾會不會有殘留」→ 逐欄稽核 `pickBeliever` 後修 2 項）**：
    - **改選信眾的 in-flight race**：多個 await 但無 token guard（搜尋有、這裡沒有），快速改選時先點那筆的慢回應會蓋掉/混入後點的（地址最明顯：區域選項與已選 zipcodeId 對不起來）→ 加 `pickToken`/`isStale()`，`applyAddress`、`prefillPrepayHistory` 加選用 `isStale` 參數，`resetBelow()` 一併作廢在途回應；改選時順手清 `errorMessage`
    - **選了信眾但沒打字就切走草稿不存**：`patchValue` 不標髒 → 草稿的 `form.dirty` 條件擋掉 → 加 `markAsDirty()` + `dirtyChange.emit(true)`
  - **同日追加（使用者指定）新增成功後的行為**：**不清除表單資料、不關閉**，只跳單按鈕結果 dialog「編號{number}，新增報名成功」（`ConfirmDialogService` + `hideCancel`，非原生 alert），列表照樣在背景重查——完全對齊舊 `NewSignupForm.btnConfirm_Click:355-361`（`LoadSearchSignups()` → `CustomMessageForm` → 表單原樣留著）。**草稿記憶則清掉** + `markAsPristine()` + `dirtyChange.emit(false)`，避免已存檔內容被當未完成草稿再帶回。實作：`saved` output 改帶 `SignupSavedEvent { keepOpen }`（`keepOpen = !編輯 && !插入`），overlay 與 `/signups/new` 兩個 host 依旗標決定關不關。⚠ 同舊系統的取捨：資料留著且確認鈕可再按 → 重按會再新增一筆，要開下一筆請按「取消」
  - **同日追加（使用者指定）改選信眾不再清空「費用」**：費用不會從搜尋結果列帶入，唯一來源就是使用者自己輸入，2026-07-21 那次「清掉殘留欄位」把它一起清了 → 等於吃掉已打好的金額。舊 `BelieverSelected` 也完全沒碰 `txtFee`（只在 `btnConfirm_Click:236` 讀值 + `txtFee_Validating` 驗數字），**不清才是對齊舊系統**。預繳仍維持先歸零再條件回填（預繳有資料源，前一位信眾的預繳不該留給下一位）
  - 驗證：`npx ng test --watch=false` **9 綠**（新增 8 case，含「只選信眾沒打字也帶回」「連續改選慢回應不蓋新選」「新增成功資料留著/記憶清掉/跳編號訊息」「改選信眾不清費用」；race case 以暫時移除 guard 轉紅確認有效）、`ng build` 0 warning；docs 同步 [signup-management](blueprints/signup-management.md)、[frontend-design](design/frontend-design.md)、[visual-design](design/visual-design.md)
  - 待使用者實機複驗（新增報名填一半 → 切到信眾維護/載入預繳 → 回新增報名；另可快速連點兩列信眾看欄位是否一致）

- [x] **新增報名「選信眾帶錯資料」客訴修正** — Done 2026-07-27
  - 症狀：信眾搜尋結果一列＝一筆報名，但點選後一律以 `Believers` 主檔覆蓋整張表單，同一信眾點哪一列都拿到同一份（多半是建檔時的）名單/地址，看不出各筆差異
  - 修正（使用者選定「對齊舊系統」）：`pickBeliever` 改帶**點到那筆報名**的姓名/電話/寄件+文牒地址/往生+陽上名單/備註（`SignupListItem` 既有欄位，無新增 API）；`GET /believers/{id}` 降為欄位為空時的 fallback 與「已選信眾」摘要卡資料源，取不到也不阻斷選取。年份/法會/類型/編號/費用仍不帶、費用清空、預繳續走 `prefillPrepayHistory` 條件回填
  - 依據：舊 `NewSignupForm.BelieverSelected:991-1101`（`signup != null ? signup.X : believer.X`，名單/備註直接取 grid row）；舊系統報名不回寫 Believers，主檔本就會與歷次報名脫節
  - 檔案：[signup-edit-form.component.ts](../frontend/src/app/features/signups/signup-edit-form.component.ts) `pickBeliever`；docs 同步 [signup-management](blueprints/signup-management.md)、[legacy-coverage/new-signup-form](blueprints/legacy-coverage/new-signup-form.md) rows 4/34
  - 待使用者實機複驗（點不同年份的報名列，確認名單/地址/備註隨列變動）

- [x] **修掉 NU1903：`Microsoft.OpenApi` 2.0.0 高風險弱點** — Done 2026-07-27
  - 每次 build/test 都噴的那行 warning（GHSA-v5pm-xwqc-g5wc，circular schema references 可中止 OpenAPI 解析）
  - 真因：它是 `Microsoft.AspNetCore.OpenApi` 帶進來的 transitive，而**升上游沒用**——連 10.0.10 的 nuspec 相依下限都還是 `Microsoft.OpenApi 2.0.0`
  - 修法：[Ceremony.Api.csproj](../backend/src/Ceremony.Api/Ceremony.Api.csproj) 直接 pin `Microsoft.OpenApi 2.7.5`（該 advisory 在 2.x 線的 first patched version，不跳 3.x）覆寫 transitive
  - 驗證：`dotnet build` **0 warning 0 error**、`dotnet list package --vulnerable --include-transitive` 全部「未提供任何易受攻擊套件」、實跑 API 取 `/openapi/v1.json` 回 **200**（30 條 path、`openapi 3.1.1`，確認 runtime 無型別綁定失敗）、Application 207／Infrastructure 109／Integration 67 全綠
  - 踩雷入 [gotchas.md](gotchas.md)（含 macOS 驗 API 要 `--no-launch-profile --urls`，否則吃 launchSettings 的 5050 埠）

- [x] **信眾搜尋補回「從未報名過的信眾」（舊 BelieverView 語意）** — Done 2026-07-27
  - 落差：新增報名的信眾搜尋只查 `/signups`（每筆報名一列），**沒報名過的信眾完全搜不到**——舊 `LoadBelievers` 資料源是 `BelieverView`（Believers LEFT JOIN Signups），舊 code 註解「如果沒有報名過就查不到」正是當初從 `SignupView` 換過去修掉的 bug，等於被退回
  - 後端：既有 `GET /api/v1/believers` 加 `searchKey` 參數（OR 比對 Name/Phone/陽上 1-6/往生 1-6 共 14 欄，對齊舊 `NewSignupForm.cs:715-722` txtQ；與其他條件 AND，單獨給也通過「至少一個條件」驗證）；`BelieverSearchQuery`/`SearchBelieversHandler`/`BelieverRepository`/`BelieversController` 各一處
  - 前端：`runBelieverSearch` 改 `Promise.all` 併查 `/signups` + `/believers?searchKey=`，濾掉已有報名列的 `believerId`，其餘由 `makeSignupRowFromBeliever` 包成報名欄位留空的列，**接在報名列之後**（對齊舊 BelieverView `Year desc`、null 墊底），獨立額度 50 列不與報名列 200 列互相排擠
  - 驗證：Application 207（+2 searchKey 單元測試）、Integration 67（+1 真實 DB：建一個沒有報名的信眾，姓名與往生名兩種關鍵字都要命中，測完刪除）、`ng build` 綠
  - docs 同步：[get-believers.md](blueprints/api-endpoints/get-believers.md)（參數/邊界 case/SQL）、[api-design.md](design/api-design.md) endpoint 表（順手修正該列寫成 `/believers/search?...&page=&pageSize=` 的舊路徑）、[signup-management](blueprints/signup-management.md)、[legacy-coverage/new-signup-form](blueprints/legacy-coverage/new-signup-form.md) rows 3/24

- [x] **發版 v2.3.1** — Done 2026-07-21（PATCH：自 v2.3.0 起累積的報表/UI 列印客訴微調——薦牌/資料卡/收據/文牒/普桌套印座標與字級校正，皆向後相容 bug 修復/樣式微調）
  - `frontend/package.json` version 2.3.0→2.3.1、status.md 標頭同步、tag `v2.3.1`

- [x] **文牒列印客訴五項（往者/陽上字級統一 0.8＋上下名間空全形＋往者右移 0.5＋陽上下移右移 1cm＋地址右移 0.5＋提高解析度）** — Done 2026-07-21（待客戶實體套印複驗）
  - ① 往者/陽上字級統一 0.8cm（`NameBaseFontCm` 0.9→0.8，推翻 07-18 的 0.9）② 同欄上下姓名間空一個全形（套用既有 `VerticalText.WithBottomGap`，往者/陽上各三組同欄配對，不動座標）③ 往者整體右移 0.5cm＋下移 0.5cm（`DeadShiftX`/`DeadShiftY`；堂號在往者正上方共用同位移一起右移下移）④ 陽上整體下移 1cm＋右移 1cm（`LivingShiftY/X`）⑤ 地址右移 0.5cm（`bandRight` 25.4→25.9）＋PNG canvas ×`Supersample`=4 提高解析度（27→108px/字 ≈366DPI，帶尺寸不變）
  - 檔案：[TextRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs)、[SkiaImageHelpers.cs](../backend/src/Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs)
  - 驗證：Infrastructure 109 測試綠、`text_mail1_sample.pdf`/`text_six.pdf` 疊圖目視 OK（上下排全形間距明顯）；文件同步 [positions §12/§13](blueprints/printing-reports-positions.md)

- [x] **報名維護 UI 客訴四項（編號微調鈕 / 預繳欄換行 / 搜尋列印鈕加高 / 捲軸右鍵選單）** — Done 2026-07-21
  - ① 編號＋批次列印起迄加 `.num-stepper` 垂直 ▲▼ 做 ±1（下限 1），對齊舊 `nudSearchNumber` NumericUpDown；新增共用 class（[styles.scss](../frontend/src/styles.scss)）＋頁面 `stepNumber(control, delta)`，維持 `appNumericInput` 既有數字清洗/IME 行為
  - ② 編輯表單「預繳民國年」移到下一行、置於「預繳法會」之前（`.prepay-line` span-row 內切兩等欄，年在前）
  - ③ 搜尋/列印按鈕「太矮」根因＝`.search-grid`/`.print-grid` 為 `align-items:center` 令按鈕只以自然高置中；`.search-btn`/`.print-btn` 補 `align-self:stretch` 才真正撐滿列高（對齊舊 btnSearch 75×99 / btnPrint 75×63）
  - ④ 清單垂直捲軸右鍵子選單〔捲動到這裡/頂端/底部/上一頁/下一頁/向上/向下捲動〕，對齊舊 WinForms 原生捲軸選單。**初版靠原生捲軸偵測失敗**（使用者 macOS「沒看到」）：原生捲軸右鍵事件不派送給 JS＋macOS 0 寬懸浮捲軸——改**自繪捲軸**（`.has-custom-vscroll` 隱藏原生垂直捲軸＋`.vscroll`/`.vscroll-thumb` 自控拖曳/翻頁/滾輪/右鍵，thumb 用 signal computed、`ResizeObserver` 量測），捲動沿用 `ContextMenuService` + `CdkVirtualScrollViewport.scrollToOffset/measureScrollOffset/getViewportSize`；踩雷入 [gotchas.md](gotchas.md)
  - 檔案：[signup-list-page.{html,scss,ts}](../frontend/src/app/features/signups/)、[signup-edit-form.component.{html,scss}](../frontend/src/app/features/signups/)、[styles.scss](../frontend/src/styles.scss)
  - 驗證：`ng build` 綠（無錯誤）；文件同步：[frontend-design.md](design/frontend-design.md)、[visual-design.md](design/visual-design.md)、[signup-management.md](blueprints/signup-management.md)

- [x] **新增信眾表單客訴改版：地址寄件上/文牒下、名單往生上/陽上下無底色、拿掉「最多 6 位」** — Done 2026-07-18，發版 **v2.3.0**（使用者指定版號）
  - 需求：客訴指定信眾表單比照報名表單——寄件地址在上文牒在下、往生名單在上陽上在下、往生輸入框不套底色；「（最多 6 位）」legend 字樣兩表單（信眾＋報名）都拿掉，6 格上限行為不變
  - 修法：[believer-edit-form.component.html](../frontend/src/app/features/believers/believer-edit-form.component.html)（fieldset 順序對調＋legend）＋ [scss](../frontend/src/app/features/believers/believer-edit-form.component.scss)（`.addr-cols` 並排半欄→單欄堆疊、移除 `&.dead` 底色規則）；[signup-edit-form.component.html](../frontend/src/app/features/signups/signup-edit-form.component.html) 僅 legend 文字
  - 驗證：`ng build` 綠；文件：[frontend-design.md](design/frontend-design.md)、[visual-design.md](design/visual-design.md) token 例外註記

- [x] **普桌資料卡客訴：template 一樣要全印（白紙可印，不再依賴預印卡紙）** — Done 2026-07-18（待客戶實體複驗）
  - 需求：使用者要求「普桌資料卡一樣也是要把 template 印出」（與資料卡同款客訴的延伸）
  - 修法：[WorshipCardRenderer](../backend/src/Ceremony.Infrastructure/Reporting/WorshipCardRenderer.cs) 新增 `DrawTemplate`（生產路徑恆繪製）——葫蘆輪廓重用 `worship2.png`（與卡片樣板同一款線稿）以「墨跡落在樣板量測 bbox」反推圖框 FitUnproportionally 縮放；右側標題「電話：」「備註：」（0.6cm）＋「確認無誤請簽名」（0.7cm）＋簽名底線（x 13.6525、寬 4.9276 / y 13.792）依樣板墨跡量測繪製；內容欄位座標與葫蘆映射錨值完全不動
  - 驗證：**生產字型**（ReportFonts 真 BiauKai，非測試 fallback——兩者 em-box 偏移差 1~4px）渲染 → 200 DPI 回掃 vs 樣板量測，逐項誤差 ≤0.013cm；帶內容 6 變體樣張目視正常；全套測試綠（新增回歸鎖 `WorshipCard_EmptyContent_StillPrintsTemplate` 防退回套印模式）
  - 文件：[printing-reports.md](blueprints/printing-reports.md) §6、[positions](blueprints/printing-reports-positions.md) §20 template 元素表（含回掃校正流程）、[get-reports-worshipcard.md](blueprints/api-endpoints/get-reports-worshipcard.md)

- [x] **資料卡客訴改版：把 template 都印出來（白紙可印，不再依賴預印樣板紙）** — Done 2026-07-18（待客戶實體複驗）
  - 需求：使用者要求「資料卡的列印需要把 template 都印出來」。原 2026-07-03 改版把標題/底線全移除（假設印在預印樣板紙上、程式只套印內容），本次反向：template 改由程式繪製
  - 修法：[DataCardRenderer](../backend/src/Ceremony.Infrastructure/Reporting/DataCardRenderer.cs) 新增 `DrawTemplate`（生產路徑恆繪製）——5 個欄位標題（陽上/地址/電話/備註/確認無誤請簽名，0.6~0.75cm）＋簽名底線（x 8.23~12.29）＋「故◯◯靈位」窗框矩形（14.973~17.983 × 4.394~14.046）＋「故」「靈位」1.10cm 置中窗框中軸；座標全部來自 `reference/template/資料卡.jpg` 200 DPI 墨跡量測，內容欄位座標與亡者矩陣硬邊界（故下緣 5.639／靈上緣 11.443）完全不動
  - 驗證：渲染後像素量測 vs 樣板掃描逐項誤差 ≤0.05cm；debugOverlay 疊圖目視重合；帶內容範例目視正常；全套 372 測試綠（新增回歸鎖 `DataCard_EmptyContent_StillPrintsTemplate` 防退回套印模式）；`reference/output/datacard_*.pdf` 已重產
  - 同日追加客訴：編號（Number）往下 0.5cm（Top 0.538→1.038），與陽上列（2.690 起）無重疊
  - 文件：[printing-reports.md](blueprints/printing-reports.md) §1＋資料卡改版段推翻註記、[printing-reports-positions.md](blueprints/printing-reports-positions.md) §1 template 元素座標表＋Number 位移註記

- [x] **文牒三項客訴：往生者沒印＋地址右移/加大＋亡陽姓名加大** — Done 2026-07-18（待客戶實體複驗）
  - 根因：[PrintTemplateSelector](../backend/src/Ceremony.Domain/Services/PrintTemplateSelector.cs) 模板選擇誤實作 count-based，舊系統實為 slot-based（「只有 2 位」＝slot2 有且 3~6 全空）——名字只填第 3、4 格時誤選 Two 變體（只畫 slot 1/2）→ 往生者整組沒印；抽 `SlotTier` 復刻舊三段 if/else，文牒/薦牌同步修，緊湊資料行為不變
  - [TextRenderer](../backend/src/Ceremony.Infrastructure/Reporting/TextRenderer.cs)：亡/陽姓名 0.8→0.9cm；PhotoAddress 定位三輪收斂為「預印『臺灣』正下方水平置中」——Left 25.4（曾右移 0.4 又移回）＋Top 4.1→4.9（「臺灣」疊圖量測 x 25.51~26.04 / y 3.30~4.64cm）＋帶 0.75×18.13cm、[SkiaImageHelpers](../backend/src/Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs) canvas 27×653px 等比（地址每字 0.66→0.75cm 仍 < 姓名 0.9，容量維持 ~23 字）；超過 ~23 字折兩欄（平均拆、右欄先讀、往左擴，右欄固定「臺灣」正下方）
  - 驗證：370 測試綠（新增 slot-based 回歸 5 case）；檢視 PDF `reference/output/text_review_{3d3l,2d,holes}_overlay.pdf` 疊圖目視 OK
  - 文件：[printing-reports.md](blueprints/printing-reports.md)「文牒三項客訴修正」、[positions](blueprints/printing-reports-positions.md) §12/§13 偏差註記＋模板選擇 slot-based 釐清、[gotchas.md](gotchas.md)

- [x] **收據套印座標依客戶樣張校正（reference/收據.jpg 手寫註記）** — Done 2026-07-18（待客戶實體複驗）
  - 客戶實印套版的手寫標註四項位移，[ReceiptRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/ReceiptRenderer.cs) 上下聯同步套用：Name 下移 0.2、Number 下移 0.8＋右移 1.0（原壓到預印「為」字，移進「為 ___ 號」空格）、Prepay 下移 0.3、年月日列下移 0.5（cm）
  - 樣張另圈「2026」（民國年）與預繳補「至」「年」——同日稍早已修；大字「郵」為手工郵撥戳非系統列印
  - 驗證：365 測試綠；pdftoppm 目視位移方向/量值正確，PDF 更新至 `reference/output/receipt_with_cover.pdf`
  - 文件：[printing-reports-positions.md](blueprints/printing-reports-positions.md) §2 改版覆蓋註記、[printing-reports.md](blueprints/printing-reports.md) §2

- [x] **報表對齊舊系統追加三項：收據 Fee 千分位＋Prepay 字樣＋資料卡/文牒地址來源** — Done 2026-07-18
  - 使用者確認「都要改」後實施：(1) 收據 Fee 補 `ToString("N0")` 千分位（舊 SignupForm.cs:522）；(2) 資料卡＋收據 Prepay 字樣改「預繳至X年Y」（舊 220/489/527，先前為「預繳 X Y」）；(3) **順帶稽核發現並修正**：資料卡與文牒的地址舊系統兩條路徑都取文牒地址（Text\*，SignupForm.cs:233/502/350-352/608），新版誤用郵寄地址——新增 `SignupReportContext.TextAddressOf`，收據封面維持郵寄地址（唯一用 Mail\* 的報表）
  - 同步更正 [printing-reports-positions.md](blueprints/printing-reports-positions.md) 盲點 10：「Fee 無千分位」寫反了，舊收據實為 N0
  - 驗證：全套 365 測試綠（新增 Fee/Prepay/地址來源 5 個 builder 測試，Make() 測資 Text 地址改為與 Mail 不同值以具鑑別力）
  - 文件：[printing-reports.md](blueprints/printing-reports.md) §1/§2/§4、[signup-form.md](blueprints/legacy-coverage/signup-form.md) rows 28/29/31

- [x] **收據列印兩項修正：封面頁沒印（客訴）＋年份改民國年** — Done 2026-07-18
  - 封面：舊 RDLC `tmpReceipt` Tablix 高 59.4cm＝每筆固定 2 頁——第 1 頁上下聯、第 2 頁郵寄封面（Textbox22-24：Zipcode/Address/Name，16pt，Left 4.756、第二頁 Top 3.90/4.671/5.441cm）；新版 [ReceiptRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/ReceiptRenderer.cs) 只畫了第 1 頁
  - 修法：`ReceiptModel`/`ReceiptData` 加 `Zipcode`（`MailZipcode`）/`Address`（`AddressOf`＝MailCity+MailZone+MailAddress，同舊 SignupForm.cs:520-521），renderer 補第 2 頁；**地址空白也照樣輸出封面頁**（RDLC 行為，維持送紙順序）
  - 年份：`Receipt()` 誤用 `now.Year`（西元），改 `now.Year - 1911` 對齊舊 `taiwanCalendar.GetYear`（SignupForm.cs:524）；月/日照印公曆數字
  - 驗證：全套 360 測試綠（新增 `Receipt_EmptyAddress_StillTwoPages`、頁數=2 斷言、`Receipt_prints_roc_year_month_day`、`Receipt_fills_mailing_cover_fields`）；pdftoppm 目視兩頁 OK，PDF 存 `reference/output/receipt_with_cover.pdf`
  - 文件：[printing-reports.md](blueprints/printing-reports.md) §2、[signup-form.md](blueprints/legacy-coverage/signup-form.md) row 29

- [x] **批次列印起迄「沒辦法手動輸入」（客訴）：全站數字欄改 appNumericInput 加固** — Done 2026-07-18
  - 調查：Playwright（Chromium）實測 dev build 全路徑——點擊聚焦、打字、貼上（全形自動轉半形）、CDP 模擬 IME commit/組字、1100–1400px 視窗——**全部正常、無法重現**；欄位無 disabled/readonly/覆蓋、Electron main 無鍵盤攔截
  - 根因（高度確信）：Chromium `<input type=number>` 不支援 IME 組字——中文輸入法中文/全形模式打數字會被整段丟棄且無回饋（macOS 模擬不出，詳見 [gotchas.md](gotchas.md) 2026-07-18 條）
  - 修法（使用者選「直接加固」）：新增 [numeric-input.directive.ts](../frontend/src/app/shared/directives/numeric-input.directive.ts)（CVA：組字可見、compositionend 全形→半形＋濾非數字、control 維持 `number | null`），全站 12 個 `type="number"` 欄改 `type="text" inputmode="numeric" appNumericInput`（報名維護 起/迄/年份/編號、列印預覽 年份/起/迄、報名表單 年份/編號/費用/預繳年、法會類型 排序）
  - 驗證：ng build 過；Playwright 實測——組字過程可見、`ㄅㄆ３４`→`34`、貼全形`５０`→`50`、批次列印 POST payload 數字正確、列印預覽初始值 1/50 正常渲染；規則寫入 [frontend-coding-style.md](design/frontend-coding-style.md)（新數字欄禁 type=number）
  - 待客戶回饋確認：若加固後仍不能打，再查客戶端 App 版本/環境

- [x] **報名維護「備註」搜尋沒反應修復（前端漏送參數）** — Done 2026-07-18
  - 症狀：勾「備註」搜尋關鍵字完全不過濾（看似沒反應）；後端 SQL 本身正確（`Remark LIKE '%key%'` 含跳脫，[SignupRepository.cs](../backend/src/Ceremony.Infrastructure/Repositories/SignupRepository.cs)）
  - 根因：[signup.api.ts](../frontend/src/app/core/api/signups/signup.api.ts) `search()` 組 query string 漏了 `scopeRemark`（其餘四個 scope 都有送）→ 後端收不到 flag、OR 群組組不出來，關鍵字被整個忽略
  - 修法：補上 `scopeRemark` 一行；Excel 匯出走 POST body 序列化整個 query，原本就沒漏
  - 驗證：tsc 通過

- [x] **右鍵「列印普桌／列印普桌資料卡」完全解鎖（客訴：常被鎖；前端＋後端）** — Done 2026-07-18
  - 客訴：報名維護右鍵這兩項常灰色不可按；第一階段只解前端後，單選非普桌又踩後端 422 `WORSHIP_ONLY_TYPE_4`
  - 考據：舊系統 `tsmiPrintWorship_Click`（SignupForm.cs:380-403）與批次 case 5 **均無型別檢查**——「限 type-4」是新系統自加的嚴格化，正是被鎖根因
  - 修法：前端 `buildPrintItem` 移除選取列型別檢查（[signup-list-page.ts](../frontend/src/app/features/signups/signup-list-page.ts)）；後端撤回全部 type-4 限制：`GenerateWorshipHandler`/`GenerateWorshipCardHandler` 移除 422、`BatchReportHandler` 移除 signupIds 過濾與編號區間強制 type=4（改跟隨呼叫端篩選）、`ExceptionMiddleware` 移除死碼 error code
  - 驗證：357 測試綠（改寫 3 個防呆測試為解鎖語意）；以新版 API 實測原 422 的 signupId → worship/worshipcard 均 200 PDF
  - 順手修：`PrepayEndpointsTests.POST_load_withRealSource…` 測試隔離缺陷（880/881 專用年份殘留使 Skipped 計數失真、第二次跑必失敗）→ 測試開頭先清殘留
  - 文件：[business-rules-implicit.md](business-rules-implicit.md) §16、[signup-management.md](blueprints/signup-management.md) row 7＋啟用條件＋驗收、[printing-reports.md](blueprints/printing-reports.md)、[api-design.md](design/api-design.md) endpoint 表、[post-reports-batch.md](blueprints/api-endpoints/post-reports-batch.md)、[get-reports-worshipcard.md](blueprints/api-endpoints/get-reports-worshipcard.md)、[signup-form.md](blueprints/legacy-coverage/signup-form.md) row 13

- [x] **普桌六位客訴置中修正（六位的要靠右一點）** — Done 2026-07-18
  - 客訴：普桌列印六位（Base 2×3）變體整組偏左，「要靠右一點，比較置中」
  - 量化：RDLC 原值 2cm 字級下墨跡範圍 6.62834–13.0925cm、中心 9.8604，偏離葫蘆墨跡中軸 10.039（positions §20 錨值）0.1786cm；1–5 位變體中心皆 ≈10.0 無此問題
  - 修法：[WorshipRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/WorshipRenderer.cs) Base 分支 6 欄 Left 統一 +0.1786cm（保留上下排原有微小 X 差）；[WorshipCardRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/WorshipCardRenderer.cs) 縮小版同步同字面值
  - 驗證：Worship 27 測試綠；重產 `reference/output/worship_base_5chars_gap.pdf` 轉圖目視置中 OK，**待實體列印驗收**
  - 文件：[printing-reports-positions.md](blueprints/printing-reports-positions.md) §14 座標表改值＋客訴修正註記

- [x] **報名編輯 overlay「按確認沒反應」修復（編號欄藏在 checkbox 後 → 所有編輯必 400）** — Done 2026-07-17
  - 症狀：使用者反映「載入（預繳）後資料修改按確認沒反應」。Playwright 重現：確認鈕其實有發 `PUT /signups/:id` 但必回 400「請輸入編號」→ overlay 不關、紅條在最上方易忽略；影響**所有**編輯不只預繳載入筆
  - 根因：後端 PUT 編號必填（排除自己的重複檢查需要），但前端編號欄藏在「指定編號」checkbox 後（語意只屬新增模式自動配號），編輯模式未勾 → `customNumber: null`。次因：`submit()` 對 form.invalid 靜默 return，真正無效時完全沒反應
  - 修法（[signup-edit-form](../frontend/src/app/features/signups/signup-edit-form.component.ts)，純前端）：編輯模式編號欄恆顯示＋預填（對齊 legacy `txtNumber` 恆可改）、checkbox 僅新增/插入模式顯示；form invalid 改 markAllAsTouched＋顯示「必填欄位未完成，請檢查標紅的欄位」
  - 驗證：`ng build`/`ng test` 綠；Playwright 實測 4 情境（編輯預繳載入筆儲存成功 PUT 200＋overlay 關閉＋列表刷新／編號欄預填且 checkbox 隱藏／清空必填按確認 → 顯示提示且 0 API call／新增模式 checkbox 照舊、編號欄預設隱藏）
  - 文件：[edit-signup-form.md](blueprints/legacy-coverage/edit-signup-form.md) 修正註記＋row 12、[gotchas.md](gotchas.md)「必填欄位藏在 checkbox 後」條（含 3 條預防原則）

- [x] **載入預繳 500「未預期的伺服器錯誤」修復（7/4 對齊稽核引入的 regression）** — Done 2026-07-17
  - 症狀：載入預繳一律 500。實機重現 + stack trace 定位：SqlException 515 `Cannot insert NULL into 'Name', table 'SignupLogs'` → 單一 transaction 整批 rollback
  - 根因：7/4「Name/Phone 對齊舊系統留 null」被過度套到 SignupLog 快照——`Signups.Name` nullable 但 `SignupLogs.Name` **NOT NULL**；SignupLog 是新版補強（舊系統載入預繳不寫 log），無「對齊」問題。當時測試全綠是因 unit 用 mock、整合測試成功案例用不存在年份（0 筆來源）從未走到 insert
  - 修法：`PrepaySourceRow` 加 `BelieverName`（source 查詢本就 join Believers）；log 快照 Name＝信眾姓名（比照 POST /signups log 語意）、Phone 留 null；Signup.Name/Phone 維持 null 不動
  - 驗證：**357 測試綠**（189+103+65）；新增整合測試 `POST_load_withRealSource_inserts_signup_and_log_then_rerun_skips`（專用年份 880/881 真實 insert Signup+Log + 冪等 re-run skipped=1）；重啟 API 以 HTTP 實測 200
  - 文件：[prepay-loading.md](blueprints/prepay-loading.md)、[post-prepay-load.md](blueprints/api-endpoints/post-prepay-load.md) step 8、[load-prepay-form.md](blueprints/legacy-coverage/load-prepay-form.md)、[gotchas.md](gotchas.md) 新條目（含測試覆蓋教訓）

- [x] **薦牌列印 3 項客訴修復（5 位字太小／陽上超出列印範圍／編號被裁）** — Done 2026-07-17
  - 客訴（`reference/薦牌.jpg` 郵27 實印 vs 郵2193 舊系統對照＋手寫量測）：(1) 往者/陽上各 5 位時字縮到 0.36~0.47cm；(2) 陽上間距太寬且最左欄（Left=0.1）整欄被印表機不可列印邊界吃掉（5 位只印出 3 位）；(3) 編號「郵」左半被裁
  - 根因：固定列距（1.8639/1.43785）＋ WithBottomGap 補空格 → 上排 3 字名要塞 4 列進列距 → 整組等比縮到極小；Left=0.1 座標落在印表機不可列印區
  - 修法：新增 `VerticalText.MatrixLayout`（方框內動態排版：字級 0.6 起算、下排起點＝上排最長+1 字高間距、塞不下才整組縮）；亡者矩陣改「故」下 0.2cm 起 2.8×5.4cm 框（手寫量測）；陽上矩陣改「陽上」標籤下 1cm（Top 14.579）、欄位 Left 0.5/1.227/1.954；編號 Left 0.1→0.5。1-2 位變體不動
  - 驗證：88 個 Reporting 測試綠（含新增 `Tablet_Base_FiveDeadFiveLiving_KeepsBaseFontSize`、`MatrixLayout_ShrinksUniformly_OnlyWhenChainOverflows`）；`reference/output/tablet_5dead_5living_overlay.pdf` 疊圖目視 OK；**待實體列印驗收**
  - 文件：[printing-reports-positions.md](blueprints/printing-reports-positions.md) §3 2026-07-17 條、[gotchas.md](gotchas.md) 「印表機不可列印邊界」條（含 2 位陽上 l[1]=0.306 殘留風險）

- [x] **新增報名表單對齊舊系統四項（信眾常駐搜尋列表／地址上下排／往生上陽上下無底色／未選信眾自動建信眾）** — Done 2026-07-17，發版 **v2.2.1**（PATCH：沿用既有 endpoint，前端行為/版面對齊＋缺陷修復）
  - 需求（使用者四項指定）：(1) 信眾搜尋比照舊系統，結果 list 直接顯示、可隨時改選；(2) 地址寄件在上、文牒在下；(3) 往生者在上、陽上在下，往生欄位不要背景色；(4) 查明「沒選信眾就無法新增報名」的舊系統做法並修復
  - 稽核（舊 `NewSignupForm.cs`/`Designer.cs`）：搜尋是**常駐 DataGridView**（`txtQ`+`dgvBelievers` 在面板上，選後列表仍在可再選）；寄件 Y≈222/文牒 Y≈311；往生 Y≈401/陽上 Y≈517 且兩組 textbox 皆無 BackColor；`btnConfirm_Click:186-223` 未選信眾時**自動 `Guid.NewGuid()` INSERT Believers** 再建報名——新版 API 刻意改「前端先 POST /believers」（[CreateSignupContract.cs](../backend/src/Ceremony.Application/Signups/CreateSignupContract.cs) remark）但前端從未實作且 `believerId` 掛 required → 這就是 (4) 的根因
  - 做法（[signup-edit-form](../frontend/src/app/features/signups/signup-edit-form.component.ts)，純前端）：信眾 fieldset 移表單頂部全寬、搜尋列+結果表格常駐（取代 modal picker；選定列高亮、列表保留可改選、「已選信眾」摘要；**最多 render 前 200 列＋總筆數提示**——實測「陳」命中 21,607 列全塞 DOM 會卡死，表格 `max-height:158px` 內捲）；地址改上下堆疊、「同寄件地址」checkbox 併入文牒地址同列省高；名單往生上/陽上下、移除 `--c-dead-name-bg` 底色（僅此表單輸入框，列表往生欄不動）；`submit()` create 模式無 believerId 時先 `BelieverApi.create`（employeeType=1/isFixedNumber=false 同舊預設）取得 id 綁回表單再建報名（報名失敗重送不重複建信眾）；`believerId` 解除 required；雙欄重配平衡（左：法會/基本/地址、右：往生/陽上/編號費用）
  - 驗證：`ng build` 0 error；**Playwright 實機 17 項全過**（常駐列表/截斷提示/改選覆蓋/高亮/地址與名單座標比對/往生欄 bg=white/空表單無明顯垂直捲動(7px)/未選信眾送出 → `POST /believers` 201 + `POST /signups` 201 且 believerId 正確綁定）；測試建立的 2 筆報名+2 筆信眾已用 API DELETE 清除；展開結果列表+重複警示時 overlay 內可捲動（常駐列表固有代價，使用者指定列表要直接顯示）
  - **同日第四輪（使用者追加 3 項）**：(a) **hover 也不對**——vgrid 根本沒有 row hover 變色，結果表原本的 `--c-row-alt` hover 移除，並在 `.data-table.dense` 顯式蓋掉基底 `.data-table` 的 hover（規範表 hover 條目改為「一律無 hover 變色，可點選列以 cursor:pointer 表示」）；(b) 移除「未選信眾——直接填表送出將自動建立新信眾」提示行（自動建信眾**行為保留**）；(c) 移除「符合 N 筆，僅顯示前 200 筆」提示行（200 列**靜默截斷保留**）。Playwright：hover 前後 computed bg 不變、兩行提示消失、200 列上限與選取高亮回歸、9 項配色比對仍全同值
  - **同日第三輪（使用者指出兩清單配色仍不同）**：實查差異在**框線**（第二輪只比背景色沒抓到）——`.data-table.dense` 缺直向格線、表頭底線用 `--c-border-soft`（vgrid 用 `--c-border`）、往生欄右框線缺 `--c-text-disabled`。修法＝把 `.data-table.dense`（styles.scss）補齊與 `.vgrid-*` 一一對應的框線 token；並把整套清單配色**寫進 [visual-design.md](design/visual-design.md)「清單/資料格配色規範」成為全站唯一權威**（改寫過時的 DataGrid 段，廢棄 24px 列高/奇偶斑馬紋等舊 mockup 敘述；使用者指定之後所有清單都參照）。Playwright computed-style 9 項（表頭背景/表頭直線/表頭底線/資料格直線/橫線/往生欄背景/往生欄右框線/選取列/選取×往生混色）兩清單逐項同值
  - **同日第二輪（使用者追加 2 項）**：(a) 結果列表**配色/列高對齊報名維護 grid**——移除先前 `--c-primary-soft` 選取色 override，沿用全域 `.data-table.dense` token（選取 `--c-row-selected`/往生 `--c-dead-name-bg`/混色與 vgrid 同值，Playwright computed-color 逐項比對相同）；cell padding 2px 6px（列高 25px≈vgrid 26px）、表格 max-height 140px。(b) **法會資料提到表單最上方**（全寬 fieldset，高於信眾搜尋）；為補回高度：表單 gap/padding 收緊 6px 系、備註 rows=1、費用/預繳年/預繳法會併一列 → 1366×768 空表單**完全無垂直捲動**（582=582）。回歸：round-1 17 項+round-2 5 項全過、`ng build`/`ng test` 綠、測試資料已清
  - 文件同步：[signup-management.md](blueprints/signup-management.md) 新增段、[legacy-coverage/new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md) rows 3/4/6/24+頂部註記（inline 新建 Believer ❌→✅）、[frontend-design.md](design/frontend-design.md)、[visual-design.md](design/visual-design.md) `--c-dead-name-bg` 例外註記

- [x] **列印新增「普桌資料卡」（worshipcard）— 全新報表，A5 橫預印卡紙套印** — Done 2026-07-04，發版 **v2.2.0**（MINOR：新 endpoint + 新列印入口，向後相容）
  - 需求：使用者提供新樣板 [reference/template/普桌資料卡.jpg](../reference/template/普桌資料卡.jpg)（左葫蘆輪廓＋右側「電話／備註／確認無誤請簽名」預印），定案規格：葫蘆內印編號＋陽上姓名**依人數套普桌 6 變體**（＝牌位縮小預覽供信眾核對簽名）、右側套印 Phone/Remark、A5 橫 21×14.8、預印紙程式只印內容、限 SignupType=4。舊系統無此報表
  - 做法：新 [WorshipCardRenderer.cs](../backend/src/Ceremony.Infrastructure/Reporting/WorshipCardRenderer.cs)——6 變體座標**不重新設計**，用「墨跡對墨跡」仿射映射從 `WorshipRenderer` 搬（worship2.png 葫蘆 ink bbox ↔ 卡片葫蘆 ink bbox，X 錨用 Number 中軸 10.039 繞過 FitArea 歧義；Sy≈0.4694、Sx≈0.4609，長寬比差 1.8%），renderer 保留原座標字面值統一過 `MapTop`/`MapLeft`；字級 ×Sf（2cm→0.92）、`GroupFontPt` 格高 ×Sy；電話/備註對齊樣板量測 label 上緣（4.4704/5.6515）與冒號右緣＋0.2（Left 13.662）。全鏈路接線：`RenderWorshipCard`＋`WorshipCardModel`／`ReportModelBuilders.WorshipCard`／`GenerateWorshipCardHandler`（非 type-4 丟 `WORSHIP_ONLY_TYPE_4`）／`GET /reports/worshipcard`（dev-only debugOverlay）／batch 白名單＋type-4 防呆泛化／前端 `SingleReportType`＋右鍵選單＋列印預覽頁。樣板 jpg 烘焙 EXIF 旋轉（Orientation 6→1，1653×1165）作 debug 疊圖底圖（EmbeddedResource），生產 PDF 不嵌圖
  - 驗證：新增 14 個 `WorshipCard_*` 測試（6 變體渲染、丟字回歸鎖、Phone/Remark 有渲染、6 情境 dump）；**全套 354 測試綠**（189+101+64）；前端 tsc 0 err；`reference/output/worshipcard_*{,_overlay}.pdf` 12 張落地、6 變體疊圖轉圖目視全部在葫蘆輪廓內、編號置中葫蘆中軸、長備註換行不壓簽名區。**待實體卡紙套印驗收**（見 Backlog 實機驗收項）
  - 文件同步：[printing-reports.md](blueprints/printing-reports.md) §6、[printing-reports-positions.md](blueprints/printing-reports-positions.md) §20（錨值＋公式權威）、[api-design.md](design/api-design.md) endpoint 表、[get-reports-worshipcard.md](blueprints/api-endpoints/get-reports-worshipcard.md)（新）、[post-reports-batch.md](blueprints/api-endpoints/post-reports-batch.md)、api-endpoints README

- [x] **普桌（Worship）列印修正 — 丟字修復 + 6 變體各自座標 + 每格 5 字 + 同欄上下排空格** — Done 2026-07-04
  - 需求來源：使用者要求檢視舊程式普桌列印並對照新程式 → 稽核發現 One/Two/Three 變體姓名被 QuestPDF 靜默丟字（3cm 字塞 2.2cm 欄寬）、6 變體全共用 Base 矩陣座標；客戶樣張 [reference/普桌.jpg](../reference/普桌.jpg)（紅筆標註普595–600）確認舊 RDLC 排版即驗收標準，並定案兩需求：「各容納5個字」與「同欄上下排名字間要有空格」
  - 做法：`WorshipRenderer` 全面改寫——姓名改 `VerticalText.Stack` 顯式直書（免丟字）；6 變體各自座標依 [printing-reports-positions.md](blueprints/printing-reports-positions.md) §14–19（One 單欄置中 / Two 雙欄 / Three 三角 / Four 2×2 / Five 上 2 下 3 / Base 2×3 矩陣）；`GroupFontPt` 整組統一字級守 RDLC 格高（涵蓋 5 字容量）；有上下排的變體套 `WithBottomGap` 全形空格（Base 0↔3/1↔4/2↔5、Four 0↔2/1↔3、Five 取 X 重疊欄），5 字＋空格＝6 列由縮字吸收（≈1.70cm）
  - 驗證：新增回歸鎖 `Worship_LivingNames_AreNotSilentlyDropped`（6 變體有/無姓名 PDF 位元組差）+ `Worship_CustomerSampleScenarios_DumpCalibrationPdfs`（樣張六情境）；**全套 340 測試綠**（189+87+64）；6 張 PDF 轉圖目視與客戶樣張逐一比對排版一致，存於 `reference/output/worship_*.pdf`
  - 文件同步：[printing-reports.md](blueprints/printing-reports.md)（known issue 結案 + 修法記錄）、[signup-form.md](blueprints/legacy-coverage/signup-form.md) row 13/32 過時註記更新、本檔 P1 兩項收斂（順帶清掉過時的 SkiaImageHelpers「連帶」註記——實際早於 2026-05-29 已改 `FromFile(ReportFonts.ResolvedPath)`）

- [x] **報名編號「插入並順移」— 列表右鍵「在此前插入」（新版增強，legacy 無）** — Done 2026-07-04
  - 需求：預繳載入後常需在既有連號序列中間補插一筆，並讓插入點其後的既有報名編號自動 +1 順移。舊 NewSignupForm 只能自動 MAX+1 或手動指定空號（指定已佔用號被擋）→ 全新功能。使用者定案觸發方式＝**報名維護列表右鍵「在此前插入」**
  - 後端：新 `POST /api/v1/signups/insert-shift`（`InsertShiftSignupHandler` → `SignupRepository.InsertWithShiftAsync`）。單一交易內 `sp_getapplock`（resource `signup-number:`，**與預繳載入共用**，逾時回 `SIGNUP_BUSY`）→ `UPDATE Signups SET Number=Number+1 WHERE ... AND Number >= @N`（set-based 一句，`(Year,Cat,Type,Number)` 無 unique index 故無中間衝突）→ 插入新筆 + SignupLog。**刻意不做編號重複檢查**；順移列只 UPDATE Number 不 append log。重構出共用私有 `InsertSignupWithLogRowsAsync`；順帶把 `PrepayRepository` 的 applock resource 改為共用命名空間
  - 前端：列表右鍵「在此前插入」（`actionInsertBefore`，新 icon `insert-above`）→ `signup-edit-form` 插入模式（新 `insertAt` input）：帶入目標群組 + 插入位置編號、鎖定年/法會/類型 + `keepNumber`、預填 `customNumber`，`submit()` 改呼叫 `SignupApi.insertShift()`；overlay title「插入報名（後續順移）」+ 說明 hint
  - 驗證：`dotnet build` 0 warning；新增 `InsertShiftSignupHandlerTests`（6）+ 整合測試（真實 MSSQL：自動配 3 連號 → 中間插入 → 斷言原 a+1/a+2 各 +1、新筆取得插入位、有對應 log）；**全套 333 測試綠**（189+80+64）；`ng build` 0 error；**Playwright 實機**確認右鍵入口 → 插入模式 overlay（title/預填編號/鎖定欄位）
  - 文件同步：新增 [post-signups-insert-shift.md](blueprints/api-endpoints/post-signups-insert-shift.md)、[signup-management.md](blueprints/signup-management.md)「插入並順移」、[api-design.md](design/api-design.md) endpoint 表、[frontend-design.md](design/frontend-design.md)、[gotchas.md](gotchas.md)、[new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md) 增強註記

- [x] **薦牌（TabletRenderer）實體對位 — 使用者確認 OK，結案（原 Blocked 項解除）** — Done 2026-07-04
  - 沿革：2026-07-02 客戶反映列印紙條插入蓮花瓶牌位座後對不準視窗（`reference/薦牌問題.pdf`）→ 2026-07-03 `debugOverlay` 樣板照片量測修正 Base 主欄 `deadFull` 多出 2.5cm 的 porting 落差 → 2026-07-05 亡者改「故／靈位」字符中心線動態置中、頁高改 25.5cm、OneOne 變體 2cm Margin 錯位補償等多輪修正（過程詳見下方各條與 [gotchas.md](gotchas.md)）
  - 結案依據：使用者確認「薦牌目前 OK」——先前「樣板照片是否等於客戶實際牌位座」的疑慮由使用者驗收結果解除，不再需要 debugGrid 刻度回報
  - 文件同步：[printing-reports.md](blueprints/printing-reports.md)「薦牌實體對位」段改結案、[gotchas.md](gotchas.md)「薦牌實體對位」條補結案註記

- [x] **載入預繳（LoadPrepayForm）對齊稽核 + 修正 4 項落差** — Done 2026-07-04
  - 需求來源：使用者要「研究舊系統載入預繳、比較新系統是否對齊」，稽核後「修正好並對齊舊系統」
  - 稽核發現（新 code vs 舊 `LoadPrepayForm.cs`）：(1) **Name/Phone** 新版誤從來源複製，舊系統留 null；(2) **配號往回設** 新版用 `Math.Max` 偏離舊 `nextNo = 固定號+1`；(3) **並行鎖** 藍圖/介面註解聲稱有 UPDLOCK/`sp_getapplock` 但實作根本沒做（讀 MAX 在交易外、與 insert 分離 → 並發重號風險）；(4) **預覽模式** 藍圖列為功能但未實作（舊系統本無）
  - 修正（全部對齊舊系統）：
    - Name/Phone → `null`（Signup 與 SignupLog 快照皆是）
    - 配號抽為純函式 `Domain.Services.PrepayNumberAllocator`，`nextNo = n+1` 完全對齊（含往回設 latent bug，記入 [gotchas.md](gotchas.md)）
    - 重構 `PrepayRepository.InsertPrepayBatchAsync`：「讀 `MAX(Number) WITH (UPDLOCK,HOLDLOCK)` → 配號 → insert Signup+Log」收進**單一 transaction** + `sp_getapplock`（Exclusive/Transaction/30s，逾時回 `PREPAY_BUSY`）；idempotency 改為交易內比對已存在 BelieverID
    - 預覽模式確認不做（對齊舊系統單鍵載入）；handler 只建候選，配號/dedup 移到 repo 交易內
  - 驗證：`dotnet build` 0 warning；新增 `PrepayNumberAllocatorTests`（6，含 `LegacyBackwardSet`）、改寫 `PrepayLoadHandlerTests`（8，含 Name/Phone null + 結轉）；**全套 326 測試綠**（183 unit + 80 infra + 63 integration，含真實 MSSQL 跑 sp_getapplock/UPDLOCK 路徑）
  - 文件同步：[prepay-loading.md](blueprints/prepay-loading.md)、[post-prepay-load.md](blueprints/api-endpoints/post-prepay-load.md)、[load-prepay-form.md](blueprints/legacy-coverage/load-prepay-form.md)、[gotchas.md](gotchas.md)

- [x] **新增信眾表單（believer-edit-form）改雙欄密集排版節省空間，避免 overlay 垂直捲動** — Done 2026-07-04
  - 需求來源：使用者要求「新增信眾的表單設計節省上下空間，盡量不要有垂直 scroll」（同日 signup-edit-form 已做過同款改版，本次比照辦理）
  - 做法：比照 signup-edit-form 的 `.form-cols` 雙欄手法——左欄「基本資料（類型/姓名/堂號/電話 2×2 + 固定編號）→ 地址（寄件/文牒並排半欄，取代原上下堆疊）」／右欄「陽上名單 → 往生名單（各 3 欄 × 2 列）」；fieldset padding 收緊為 signup 同款 `.block`。邏輯欄位、驗證、TS 完全不動，純視覺重排（DOM 順序＝tab 順序：左欄再右欄）
  - 驗證：`ng build --configuration development` 0 error；Playwright（`sa@system.local` 登入 → /believers → 新增信眾 overlay）實測 1280×720／1366×768／1440×900／1920×1080 四種視窗：**全部無垂直/水平捲動**（overlay body scrollHeight＝clientHeight＝386px，panel 高 ~490px），截圖目視排版正常
  - 追加修正（同日）：使用者反映「文牒地址沒有對齊左邊的寄件地址」——文牒側 grid 少一列（無「同寄件地址」checkbox）被 `.addr-cols` stretch 均分列高導致下漂；`.addr-cols > .grid` 加 `align-content: start` 修正（signup-edit-form 因多包一層 `.addr-col` wrapper 無此問題）。Playwright 量測兩側地址輸入框 top 同為 496px、城市下拉同為 436px，已對齊
  - 文件同步：[frontend-design.md](design/frontend-design.md) 對齊本規範 feature 段 believers-page 條目

- [x] **新增報名表單（signup-edit-form）改雙欄密集排版節省空間，避免整頁垂直捲動** — Done 2026-07-04
  - 需求來源：使用者反映新增報名表單「要節省空間，不要有垂直的 scroll」
  - 做法：`.form-cols` 拆左欄（法會資料→信眾→基本資料）／右欄（地址→陽上/往生名單→編號/費用/備註/預繳合併一個 fieldset）；地址寄件/文牒並排半欄、陽上/往生名單並排（原本各自全寬堆疊）；整體 padding/gap 收緊；重複報名警示文案縮短避免窄欄換行。邏輯欄位順序與驗證邏輯不變，純視覺重排（DOM 順序＝tab 順序：左欄再右欄）
  - 驗證：`ng build --configuration development` 0 error；用 Playwright（`sa@system.local` SuperAdmin 帳號登入）實測 `/signups` 列表頁 overlay 與 `/signups/new` 獨立頁兩個入口，涵蓋空表單、已選信眾、已選信眾+重複報名警示三種情境 × 1280×720/1366×768/1440×900/1920×1080 視窗：**1366×768 以上完全無垂直捲動**；僅 1280×720 且同時出現重複報名警示時有 ~20px 輕微捲動（極端邊界情境，可接受）
  - 文件同步：[frontend-design.md](design/frontend-design.md) 對齊本規範 feature 段 + signup-edit-form.component.ts 內部排版註解

- [x] **修正全站文字太小/顏色不清楚（WCAG AA 對比實測 + 字級再 +1px）** — Done 2026-07-04
  - 需求來源：使用者反映「文字太小」「文字顏色不清楚」；2026-07-02 已因同樣抱怨做過一次 +1px，這次先用 WCAG 對比公式實測而非憑感覺調整
  - 發現：`--c-text-secondary`(#7A7466) 對主背景/grid 偶數列對比僅 4.41:1/4.38:1，未達 AA 一般文字門檻 4.5:1，且遍布 15 處 hint/meta/breadcrumb/legend；`.btn-primary`/`.login-btn` 白字疊在 `--c-primary`(#CC785C) 上僅 3.28:1；三個 dev 工具頁（setup/prereq/backup）字級寫死 px 未跟上先前的 token 調整
  - 做法：`--c-text-secondary` 改深至 `#6E685C`（對比 5.2-5.5:1）；新增 `--c-primary-strong`(#B35738)/`--c-primary-strong-hover`(#9C4B31) 專供實心按鈕白字使用（對比 4.84/6.06:1），`--c-primary` 保留給連結/icon/邊框等 3:1 門檻場合；字級 token 全面再 +1px（12/13/14/15/17/21 → 13/14/15/16/18/22）；dev 工具頁改用字級 token
  - 未做（記入 gotchas 待討論）：`--c-border` 對比僅 1.51:1（遠低於非文字元件建議 3:1），但要修到位需大幅加深、視覺重量改變明顯，先不動；文件早已承諾但從未實作的 DPI 100/125/150% 縮放切換，同樣先不做
  - 驗證：`ng build --configuration development` 0 error；Python 重算全部對比組合皆 ≥ 目標值
  - 文件同步：[visual-design.md](design/visual-design.md) 色彩表 + 字級段 + 新增「已知待處理」小節

- [x] **薦牌亡者/陽上矩陣同欄上下排姓名間補全形空白間距** — Done 2026-07-06
  - 需求來源：使用者檢視 5 亡 5 陽薦牌檢視 PDF 後指定「上下名字的中間要有一個全形的空格」——確認為 2×3/3-6 位矩陣同一欄「上排」與「下排」姓名（不同人）之間要留視覺間距，非姓名內部字距
  - 做法：新增 `VerticalText.WithBottomGap(name, below)`，正下方有名字時在姓名尾端補一個全形空格（U+3000），透過既有 `Stack`/`GroupFontPt` 機制自然多留一列空白，**不動任何 Top/Left 座標**（符合 [printing-reports-positions.md](blueprints/printing-reports-positions.md) 零容忍偏差條款）；套用在 `TabletRenderer.DrawDeadNames`（Base/UnderscoreOne/UnderscoreTwo）與 `DrawLivingNames`（Two/One/Base）共 6 組同欄配對
  - 驗證：16 個既有 Tablet 測試全數通過（未新增測試，屬字級/顯示內容微調，既有測試已覆蓋渲染成功與不重疊）；PDF 存於 `reference/output/tablet_5dead_5living_overlay.pdf`
  - 文件同步：[printing-reports-positions.md](blueprints/printing-reports-positions.md) §3

- [x] **薦牌列印位置檢視工具加 `GET /reports/tablet/sample`：5 位亡者 + 5 位陽上固定樣本，免 signupId** — Done 2026-07-03
  - 需求來源：使用者要「開發的薦牌列印檢視，可以輸出五位亡者跟五位陽上的 PDF」——既有 `debugOverlay` 疊圖工具仍要求 `signupId` 對應一筆真實 DB 報名資料，但 dev DB 不一定剛好有「5 亡 5 陽」這種組合，且這剛好是排版最擁擠的 `TabletTemplate.Base`（3+ 亡 3+ 陽 fallback，2×3 矩陣）變體，最需要拿來檢視對位
  - 做法：新增 `GenerateTabletSampleHandler`（`Ceremony.Application.Reports`，不吃 `ISignupRepository`）+ `ReportModelBuilders.TabletSample()`（固定假資料：亡者一~五、陽上一~五，透過既有 `PrintTemplateSelector.ChooseTablet` 算出變體，不寫死 Base，維持與真實路徑同一套選擇邏輯）；`ReportsController` 新增 `[HttpGet("tablet/sample")]`，僅 `Development` 環境放行（同既有 debugOverlay 端點），可搭配 `?debugOverlay=true` 疊樣板照片
  - 驗證：新增整合測試 `GET_tablet_sample_returns_5dead5living_PDF_in_development`；`dotnet test` 322 個測試全數通過；實機啟動 dev API 用 `pdftoppm` 轉圖目視確認 5 位亡者置中在「故／靈位」矩陣、5 位陽上落在陽上欄、樣板疊圖正確對齊
  - 文件同步：[printing-reports.md](blueprints/printing-reports.md)「開發用列印位置檢視工具」、[api-design.md](design/api-design.md) Reports/Print 表

- [x] **報名維護：勾選多筆只精準列印勾選的那幾筆** — Done 2026-07-03
  - 需求來源：使用者問「報名維護的資料可以勾選，勾選好後，能只列印勾選的嗎」；查現況發現 grid 已有 checkbox 多選（shift-click 範圍選取），但多選列印會退化成「編號 min~max 區間批次列印」，編號不連續時會多印非選取列（v1 既知限制，見 [signup-management.md](blueprints/signup-management.md) 舊版「多筆列印實作策略」段）。使用者選擇：後端加 `signupIds` 批次列印（而非前端逐筆呼叫單筆 API 再合併）
  - 做法：`POST /api/v1/reports/batch` 的 `BatchReportRequest` 加 `SignupIds`（`IReadOnlyList<Guid>?`），有值時優先於 `numberStart`/`numberEnd`；`ISignupRepository` 加 `SearchByIdsAsync`（`WHERE SignupID IN @Ids ORDER BY Number`）；worship 過濾規則（只印 SignupType=4）在兩種模式下一致。前端 `signup-list-page.ts` 的 `actionPrint` 改為多選時直接送 `signupIds`，移除原本「將列印編號 X–Y…含非選取 N 筆」的確認對話框（不再需要，因為現在真的精準）
  - 驗證：後端新增 6 個單元測試（`BatchReportHandlerTests`）+ 2 個整合測試（`ReportsEndpointsTests`，含真實 DB），`dotnet test` 全綠；前端 `ng build` 0 warning/0 error
  - 文件同步：[post-reports-batch.md](blueprints/api-endpoints/post-reports-batch.md)、[signup-management.md](blueprints/signup-management.md)「多筆列印實作策略」、[api-design.md](design/api-design.md) Reports/Print 表

- [x] **開發用列印位置檢視工具（文牒/資料卡/薦牌樣板疊圖）** — Done 2026-07-03（內部 dev-only 工具，不影響對外版本號）
  - 需求：延續薦牌既有 `debugGrid` 格線校正工具的精神，讓開發人員能疊上 `reference/template/` 的實體樣板掃描照直接肉眼比對列印欄位對不對齊，涵蓋文牒/資料卡/薦牌三種報表
  - 做法：比照 `WorshipRenderer` 既有的 EmbeddedResource 背景圖手法，`DataCardRenderer`/`TextRenderer`/`TabletRenderer` 的 `Render(...)` 加 `debugOverlay` 參數；`ReportsController` 的 3 個 GET endpoint 加 `?debugOverlay=true`，僅 Development 環境放行（其他環境回 404）；不加前端 UI
  - 素材：`reference/template/{文牒,資料卡,薦牌}.jpg`（200 DPI 掃描），資料卡樣板有 EXIF 側拍已用 Pillow 轉正
  - **附帶發現**：疊圖後直接印證了下方 Blocked 項「薦牌實體對位」的客訴——Base/OneOne 變體文字貼近甚至超出雕花窗框邊緣；另外資料卡的欄位標籤與樣板紙已印標籤重複繪製、略為錯位
  - 驗證：`dotnet build`/`dotnet test` 全數通過；`RendererSmokeTests.cs` 新增 `DebugOverlay` 回歸測試；`CEREMONY_PDF_DUMP` 落地後用 `pdftoppm` 轉圖目視確認三種報表疊圖皆正確對齊且方向正確
  - 文件同步：[printing-reports.md](blueprints/printing-reports.md)「開發用列印位置檢視工具」、[api-design.md](design/api-design.md) Reports/Print 表註記
  - **追加（2026-07-03）用樣板照片量測薦牌，修正一個確定的 bug**：對「附帶發現」的薦牌窗框溢出做像素分析（量出雕花窗框內緣 Y: 6.2294~16.0782cm），確認 Base 變體主欄可用高度 `deadFull=11.0331cm` 確實比窗框內緣多出約 2.5cm（14 字以上長名字會印到窗框外）——這是可從量測值直接反推的 porting 落差，經使用者確認後改為量測值 `deadFull=8.4957`，回歸鎖 `Tablet_Base_LongDeadName_StaysWithinMeasuredWindow`；仍歸類在下方 Blocked（樣板照片是否等於客戶實際牌位座尚待實機確認）
  - **追加（2026-07-03）資料卡改版，已結案**：量測發現樣板照片沒有「亡者」欄、也沒有堂號（HallName）欄，樣板第一個欄位「陽上：」實際在 Top≈2.69cm（原程式碼畫在 4.707cm），樣板右側印有跟薦牌同款「故◯◯靈位」窗框圖案。經使用者確認改版方向（Number 留左、預繳留右、堂號不印、亡者改印進右側窗框）後：`DataCardData`/`DataCardModel`/`ReportModelBuilders.DataCard` 移除 `HallName`；新增 `DrawDeadNamesInWindow`（比照 TabletRenderer 直書堆疊 + GroupFontPt 縮字，多位亡者用「、」串接塞進窗框缺口）；陽上整段上移對齊樣板；移除失去意義的虛線分隔。因資料卡是平面 A5 紙（不像薦牌要塞實體 3D 牌位座），量測值可直接定案不需等實機測試。回歸鎖 `DataCard_MultipleDeadNames_StayWithinMeasuredWindow`。詳見 [printing-reports.md](blueprints/printing-reports.md)「資料卡改版」
  - **再追加（2026-07-03）拿掉重複標題**：使用者指出樣板紙本身就已經預印每個欄位的標題文字，程式不需要再印一次。拿掉「陽上：」「地址：」「電話：」「備註：」「確認無誤請簽名：」5 個標題 `DrawText` 呼叫 + 簽名底線 `Line1`（樣板已印），程式現在只印欄位內容；順手清掉因此變成死碼的 `DrawLine` method 與 `DrawText` 的 `vAlign`/`VerticalAlign` 參數。用 `CEREMONY_PDF_DUMP` + `pdftoppm` 目視確認疊圖後不再有雙重疊字，PDF 複製存於 `reference/output/`（`.gitignore` 排除，不進 repo）供直接開啟檢視。`dotnet test` 309 個測試全數通過
  - **再追加（2026-07-04）使用者指定版面微調**：陽上改 3 排 × 2 欄（6 字寬 4.8cm，1st→第一排、2nd/4th→第二排前/後、3rd/5th→第三排前/後）；地址上移 1cm、備註下移 0.5cm，兩者皆縮寬到 10.4cm 避開右側樣板窗框、可換行不裁切；亡者窗框內文字再靠右 0.3cm。新增回歸測試 `DataCard_FiveLivingNamesAndWrappedText_DumpsCalibrationPdf`（5 位陽上 + 刻意寫長地址/備註觸發換行），疊圖確認新版面互不重疊，PDF 存於 `reference/output/datacard_five_living_wrapped_overlay.pdf`。`dotnet test` 310 個測試全數通過
  - **再追加（2026-07-05）使用者再指定版面調整**：地址/電話/備註改對齊陽上的方式（直接對齊樣板量到的標題「上緣」：地址 6.4135、電話 8.8392、備註 9.8679，取代前一版用位移量推算的座標）；亡者改成跟薦牌一樣的 2×3 矩陣（1st 中間上、2nd 右邊上、3rd 左邊上、4th 右邊下、5th 左邊下、6th 中間下，完全比照 `TabletRenderer.DrawDeadNames`），並整體往下 0.1cm、往左 0.1cm。**踩雷**：窗框內緣只有 2.9845cm 寬塞不下 3 欄用 0.8cm 字級（短名字時 `GroupFontPt` 不會縮，欄距 0.75cm 幾乎貼在一起），改把這個窗框專用字級基準降到 0.6cm 才留得出間隙——用 `甲乙丙丁戊己` 6 個相異單字疊圖才看得出這個問題（用同姓氏測試資料會誤判成正常）。新增回歸測試 `DataCard_SixDeadNames_MatrixStaysWithinMeasuredWindow`、`DataCard_SixDistinctDeadNames_MatrixColumnsDoNotTouch`、`DataCard_OneDeadName_MatrixCenterTopRenders`；PDF 存於 `reference/output/`。`dotnet test` 312 個測試全數通過

- [x] **薦牌（TabletRenderer）Number 位置微調** — Done 2026-07-05
  - 需求：使用者提出薦牌 3 項修改，經確認後只有第 3 項需要動 code——亡者「中間上/右邊上/左邊上/右邊下/左邊下/中間下」矩陣（3 位以上變體）使用者確認現況已符合、不用改；陽上排法使用者要求維持參照舊系統 RDLC 座標、不重新設計；Number（掛號）位置從左上角原點往下、往右各移 0.1cm
  - 做法：`TabletRenderer.cs` 的 Number `DrawText` 呼叫從 `(0.0, 0.0)` 改成 `(0.1, 0.1)`，9 個變體共用同一行程式碼，全部套用
  - 驗證：`dotnet test` 312 個測試全數通過；用 `debugOverlay` 疊圖 + 裁切左上角目視確認「郵1」不再貼齊紙張邊緣
  - 文件同步：[printing-reports.md](blueprints/printing-reports.md)「薦牌實體對位開放問題」、[printing-reports-positions.md](blueprints/printing-reports-positions.md) §3
  - **追加（2026-07-05）使用者反映「薦牌亡者的列印沒有很正」**：第一輪用 `debugOverlay` 疊圖逐一實測（不是憑感覺）發現 Two 變體 `DeadNameTwo Left=4.2` 跟窗框內緣（量測 4.191cm）幾乎貼齊、Base 變體 `DeadNameThree/Five Left=4.0` 更嚴重直接印到邊框外，先用固定值 `Left=4.34`／`4.25` 修正
  - **再追加（2026-07-05）使用者給出更完整規則，全面改版取代固定值**：以樣板紙「故」「靈位」兩組靜態字的字符中心線為排版基準——1 位亡者完全置中、2 位分居中心線左右、3+ 位沿用 2×3 矩陣但中間欄置中在中心線。量出中心線 `X=5.685cm`（「故」「靈位」bounding box 中心幾乎重合，跟窗框幾何中心互相印證），並疊回無渲染文字的原始樣板照片核對精確貫穿兩組字視覺中心。**方法論改變**：位置改成「先算 `GroupFontPt` 共用字級，再動態算置中座標」，取代「編譯期固定常數、不管字級縮多小位置都不變」的舊做法，一併解決 Base 變體先前「只能剛好清邊框」的取捨疑慮。新增回歸測試 `Tablet_OneDeadName_DumpsCenteredOverlay`；`dotnet test` 314 個測試全數通過；PDF 存於 `reference/output/{tablet_one_dead_centered_overlay,tablet_two_variant_overlay,tablet_base_three_dead_overlay}.pdf`
  - **三追加（2026-07-05）「只有一位時，亡者位置沒在故靈位正中間」，第一次改法猜錯方向**：誤判成「Y 座標也要整體置中在故～靈位空隙裡」（`Top = 故下緣 + (空隙高度 − 文字高度) / 2`），量出故下緣 `Y=7.5946cm`／靈上緣 `Y=13.462cm`（空隙 5.8674cm）套用。收緊 `GroupFontPt` avail 至實測空隙這項改動是對的、有保留。
  - **四追加（2026-07-05）使用者糾正「還是不對 要在故的正下方」**：原意是水平方向在中心線上，垂直方向要**緊接在故正下方**，不是整塊漂浮置中在空隙中間。改回 `Top = 故下緣量測值 7.5946`（跟改版前的舊值 7.5825 幾乎相同，等於只補上水平置中、垂直維持原邏輯）。`dotnet test` 314 個測試全數通過（無新增測試，沿用同一個回歸測試驗證新結果）；PDF 已更新至 `reference/output/tablet_one_dead_centered_overlay.pdf`
  - **五追加（2026-07-05）使用者確認實體紙張尺寸為 11.5×25.5cm**：原 RDLC 值 25.4cm 高度少了 0.1cm。`TabletRenderer.PageHeightCm` 改為 `25.5`（9 個變體共用同一常數，全部套用），順手把 `page.Size(...)` 呼叫跟 `DrawCalibrationGrid` 內原本重複寫死的 `25.4f`/`11.5f` 都改成讀取 `PageWidthCm`/`PageHeightCm` 常數，避免下次改頁面尺寸又漏改其中一處。所有欄位座標都是絕對值、不受頁高影響，只補足頁尾多出的 0.1cm 空白。`dotnet test` 314 個測試全數通過（無需新增測試）；重新產出全部薦牌疊圖 PDF 確認頁面比例正確、樣板疊圖仍對齊
  - **六追加（2026-07-05）使用者反映「只有一位往生者的 template 引用有問題，template 變比較小，上方跟右方有一大片留白」，抓到真的 bug**：三個 renderer（DataCard/Text/Tablet）的 debugOverlay 最初都用 `.Image(TemplateImage).FitArea()`（保留原圖比例、留白），但樣板掃描照實際比例跟假定的頁面 cm 比例對不上，尤其**薦牌 OneOne 變體**（內容區 11.5×21.5cm，比例 1.87）跟樣板原生比例（2.23）落差最大，量測確認疊圖只填滿容器寬度的 83.7%、右側留白達 16%。改用 `.FitUnproportionally()`（直接拉伸填滿容器，忽略原圖比例）——這個工具本來就是假設「樣板照片＝我們的 cm 座標系統」去比對位置，非等比縮放反而更符合這個假設。三個 renderer 都受影響、都已修正（不只薦牌）。修正後像素量測確認全部疊圖填滿容器寬高達 99.8%+。`dotnet test` 314 個測試全數通過（無需新增測試）；PDF 已更新至 `reference/output/`
  - **七追加（2026-07-05）使用者追問「上下也（跟）右有留白，再確認一下」，第一次判斷「這是 QuestPDF 限制非 bug」**：OneOne 變體疊圖上下緣各留 118px（≈2cm），對應 `tmpTabletOneOne` 的 Page Margin 設計。試過負值 `TranslateY(-2cm)` 想蓋滿整張紙，但在 `page.Content().Layers(...)` 底下操作會被 Margin 整層裁掉（回歸測試抓到：疊圖版 PDF 位元組數跟不疊圖版完全一樣），因此先下結論「技術限制、改不了」，改回原本版本。
  - **八追加（2026-07-05）使用者不接受「限制」的說法、指示參考 3 位亡者（無 margin）疊圖方式，重新查出正確做法**：關鍵在於先前只試了 `page.Content()` 內的路徑，沒有進一步查 QuestPDF 是否有繞過 Margin 的其他 API。改用 `page.Background(...)`——這是畫在「整張實體紙」座標系統，不受 `page.Content()` 的 Margin 影響；`layers.PrimaryLayer().Background(...)` 在 `debugOverlay=true` 時改用 `Colors.Transparent`（保留呼叫維持 Layers 容器尺寸，只是不再蓋白底擋住 Background 疊的樣板照片）。修正後像素量測確認 OneOne 疊圖四邊留白全部歸零，完整看到牌位圖案。`dotnet test` 314 個測試全數通過；PDF 已更新至 `reference/output/`。**教訓**：「這是第三方套件的技術限制」這個結論下得太早——只證明了一條路走不通，不代表沒有其他路徑；使用者的直覺（3 位亡者疊圖沒問題，代表 template 引用方式本身沒問題，問題出在別處）是對的
  - **九追加（2026-07-05）疊圖修好、蓋滿整張紙後，露出更早就存在的排版 bug**：使用者指出「留白可以了，但是 y 軸的位置不對，請參考三位亡者的 y 軸位置」，點名 Number、陽上、亡者三處。用 cm 尺標疊在渲染結果上精確量測，確認根因：這三處分別跟 TwoOne/UnderscoreOne/OneTwo/One 等「沒有 Page Margin」的變體共用同一個座標常數（`Number Top=0.1`、`LivingNameOne Top=14.00389`、`DeadGapTop=7.5946`），但只有 OneOne 有 2cm Margin，`page.Content()` 座標原點比真實頁面頂端低 2cm，OneOne 印出來的實體位置因此比其他共用同一常數的變體低了 2cm——這個錯位其實從一開始就存在，只是被「舊版疊圖只顯示裁切後內容區」巧合遮住，這輪蓋滿整張紙才第一次真正看見。三處都加上 `data.Template == TabletTemplate.OneOne ? 2.0 : 0.0` 的補償，content-Y 減去這個值。**技術細節**：原本擔心負值 Y（如 `0.1-2.0=-1.9`）會像先前 Image 疊圖一樣被 QuestPDF 整層裁掉，但實測**文字元素不會被裁**，只有 `Image` 疊圖那條路徑會——同一個 Margin 座標系統，不同元素類型的裁切行為不一樣。`dotnet test` 314 個測試全數通過；PDF 已更新至 `reference/output/`

- [x] **新增報名「選擇信眾」picker 對齊舊系統** — Done 2026-07-02，**更版 v2.1.2**（PATCH：沿用既有 endpoint，僅前端行為/樣式對齊）
  - 需求：使用者要求 signup-edit-form 的信眾 picker 搜尋方式與清單欄位要跟舊 `NewSignupForm` 完全一樣
  - 落差：舊系統單一輸入框 OR 比對 14 欄（Name/Phone/6組陽上/6組往生），清單每筆報名一列共 16 欄；新版原本只搜 Name、每信眾一列簡化卡片
  - 做法：**不新增後端功能**——改用既有 `GET /api/v1/signups`（`SignupApi.search` + `scopeName/scopePhone/scopeLivingName/scopeDeadName`）取代 `/believers` 搜尋，回傳的 `SignupListItem` 本已含全部所需欄位；選定後仍用既有 `GET /believers/{id}` 補完整明細（zipcode ID 等）供表單預填
  - 詳見 [signup-management.md](blueprints/signup-management.md)「新增（NewSignupForm）」段落與 [legacy-coverage/new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md) row 3/4/24
  - 已知落差：`/signups` 未暴露 `CeremonySort`，無法 100% 重現舊排序，前端以整體反轉近似
  - **追加修正（2026-07-02）**：placeholder 改「輸入姓名、電話、陽上名或往生名...」（原文寫「信眾姓名」易誤導只搜姓名）
  - **追加修正 2（2026-07-02）**：搜尋改回「按鈕觸發」（原本 `(input)` 事件無論有無 debounce 都是「打字就打 API」，使用者反映感覺慢）——對齊舊 `btnBelieverSearch_Click` 語意，文字輸入只更新框內顯示，按「搜尋」鈕或 Enter 才真正查詢；新增 `believerHasSearched` 旗標修正「無符合資料」提示的觸發時機（避免打字未按搜尋就誤顯示）
  - **追加修正 3（2026-07-02）**：`--c-dead-name-bg`（往生欄底色，全域 token）從 `#EFDCC4` 改成 `#E3B274`——原色跟 grid hover 色（`--c-row-alt`/`--c-primary-soft` 這類淺米色）太接近分不清，此為全域樣式變數，believers-page / signup-list-page 等其他頁面的往生欄也一併變深，見 [visual-design.md](design/visual-design.md)
  - **追加修正 4（2026-07-02）**：picker「搜尋」按鈕高度跟 `.search-input` 對不齊（`.btn`/`.btn-sm` 預設高度都跟 `--control-height` 不同），改為 scoped override 明確對齊；hover 往生欄「沒反應」——因 `.dead` 自己有底色蓋掉 `tr:hover` 的背景，比照既有 `is-selected + dead` 的 `color-mix` 手法，讓 hover 時整列（含往生欄）都一起變色
  - 驗證：`ng build` 0 warning/err、`ng test` 通過；**仍待**實機手測：搜尋 14 欄命中 + 多筆報名重複列顯示 + 搜尋改成按鈕觸發（打字不再自動查）+ 搜尋按鈕高度與輸入框對齊 + hover 整列（含往生欄）都變色

- [x] **prereq 離線安裝檔內建（VC++ Redistributable + .NET 10 ASP.NET Core Runtime）** — Done 2026-07-01，**更版 v2.1.1**（PATCH：僅打包資源調整，無程式邏輯變更）
  - 背景：實機打包測試時 prereq 頁偵測到缺 ASP.NET Core Runtime 10.x（[frontend/electron/prereq.ts](../frontend/electron/prereq.ts) 判斷正確、非 bug，見 [gotchas.md](gotchas.md)），使用者要求現場安裝不依賴連網下載
  - 做法：把 `vc_redist.x64.exe`（[aka.ms/vs/17/release/vc_redist.x64.exe](https://aka.ms/vs/17/release/vc_redist.x64.exe)）與 `aspnetcore-runtime-10-win-x64.exe`（[aka.ms/dotnet/10.0/aspnetcore-runtime-win-x64.exe](https://aka.ms/dotnet/10.0/aspnetcore-runtime-win-x64.exe)）放入 `frontend/build/prereqs/`（既有 gitignore + electron-builder.yml extraResources 機制，本身無需改 code）；已驗證兩檔為合法 Windows PE 執行檔
  - 文件同步：[infrastructure.md](design/infrastructure.md) 「軟體相依偵測」補來源連結與決策
  - **注意**：兩檔不進 repo，新機器/CI 打包前須重新放置（見 infrastructure.md 提醒）

- [x] **重複報名警示：同信眾同年同法會即時提示（不阻擋）** — Done 2026-06-30，**更版 v2.1.0**（MINOR：新增 endpoint + UI，向後相容）
  - 需求：新增/編輯報名時，若選定信眾在同一 `(Year, CeremonyCategoryID)`（**忽略報名類型**）已有報名 → 跳警示，但**仍可報**
  - 後端：新增唯讀 `GET /signups/duplicates`（`CheckSignupDuplicatesHandler` + `SignupRepository.FindDuplicatesByBelieverAsync`，直接查 `dbo.Signups` 5 欄，編輯帶 `excludeSignupId` 排除自身）
  - 前端：`SignupApi.checkDuplicates` + `signup-edit-form` 以 `combineLatest`(year/法會/信眾，debounce 300ms) 即時觸發 → 信眾區塊下 `.alert-warn` 逐筆列「編號·報名類型」；`submit()` 不變
  - 決策：判定**忽略 SignupType**（會把同年同法會跨類型的既有合法情境也提示，刻意）、比對精確 CeremonyCategoryID（同 §1.2 粒度）、僅警示不影響 409 編號衝突
  - 驗證：`dotnet build` 0 err、`npm run build` 0 err；**仍待**端到端手測
  - 文件同步：[get-signup-duplicates.md](blueprints/api-endpoints/get-signup-duplicates.md)（新藍圖）、[api-design.md](design/api-design.md) endpoint 表、[signup-management.md](blueprints/signup-management.md) 新增/編輯段、[business-rules-implicit.md §1.4](business-rules-implicit.md)、legacy-coverage new/edit-signup-form 註記新版增強

- [x] **薦牌／文牒印滿第 6 位往生/陽上（修正 legacy 缺陷）** — Done 2026-06-30
  - 背景：舊系統第 6 位可登錄/存 DB/搜尋但列印被默默丟掉（11 個 RDLC 變體皆無第 6 格 textbox）；新 renderer 沿用同缺陷只畫 `[0..4]`
  - 實作：`TabletRenderer`(往生 default + 陽上 Two/One/Base) + `TextRenderer`(往生 tmpText + 陽上 inline) 共 4 組補 `[5]`，座標補矩陣空位、納入 `GroupFontPt` 統一字級分組（主名 `Avail` 改看第 6 位、無第 6 位時行為不變＝向後相容）
  - 座標：薦牌往生 `9.4464/4.9`、薦牌陽上 `15.44174/1.56167`、文牒往生 `5.72264/12.41251`、文牒陽上 `17.25916/21.87382`（見 [business-rules-implicit.md §18](business-rules-implicit.md)）
  - 驗證：solution build 0 err；Infrastructure 65 測試綠（新增「只填第 6 位 vs 全空」回歸鎖隔離 `[5]` 渲染）；pdftotext + pdftoppm 影像確認薦牌/文牒往生+陽上各 6 位全印出、第 6 位落在矩陣空位
  - **仍待**：實機預印紙對位驗收（±0.2cm，需印表機環境）

- [x] **「列印普桌」啟用條件改看選取列（與搜尋篩選解耦）** — Done 2026-06-29
  - 需求：即使搜尋篩選非普桌，也要能直接挑普桌資料列印；但要驗證、不能出 bug
  - 改法：右鍵「列印普桌」由 `filters.signupType === 4` 改為 `selected.every(r => r.signupType === 4)`；混選含非普桌即 grey out + tooltip「選取含 N 筆非普桌資料」（[signup-list-page.ts](../frontend/src/app/features/signups/signup-list-page.ts) `buildPrintItem`；同時移除 `MenuContext.signupTypeFilter` 死碼）
  - 無 bug 依據：後端防呆未動且本就是真正守門 — 單筆 by-id 驗證 `type=4`（[GenerateReportHandlers.cs:121](../backend/src/Ceremony.Application/Reports/GenerateReportHandlers.cs)）、批次 `BatchReportHandler` 強制 `type=4`（[BatchReportHandler.cs:25-26](../backend/src/Ceremony.Application/Reports/BatchReportHandler.cs)）；前端只放行純普桌選取
  - 驗證：`tsc -p tsconfig.app.json --noEmit` 0 err；無殘留 `signupTypeFilter` 參照
  - 文件同步：[business-rules-implicit.md §16](business-rules-implicit.md)（淘汰舊規則 + 記錄 why-safe）、[frontend-design.md](design/frontend-design.md) 選單啟用表、[signup-management.md](blueprints/signup-management.md)（選單表/啟用條件/2 checklist）
- [x] **解除「DB 完全凍結」限制，改為可走 migration（DbUp）** — Done 2026-06-29（決策 + 文件同步）
  - 沿革：2026-05-26 客戶曾裁定「DB 完全凍結、密碼明碼、無 migration」（status 下方 Archive 有記錄）；**2026-06-29 解除**，schema 可變更、走 **DbUp** 版本化 `.sql` migration（不導入 EF Core Migrations，ORM 維持 Dapper）
  - 範圍：本次只「解除原則 + 引入 migration 工具」；具體變更（密碼雜湊、加索引、audit/login_attempts 新表、RBAC role 欄位）改列為**待個別評估**的 backlog，不一次拍板
  - 原則：runtime DB 帳號仍**無 DDL**，migration 於部署時用獨立高權限帳號執行；schema 變更須**向後相容**（並行運行期舊系統仍讀寫同一 DB）
  - 文件同步：[database-design.md](design/database-design.md)（單一真實來源，重寫決策段 + 技術選型 + 索引段）、[backend-design.md](design/backend-design.md)（Migration→DbUp、加 `Ceremony.Migrations` 專案）、[data-migration.md](blueprints/data-migration.md)（un-deprecate、改 active）、[performance.md](design/performance.md)（索引改可走 migration 的待評估）、[security.md](design/security.md)（密碼/RBAC/audit/鎖定改待評估 migration）、[auth-and-admin.md](blueprints/auth-and-admin.md)、[infrastructure.md](design/infrastructure.md)（DB 區塊 + rollback 前提）
- [x] **報名堂號隔離（修正 legacy 連動缺陷）** — Done 2026-06-29
  - 缺陷：legacy 編輯一筆報名改堂號會回寫共用 `Believers.HallName`，連動同信眾全部報名；新版原樣保留。業務定案堂號為**信眾層級** → 採方案 C（零 schema）
  - 後端：`UpdateWithLogAsync` 移除整段 Believer 更新 + 三個 `*ForBeliever` 參數（[ISignupRepository.cs](../backend/src/Ceremony.Application/Signups/ISignupRepository.cs) / [SignupRepository.cs](../backend/src/Ceremony.Infrastructure/Repositories/SignupRepository.cs) / [UpdateSignupHandler.cs](../backend/src/Ceremony.Application/Signups/UpdateSignupHandler.cs)）；堂號仍寫 SignupLog 快照
  - 前端：報名表單堂號改唯讀（比照員工/固定編號），取自 `selectedBeliever()`；移除 `hallName` form control（[signup-edit-form](../frontend/src/app/features/signups/signup-edit-form.component.ts)）
  - 驗證：新增 `UpdateSignupHandlerTests`（6 測試，含 `Edit_never_writes_back_to_Believer` 回歸守門）；後端 291+6 綠、前端 ng build 綠
  - 文件：[signup-hallname-isolation.md](blueprints/signup-hallname-isolation.md)（done）、B13 ✅、glossary / business-rules §3.1 / edit-signup-form 覆蓋表同步
- [x] **報名表單依當月自動帶季別法會** — Done 2026-06-23
  - 需求：新增報名時「法會分類」依當前月份自動帶出季別 root（1-4月春季 / 5-8月中元 / 9-12月秋季），可編輯預設，子法會仍人工挑選
  - 實作：新增 [ceremony-season.ts](../frontend/src/app/shared/util/ceremony-season.ts)（`seasonForMonth`/`currentSeason`/`resolveSeasonRootId`，GUID 優先 title 退場）；[signup-edit-form.component.ts](../frontend/src/app/features/signups/signup-edit-form.component.ts) `loadCategories()` 後呼叫 `applySeasonDefault()`（僅 create 模式 + 欄位未有值才帶入，編輯模式不覆蓋）。`tsc --noEmit` 綠
  - 業務面：定案 pending B3 的「月份範圍」部分，記入 [business-rules-implicit.md](business-rules-implicit.md) §17；尚待每日尖峰筆數
- [x] **開始功能表加「解除安裝」捷徑 + 升級政策定為手動覆蓋安裝** — Done 2026-06-18
  - 升級：手動覆蓋安裝（NSIS 同 appId 認舊版→先靜默移除再裝新版，沿用 `$PROGRAMFILES64\Ceremony`，config 保留）；electron-updater 自動更新未實作（標未來項）。文件改 [infrastructure.md](design/infrastructure.md)
  - 解除安裝：原本只能從控制台移除 → [installer.nsh](../frontend/build/installer.nsh) `customInstall`/`customUnInstall` macro 在開始功能表建/刪 `解除安裝 ${PRODUCT_NAME}.lnk`（指向 electron-builder uninstaller）。已對照 app-builder-lib NSIS 模板確認 hook 與 `UNINSTALL_FILENAME`/`PRODUCT_NAME` 變數；最終 NSIS 編譯待 Windows 打包驗證。見 [electron-packaging.md](blueprints/electron-packaging.md) 第 5 項
- [x] **UI 版號改從 package.json 自動連動** — Done 2026-06-18
  - 症狀：bump `frontend/package.json` 到 2.0.1 後，介面仍顯示 v2.0.0（不連動）
  - 真因：`environment.ts` / `environment.prod.ts` 的 `version` 為寫死字串 `v2.0.0`，發版時只改了 package.json
  - 修：兩個 environment 檔改 `import { version } from '../../package.json'` → `version: \`v${version}\``；`npm run build` 通過，產物含 `2.0.1`。發版規範同步縮為「只 bump package.json + status.md」（見 [conventions.md](conventions.md) / [frontend-design.md](design/frontend-design.md)）
- [x] **修正「DB 連線後直接進首頁」→ 強制登入** — Done 2026-06-18
  - 症狀：DB 連線成功 / App 啟動後 renderer 重載，直接進首頁、跳過登入
  - 真因：`AuthStore` 把 `{user, token}` 寫 `localStorage`，重載時 `loadFromStorage` 還原舊 token → `authGuard.isLoggedIn()` 為 true → 放行（殘留 token 可能來自不同 DB / 已失效）
  - 修：[auth.store.ts](../frontend/src/app/core/auth/auth.store.ts) session 改 **記憶體 only**（移除 load/saveToStorage），重載即清空 → 強制回 `/login`
  - 驗證：`ng build` 0 error；Docs 同步 [security.md](design/security.md) JWT 段 + checklist

- [x] **移除 weypro 後門 → 系統 SuperAdmin `sa@system.local`** — Done 2026-06-18
  - 舊系統硬編後門 `weypro/weypro12ab` 改為系統內建 SuperAdmin `sa@system.local` / `Admin@123`（非 DB，adminId 0）
  - Code：`AuthOptions` `Backdoor*`→`SuperAdmin*`、[LoginHandler.cs](../backend/src/Ceremony.Application/Auth/LoginHandler.cs)、`appsettings.json`；**168 unit 測試綠**、整合測試專案編譯過（憑證字面同步替換）
  - Docs 同步：security/database-design/infrastructure/glossary/auth-and-admin/post-auth-login/user-training/pending-business-input/README（legacy `reference/*` 保留 weypro 為史實）
  - ⚠️ `Admin@123` 在 `appsettings.json`（私有 repo），屬 security.md 已知風險 #2；prod 可由 `Auth:SuperAdminEnabled=false` 關閉（待業務確認）

- [x] **上 GitHub（私有）+ Windows 打包 CI + 歷史 secret 清除** — Done 2026-06-18
  - **打包預設連線最終定案＝gitignored 種子檔（合規）**：曾短暫走「硬編 `DEFAULT_CONFIG`」(規則 11 例外)，後**撤回**改回遠端原本的 `readDefaultConfig` + `build/default-config.json`（gitignore）+ `default-config.example.json` 範本；密碼不入 repo
  - **新增 [.github/workflows/release.yml](../.github/workflows/release.yml)**：`v*` tag / 手動 → `windows-latest` → setup-dotnet(global.json) + Node22 → npm ci → 從 secret `DEFAULT_DB_CONFIG` 寫種子 → publish.ps1 → electron:build → `electron-builder --win` → release.exe 附到 GitHub Release。解決 mac 無法產 NSIS
  - **歷史改寫（git-filter-repo）**：移除 `reference/*.bak`（102MB 超 GitHub 限制、含 PII）+ scrub 兩組 sa 密碼字面（dev/prod）。repo 由公開改私有後 push 到 `github.com/waiting0201/ceremony`
  - **合併遠端 `windows打包`**：吸收 sidecar cwd 修正（備份 500 真因）、無選單列、installer.nsh 英文安裝目錄、backup-page 直寫 D:\Backup
  - 需在 GitHub 設 Actions secret `DEFAULT_DB_CONFIG`（CI 打包用，見 [infrastructure.md](design/infrastructure.md) Release workflow 段）

- [x] **補 2 項便利功能 B1+B2：選信眾自動帶入預繳歷史 + 固定編號顯示（含修信眾編輯洗掉 IsFixedNumber 既有 bug）** — Done 2026-06-02
  - **B1 預繳歷史自動帶入**（對齊舊 `NewSignupForm.BelieverSelected:1102-1115`）：新 endpoint `GET /api/v1/prepay?believerId&year` → 撈該信眾「Year ≤ year 最新一筆報名」的預繳（`ORDER BY Year DESC, CeremonySort DESC`，查 `dbo.SignupView`），`prepayYear` 非 null 才回值；新檔 `GetBelieverLatestPrepayHandler` + `ISignupRepository.GetLatestPrepayByBelieverAsync` + `BelieverLatestPrepayResult` 契約。前端 `signup-edit-form.pickBeliever` 選信眾後呼叫並 patch 預繳年/法會（失敗 try/catch 不阻斷）
  - **B2 固定編號**：`BelieverListItem` 補 `IsFixedNumber`（repo 兩個 SELECT + 映射）；報名表單新增唯讀「固定編號 是/否」顯示（比照員工類型）；**連帶修既有 bug** — `believer-edit-form` 編輯時 `isFixedNumber` 寫死 false → 存檔把信眾 IsFixedNumber 洗成 false，且原本無 UI；改為載入真值 `item.isFixedNumber` + 新增 checkbox
  - **測試**：`GetBelieverLatestPrepayHandlerTests` 3 case；後端 **168 unit + 45 infra + 60 integration = 273 全綠**；前端 tsc 0 / ng build 0 warning
  - **實機驗證（dev real DB，已重啟 API）**：`GET /prepay?believerId=…&year=115` → 200 `{prepayYear:121, …title:"春季"}`；不存在 believerId → 200 三欄 null；believers 清單已帶 `isFixedNumber`
  - **Doc**：新 [get-prepay-believer-latest.md](blueprints/api-endpoints/get-prepay-believer-latest.md) / [new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md) rows 22+34 ✅ / [api-design.md](design/api-design.md) prepay 段 / [api-endpoints/README.md](blueprints/api-endpoints/README.md)

- [x] **進 Electron 前最終新舊交叉比對 + 全 CRUD live 測試 + 修 3 偏差 + coverage 文件刷新到 100%** — Done 2026-06-02
  - **CRUD live 測試（dev real DB，跑完已清乾淨）**：Categories / Admins / Believers / Signups 全 create→read→update→delete round-trip 通過，含業務規則 live 驗證：
    - 法會類型深度限制（孫節點）→ 422 `CATEGORY_DEPTH_LIMIT`；刪有子節點根 → 409；管理者重複 username → 409、username 編輯不可變、軟刪 `IsEnabled=0`；信眾名單必恰 6 元素、刪有報名信眾 → 409 `BELIEVER_HAS_SIGNUPS`「…已有報名資料，不能刪除！」
    - **報名 NumberTitle 自動推導全 5 型**：1→No / 2→寺 / 3→觀 / 4→普 / 5→郵；重號 → 409「{year} {法會} {類型} 編號重複，請重新確認！」；改報名後 SignupLog 快照累加（1→2）
    - 用 year=999 隔離測試資料；附帶清掉 45 筆殘留整合測試垃圾（"another"/"itest_b_…"）
  - **交叉比對（10 Form vs 新實作）**：3 組稽核 agent 逐行對照舊原始碼，結論「無阻擋上線的缺漏功能」；查出並**全部修正** 3 個真實偏差：
    1. **報表編號字串格式**（`GenerateReportHandlers.cs` `SignupReportContext`）：先前一律 `{title}-{號}` 連字號錯誤 → 改 per-type（datacard `title.號` / receipt 只印號 / tablet·text `type==2 只印 title` 否則 `title+號` / worship `title+號`），對齊舊 `SignupForm.btnPrint` 488-637；新增 `ReportNumberFormatTests` 9 case
    2. **SignupLog 排序**（`SignupLogRepository.cs:28`）：`ASC` → `DESC`（最新在前，對齊舊 `OrderByDescending`）
    3. **信眾表單地址 cascade**（`believer-edit-form`）：移植報名表單城市→區域連動下拉 + 同寄件地址，取代「郵遞區號 ID」數字框（契約不變；tsc 0 / ng build 0 warning）
  - **coverage 文件刷新**：10/10 Form 全達 **100% complete**（先前低覆蓋多為「前端 shipped 未打勾」stale）；上線 gate grep（`⏳/🤔`）**0 row-level 命中**；NewSignupForm 剩餘 WinForms 列印內部事件統一 ❌ 故意捨棄（改 server-side PDF）
  - **測試**：後端 156+45+60 → **165 unit + 45 infra + 60 integration = 270 全綠**（+9 編號格式）
  - **⚠️ 仍待後續（不阻 Electron，已記 backlog/pending）**：(a) 列印實機驗收 + Worship variant（P1）；(b) 2 項便利功能 — 選信眾自動帶預繳歷史（需 `GET /prepay?believerId`）、`BelieverListItem` 補 `IsFixedNumber`；(c) **安全簽核**：prod 關後門帳號 `sa@system.local`、密碼明文儲存取捨需 owner（[security.md](design/security.md)）
  - **Doc**：10 份 legacy-coverage + README / [printing-reports.md](blueprints/printing-reports.md) / [get-signup-logs.md](blueprints/api-endpoints/get-signup-logs.md) / [gotchas.md](gotchas.md)（+3 條）/ believer & signup coverage
  - **注意**：dev API（PID 在跑）仍是舊 DLL；report/log 修正需重啟 `dotnet run` 才會 live 生效（測試已覆蓋）

- [x] **薦牌直書修正開頭全形空格「蓋到下一格」(GroupFontPt 列數 Trim→Length，對齊 Stack)** — Done 2026-06-02
  - **真實案例驗證**：signup `543EA33D-3DFB-472B-8DCF-C8663792F12D` 的 `DeadNameTwo="　蔡炎城"`（開頭 U+3000，用來把名字往下推排版）render 後**蓋到下方「蔡貴仁」**（pdftoppm 轉圖目視確認）
  - **根因**：`GroupFontPt` 用 `Trim().Length` 算列數（去掉開頭空格→3 列），但 `Stack` 渲染不 trim（4 列）→ 字級沒縮 → 溢出列距蓋下一格
  - **修正**：`VerticalText.GroupFontPt` 改 `name.Length`（與 Stack 一致）→ 縮到 0.466cm 剛好塞進列距、不蓋。回歸測試 `GroupFontPt_counts_leading_fullwidth_space_as_a_row`；Application 155 + Infrastructure 45 全綠
  - **已決策（使用者）**：寫入端**完全不 trim 姓名開頭/結尾**（保留半/全形開頭結尾空格作排版，刻意偏離 legacy 的 save-time `.Trim()`）。**前後端共 5 處**改為僅純空白 → null：後端 `CreateSignupHandler`/`UpdateSignupHandler`/`BelieverWriteValidator` 的 `NormalizeNames`、前端 `signup-edit-form`/`believer-edit-form` 的 names `.map`。新增 `Names_preserve_leading_fullwidth_space_for_layout` 測試；Application 156 全綠
- [x] **薦牌字級門檻改用「真實字數」(排除半/全形空格)，姓名中間刻意空格不再誤縮字級** — Done 2026-06-02
  - **問題**：使用者在姓名中間故意輸入空格作排版間隙；`PrintTemplateSelector` 字級門檻用原始 `.Length > 7`，空格被當一字 → 7 真字+1 空格=8 → 誤把 0.8cm 縮成 0.6cm
  - **釐清（AskUserQuestion）**：空格是**刻意排版用、要保留** → 渲染（`VerticalText.Stack`/`GroupFontPt`）不動，只修字級門檻
  - **修正**：`PrintTemplateSelector.RealCharCount`（`char.IsWhiteSpace`）套到 `dead1Long`/`dead2Long`；**刻意偏離 legacy**（舊 `Trim().Length` 計入中間空格）。新增門檻 + 渲染回歸測試（鎖住兩 helper 語意相反），Application 155 + Infrastructure 44 全綠
  - **Doc**：[business-rules-implicit.md](business-rules-implicit.md) 字級段 / [gotchas.md](gotchas.md)「姓名中間空格」/ [legacy-coverage/signup-form.md](blueprints/legacy-coverage/signup-form.md) / [printing-reports.md](blueprints/printing-reports.md)
- [x] **列印直書姓名改「整組統一字級」（修正字有大有小，對齊舊系統固定字級）** — Done 2026-05-29
  - **回報**：文字變有大有小，還是參考舊程式碼的邏輯（舊系統同類名字**同大小**）
  - **釐清（AskUserQuestion）**：舊邏輯是固定字級（薦牌 ParaFontSize、文牒固定 0.8）→ 同大小但長名字會疊；逐格縮 → 不疊但大小不一。使用者選 **「一致字級 + 不疊（整體縮）」**
  - **修正**：`VerticalText` 把逐格 `FitFontPt` 改成 **`GroupFontPt`**：以舊字級為起點，取整組（所有往生一組、所有陽上一組）每格「可用高/字數」的最小值當**統一字級**套到全組 → 全組同大小、最擠的也塞得下、不重疊；不需要時 = 舊字級。往生/陽上各自一組（對齊舊系統 ParaFontSize 只管往生）。薦牌 + 文牒同步
  - **驗證（影像）**：文牒 5 亡 → 5 個往生**同大小**不疊（之前主欄較大）；文牒/薦牌 3 亡 3 陽 → 全維持 0.8/0.6 不縮；薦牌 4 亡 4 陽 → 往生同大小、陽上整組同縮不疊。Infrastructure **42 綠**（`GroupFontPt` 4 case）。未開 API
  - **Doc**：[printing-reports.md](blueprints/printing-reports.md)（第四輪字級策略）/ [gotchas.md](gotchas.md)（直書改「整組統一字級」不逐格縮）

- [x] **文牒往生/陽上姓名重疊修正（檢查數量+字級，對照舊 code）+ 抽共用 VerticalText** — Done 2026-05-29
  - **回報**：文牒往生者文字會重疊，檢查數量跟文字大小
  - **檢查（對照舊 [SignupForm.cs PrintText:1335](../reference/old/Ceremony/SignupForm.cs#L1335)）**：數量判斷（恰 2 亡→tmpTextTwo 否則 tmpText）與 `ChooseText` 一致 ✅；舊 PrintText **無 ParaFontSize**，亡/陽固定 0.8cm，與新版一致 ✅
  - **真因**：TextRenderer 先前**沒**套用薦牌那輪的直書/縮字修正（仍 width-wrap）→ 次要格 3 字名溢出到下一格重疊
  - **修正**：抽共用 [VerticalText](../backend/src/Ceremony.Infrastructure/Reporting/VerticalText.cs)（`Stack` 直書 + `FitFontPt` 縮字 + `Avail` 列距），薦牌/文牒共用；TextRenderer 亡者矩陣列距 2.06375cm、陽上 1.98436cm；薦牌也同步改用共用工具
  - **新增 `Avail`（faithful 文字大小）**：次要格**只有「正下方有名字」才用列距縮字**，否則維持原字級 → 3 亡 3 陽全部 0.8cm 不縮（無第 4/5 位）；5 亡才縮上排。薦牌同步套用（3 亡全 0.6 不縮）
  - **驗證**：影像（文牒 3d3l/5d2l/2d2l + 薦牌 3d3l/4d4l 回歸）皆不重疊、僅必要時縮字；Infrastructure **41 綠**（測試引用改 `VerticalText.*`）。未開 API
  - **Doc**：[printing-reports.md](blueprints/printing-reports.md)（第三輪驗證）/ [gotchas.md](gotchas.md)（直書五要點 + `Avail`「下一格空則不縮」）

- [x] **文牒地址字黏一起 + 薦牌往生/陽上字級過縮重疊（皆對照舊 code 修正）** — Done 2026-05-29
  - **(1) 文牒地址黏在一起**：[SkiaImageHelpers.VerticalAddress](../backend/src/Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs) 逐字步進原照搬舊 [Library.cs:34-124](../reference/old/Ceremony/Commons/Library.cs#L34-L124) 的 `MeasureString.Height − 9`，但 GDI+ MeasureString.Height 膨脹（≈1.4–1.5×字級），SkiaSharp 的 `Descent−Ascent` 已是緊湊行高（25px字→25.6px），再 −9 變 16.6px < 字面 23px → 重疊。**修正**：步進改用字型行高（不再 −9/−10）。影像驗證字距正常
  - **(2) 薦牌往生/陽上字級+重疊**：對照舊 [SignupForm.cs PrintTablet:1148](../reference/old/Ceremony/SignupForm.cs#L1148)（字數判斷：ParaFontSize 亡>7字→0.6否則0.8，與新版一致）+ RDLC 格屬性（次要格 `CanGrow=true`）。**真因**：上一輪縮字用 RDLC **名目格高**（往生1.5875）過度縮小 3 字往生名。**修正**：縮字可用高改取**到下一格的列距**（往生 1.8639、陽上 1.43785cm）→ 3 字往生名（1.8<1.8639）**維持舊系統 0.6cm 不縮且不重疊**；陽上列距較窄仍略縮但分開。影像驗證 2d4l/4d4l/3d3l 往生回原字級不疊、陽上不疊
  - **驗證**：Infrastructure 測試 **41 綠**（新增列距案例守門）；用測試 harness 直接算圖目視，未開 API
  - **Doc**：[printing-reports.md](blueprints/printing-reports.md)（薦牌驗證段 + 地址段）/ [gotchas.md](gotchas.md)（直書四要點：不約束寬度+顯式換行+依**列距**縮字+主欄不縮；GDI+→Skia magic number 不可照搬）

- [x] **文牒地址字體修正：SkiaSharp 垂直地址 PNG 渲染成 tofu 方框** — Done 2026-05-29
  - **回報**：文牒地址字體有問題
  - **真因**：文牒地址是 [SkiaImageHelpers.VerticalAddress](../backend/src/Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs) 畫的垂直 PNG，用 `SKTypeface.FromFamilyName("BiauKai")` → OS 找不到家族名（macOS 叫「標楷體-繁」）→ `SKTypeface.Default`（無中文字符）→ 地址整排 **tofu 方框**。**關鍵**：Skia 的 FromFamilyName 與 QuestPDF 的 FontManager 是**兩條獨立**字型路徑，前一輪的 `ReportFonts` 註冊只救到 QuestPDF，救不到 Skia（故薦牌好了、文牒地址仍壞）。**此 bug 在 production 也會發生**（非僅 dev）
  - **修正**：SkiaImageHelpers 改用 `SKTypeface.FromFile(ReportFonts.ResolvedPath)` 載入與 QuestPDF 同一個字型檔（快取一次），找不到才退 FromFamilyName/Default
  - **驗證**：dump 垂直地址 PNG 影像 → 修正前整排 tofu 方框；修正後「台北市中正區忠孝東路一段2號」正確直排標楷體、數字 2 旋轉 90°（對齊舊 [Library.cs](../reference/old/Ceremony/Commons/Library.cs#L34-L124)）。Infrastructure 測試 **40 綠**
  - **Doc**：[printing-reports.md](blueprints/printing-reports.md)（remaining 該項標 ✅）/ [gotchas.md](gotchas.md)（QuestPDF 與 SkiaSharp 兩條獨立字型路徑、各自用檔案路徑載入）

- [x] **薦牌往生/陽上姓名重疊修正 + 確認數量判斷/字級/位置** — Done 2026-05-29
  - **回報**：薦牌往生跟陽上名字會重疊，請檢查判斷名字數量 / 文字大小 / 文字位置
  - **逐項對舊系統核對**（用測試 harness 渲染 9 變體×3字姓名目視 + 對 [SignupForm.cs PrintTablet:1148](../reference/old/Ceremony/SignupForm.cs#L1148)、9 個 RDLC）：
    - **判斷名字數量** ✅：`ChooseTablet` 與舊連續填值情境一致；**Base 版面只有 5 亡+5 陽格 → 第 6 名不印，與舊系統一致**（RDLC 無第 6 格，非 bug）
    - **文字大小** ✅：ParaFontSize（亡 >7字→0.6cm 否則 0.8cm）與舊一致；陽上字級依變體 0.6/0.8cm 對齊 RDLC
    - **文字位置** ✅：對齊 RDLC 絕對座標
  - **重疊真因**：RDLC 次要姓名格很矮（往生2/3 高 1.5875cm≈2字、陽上次欄 1.26cm≈2字）且 `CanGrow=true`；前一輪修字型丟字時**完全移除了高度約束** → 3 字姓名直書溢出到下一格 → 重疊
  - **修正**：[TabletRenderer](../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) 直書改 **縮字塞欄高**（新 `FitVerticalFontPt`：n字×字級 ≤ 欄高才不溢出；主欄夠高不縮、只壓矮的次要格；**縮字級不壓行高** → 字與字不互疊）。影像確認 4d4l/2d4l 次要姓名縮小但**不再重疊**、主姓名維持原字級
  - **驗證**：Infrastructure 測試 **40 綠**（新增 `FitVerticalFontPt` 2 case）；9 變體影像目視
  - **Doc**：[printing-reports.md 薦牌驗證段](blueprints/printing-reports.md) / [gotchas.md](gotchas.md)（直書三要點：不約束寬度+顯式換行+依欄高縮字）

- [x] **薦牌（Tablet）尺寸/字體修正：字型未真正註冊 + 直書姓名被靜默丟字** — Done 2026-05-29
  - **回報**：薦牌尺寸/文字尺寸/位置/字體有問題
  - **排查（RDLC ground truth）**：把 9 個 `tmpTablet*.rdlc` 的頁面/欄位座標（Top/Left/W/H/FontSize/Family）逐一抽出比對 [TabletRenderer](../backend/src/Ceremony.Infrastructure/Reporting/TabletRenderer.cs) → **座標全部正確**。真因有二：
    1. **字型沒真正載到**：renderer 用 `FontFamily("BiauKai")`，但 macOS BiauKai.ttc 家族名其實是「標楷體-繁/BiauKaiTC」→ SkiaSharp 找不到 → silently fallback **PingFang TC**（`pdffonts` 實測）。字寬不同 → 尺寸/位置/字體全錯
    2. **直書姓名整欄消失**：窄欄(≈字級)+自動換行的直書，換成真標楷體（全形字寬≈欄寬）後 QuestPDF 因單字放不下而**靜默丟字**（fallback PingFang 較窄時剛好沒事，故被字型 bug 掩蓋）
  - **修正**：
    - 新增 [ReportFonts.cs](../backend/src/Ceremony.Infrastructure/Reporting/ReportFonts.cs)：啟動時 `FontManager.RegisterFontWithCustomName("BiauKai", stream)`，字型來源 `CEREMONY_KAI_FONT` → Windows kaiu.ttf → macOS BiauKai.ttc(glob) → Linux TW-Kai；找不到印警告不 fallback。在 `AddCeremonyInfrastructure` 呼叫
    - TabletRenderer 直書姓名改 `StackVertical`（每字一行 `\n`、不約束寬度）；新增 helper 單元測試
  - **驗證（dev real DB，1亡1陽 OneOne）**：`pdffonts` PingFangTC → **BiauKaiHK-Regular(標楷體)**；`pdftotext`+`pdftoppm` 影像：姓名整欄消失 → 「往/生/甲」「陽/上/一」正確直書定位。旁證 datacard/receipt/text 姓名正常。Infrastructure 測試 **35 綠**
  - **Doc**：[printing-reports.md 字型註冊段](blueprints/printing-reports.md)（重寫）/ [gotchas.md](gotchas.md)（+2 條：家族名 fallback、全形 CJK 窄欄丟字）
  - **⚠️ 連帶發現（已記 backlog P1）**：**普桌（Worship）陽上姓名同類丟字、目前不顯示**——字型修正是共用的、讓普桌字型也變正確，但普桌窄欄丟字是既有問題（3cm 字 > 2.2cm 欄寬，與字型無關），需另做

- [x] **列印預覽：預覽區填滿視窗、距底 12px** — Done 2026-05-29
  - [reports-preview-page.scss](../frontend/src/app/features/reports/reports-preview-page.scss) 改 flex chain（`:host height:100%` → `.page` flex column → `.page-header`/`.form-bar` flex:0 → `.preview` `flex:1; min-height:0` → `.pdf-frame` `height:100%`），取代原 iframe 固定 720px / `.preview min-height:600px`；對齊報名維護/信眾維護填滿模式（shell `.content` 已 12px）。`ng build` 0 warning。Doc：[visual-design 列印預覽段](design/visual-design.md)

- [x] **法會類型「看不到子項」排查 → 非 bug（dev DB 無子分類），加 dev seed** — Done 2026-05-29
  - **症狀**：使用者回報法會類型維護頁看不到子項
  - **排查**：直查 dev DB `dbo.CeremonyCategorys` → 僅 **3 筆根分類（春季/中元/秋季）、0 筆子項**（ParentID 全 NULL）；live API 跑「建立子項」round-trip（POST parentId=春季 → GET 回 `春季 children=[__diag_child__]` 正確巢狀 → DELETE 204 清掉）證實**前後端皆正常**（`ListCategoriesHandler` 樹建構 + `categories-page` 渲染 `root.children`）。結論：純資料缺，非程式 bug
  - **處理（依使用者選擇）**：新增 idempotent dev seed [backend/db/seed/dev-seed-categories.sql](../backend/db/seed/dev-seed-categories.sql)，以**根分類名稱**對應 ParentID（不寫死 GUID）、`WHERE NOT EXISTS (Title, ParentID)` 防重覆；春季→梁皇寶懺/藥師法會/大悲懺、中元→盂蘭盆/三時繫念/瑜伽焰口、秋季→地藏法會/水陸法會（共 8 筆）
  - **已套用 dev DB 並驗證**：執行後 total=11/children=8；**再跑一次仍 11（idempotent）**；API `/categories` 回完整兩層樹。**僅 dev**；正式 DB 凍結
  - **Doc 同步**：[database-design.md §2 CeremonyCategorys](design/database-design.md) 加「本機 dev 資料現況」註

- [x] **新增報名表單編排對齊舊 NewSignupForm + 地址城市/區域連動下拉（含新後端 Zipcodes API）** — Done 2026-05-29
  - **需求 + 決策**：使用者要「新增報名表單編排參照舊原始碼」。釐清後（AskUserQuestion）定案：**保留單頁**（不重做舊兩步驟，沿用 mockup v4）+ **欄位編排對齊舊版** + **地址做城市→區域連動下拉**（需新後端 Zipcodes API）
  - **後端（全新 Zipcodes 唯讀 API）**：
    - `GET /api/v1/zipcodes/cities`（distinct City，`GROUP BY City ORDER BY City`）+ `GET /api/v1/zipcodes?city=`（該城市區域，item `{zipcodeId,city,area,zipcode}`，`ORDER BY Zipcode`；city 空回空陣列）；對齊舊 [NewSignupForm.cs:662-677/406-460](../reference/old/Ceremony/NewSignupForm.cs#L662)，**未過濾 IsDisplay**（同舊）
    - 新檔：`Application/Zipcodes/`（ZipcodeContracts / IZipcodeRepository / ListZipcodeCitiesHandler / ListZipcodeAreasHandler）、`Infrastructure/Repositories/ZipcodeRepository.cs`（Dapper）、`Api/Controllers/ZipcodesController.cs`（`[Authorize]`）；DI 兩處註冊
    - **實機 dev DB smoke**：login(sa@system.local) → cities **22** 筆、`台北市` areas **12** 筆（中正區/100、大同區/103、中山區/104… 依 Zipcode 排序）皆 HTTP 200
    - Tests：`Ceremony.Application.Tests/Zipcodes/ZipcodeHandlersTests` 5 case；Application 單元測試 **151 綠**；`dotnet build` 0 warning
  - **前端**：
    - 新增 `core/api/zipcodes/`（ZipcodeApi.cities/areas + models）
    - 重寫 [signup-edit-form.component](../frontend/src/app/features/signups/signup-edit-form.component.ts)（create/edit 共用）單頁編排對齊舊版：**法會資料→信眾→基本資料→地址→陽上/往生名單→編號/費用→備註/預繳**
    - 地址改 **城市→區域連動下拉**（區域 option value=ZipcodeID）+ 唯讀郵遞區號顯示 + **同寄件地址 checkbox**（複製 mail→text；mail 空 → verbatim「請先輸入寄件地址」）；取代原本手填「郵遞區號 ID」數字
    - 員工類型**唯讀顯示**（信眾屬性；inline 編輯信眾故意捨棄）；**固定編號待補**（read DTO `BelieverListItem` 無 `IsFixedNumber`）
    - 既有報名（編輯/代入）只有 city/area 字串無 zipcodeId → `applyAddress` 以區域名稱比對回填 zipcodeId
    - 契約不變（仍送 `CreateSignupRequest` 的 `mailZipcodeId`/`textZipcodeId`）；`tsc` 0、`ng build` 0 warning
  - **未做（刻意）**：兩步驟流程（單頁 mockup v4）/ inline 新建信眾 / `GET /zipcodes/lookup` 反查（不需要）/ 固定編號（待 read DTO 補欄）
  - **Doc 同步**：新 [api-endpoints/get-zipcodes.md](blueprints/api-endpoints/get-zipcodes.md) / [api-design.md Zipcodes 段](design/api-design.md)（標 ✅）/ [legacy-coverage/new-signup-form.md](blueprints/legacy-coverage/new-signup-form.md)（rows 3/4/5/9-13/19-24 ✅、覆蓋率 21→59%）/ [signup-management.md 新增段](blueprints/signup-management.md)（重寫）/ [frontend-design.md](design/frontend-design.md)

- [x] **信眾維護清單三項微調：距底 12px、欄位對齊舊原始碼、改右鍵選單** — Done 2026-05-29
  - **動機**：使用者要求信眾維護清單比照報名維護處理 — (1) 表格距 bottom 12px (2) 欄位參照舊原始碼 (3) 改右鍵選單的方式
  - **距底 12px**：[believers-page.scss](../frontend/src/app/features/believers/believers-page.scss) 改 flex chain（`:host height:100%` → `.page` flex column → `.results-card` flex:1 → `.vgrid-zone`/viewport flex:1）；shell `.content` padding-bottom 12px 已是全域（沿用報名維護那次）
  - **欄位對齊舊原始碼**：新增 [believer-columns.ts](../frontend/src/app/features/believers/believer-columns.ts)，22 個可見欄 1:1 抽自 [BelieverForm.Designer.cs](../reference/old/Ceremony/BelieverForm.Designer.cs) dgvBelievers（header/width/順序）：員工/堂號/姓名/聯絡電話/寄件城市·區域·地址/文牒城市·區域·地址/往生1·2·3·3-1·5·6/陽上1·2·3·3-1·5·6 + 列尾 ⋮ 操作欄；取代原本 6 欄 RWD 簡表（hide-sm/md/lg）。清單由 plain `<table>` 改 CDK 虛擬捲動 div-grid（沿用全域 `.vgrid-*`；believer 搜尋無 TOP cap，名字如「陳」可能上千筆，虛擬捲動護 DOM）；往生欄底色沿用 `.vgrid-td.dead`
  - **改右鍵選單**：移除每列 inline「編輯/刪除」按鈕，改共用 [ContextMenuService](../frontend/src/app/shared/context-menu/context-menu.service.ts)（右鍵 contextmenu 事件 + 列尾 ⋮ kebab 兩入口），選單「編輯 / 刪除（danger）」；對齊 admins/signups pattern（舊 cmsBelievers 僅「刪除」，編輯走 cell-click，新版合併）。刪除沿用 `ConfirmDialogService`；有報名衝突由 backend `DeleteBelieverHandler` 回 409 verbatim「{name} 已有報名資料，不能刪除！」前端顯示
  - **未做（刻意）**：欄寬持久化 / 多選批次（信眾維護無此需求；完整版見報名維護）
  - **驗證**：`tsc --noEmit` ✅ exit 0；`ng build` ✅ 0 warnings；believers-page chunk ~8 → 20.17 kB（虛擬捲動 + 欄定義 + context menu）；後端未動
  - **Doc 同步**：[visual-design.md 信眾維護頁面](design/visual-design.md)（全段重寫）/ [frontend-design.md](design/frontend-design.md) 實作參考 / [legacy-coverage/believer-form.md](blueprints/legacy-coverage/believer-form.md)（row 7 右鍵 ✅、覆蓋率 47→53%）/ [believer-management.md](blueprints/believer-management.md) 驗收標準（修正 26 欄筆誤 + 勾選）

- [x] **資料備份加「清交易紀錄檔」checkbox（儲存位置延後 Electron）** — Done 2026-05-29
  - **需求**：使用者要「立即備份先跳選儲存位置 + 一個清 log checkbox」。釐清後：選儲存位置**延後 Electron**（browser 無法選伺服器路徑，已記 P3 backlog）；清 log = **SQL Server 交易紀錄檔**，本次實作
  - **後端**（[SqlBackupService.cs](../backend/src/Ceremony.Infrastructure/Backup/SqlBackupService.cs)）：`BackupRequest` 加 `ClearLog`；`BackupResponse` 加 `LogCleared`/`LogBackupFileName`/`LogClearError`。清 log 依 recovery model 安全處理（不破壞還原鏈）：
    - **FULL/BULK_LOGGED** → `BACKUP LOG [db] TO DISK=...{ts}.trn`（正確截斷、保留 .trn）+ `DBCC SHRINKFILE(log,1)`
    - **SIMPLE** → `CHECKPOINT` + `DBCC SHRINKFILE(log,1)`
    - 純函式 `BuildClearLog()` 供單測；清 log 失敗 try/catch 不讓備份 API 失敗（回 `logCleared=false`+原因）
  - **前端**（[backup-page.ts](../frontend/src/app/features/backup/backup-page.ts)）：加 checkbox「備份後清除交易紀錄檔」；勾選時 confirm dialog 加警語（danger）；成功 dialog 顯示清 log 結果（FULL 附 .trn 檔名 / 失敗顯示原因）
  - **Tests**：`BackupSqlTests` +6（SIMPLE/FULL/BULK_LOGGED/Windows 分隔/identifier+log 名跳脫）→ 14；全後端 **243 綠**（148+35+60）
  - **實機驗證（dev real DB）**：dev Ceremony 為 **FULL** recovery → `POST /api/v1/backup {"clearLog":true}` 回 200、`logCleared=true`、產 `*.trn`；`{}` → `logCleared=false`

- [x] **列印資料套入 — 4 項版面精修 + QuestPDF 裁字 bug 修正（這才是「列印資料還沒套入」真因）** — Done 2026-05-29
  - **🐛 關鍵 bug（真因）**：5 個 renderer 用 QuestPDF `.Height()` 把 text box 夾成 RDLC 精確高度，但 QuestPDF 預設 line-height（~1.2–1.5× 字級）**超過**該高度 → QuestPDF **靜默裁切 / 丟棄**文字（不報錯）。結果 Number、所有 label（亡者:/陽上:/地址:/電話:）、phone、prepay、簽名 label 都沒印出（pdftotext 驗證修正前 ~17 欄位只有 4 個渲染）
    - **修正（5 renderer 全改）**：停用 `.Height()` 夾字；VerticalAlign Middle/Bottom 改 translate Y offset 模擬；每個 text span 設 `.LineHeight(1f)`。修正後全欄位正確（pdftotext + pdftoppm 影像雙驗）
  - **完成 4 項**：
    1. **worship2.png 背景嵌入**（WorshipRenderer）：copy 成 `Reporting/Assets/worship2.png` EmbeddedResource，載一次當底層（Top 0.26141 Left 0.42 W 20.04729 H 28.88438 cm FitProportional）；Number 改置中且不再被裁
    2. **Tablet 9 變體座標**（TabletRenderer）：依 `TabletTemplate` 切換；座標權威抽自 9 個 `tmpTablet*.rdlc` XML（含 Tablix→cell→Rectangle 巢狀絕對座標）；`tmpTabletOneOne` Page margin 2cm；DeadName 字級來自 ParaFontSize
    3. **Text 2 變體 + PhotoAddress 垂直地址**（TextRenderer）：依 `TextTemplate` 切換 + DeadName 座標取自 tmpText/tmpTextTwo.rdlc Rectangle2；PhotoAddress 改真 25×605px 垂直地址 PNG（新 `SkiaImageHelpers.VerticalAddress`，1:1 移植 [Library.cs:34-124](../reference/old/Ceremony/Commons/Library.cs#L34-L124)：中文直排、`[a-zA-Z0-9\-\(\)]` 旋轉 90°）；嵌 Top 4.1 Left 25.4 W 0.66 H 16.8 FitProportional
    4. **DataCard 虛線**（DataCardRenderer）：Line2 改真虛線 PNG（新 `SkiaImageHelpers.DashedLine`，先前因 QuestPDF 2026 收回 SkiaSharp Canvas 而用 solid）；實線簽名線 Line1 不變
  - **新 helper**：`Ceremony.Infrastructure/Reporting/SkiaImageHelpers.cs`（VerticalAddress + DashedLine；SkiaSharp 3.119.4 已引用）
  - **字型 bundling 風險**：QuestPDF 與 SkiaSharp 都需標楷體；部署機（Windows / Electron sidecar）必須 bundle TW-Kai / DFKai-SB
  - **Tests**：`RendererSmokeTests.cs` 21 case（DataCard / Receipt / 9 Tablet / 2 Text / 6 Worship / SkiaImageHelpers PNG 全綠）；後端全套 148 unit + 25 infrastructure + 60 integration = **233** 綠
  - **仍 pending**：實機列印驗收（需印表機）/ Worship 6 variant 各自座標 / ±0.05cm CI 量測
  - **Doc 同步**：[printing-reports.md](blueprints/printing-reports.md)（列印資料套入段 + 技術選型表）/ [gotchas.md](gotchas.md)（4 條新陷阱）

- [x] **資料備份 end-to-end — 前端串接 + 後端對齊舊 code** — Done 2026-05-29
  - **後端對齊舊 [MainForm.cs:95-113](../reference/old/Ceremony/MainForm.cs#L95-L113)**（[SqlBackupService.cs](../backend/src/Ceremony.Infrastructure/Backup/SqlBackupService.cs)）：
    - 檔名 `Ceremony-{yyyyMMddHHmmss}.bak` → `{yyyyMMddHHmmssffffff}.bak`（6 位微秒、無前綴）
    - SQL flags `WITH FORMAT, INIT, COMPRESSION` → `WITH NOFORMAT, NOINIT, NAME = N'Ceremony-Full Database Backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10`
    - DB 名稱由開啟連線動態取得（`conn.Database`，非 hardcode `[Ceremony]`）
    - 備份目錄建立改 **best-effort**（try/catch）；路徑用 `JoinForSqlServer()` 依 DB 主機分隔符組（不用 `Path.Combine`，避免 API 在 macOS/Linux 跑時組出 `D:\Backup\/file` 混用分隔符）；仍 config-driven（`Backup:Directory`）
    - `sizeBytes`：API 看得到檔用實檔大小，否則 fallback 查 `msdb.dbo.backupset`（API 與 DB 不同機時 .bak 在 DB 主機）
    - 抽 `internal static BuildBackup()` / `JoinForSqlServer()` pure helper 供單測
  - **Config**：appsettings.json 加 `"Backup": { "Directory": "D:\\Backup\\", "RetentionDays": 30 }`（prod Windows 預設，非 secret）；**dev override**：`appsettings.Development.json` 設 `/var/opt/mssql/data/`（`(local)` Docker Linux MSSQL 可寫，無 `D:\`）；目錄須 SQL Server 服務帳號可寫；**RetentionDays 尚未實作清理服務**（仍靠外部 SQL Agent）
  - **實機驗證（dev real DB）**：login(sa@system.local) → `POST /api/v1/backup` 預設名 + 自訂名皆 **HTTP 200**，回正確路徑 `/var/opt/mssql/data/{yyyyMMddHHmmssffffff}.bak` + sizeBytes≈108MB（msdb backupset）
  - **踩雷**：舊版 `Directory.CreateDirectory("D:\\Backup\\")` 曾在 macOS 建出垃圾資料夾 `src/Ceremony.Api/D:\Backup\`，其反斜線名稱使 MSBuild `**/*.resx` glob 列舉失敗（`MSB3552`）→ build 壞；已刪並改 best-effort（見 [gotchas.md](gotchas.md)）
  - **Tests**：新 test project `Ceremony.Infrastructure.Tests` 的 `BackupSqlTests` 8 case（檔名格式 / 自訂名 / SQL flags verbatim / 識別子與路徑跳脫 / `JoinForSqlServer` Windows+Unix 分隔符無 `\/`）；加入 Ceremony.slnx
  - **Frontend（全新）**：icon `database`、`core/api/backup/`（BackupApi.run + models）、nav item `{ /backup, 資料備份, database }`（位於載入預繳與法會類型之間）、route `/backup`、`features/backup/backup-page.ts`（ConfirmDialog 確認 → run → 成功 dialog 顯示 fileName/fullPath/size，錯誤顯示後端 verbatim 中文）；`ConfirmDialogConfig` 加 `hideCancel?` 單 OK 結果 dialog
  - **Doc 同步**：[legacy-coverage/main-form.md](blueprints/legacy-coverage/main-form.md)（backup row end-to-end ✅）/ [auth-and-admin.md](blueprints/auth-and-admin.md)（驗收標準勾選）/ [api-design.md](design/api-design.md)（路徑改 `/backup` + 檔名/flags/動態 DB 名）/ [infrastructure.md](design/infrastructure.md)（Backup config）/ [frontend-design.md](design/frontend-design.md) + [visual-design.md](design/visual-design.md)（nav + 結果 dialog）

- [x] **管理者維護加 row 右鍵 + 編輯 / 刪除 + 對應 backend endpoints** — Done 2026-05-28
  - **動機**：用戶要求清單按右鍵要有編輯跟刪除（同 signups 互動 pattern）
  - **舊系統行為**（[AdminsForm.cs:124-158](reference/old/Ceremony/AdminsForm.cs#L124-L158)）：右鍵只有「刪除」；編輯是 cell click 載入 form。username 編輯時 disabled、軟刪除（IsEnabled=0）
  - **新版改善**：右鍵 menu 兼具「編輯」+「刪除」；編輯沿用 overlay shell；密碼編輯時選填（留空=不變更）
  - **Backend 新增 2 endpoint**：
    - `PUT /api/v1/admins/{id}` — 更新 name + 選擇性 password；username immutable（對齊舊 [`txtUsername.Enabled = false`](reference/old/Ceremony/AdminsForm.cs#L84)）
    - `DELETE /api/v1/admins/{id}` — 軟刪除（`IsEnabled = 0`）對齊舊行為
    - 新檔：`UpdateAdminHandler` / `DeleteAdminHandler` + `UpdateAdminRequest` contract
    - 擴充 `IAdminRepository`：`UpdateAsync(id, password?, name)` / `SoftDeleteAsync(id)` / `GetByIdAsync(id)`
    - 註冊 DI + 沿用 `ExceptionMiddleware` `_NOT_FOUND` 後綴 → 404
    - 驗證：`dotnet build` ✅ 0 warnings；148 unit + 60 integration 全綠
  - **Frontend**：
    - `AdminApi.update(id, body)` / `remove(id)` + `UpdateAdminRequest` model
    - [admin-edit-form](../frontend/src/app/features/admins/admin-edit-form.component.ts) 支援 edit mode：
      - `admin: AdminListItem | null` input；signal effect 切 mode
      - 編輯模式 → username `disable()`、password validators 改 optional（minLength 4 仍 enforced 但 required 拔掉）
      - placeholder「留空表示不變更」提示
    - [admins-page](../frontend/src/app/features/admins/admins-page.ts) 加 row 右鍵 + kebab button：
      - 沿用 [ContextMenuService](../frontend/src/app/shared/context-menu/context-menu.service.ts)（reuse signups pattern）
      - 2 menu items：編輯 / 刪除（danger）
      - 刪除走 [ConfirmDialogService](../frontend/src/app/shared/confirm-dialog/confirm-dialog.service.ts) 取代 native confirm
    - 驗證：`tsc --noEmit` ✅；`ng build` ✅ 0 warnings；admins-page chunk 7.9 → 11.1 kB
  - **未測**：backend dev server 仍跑舊版 DLL（dotnet run 不 auto-reload），需重啟後 PUT / DELETE 才會生效；前端 HMR 已抓到新 code，重整瀏覽器即可

- [x] **全系統 create/edit form 統一改 Full-Screen Overlay** — Done 2026-05-28
  - **動機**：4 個 CRUD feature 原本 4 種不同 pattern（signups route / believers side sheet / categories split panel / admins inline card），不一致；報名 form 25 欄 + picker 撞 sheet 560px；route 切換造成列表 destroy + 重打 API
  - **共用元件**：
    - 全域 `.overlay-*` SCSS primitive（[styles.scss](../frontend/src/styles.scss)）— backdrop / panel / header / body / actions / close-btn；panel **content-adaptive**：`min-width: min(420px, 92vw); max-width: 92vw; max-height: 92vh`，小 form 縮成小窗、大 form 自動撐大
    - `<app-form-overlay>` shared component（[shared/form-overlay/form-overlay.component.ts](../frontend/src/app/shared/form-overlay/form-overlay.component.ts)） — inputs `title` / `dirty`，output `close`；ESC + backdrop + × button 三路皆觸發；dirty 時走 `ConfirmDialogService` 確認再關
    - 全域 `@keyframes fadeIn` / `pop` 動畫 keyframes 抽到 styles.scss（原本只在 confirm-dialog 內部）
  - **4 feature 全部遷移**：每個 feature 抽出 `*-edit-form` standalone component（含 form / API call / dirtyChange emit / submit() 公開方法），list page 用 `<app-form-overlay>` 包：
    - **Signups**：抽 [signup-edit-form.component](../frontend/src/app/features/signups/signup-edit-form.component.ts)；list page 加 `editOverlay` signal + 3 entry points（新增報名 / 修改報名 / 右鍵代入新增 + 修改資料）；signup-edit-page route 改 thin wrapper 保留 deep link
    - **Believers**：抽 [believer-edit-form.component](../frontend/src/app/features/believers/believer-edit-form.component.ts)；移除 `.sheet-*` 用法；刪除走 `ConfirmDialogService` 取代 native `confirm()`
    - **Categories**：抽 [category-edit-form.component](../frontend/src/app/features/categories/category-edit-form.component.ts)；移除右側 panel split layout；3 個 entry（新增根 / 新增子 / 編輯）+ 刪除確認
    - **Admins**：抽 [admin-edit-form.component](../frontend/src/app/features/admins/admin-edit-form.component.ts)；移除 inline expand 卡片；密碼 mismatch 驗證保留
  - **文件規範**：
    - [frontend-design.md「CRUD 頁面排版模式」段](design/frontend-design.md#crud-頁面排版模式2026-05-28e-全系統統一改-form-overlay) 全段重寫，列出 4 feature 對齊、共用 shell API、deprecated pattern 清單
    - [visual-design.md「Form Overlay」段](design/visual-design.md#form-overlay編輯彈窗2026-05-28e-取代-side-sheet-成為-createedit-唯一-pattern) 新增 spec；舊「Side Sheet」段加 deprecated 標記
  - **保留**：`/signups/new`、`/signups/:id/edit` route 作 deep link fallback（重整或外部連結進入仍能用）；`signup-search-state` + `markStale` 邏輯沿用（list 用 overlay 後其實不再需要 markStale，但 route fallback 仍會用）
  - **驗證**：每 step 都 `tsc + ng build` 通過；最終 initial 312.86 kB、signup-list-page 108.5 kB、signup-edit-page 3.1 kB（從 20 kB 大幅縮減）、believers 17.7 kB、categories 9.7 kB、admins 7.9 kB
  - **背後資料**：backend 完全沒動，148 unit + 60 integration 持平

- [x] **搜尋功能對齊舊系統 LoadSearchSignups + bug 修正** — Done 2026-05-28
  - **Backend bug fix**（[SignupRepository.cs](../backend/src/Ceremony.Infrastructure/Repositories/SignupRepository.cs)）：
    - `SignupType = -1` 視為「全部」不過濾（對齊舊 [SignupForm.cs:828](../reference/old/Ceremony/SignupForm.cs#L828) `(int)dlSearchSignupType.SelectedValue != -1`）；之前後端會送 `WHERE SignupType = -1` → 永遠 0 筆 ❌
    - `Number = 0` 視為「無篩選」（對齊舊 [SignupForm.cs:829](../reference/old/Ceremony/SignupForm.cs#L829) `nudSearchNumber.Text != "0" && != ""`）
    - `SearchByNumberRangeAsync` 同步加 -1 處理
  - **Frontend 對齊舊邏輯**（[signup-list-page.ts](../frontend/src/app/features/signups/signup-list-page.ts)）：
    - 「啟用」label → 「範圍」（舊 [Designer.cs cbIsScope.Text](../reference/old/Ceremony/SignupForm.Designer.cs) = "範圍"；只控年份 `>=` vs `==`）
    - 預設 `year = null`（舊 txtSearchYear 起始空白），不再自動填當年
    - 預設 `scopeName = false`（4 個 scope checkbox 全部 unchecked）
    - **不自動執行搜尋** — `ngOnInit` 改只 `loadCategories()`；對齊舊 SignupForm constructor 沒呼叫 `LoadSearchSignups()`
    - **scope checkbox 連動 key textbox**：當 4 個 scope 全部 unchecked → key 控件 `disable() + setValue('')`；任一勾選 → `enable()`（對齊舊 [SignupForm.cs:730-780](../reference/old/Ceremony/SignupForm.cs#L730-L780) `cbSearchName_CheckedChanged` + `EnabledSearchKey`）
    - 用 `valueChanges + takeUntilDestroyed` 訂閱 4 個 scope 控件值
    - **初始空狀態文案**：「請設定搜尋條件後點「搜尋」」（hasSearched signal）；搜過才顯示「無資料，請重新搜尋！」
  - **驗證**：backend dotnet build ✅；148 unit + 60 integration 全綠；frontend tsc + ng build ✅ 0 warnings

- [x] **報名維護清單三項微調：單一水平 scroll、表格填滿視窗、底色欄位隔線加深** — Done 2026-05-28
  - **單一水平 scroll**：
    - 拆掉外層 `.vgrid-scroll-wrap` 的 `overflow-x: auto`（之前 viewport 內 + 外層各 1 條 h-scroll，共 2 條）
    - 改成 cdk-virtual-scroll-viewport 本身的 `cdk-virtual-scrollable` `overflow: auto` 同時負責 h + v scroll（只剩 1 條 h + 1 條 v）
    - header 移到上方獨立的 `.vgrid-header-clip { overflow: hidden }`，內層 `.vgrid-header` 設 `[style.width.px]=totalGridWidth`
    - viewport 滾動 → `(scroll)` 事件 → `headerInner.style.transform = translateX(-scrollLeft)` 同步 header 水平位移
    - ViewChild 抓 `CdkVirtualScrollViewport` + header 元素以驅動 sync
  - **表格高度填滿視窗（距底 12px）**：
    - shell `.content` `padding-bottom` 從 16px → 12px（precision 對齊使用者要求；其他 padding 不變）
    - signup-list-page 改 flex chain：`:host { height: 100% }` → `.page { display: flex; flex-direction: column; height: 100% }` → `.results-card { flex: 1; min-height: 0; display: flex; flex-direction: column }` → `.vgrid-zone { flex: 1; min-height: 0 }` → viewport `flex: 1`
    - 移除 viewport hard-coded `height: 600px`；現由 flex 自動填滿剩餘空間
  - **底色欄位隔線加深**：`.vgrid-td.dead { border-right-color: var(--c-text-disabled) }` (#B3AC9C，比原 `--c-border-soft` #E8E2D3 深 30%；在 `--c-dead-name-bg` #EFDCC4 橙底上對比 ≥ AA)；header `.vgrid-th` 也改用 `--c-border`（深一階）
  - **驗證**：`tsc --noEmit` ✅；`ng build` ✅ 0 warnings；signup-list-page chunk 103 → 104 kB（極小增量）

- [x] **報名維護 — virtual scroll + 欄寬持久化 + cbShowAll 持久化 shipped** — Done 2026-05-28
  - **virtual scroll**：把 `<table>` 重寫成 CDK Virtual Scroll + div-grid
    - 引入 `@angular/cdk/scrolling` `ScrollingModule`
    - 列固定 `itemSize=26`，viewport 高 600px；只渲染可視 ~25 列（資料量再多也維持輕量 DOM）
    - 用 div-grid（`display: grid; grid-template-columns`）對齊各欄；保留 `role="table/row/cell"` 確保 a11y
    - 取捨：失去 `<table>` 結構但換來 virtual scroll；舊有 sticky header / 選取背景 / 往生欄底色全保留
  - **欄寬持久化**（localStorage `ceremony.signupList.colWidths`）：
    - 每欄抽出 `SignupColumnDef`（id / label / width / toggleOnly / cellClass / accessor / resizable）放於 [signup-columns.ts](../frontend/src/app/features/signups/signup-columns.ts)
    - signal `columnWidths: Record<string, number>` + effect 自動 sync localStorage
    - 每欄 header 右緣 6px `.vgrid-resize` handle，pointer-drag 即時調整；clamp 32–600px
    - 「重設欄寬」按鈕（results-header）→ `columnWidths.set({})` 回預設
    - reload 後沿用上次寬度
  - **cbShowAll 持久化**（localStorage `ceremony.signupList.showAll`）：
    - signal `showAll` 從 localStorage 初始化；effect 自動 sync；reload 沿用上次狀態
  - **共用樣式抽到全域** [styles.scss](../frontend/src/styles.scss)：
    - `.vgrid-scroll-wrap / .vgrid-stack / .vgrid-header / .vgrid-th / .vgrid-row / .vgrid-td / .vgrid-resize / .vgrid-viewport` — 整套 virtual grid 樣式可給未來其他 list page 共用
    - 配合 `.dense-controls / .pane / .data-table.dense / .kebab-btn`，全域 reusable primitive 共 9 組
  - **共用工具抽出**：[shared/util/avoid-four.ts](../frontend/src/app/shared/util/avoid-four.ts) `formatAvoidFour(n)`（pipe 內部改 delegate），讓 column accessor 可重用避4 邏輯
  - **驗證**：`tsc --noEmit` ✅；`ng build` ✅ 0 warnings；signup-list-page chunk 83 kB → 103 kB（virtual scroll + column defs 額外 +20 kB）；initial 291 kB → 310 kB（含 ScrollingModule）
  - **規格同步**：[visual-design.md DataGrid 實作段](design/visual-design.md#datagrid-實作2026-05-28d-virtual-scroll--欄寬持久化) 補完整實作說明 + 為何不用 `<table>` 的 trade-off

- [x] **報名維護 toolbar + 清單欄位緊湊版對齊舊系統** — Done 2026-05-28
  - **動機**：先前 ship 的 toolbar 是堆疊式（filter card / batch card / results 三層）+ 11 欄精簡清單，使用者反映「太佔空間 / 欄位太少」
  - **toolbar 改 3-panel 並排**（[search-pane 615px] + [print-pane 203px] + [action-pane 126px] 對齊舊 [SignupForm.Designer.cs:336-587](../reference/old/Ceremony/SignupForm.Designer.cs#L336-L587) 三 panel）：
    - **搜尋 pane** 3 列 6 欄 dense grid：Row1 ☑啟用/年份/scope4 連勾、Row2 ☑顯完整/法會/關鍵字/☑固定編號、Row3 類型/編號/匯出 Excel；右側「搜尋」按鈕縱跨 3 列（對齊舊 btnSearch 75×99）
    - **列印 pane** 2×3 grid：Row1 起編號~迄編號、Row2 reportType；右側「列印」按鈕縱跨 2 列（對齊舊 btnPrint 75×63）
    - **動作 pane** 縱向 stack：「+ 新增報名」「✎ 修改報名」（後者僅單選啟用，對應舊 btnEdit）
    - 控件高度統一 `--control-height` (28px)、font 12px、row gap 4px — 整條 toolbar ~110px 高
  - **清單欄位擴成 27 預設 / 32 含完整**（對齊舊 cbShowAll 邏輯）：
    - 預設 27：年份 / 法會 / 類型 / 編號 / 姓名 / 備註 / 往生 1,2,3,3-1,5 / 陽上 1,2,3,3-1,5 / 預繳年份 / 預繳法會 / 聯絡電話 / 寄件城市,區域,地址 / 文牒城市,區域,地址 / 編輯者 / 編輯日期
    - 顯完整 +5：費用 / 員工 / 堂號 / 往生6 / 陽上6（對齊 [SignupForm.cs:782-797](../reference/old/Ceremony/SignupForm.cs#L782-L797)）
    - 表頭 sticky / `width: max-content` / row 高 ≈ 26px (`padding 4px 6px`) / font 12px
    - 往生欄位背景 `--c-dead-name-bg` (#EFDCC4)；選取列覆蓋層 `--c-row-selected` (#F5E5DC) + `color-mix` 處理交集
  - **共用樣式抽到 [styles.scss](../frontend/src/styles.scss) 全域**（避免 SCSS budget 撞 4kB）：
    - `.dense-controls` — 統一 input/select 28px 高、`.lbl` 文字標、`.chk` checkbox
    - `.pane` — 緊湊式 fieldset 樣式
    - `.data-table.dense` — sticky thead、dead-cell 背景、selected row 規則、`color-mix` 交集
    - `.kebab-btn` — row 列尾 ⋮ 按鈕
  - **驗證**：`tsc --noEmit` ✅；`ng build` ✅ 0 warnings；signup-list-page chunk 83 kB；signup-list-page.scss 縮到 ~3.0 kB
  - **規格同步**：[visual-design.md 報名維護頁面](design/visual-design.md#報名維護頁面signups2026-05-28c-緊湊版對齊舊-signupform-三-panel) 全段重寫 + 欄位清單與表頭規則

- [x] **bug fix：SignupListItem 加 BelieverId 欄位，「代入新增」才能正確預填 form** — Done 2026-05-28
  - **問題**：先前 ship 的代入新增流程把 `?fromSignupId=` query 帶過去後，edit page 撈 signup 但拿不到 `believerId`（後端 DTO 沒有此欄位），導致表單卡在 `Validators.required('believerId')`
  - **修補**：
    - backend `SignupListItem` record 加 `BelieverId: Guid?` 欄位（位於 Employee 後、Name 前）
    - `SignupRepository` SearchAsync / GetByIdAsync / SearchByNumberRangeAsync 三條 SQL `SELECT` 加 `BelieverID`
    - inline mapper + `MapRow` 兩處補映射（`d["BelieverID"] as Guid?`）
    - 2 個 unit test mock 補參數（`CreateSignupHandlerTests` × 2、`BatchReportHandlerTests` × 1）
    - frontend `SignupListItem` interface 加 `believerId: string | null`
    - `signup-edit-page` `prefillFromSignup`：只帶信眾相關欄位（**不**含 year/ceremony/type，使用者要重選），`applyItem`（edit mode）也補 believerId
  - **驗證**：backend dotnet build 0 warnings；148 unit + 60 integration 全綠；frontend tsc + ng build 0 warnings

- [x] **報名維護 grid 右鍵 + 列印 UI 對齊舊系統 shipped** — Done 2026-05-28
  - **共用元件**：
    - `<app-context-menu>` ([shared/context-menu/](../frontend/src/app/shared/context-menu/)) — CDK Overlay-based、座標/element 兩種 origin、鍵盤導航 (↑↓Enter Esc)、`enabledWhen` 回傳 `{enabled, reason}` 自動 disable + tooltip
    - `<app-confirm-dialog>` ([shared/confirm-dialog/](../frontend/src/app/shared/confirm-dialog/)) — modal dialog 取代 `confirm()`；支援 danger 樣式；service-based promise API
    - Icon 庫補 6 個：`pencil / trash / history / file-plus / more / close`
    - styles.scss 加 `@import '@angular/cdk/overlay-prebuilt.css'`
  - **[signup-list-page](../frontend/src/app/features/signups/signup-list-page.ts) 改造**：
    - 列首 checkbox + header tri-state（all / partial / none，indeterminate 屬性手動同步）
    - 9 項 context menu：代入新增 / 修改 / 列印 5 種 / 刪除 / 瀏覽歷程（對齊 cmsSignups Designer.cs:236-313）
    - 「列印普桌」grey-out 規則：signupType filter ≠ 4 → disable + reason「僅普桌類型 (4) 可列印」
    - 右鍵（contextmenu event）+ 列尾 ⋮ kebab button + 上方「對選取項目」bulk button 三入口
    - 多筆列印走 min..max 區間 + 含非選取 warning dialog；單筆走 single endpoint
    - 刪除：danger confirm dialog（單筆顯示完整資訊；多筆顯示「N 筆」）
    - 批次列印獨立 panel（起 / 迄編號 + reportType）接 `POST /reports/batch`，沿用搜尋區 filter
    - 「代入新增」navigate `/signups/new?fromSignupId=:id`
  - **[signup-edit-page](../frontend/src/app/features/signups/signup-edit-page.ts) 補 query 預填**：讀 `?fromSignupId=` query 從現有 signup 撈出資料填入表單（不帶 number / year，使用者從 step1 重選）
  - **驗證**：`tsc --noEmit` ✅ exit 0；`ng build` ✅ 0 warnings；signup-list-page chunk 14kB → 77kB（含 CDK Overlay + 兩個 shared 元件）；initial 282kB → 291kB
  - **規格已記錄**：[blueprints/signup-management.md 右鍵段](blueprints/signup-management.md#grid-context-menucmssignups-等價新版重現) / [visual-design.md 報名維護頁面](design/visual-design.md#報名維護頁面signups2026-05-28-補右鍵--列印-ui-規格) / [frontend-design.md Grid Context Menu Pattern](design/frontend-design.md#grid-context-menu-pattern2026-05-28-補規格)

- [x] **Sidecar 部署架構決策**：Electron + .NET self-contained API 打成同一 .exe；DB 集中、認證走方案 C（純文字 JSON config）— Decided 2026-05-28
  - 取代原「server-side API + thin client」規劃；IT 維護門檻最低
  - Doc 同步：
    - [infrastructure.md 部署型態](design/infrastructure.md#部署型態2026-05-28-改為-sidecar-架構) — 全段重寫 + 環境變數 + 部署單元
    - [frontend-design.md Sidecar 部署模型](design/frontend-design.md#sidecar-部署模型2026-05-28-決策) — `electron/` 目錄補 `sidecar.ts` / `config.ts` / `ipc/setup.ts`
    - [security.md Sidecar 模式 DB 認證決策](design/security.md#sidecar-模式-db-認證決策2026-05-28) — 三方案對照 + 風險緩解（最小權限 DB 帳號 / LAN-only / 升級路徑保留）
    - status.md P3 backlog「Electron 包裝」展開實作項目 + 前置條件 + 估時

- [x] **Nav 命名：「報名查詢」→「報名維護」**（與「信眾維護」/「法會類型」一致；該頁同時含編輯/刪除/匯出，不只查詢）— Done 2026-05-28
  - 改動：[shell-layout](../frontend/src/app/core/layout/shell-layout/shell-layout.ts) sidebar、[dashboard-page](../frontend/src/app/features/dashboard/dashboard-page.ts) tile、[app.routes](../frontend/src/app/app.routes.ts) title + breadcrumb、[signup-list-page.html](../frontend/src/app/features/signups/signup-list-page.html) h1、[reports-preview-page.html](../frontend/src/app/features/reports/reports-preview-page.html) 返回連結
  - Doc 同步：[visual-design Nav 中文標籤對照](design/visual-design.md#nav-中文標籤對照2026-05-28-命名決策) + [frontend-design 側邊選單 active 規則](design/frontend-design.md#側邊選單-active-規則)

- [x] **信眾維護頁重新設計：single-column + side sheet 模式 + 全面 RWD（5 個斷點）+ 共用 sheet/empty-state 樣式抽到全域** — Done 2026-05-28
  - 廢除舊「左列表 + 右編輯欄」split-view，改為「single-column + 右側滑入 sheet」結構（[visual-design 信眾維護頁面](design/visual-design.md#信眾維護頁面believers2026-05-28-重新設計)）
  - RWD 5 斷點：1200/1000/700/600px，依寬度自動隱欄、堂號塞入姓名下、sheet 在 mobile 滿版、表單 2→1 欄、名單 3→2 欄
  - **新共用樣式**（[styles.scss](../frontend/src/styles.scss)）— 抽出 reusable primitive：
    - `.sheet-*`：抽屜元件（backdrop / sheet / header / form / body / actions / close-btn）+ fadeIn / slideIn 動畫 keyframes
    - `.empty-state` / `.empty-illustration` / `.empty-title` / `.empty-hint`（也讓 reports preview 共用）
    - `.hide-sm` / `.hide-md` / `.hide-lg` / `.show-md` 響應式 helper class
  - **新 doc 段**：[frontend-design CRUD 頁面排版模式](design/frontend-design.md#crud-頁面排版模式2026-05-28-標準化) + [響應式策略](design/frontend-design.md#響應式策略rwd) + [visual-design Side Sheet 規格](design/visual-design.md#side-sheet編輯抽屜2026-05-28-新增)（未來新增 CRUD 頁面照此模式）
  - **驗證**：`npm run build` ✅ 0 warning（信眾頁 SCSS 抽到全域後從 4.79kB 降到 ~3.0kB，未撞 4kB budget）

- [x] **前端 UI 打磨：SVG icon component、移除介面英文 form 名、列印預覽頁重新設計、sidebar active fix、API port 5050** — Done 2026-05-28
  - **API port 改 5050**：[backend launchSettings.json](../backend/src/Ceremony.Api/Properties/launchSettings.json)、[Ceremony.Api.http](../backend/src/Ceremony.Api/Ceremony.Api.http)、[frontend environment.ts](../frontend/src/environments/environment.ts) 同步從 `5084 → 5050`
  - **Sidebar active route fix**：在 `/signups/new` 不再誤亮「報名查詢」 — `NavItem` 加 `exact?: boolean` flag；`/signups` + `/signups/new` 開 exact，其他保持 prefix 比對（[frontend-design.md 側邊選單 active 規則](design/frontend-design.md#側邊選單-active-規則)）
  - **介面去英文**：sidebar / dashboard 不再顯示 `BelieverForm` / `SignupForm` 等英文 form 名（[visual-design.md UI 文字 vs 程式識別](design/visual-design.md#ui-文字-vs-程式識別2026-05-28-決策)）
  - **統一 icon 系統**：新增 [shared/icon/icon.component.ts](../frontend/src/app/shared/icon/icon.component.ts) — inline SVG / 24×24 / currentColor / `<app-icon [name]="..." [size]="20" />`；取代之前混用 emoji + Unicode 造成的大小不一；目前 8 個：`believer/plus/search/download/category/printer/settings/home`
  - **Dashboard 入口磚**改成 icon + label，移除英文小字
  - **列印預覽頁完全重新設計**（[visual-design.md 列印預覽頁面](design/visual-design.md#列印預覽頁面reportspreview2026-05-28-重新設計)、[frontend-design.md 列印預覽 / 匯出](design/frontend-design.md#列印預覽--匯出2026-05-28-重新設計)）
    - 從「左 320px 表單 + 右滿版預覽」改成**垂直堆疊**：上方 tab 切單筆 / 批次 + 緊湊水平表單，下方滿寬 PDF iframe
    - 表單列：水平 flex + 各欄 `min-width`，批次模式允許 wrap；submit 按鈕固定在最右
    - 預覽工具列三個按鈕：**新分頁開啟** / **下載** / **關閉**（關閉清掉 blob URL 回空狀態）
    - 空狀態：📄 + 「尚未產生 PDF」+ 提示文字
  - **新增 gotcha 紀錄**：CSS Grid `1fr` 被 iframe / nowrap 撐爆 → 用 `minmax(0, 1fr)` + `min-width: 0`；position: sticky + 100vh 造成「覆蓋」視覺（[gotchas.md](gotchas.md)）
  - **驗證**：`npm run build` ✅ 0 warning；TS 全綠

- [x] **Angular 前端 — 9 條 feature 路由全部串接完成（取代 PlaceholderPage）+ HTTP 基礎建設 + 共用樣式** — Done 2026-05-28
  - **HTTP 基礎建設**：
    - [environment.ts / environment.prod.ts](../frontend/src/environments/) — dev base URL `http://localhost:5050/api/v1`、prod `/api/v1`
    - [core/http/api-error.ts](../frontend/src/app/core/http/api-error.ts) — `ApiError` typed class，把 backend 的 `{errorCode, message, traceId}` payload 包裝為可讀錯誤；含 NETWORK_ERROR 路徑
    - [core/http/auth.interceptor.ts](../frontend/src/app/core/http/auth.interceptor.ts) — 對 `apiBaseUrl` 開頭 request 自動注入 `Authorization: Bearer`；遇 401 自動 `clearSession + /login` redirect（login endpoint 例外）
  - **AuthStore 真實串接**（[auth.store.ts](../frontend/src/app/core/auth/auth.store.ts)）：
    - `login` 改打 `POST /api/v1/auth/login`，model 對齊 backend `LoginRequest { username, password }` + `LoginResponse { token, user{id, username, name} }`
    - 新增 localStorage 持久化（key `ceremony.auth.v1`），reload 保留 session
    - `logout` 先打 `POST /api/v1/auth/logout`（token 撤銷），catch 後做本地清除（避免已過期 token 卡住）
    - 新增 `clearSession` method 給 interceptor 401 路徑使用
  - **typed API service 層** [core/api/](../frontend/src/app/core/api/)（依 backend Application contract 1:1 映射）：
    - `signups` (search / get / logs / create / update / delete / export-excel)
    - `believers` (search / get / create / update / delete)
    - `categories` (list / create / update / delete)
    - `admins` (list / create)
    - `prepay` (load)
    - `reports` (single 5 + batch；均 `responseType: 'blob'`，自動從 `Content-Disposition` 抽 filename)
  - **9 條 feature 路由全部串接**（取代 `PlaceholderPage`）：
    - `/login` → [LoginPage](../frontend/src/app/features/login/login-page.ts) 改用 `username` 欄位、顯示 backend verbatim 中文錯誤
    - `/categories` → [CategoriesPage](../frontend/src/app/features/categories/) — 兩層樹 + create-root/create-child/edit/delete
    - `/admins` → [AdminsPage](../frontend/src/app/features/admins/) — list table + create form 含確認密碼比對
    - `/believers` → [BelieversPage](../frontend/src/app/features/believers/) — 5 欄搜尋 + 右側編輯 pane + 6 元素名單（往生格底色 #EFDCC4）
    - `/signups` → [SignupListPage](../frontend/src/app/features/signups/signup-list-page.ts) — 11 個搜尋條件對齊舊 PredicateBuilder + Excel 匯出 + 編輯/歷程/刪除 action
    - `/signups/new` + `/signups/:id/edit` → [SignupEditPage](../frontend/src/app/features/signups/signup-edit-page.ts) 單元件雙用（route param 區分 mode）+ 信眾搜尋 modal picker
    - `/signups/:id/logs` → [SignupLogsPage](../frontend/src/app/features/signups/signup-logs-page.ts) — log card list
    - `/prepay` → [PrepayPage](../frontend/src/app/features/prepay/) — 5 個下拉 + 6 個分組 + KPI result + filled gaps
    - `/reports/preview` + `/reports/preview/:type` → [ReportsPreviewPage](../frontend/src/app/features/reports/) — 單筆 + 批次兩 form + `<iframe>` 嵌 PDF blob + 下載
  - **共用元件**：
    - [shared/pipes/avoid-four.pipe.ts](../frontend/src/app/shared/pipes/avoid-four.pipe.ts) — `4 → 3-1` 顯示 pipe
    - [shared/util/categories.ts](../frontend/src/app/shared/util/categories.ts) — `flattenCategories(tree)` 轉 dropdown
    - [shared/util/signup-type.ts](../frontend/src/app/shared/util/signup-type.ts) — 5 種報名類型常數
    - [shared/util/prepay-groups.ts](../frontend/src/app/shared/util/prepay-groups.ts) — 6 個分組常數
    - [shared/util/taiwan-year.ts](../frontend/src/app/shared/util/taiwan-year.ts) — `currentTaiwanYear()` helper
  - **全域樣式擴充**（[styles.scss](../frontend/src/styles.scss)）：新增 `.btn` / `.btn-primary` / `.btn-danger` / `.btn-sm` / `.alert` / `.hint` / `.data-table` / `.field` / `.card` / `.toolbar` utility classes（避免每頁 SCSS 撞 4kB budget）
  - **ShellLayout 側欄**：新增「列印預覽」入口
  - **依賴新增**：`@angular/animations` ^21.1.0（補上 `provideAnimationsAsync` 缺的 peer）
  - **驗證**：
    - `npx tsc -p tsconfig.app.json --noEmit` ✅ exit 0
    - `npm run build` ✅ 282.80 kB initial / 0 warnings；9 個 lazy chunk（每 feature 一個）
    - SCSS budget 全綠（最大 signup-edit-page 4.0 kB 內）
  - **已知 TODO（後續迭代）**：
    - signup edit 模式目前不重打 `/believers/:id` 取出完整 belief 資料；用 SignupListItem 投影回填，足夠顯示但不可變更
    - reports preview 用瀏覽器內建 `<iframe>` 直接渲染 PDF；PDF.js 套件升級可在後續加入註解/縮放需求時引入
    - 無 unsavedChangesGuard（signup edit 離開不警告）
    - 列表沒做分頁/虛擬滾動；現有 TOP 200 limit 已足
    - Material 元件目前 0 個（純自製 CSS）；如有 mat-table / mat-dialog 需求再導入
  - **進度看板**：前端 placeholder 9 → **0**；feature page shipped 0 → **9**（含登入登出整個 auth flow 全打通）

- [x] **`POST /api/v1/auth/logout` shipped — JWT 黑名單 (jti + TTL=剩餘壽命) + 7 unit + 4 integration tests** — Done 2026-05-27
  - **新 endpoint**：`POST /api/v1/auth/logout`（新需求；舊 WinForms close form 無 server 介入）
    - Request：空 body；token 由 `Authorization: Bearer` header 提供
    - Response：`{ "ok": true }`；後續同 token 請求 401
    - `[Authorize]` 保護；未帶 token / 已撤銷 token → 401
  - **新元件**：
    - `IJwtBlacklist` / `MemoryJwtBlacklist` — IMemoryCache 實作，與既有 `LoginFailureTracker` 同模式；前綴 `jwt-blacklist:`；空 jti 或 ttl ≤ 0 為 no-op
    - `LogoutHandler.Handle(ClaimsPrincipal)` — 從 jti + exp claims 讀取，TTL = exp - now（過期則跳過避免無謂寫入）；exp 缺失 fallback 30 分鐘
    - `JwtBearerEvents.OnTokenValidated` 攔截每筆請求查黑名單，命中 → `ctx.Fail("Token revoked")` → 401
  - **JWT 結構未動**：`JwtTokenService.Issue` 早就含 `jti` claim（隨機 Guid），這次只是利用它
  - **設計取捨**：
    - 黑名單儲存單機 `IMemoryCache`（多 instance 部署後再換 Redis）
    - 撤銷粒度：per-jti（單 token），不影響該使用者其他裝置
    - process 重啟：黑名單清空 → 已撤銷但未到期 token 暫恢復可用（window ≤ token 剩餘壽命，可接受）
    - 「全部裝置登出」不支援（如需要再加 `/logout-all` 黑名單整個 sub）
  - **Tests +11**（總 148 unit + 60 integration = **208**）：
    - `LogoutHandlerTests` 4 case (missing jti → no-op / expired token → no-op / valid token TTL ≈ remaining lifetime / missing exp → 30 min fallback)
    - `MemoryJwtBlacklistTests` 3 case (basic revoke/check / empty jti not stored / zero/negative ttl no-op)
    - Integration +4: 401 without token / **login → call /admins 200 → logout → same token /admins 401** end-to-end / idempotent logout / **two parallel sessions: logout t1 doesn't affect t2** (verify different jti per login)
  - **進度看板**：endpoints 27 → **28 shipped**；tests 197 → **208**
  - **Secret 驗證**：`grep` 仍 0 命中 ✅

- [x] **批次列印 `POST /api/v1/reports/batch` shipped — PdfSharp 6.2.4 合併 + ReportModelBuilders 共用層 + 6 unit + 5 integration tests** — Done 2026-05-27
  - **新 endpoint**：`POST /api/v1/reports/batch`（SignupForm.cs:447-653 + :1698-1722）
    - Request：`{ reportType, numberStart, numberEnd, year?, yearGte?, ceremonyCategoryId?, signupType? }`
    - 對齊舊 nudStart/nudEnd + txtSearchYear + cbIsScope + dlSearchCeremony + dlSearchSignupType
    - Response：合併後 PDF + `X-Signup-Count` header + `Content-Disposition: filename="batch-<type>-<start>-<end>.pdf"`
  - **新 Repository**：`SignupRepository.SearchByNumberRangeAsync(SignupRangeQuery)` 用 Dapper 動態組 WHERE；ORDER BY Number；走既有 `dbo.SignupView`
  - **新 PDF 合併**：`IPdfMerger` (Application) + `PdfSharpMerger` (Infrastructure)；PdfSharp 6.2.4 cross-platform 移植自舊 .NET Framework 的 CombinePDFs，逐頁 `AddPage` 邏輯不變
  - **新共用層** `ReportModelBuilders`（internal static）：5 個 `Build<Type>Model(SignupListItem)` helper；同步重構 5 個單筆 handler (`DataCard / Receipt / Tablet / Text / Worship`) 改用此 helper，消除 model 建構重複；avoid4 / hallName split / address join 仍走既有 `SignupReportContext`
  - **行為亮點**：
    - **Worship 防呆**：reportType=worship 強制 `SignupType=4` filter（即使呼叫端傳其他值）— 比舊系統嚴格（舊系統會崩潰）
    - **reportType 大小寫不敏感 + trim**（`"  TABLET "` → `tablet`）
    - **range 驗證 verbatim**：`numberEnd < numberStart` → 400「編號錯誤」對齊 SignupForm.cs:454 MessageBox
    - **空結果 404 `BATCH_NO_SIGNUPS`** 「查無符合條件的報名資料」（舊系統會印空 PDF 並崩潰）
    - **❌ 故意捨棄** CustomDialogForm「列印格式 PDF / 預覽列印」對話 — API 統一回 PDF byte，預覽由前端 PDF.js 處理
  - **新套件**：`PDFsharp` 6.2.4（+ `System.Security.Cryptography.Pkcs` 8.0.1 transitive）
  - **Tests +11**（總 141 unit + 56 integration = **197**）：
    - `BatchReportHandlerTests` 6 case (invalid range / 3× invalid reportType theory / no signups / datacard merges N pages / **worship 強制 SignupType=4** / reportType case-insensitive + trim / filter forwarding all 6 params)
    - Integration +5: 401 / 400 invalid range verbatim「編號錯誤」/ 400 invalid reportType verbatim「報表類型錯誤」/ 404 `BATCH_NO_SIGNUPS` / **datacard 真實 DB 多頁 PDF 含 X-Signup-Count header**
  - **Manual smoke (real DB) end-to-end**：
    - batch datacard `numberStart=1 numberEnd=3 year=115 signupType=1` → 239KB PDF 6 pages（命中 3×ceremonies = 6 signups）
    - batch receipt 同範圍 → 6 pages
    - batch worship `numberStart=1 numberEnd=200` → **2634-page PDF**（單一回應；強制 SignupType=4 filter）
    - invalid reportType → 400 verbatim「報表類型錯誤」
    - no signups → 404 `BATCH_NO_SIGNUPS`
  - **進度看板**：endpoints 26 → **27 shipped**；tests 183 → **197**；coverage SignupForm 37%→**42%**（rows 16, 33 ✅）
  - **Secret 驗證**：`grep` 仍 0 命中 ✅

- [x] **5 個新 endpoint shipped — 列印 4 變體 (Receipt/Tablet/Text/Worship) + Backup；PrintTemplateSelector 純函式 + 23 variant 測試** — Done 2026-05-27
  - **5 個新 endpoint**：
    - `GET /api/v1/reports/receipt?signupId=`（SignupForm.cs:1052-1146）
    - `GET /api/v1/reports/tablet?signupId=`（SignupForm.cs:273-321 + 1148-1333；9 變體選擇）
    - `GET /api/v1/reports/text?signupId=`（SignupForm.cs:323-378 + 1335-1552；2 變體）
    - `GET /api/v1/reports/worship?signupId=`（SignupForm.cs:380-403 + 1554-1696；6 變體；**僅 SignupType=4 開放**，其他 422 `WORSHIP_ONLY_TYPE_4`）
    - `POST /api/v1/backup`（MainForm.cs:95-113；`BACKUP DATABASE [Ceremony] TO DISK = N'...' WITH FORMAT, INIT, COMPRESSION`，路徑 `Backup:Directory` config + `Ceremony-{yyyyMMddHHmmss}.bak`；config 缺 → 500 `BACKUP_NOT_CONFIGURED`）
  - **新 Domain Service** `PrintTemplateSelector`（refactored from `SignupForm.cs:1148-1696` 共 ~550 行 switch）：
    - `ChooseTablet(deadNames, livingNames) → (TabletTemplate, paraFontSize)` 9 變體 + `dead.Length > 7` → 0.6cm 邏輯
    - `ChooseText(deadNames) → TextTemplate` (2 dead → Two，其他 Base)
    - `ChooseWorship(livingNames) → WorshipTemplate` 6 變體（按 LivingName 最高位）
    - 純函式、可單測；舊系統 switch 全部入 enum + tuple
  - **4 新 Renderer**（`Ceremony.Infrastructure.Reporting`）：
    - `ReceiptRenderer` 21×29.7cm 直；上+下聯各 ~10cm；14pt 主資訊 / 16pt 郵寄標籤 / 0.6cm Name
    - `TabletRenderer` 11.5×25.4cm 窄；ParaFontSize 從 selector 取（0.6 / 0.8cm）；HallNameFirst/Second at 6.10cm Top
    - `TextRenderer` 36.5×26.2cm 橫；Number 1cm Bold；PhotoAddress 暫以文字繪（PNG TODO）
    - `WorshipRenderer` 21×29.6cm 直；2×3 LivingName 矩陣（右至左）；One/Two/Three 變體字級 3cm，其餘 2cm；背景 worship2.png TODO
  - **新 Application 元件**：
    - `IReportRenderer` 介面擴充 4 個 method + 4 個 Model（ReceiptModel / TabletModel / TextModel / WorshipModel）
    - `GenerateReceiptHandler` / `GenerateTabletHandler` / `GenerateTextHandler` / `GenerateWorshipHandler` 共用 `SignupReportContext` helper（Extract + SplitHallName + AddressOf）
    - `Ceremony.Application.Backup`：`BackupRequest` / `BackupResponse` / `IBackupService` / `BackupHandler`
  - **新 Infrastructure** `SqlBackupService` + DI 註冊 5 個 handler + 4 個 renderer + 1 個 service
  - **API 擴充**：
    - `ReportsController` 5 actions（datacard / receipt / tablet / text / worship）回 `File(pdf, "application/pdf", "<prefix>-<signupId>.pdf")`
    - `BackupController` `POST /api/v1/backup` (`[Authorize]`)
    - `ExceptionMiddleware` 新增 `WORSHIP_ONLY_TYPE_4` → 422、`BACKUP_NOT_CONFIGURED` → 500
  - **Tests +26**（總 132 unit + 51 integration = **183**）：
    - `PrintTemplateSelectorTests` 18+ case (9 Tablet variants 含 0.6/0.8cm 切換 + 5 Text + 5 Worship 含 sparse high-end)
    - `ReportsEndpointsTests` 重構 → 共用 `AssertReportEndpoint` helper；新增 receipt / tablet / text 各 1 PDF magic byte 測試 + worship non-type-4 → 422 verbatim `WORSHIP_ONLY_TYPE_4`
  - **Manual smoke (real DB)**：
    - receipt 11479 byte PDF / tablet 12463 byte / text 34940 byte / worship-on-type-1 → 422 / worship-on-real-type-4 → 845 byte PDF
    - 全部以 `%PDF` magic byte 驗證為 real PDF
  - **已知 TODO（變體精修）**：
    - Tablet 9 variant、Text 2 variant、Worship 6 variant 目前都用 base variant 座標；variant-specific 細部 layout 待客戶實機印表測試後精修
    - worship2.png 嵌入背景；PhotoAddress 25×605px 垂直地址 PNG（暫以文字繪）
  - **進度看板**：endpoints 21 → **26 shipped**；tests 160 → **183**；coverage SignupForm 12%→**37%**（8 個新 ✅ + AvoidFourFormatter row 41）/ MainForm 0%→**13%**（backup row 8 ✅）
  - **Secret 驗證**：`grep` 仍 0 命中 ✅

- [x] **列印 PoC 完成 — RDLC 否決、QuestPDF 定案、`GET /reports/datacard` shipped** — Done 2026-05-27
  - **RDLC 評估（cli 實測）**：在 `/tmp/rdlc-eval` 建獨立 .NET 10 console，試 3 個套件：
    - `ReportViewerCore.NETCoreRuntime`：NuGet 上找不到（已下架）
    - `AspNetCore.Reporting` 2.1.0：可裝，但 runtime throw `FileNotFoundException: System.Security.Permissions` (.NET Framework GDI+ 相依)
    - `FastReport.OpenSource`：裝得起來但僅支援 .frx 不支援 .rdlc
    - **結論：RDLC 重用在 .NET 10 不可行**
  - **QuestPDF 路徑實作**：
    - 新 namespace `Ceremony.Infrastructure.Reporting` + `DataCardRenderer`（1:1 還原 `tmpDataCard.rdlc` 的 25 個 TextBox + 2 lines）
    - 座標單位 cm（QuestPDF 原生支援）；fontSize cm → pt 轉換
    - `IReportRenderer` 抽象介面 (Application) + `QuestPdfReportRenderer` 適配 (Infrastructure)
    - DI 註冊 + `QuestPDF.Settings.License = LicenseType.Community`（寺方營收 < $1M USD/yr 適用）
    - 新 handler `GenerateDataCardHandler` 整合 SignupView 資料 → DataCardModel
    - 新 controller `ReportsController` + `GET /api/v1/reports/datacard?signupId=...` 回 PDF binary
  - **行為亮點**：
    - **避4 顯示**：Number 4 → "3-1" 用既有 `AvoidFourFormatter`
    - **地址組合**：MailCity + MailZone + MailAddress（對齊舊版顯示）
    - **預繳顯示**：「預繳 {year} {ceremonyTitle}」
  - **已知 trade-off (記錄)**：
    - QuestPDF 2026.5.0 收回 SkiaSharp Canvas 公開 API（用 `object` 取代 `SKCanvas`）；dashed line 暫用 solid，待後續引入 PdfSharp/SVG image 或 QuestPDF 更新
    - 印表機實機對位需客戶實際印 1 張驗收（PoC PDF 已產出可印）
  - **新套件**：`QuestPDF` 2026.5.0、`SkiaSharp` 3.119.4
  - **Tests +3**：`ReportsEndpointsTests` (401 / 404 unknown / **real PDF check 含 PDF magic byte %PDF**)
  - **Manual smoke**：
    - 真實 signup 4219f98d... (黃耀章 115 春季 No-1)
    - 產 PDF 34849 bytes，`file` 識別 "PDF document, version 1.4, 1 pages"
    - `pdftotext` 抽出真實資料「台北市文山區汀洲路四段31號3樓」「備註：」確認 Chinese 渲染 + 正確 join 資料
  - **進度看板**：endpoints 20 → **21 shipped** (+ PoC datacard)；tests 157 → **160**
  - **回填 [printing-reports.md](blueprints/printing-reports.md)** 決策表格（v3 PoC 結論：QuestPDF）；剩 18 個 RDLC 模板照 DataCardRenderer 範本逐個實作

- [x] **6 個新 endpoint shipped — Signup write/delete + Categories CRUD + Excel export（剩下只有列印 PoC）** — Done 2026-05-27
  - **6 個新 endpoint + 6 blueprints**：
    - `PUT /api/v1/signups/:id`（EditSignupForm.cs:186-368，全欄位覆寫 + SignupLog + 同步 Believer 部分欄位）
    - `DELETE /api/v1/signups/:id`（SignupForm.cs:405-426，硬刪除）
    - `POST /api/v1/categories`（CeremonyCategoryForm.cs:94-114，含**兩層深度限制**）
    - `PUT /api/v1/categories/:id`（115-127，Title + Sort）
    - `DELETE /api/v1/categories/:id`（143-165，**雙重檢查**：Signups + 子分類）
    - `POST /api/v1/signups/export`（655-728，**32 欄 Excel xlsx 用 ClosedXML 取代舊 NPOI HSSF**）
  - **新 Repository 方法**：
    - `ISignupRepository`: `NumberExistsExcludingAsync` (excludeSignupId 排除自己) + `UpdateWithLogAsync` (transaction + Believer 部分欄位 + Signup 全欄位 + SignupLog) + `DeleteAsync`
    - `ICategoryRepository`: `GetByIdAsync` + `InsertAsync` + `UpdateAsync` + `HasDependencyAsync` (Signups COUNT + child COUNT) + `DeleteAsync`
  - **新套件**：`ClosedXML` 0.105.0（Application project）
  - **新 handlers**：`UpdateSignupHandler` / `DeleteSignupHandler` / `ExportSignupsHandler` / `CreateCategoryHandler` / `UpdateCategoryHandler` / `DeleteCategoryHandler`
  - **新 errorCode**：`CATEGORY_HAS_DEPENDENCY` (409) / `CATEGORY_DEPTH_LIMIT` (422)
  - **行為亮點**：
    - PUT signup 含「同步寫 Believer 部分欄位 + Signup 全欄位 + SignupLog audit」單一 transaction
    - DELETE signup 硬刪除，**SignupLog 仍保留**（audit 設計）
    - POST category 含 depth check：parent 已是第 2 層 → 422 `CATEGORY_DEPTH_LIMIT`
    - DELETE category 雙重檢查 verbatim「已有報名或還有下層法會，無法刪除」
    - Excel 用 ClosedXML 取代舊 NPOI HSSF（.xls → .xlsx）；32 欄順序對齊舊 line 670-700
  - **Tests +18**（總 113 unit + 44 integration = **157**）：
    - `CreateCategoryHandlerTests` 6 case (empty/too-long/unknown parent/depth limit/valid root/valid child)
    - `DeleteCategoryHandlerTests` 3 case (not found / dependency / success)
    - Integration: PUT 404 / DELETE 404 / **Excel xlsx 驗證 (content-type + 檔名 + ZIP header bytes)** / category CRUD lifecycle 含 POST→PUT→add child→DELETE parent 應 409→DELETE child→DELETE parent / depth limit 422
  - **Manual smoke (real DB)**：
    - Excel: 41851 byte xlsx，`file` 識別為 "Microsoft Excel 2007+"
    - Category CRUD：POST/PUT/DELETE 全綠
    - DELETE 春季根 → 409 + verbatim "已有報名或還有下層法會，無法刪除"
    - PUT signup → SignupLog audit 從 1 增至 2
  - **進度看板**：endpoints **14 → 20 shipped**；coverage：EditSignup 5%→**75%**, Signup 7%→**12%**, Category 36%→**64%**；tests 139 → **157**
  - **Secret 驗證**：仍 0 命中 ✅

- [x] **POST /api/v1/prepay/load shipped — 核心業務 780 行 switch 重構成 strategy table + idempotency + 真實 DB 驗證** — Done 2026-05-27
  - **這是整個系統最具業務價值的單一 endpoint，也是最複雜的舊邏輯重構**
  - **新 Domain Service**：`PrepayGroups` strategy table — 6 個 case data-driven（`(Code, Name, SignupType, EmployeeType?)`），取代舊系統 780 行 switch；可 mock / 可單測
  - **新 Repository**：`IPrepayRepository` + `PrepayRepository`（Dapper）
    - `GetCeremonyCategoryAsync`：一次查 title + sort
    - `GetPrepaySourcesAsync`：含 Believer + PrepayCeremonyCategorys 已 join 的全欄位；對齊舊 LINQ filter (PrepayYear=target AND prepay.Sort>=targetSort OR PrepayYear>target)；ORDER BY IsFixedNumber DESC, Number
    - `GetMaxNumberAsync`：起始號
    - `SignupExistsAsync`：per-believer dedup（idempotency）
    - `InsertBatchAsync`：transaction 內逐筆插 Signup + SignupLog
  - **PrepayLoadHandler 演算法（refactored from 780 行）**：
    - 驗證 (year/ceremony/group)
    - 查 target title+sort（一次）
    - 查 source (含 join + filter)
    - 兩階段配號：fixed 先（preserve number, 收集 gaps）→ non-fixed 後（先填 gaps，再從 max+1）
    - PrepayYear **carry-forward** 邏輯逐條對齊舊行為：`prepayYear > target` OR `(== target AND prepay.Sort > target.Sort)`
    - 每筆插入前 idempotency check（per believer × year × ceremony × signupType）
  - **行為改善（vs 舊系統）**：
    - **idempotency 補強**（per-believer dedup）— 對齊 [business-rules-implicit.md](business-rules-implicit.md) 提到的舊系統缺陷
    - **SignupLog 同步寫入** — 載入也產生審計紀錄（舊系統無）
    - **transaction 包整批** — 任一失敗 rollback
  - **Tests +14**：
    - `PrepayGroupsTests` 9 case (count + 6 valid + 3 invalid)
    - `PrepayLoadHandlerTests` 10 case (year 0 / cat empty / invalid group / cat not found / no sources / single non-fixed allocates / single fixed preserves / **fixed gap filled by non-fixed** / dedup skip / **future prepay carries forward**)
    - Integration +6 case (401 / year 0 / cat empty / invalid group / unknown cat / no sources)
  - **Manual smoke (real Ceremony DB)**：
    - Load 114 春季 → 121 春季 case 1 (非員工一般): **30 個信眾載入**（黃耀章 No-1、廖德強 No-6 等）
    - Re-run: **0 loaded, 30 skipped** ✅ idempotency 完美
    - Load 114 春季 → 122 春季 case 1: **21 載入, 20 carry-forward, 1 已結算**（謝佳璋 prepay 落在當前 target 春季 → 不 carry，對齊舊 sort > 比較邏輯）
  - **Bug fix during smoke**：原本 carry-forward 太寬鬆 `==target AND HasValue`，修為 `==target AND prepay.Sort > target.Sort`（對齊 LoadPrepayForm.cs:113）
  - **進度看板**：endpoints 13 → **14 shipped**；coverage forms **2 個 complete 100%** (SignupLogForm + LoadPrepayForm)；tests 113 → **139 (104 unit + 35 integration)**
  - **Secret 驗證**：`grep` 仍 0 命中 ✅

- [x] **3 個新 endpoint shipped (GET /signups/:id + GET /signups/:id/logs + POST /signups) + 2 Domain Services + UPDLOCK 編號分配** — Done 2026-05-27
  - **3 blueprints**：[get-signup-by-id.md](blueprints/api-endpoints/get-signup-by-id.md) / [get-signup-logs.md](blueprints/api-endpoints/get-signup-logs.md) / [post-signups.md](blueprints/api-endpoints/post-signups.md)
  - **2 Domain Services**（新增 `Ceremony.Domain.Services` namespace）：
    - `NumberTitleResolver`：5-case switch (1→No / 2→寺 / 3→觀 / 4→普 / 5→郵) + `SignupTypeName` helper；驗證錯誤 → `VALIDATION_INVALID` 「報名類型錯誤」
    - `AvoidFourFormatter`：個位 4 → "3-1"（例 14 → "13-1", 24 → "23-1"）；display only，DB 仍存 int
  - **`SignupRepository` 擴充**：
    - `GetByIdAsync`：用 SignupView 已 join 的欄位
    - `NumberExistsAsync`：keepNumber 重複檢查
    - `InsertWithLogAsync`：**含 transaction + UPDLOCK + HOLDLOCK**；自動編號路徑 `SELECT MAX(Number)+1 WITH (UPDLOCK, HOLDLOCK)` + Insert Signup + Insert SignupLog 同交易；keepNumber 路徑用 explicit number
    - `GetCeremonyCategoryTitleAsync`：給 SignupLog 快照用
  - **`SignupLogRepository` 新增**：`GetBySignupIdAsync` 排序 Createdate ASC
  - **3 handlers**：`GetSignupHandler` / `ListSignupLogsHandler` / `CreateSignupHandler`
  - **`CreateSignupHandler`** 行為亮點：
    - SignupType → NumberTitle 用 Domain Service
    - **TextAddress fallback**：空時 copy MailAddress（沿用舊 NewSignupForm.cs:246-247）
    - **TextZipcodeId fallback**：textAddress 空時 copy mailZipcodeId
    - **Phone 全→半形**：U+FF01–U+FF5E → ASCII
    - **6 元素名單** normalize（**不 trim 開頭/結尾**，保留排版空格；僅純空白 → null）
    - **Zipcode -1 → null** 正規化
    - **❌ 故意捨棄 inline 新建 Believer**：API 要求前端 orchestration（POST /believers 後 POST /signups）
  - **`SignupsController` 新增 3 actions** + `ExtractCaller` helper 從 JWT claim 取 AdminId / Name
  - **`CreateSignupRequest` + `CallerContext` DTOs**
  - **`ExceptionMiddleware`** 新增 mapping：`SIGNUP_NOT_FOUND` → 404、`SIGNUP_NUMBER_CONFLICT` → 409
  - **Tests +43**：
    - `AvoidFourFormatterTests` 11 case (theory 8 個避4 / 8 個 unchanged / negative)
    - `NumberTitleResolverTests` 13 case (5 valid types / 4 invalid → throws / 5 type names)
    - `CreateSignupHandlerTests` 8 case (invalid type / 空 name / 空 mailAddress / keepNumber 空 / keepNumber 重複 verbatim「{year} {ceremony} {type} 編號重複，請重新確認！」/ 未知 believer / valid path 含 normalize / textZipcode fallback)
    - Integration +6 (signup 404 / logs unknown 200空 / POST 空 name / POST signupType=99 / POST unknown believer / **full lifecycle: create→read→logs→duplicate 409→UPDLOCK +1**)
  - **Manual smoke (curl) 全 pass**：
    - GET /signups/{id} 真實 No-1 黃耀章 春季 admin=地藏殿
    - GET /signups/{id}/logs 真實 1 筆 audit log
    - POST /signups year=999 普桌 → NumberTitle="普" Number=3 (自動分配) phone "0912" (半形)
    - GET 新建的 logs 顯示 admin="Administrator" (backdoor JWT name claim) ceremony="春季" (snapshot)
  - **進度看板**：endpoints 10 → **13 shipped**；coverage forms in-progress 5 → 6 (**SignupLogForm 100% complete — 第一個完整 form**)；tests 70 → **113 (84 unit + 29 integration)**
  - **Secret 驗證**：`grep` 仍 0 命中 ✅

- [x] **2 個新 endpoint shipped (GET /categories + GET /signups) + PredicateBuilder→Dapper 動態 SQL** — Done 2026-05-27
  - **GET /api/v1/categories** ([blueprint](blueprints/api-endpoints/get-categories.md))
    - 取兩層樹狀結構（依 Sort 排）
    - `CategoryRepository.GetAllAsync` 單次 query，handler in-memory 組樹（單層 by-ParentID lookup，不用遞迴）
    - 「法會維護」假根節點**不再回**（前端可自由決定是否顯示）— 故意行為差異
    - **驗證真實 DB**：返回 3 個固定根 GUID（春季 / 中元 / 秋季），每個含 children 陣列
  - **GET /api/v1/signups** ([blueprint](blueprints/api-endpoints/get-signups.md))
    - 11 個 query params 對齊舊系統 11 個 UI 控件
    - 用既有 `dbo.SignupView` 已 join Believer/Category/Admin
    - `SignupRepository.SearchAsync` 用 StringBuilder + Dapper DynamicParameters 動態組 WHERE
    - AND 群組（Year/Ceremony/SignupType/Number）+ OR 群組（scope* + IsFixedNumber）逐條對齊 PredicateBuilder
    - Handler 做 sentinel normalize（`-1` / `0` / `Guid.Empty` / 空白 trim → `null`）
    - `TOP 200` 限制 + LIKE wildcard escape
    - ORDER BY `Year, CeremonySort, NumberTitle, Number`
    - **驗證真實 DB**：year=115 回 200 列；OR group `scopeName + searchKey=陳` 過濾出 4 筆陳姓報名
  - **Tests +12**：
    - `ListCategoriesHandlerTests` 3 case (empty / two-level tree / orphan root)
    - `SearchSignupsHandlerTests` 5 case (normalize Guid.Empty / -1 / 0 / trim / preserve)
    - Integration +2 categories (401 + tree) +3 signups (401 + year filter + sentinel normalize)
  - **覆蓋率影響**：
    - [ceremony-category-form.md](blueprints/legacy-coverage/ceremony-category-form.md) rows 1, 7, 8, 9 → ✅；audit_status `pending → in-progress`；覆蓋率 0% → **36%**
    - [signup-form.md](blueprints/legacy-coverage/signup-form.md) rows 1, 2, 24 → ✅；audit_status `pending → in-progress`；覆蓋率 0% → **7%**（仍待大量 print + edit endpoints）
  - **進度看板**：endpoints 8 → **10 shipped**；coverage forms in-progress 3 → **5** (Login 67%, Admins 43%, Believer 47%, Category 36%, Signup 7%)；tests 56 → **70 (47 unit + 23 integration)**
  - **Secret 驗證**：`grep -rE "<dev-sa-pwd>|<prod-sa-pwd>" backend/`（實際值見 user memory db-credentials）仍 0 命中 ✅

- [x] **Believer CRUD 全部 shipped (4 個新 endpoint：GET/POST/PUT/DELETE) + 56 tests** — Done 2026-05-27
  - **4 blueprints** 全寫好：[get-believer-by-id.md](blueprints/api-endpoints/get-believer-by-id.md) / [post-believers.md](blueprints/api-endpoints/post-believers.md) / [put-believer.md](blueprints/api-endpoints/put-believer.md) / [delete-believer.md](blueprints/api-endpoints/delete-believer.md)
  - **Repository 擴充**：`GetByIdAsync` / `InsertAsync` (Guid.NewGuid + OUTPUT INSERTED.BelieverID) / `UpdateAsync` (UPDATE 22 欄) / `HasSignupsAsync` (Signups join check) / `GetNameAsync` / `DeleteAsync` (**硬刪除**，沿用舊 Believers 表無 IsEnabled)
  - **共用 `BelieverWriteValidator`**：trim + 必填 (Name/MailAddress) + EmployeeType (1/2/3) + length checks + **全→半形 phone (U+FF01–U+FF5E → ASCII)** + zipcode -1→null + 6 元素名單檢查
  - **4 個 handlers** 對齊舊 BelieverForm.cs:57-185, 211-250
  - **`BelieverUpsertRequest` DTO** POST + PUT 共用結構
  - **`BelieversController`** 4 個 action + `[Authorize]`
  - **Tests +22**：
    - `BelieverWriteValidatorTests` 11 case (空值/長度/EmployeeType/phone 全形/-1 zipcode/名單)
    - `DeleteBelieverHandlerTests` 3 case (404 / 409 conflict / 成功)
    - Integration +8: GET/:id 404 / POST 空 name / POST 空 mail / **full CRUD lifecycle** (create→read→update→delete + 驗證 phone 半形 + zipcode null) / PUT 404 / DELETE 404
  - **`ExceptionMiddleware`** 新增 mapping: `BELIEVER_NOT_FOUND` → 404, `BELIEVER_HAS_SIGNUPS` → 409
  - **行為差異記錄**：硬刪除（沿用舊行為，無 IsEnabled）；批次刪除衝突由前端 UX 處理
  - **InternalsVisibleTo** 設定讓 test project 看到 `internal BelieverWriteValidator`
  - **進度看板**：endpoints 4 → **8 shipped**；coverage forms in-progress 3 → 3 (Believer 12% → **47%**)；tests 23+11 → **39+17 = 56**
  - **Secret 驗證**：`grep -rE "<dev-sa-pwd>|<prod-sa-pwd>" backend/`（實際值見 user memory db-credentials）仍 0 命中 ✅

- [x] **2 個新 endpoint shipped (POST /admins + GET /believers) + IntegrationTests 框架 + 共 23 unit / 11 integration tests** — Done 2026-05-27
  - **IntegrationTests 框架建立**：[tests/Ceremony.Api.IntegrationTests](../backend/tests/Ceremony.Api.IntegrationTests/) (WebApplicationFactory + Microsoft.AspNetCore.Mvc.Testing)，`CeremonyApiFactory` 強制 Development env 載入 user-secrets，允許 ENV 覆蓋（CI 友善）
  - **`POST /api/v1/admins` shipped**：
    - blueprint [post-admins.md](blueprints/api-endpoints/post-admins.md) 含 5 邊界 case + 舊 code line ref (88-122, 160-205)
    - 新增 `CreateAdminHandler` (trim + 4 種驗證 + uniqueness check) + `CreateAdminRequest` DTO + `IAdminRepository.UsernameExistsAsync` / `InsertAsync`
    - SQL 用 `INSERT ... OUTPUT INSERTED.AdminID` 回傳新 ID
    - Controller 回 201 + `Location` header
    - **覆蓋率影響**：[admins-form.md](blueprints/legacy-coverage/admins-form.md) rows 3,6,9,10 ✅，覆蓋率 14% → 43%
  - **`GET /api/v1/believers` shipped**：
    - blueprint [get-believers.md](blueprints/api-endpoints/get-believers.md) 含 6 邊界 case + 5 個 query params + SQL 動態 WHERE
    - 新增 `IBelieverRepository.SearchAsync` + `BelieverRepository`（Dapper + DynamicParameters + LEFT JOIN Zipcodes 兩次）+ `BelieverSearchQuery` / `BelieverListItem` (含 6 元素 LivingNames/DeadNames array)
    - **SQL injection safety**：LIKE wildcard `%` `_` `[` 在應用層 escape
    - 「請輸入搜尋條件」verbatim 訊息對齊舊系統
    - **覆蓋率影響**：[believer-form.md](blueprints/legacy-coverage/believer-form.md) rows 2,13 ✅，覆蓋率 0% → 12%
  - **ExceptionMiddleware 改良**：用 `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`，中文錯誤訊息以 UTF-8 直接輸出（不 escape 成 `\uXXXX`），前端/curl/test 都受益
  - **測試成果**（dotnet test 全 pass）：
    - 23 unit tests (LoginHandler 11 + CreateAdminHandler 7 + SearchBelieversHandler 5)
    - 11 integration tests (health 1 + auth/login 3 + admins GET 2 / POST 2 + believers 3)
    - 整合測試共用 (local) Ceremony DB；POST 測試用時間戳 username 避免衝突
  - **Manual smoke (curl)**：name=陳 真實查回多筆信眾，含 6 欄 LivingNames 陽上名單與 Zipcodes JOIN
  - **進度看板**：endpoints 2 → **4 shipped**；coverage forms 2 → 3 in-progress (Login 67%, Admins 43%, Believer 12%)
  - **Secret 驗證**：`grep -rE "<dev-sa-pwd>|<prod-sa-pwd>" backend/`（實際值見 user memory db-credentials）仍 0 命中 ✅

- [x] **第 2 個 endpoint `GET /api/v1/admins` shipped + xUnit 測試專案 + LoginHandler 11 個測試** — Done 2026-05-27
  - **xUnit 測試專案**：[tests/Ceremony.Application.Tests](../backend/tests/Ceremony.Application.Tests/) (xunit 2.9.3 / FluentAssertions 8.10 / Moq 4.20)
  - **LoginHandlerTests 11 case 全 pass** (86ms)：empty username / empty password / unknown user / disabled user / backdoor / backdoor-disabled / wrong password / correct credentials / lockout after threshold / counter reset on success / case-sensitive password
  - **第 2 endpoint forward 規則 A**：[get-admins.md](blueprints/api-endpoints/get-admins.md) blueprint shipped；驗證項含「不外洩 Password」「需 JWT auth」
  - **Read-model pattern**：新增 `Ceremony.Application.Admins.AdminListItem` DTO（不含 Password）；`IAdminRepository.GetAllEnabledAsync` 回傳 `IReadOnlyList<AdminListItem>`；SQL 明確 select 4 個欄位不含 Password
  - **第 2 endpoint reverse 規則 A'**：[admins-form.md](blueprints/legacy-coverage/admins-form.md) row 1, 12 勾 ✅（覆蓋率 14% — 2/14 個方法；CRUD 其餘 12 個待後續）
  - **AdminsController** + `[Authorize]` + ListAdminsHandler
  - **手動驗證**（3 case 全 pass）：
    - `GET /api/v1/admins` 無 token → 401 ✅
    - `GET /api/v1/admins` 帶 backdoor JWT → 200 + 6 個真實 admin 從 (local) Ceremony DB 取出（judy / 地藏殿 / M / hui / itadmin / yun）
    - Response 不含 `password` 字串 ✅
  - **進度看板**：endpoints shipped 1 → 2；legacy-coverage forms in-progress 1 → 2 (Login 67% / Admins 14%)

- [x] **ASP.NET Core API 骨架 + 首個 endpoint `POST /api/v1/auth/login` shipped** — Done 2026-05-27
  - **Solution**：[backend/](../backend/) 4 個 project (.NET 10 LTS / C# 14) Clean Architecture
    - `Ceremony.Domain` (Admin entity, DomainException)
    - `Ceremony.Application` (LoginHandler + JwtTokenService + LoginFailureTracker + AuthOptions/JwtOptions)
    - `Ceremony.Infrastructure` (SqlConnectionFactory, AdminRepository — Dapper)
    - `Ceremony.Api` (AuthController, HealthController, ExceptionMiddleware, JWT bearer, Serilog, CORS for 4200)
  - **套件**：Dapper 2.1.79 / Microsoft.Data.SqlClient / Serilog.AspNetCore / JwtBearer / IMemoryCache
  - **首個 endpoint forward 規則 A**：[post-auth-login.md](blueprints/api-endpoints/post-auth-login.md) blueprint 完整，含舊 code line ref / 驗證對照 / 邊界 case
  - **首個 endpoint reverse 規則 A'**：[login-form.md](blueprints/legacy-coverage/login-form.md) row 2-3 已勾 ✅，覆蓋率 67% (3 個方法中 2 個實作)
  - **Secret 規則 D**：connection string + JWT signing key 透過 `dotnet user-secrets`；appsettings.json 只放 `__OVERRIDE_VIA_USER_SECRETS_OR_ENV__` 占位
  - **手動驗證**（4 case，皆 pass）：
    - `GET /health` → 200 `{"status":"healthy","db":"up"}`（Dapper SELECT 1 from `(local)` MSSQL）
    - `POST /api/v1/auth/login` backdoor `sa@system.local/Admin@123` → 200 + JWT (HS256, exp 30min)
    - `POST /api/v1/auth/login` empty username → 400 `VALIDATION_REQUIRED` + 「請輸入帳號！」verbatim
    - `POST /api/v1/auth/login` wrong password → 401 `AUTH_INVALID_CREDENTIALS` + 「帳號或密碼錯誤！」verbatim（含 DB 查詢 → null → 鎖定計數 +1）
  - **更新 backend-design.md**：.NET 8 → .NET 10、C# 12 → C# 14、新增「已落地骨架」章節
  - **下一步**：tests project 加入後寫 LoginHandler 5 case 整合測試；接續第 2 個 endpoint（建議 `GET /api/v1/admins`）

- [x] **完成 10 份 legacy-coverage 初始稽核 baseline** — Done 2026-05-27
  - 用 3 個 Explore agent 並行枚舉 10 個舊 Form (共 5964 行 code)
  - 共枚舉 **160 個方法/事件/邏輯區塊**：SignupLogForm 2 / LoginForm 3 / MainForm 8 / CeremonyCategoryForm 11 / AdminsForm 14 / BelieverForm 17 / EditSignupForm 20 / LoadPrepayForm 8 (核心是 780 行的 `btnConfirm_Click`) / NewSignupForm 34 / SignupForm 43 (含 RDLC 變體選擇 30/31/32)
  - 每行含：舊方法/事件 + line ref + 行為摘要 + 新系統狀態 (`⏳ 缺口待補`) + 候選對應 endpoint + 備註
  - 標註出 **2 個候選 ❌ 故意捨棄**（`AdminsForm.ProcessCmdKey` Enter→Tab、`NewSignupForm.btnNextStep_Click` 兩步驟）
  - 標註出 **5 個高風險業務邏輯區塊**：LoginForm 後門帳號 / LoadPrepayForm 無 idempotency / NewSignupForm UPDLOCK / SignupForm RDLC 變體 / CategoryForm 雙重刪除
  - 同步更新 [api-endpoints/README.md](blueprints/api-endpoints/README.md)：把所有 23 個 endpoint 的舊 Form line ref 從 `?` 填成具體行號 + Legacy Coverage 連結到具體 row
  - 同步更新 [legacy-coverage/README.md](blueprints/legacy-coverage/README.md) 索引：方法數欄、`last_audited: 2026-05-27`、候選決策摘要
  - Output: 10 份 [legacy-coverage/<form>.md](blueprints/legacy-coverage/) 完整 baseline，可隨 endpoint 實作逐條 ✅/❌

- [x] **後端 API 開發前置規範（5 條規則含反向覆蓋稽核 + 既有密碼洩漏清理）** — Done 2026-05-27
  - **新增 5 條規則**：
    - A (forward)：每個 endpoint 必查舊 Form code，寫入 [docs/blueprints/api-endpoints/](blueprints/api-endpoints/) `<verb>-<resource>.md`
    - A' (reverse)：每個舊 Form 維護 [docs/blueprints/legacy-coverage/](blueprints/legacy-coverage/) `<form>.md` 覆蓋表；上線前 100% 解釋每一行
    - B：dev=`(local)` / prod=`192.168.1.151`，走 `appsettings.{Env}.json` 三層覆蓋
    - C：列印 PoC 先評估 RDLC 重用，不行才 QuestPDF（文件雙路徑並存）
    - D：Secret 永不入 repo；dev 走 `dotnet user-secrets`、prod 走 ENV vars
  - **新增 2 個目錄**：
    - `docs/blueprints/api-endpoints/` (含 `_template.md` + `README.md`，README 預列 21+ 個 endpoint 對照表)
    - `docs/blueprints/legacy-coverage/` (含 `_template.md` + `README.md` + 10 個 Form stub 檔，狀態先全 `pending`)
  - **既有密碼洩漏清理**：
    - `.scratch/explore/01-auth-main.md` 1 處 → 改為 `__REDACTED__`
    - `reference/old/Ceremony/App.config` 2 處、`Ceremony.Models/App.config` 1 處、`DataTrans/App.config` 3 處 → 全改 `__REDACTED__` + 檔首加 redacted comment
    - 驗證：`grep -rE "Password=[^_<]"` 0 命中（任何明文密碼皆不應出現）
  - **新增 repo root `.gitignore`**：cover `.scratch/` + `appsettings.Production.json` + `**/secrets.json` + `**/.env*` + `bin/` `obj/` `node_modules/`
  - **真實 DB 帳密存放**：`~/.claude/projects/-Users-tim-agents-ceremony/memory/db-credentials.md`（auto-memory，repo 外）+ 更新 `MEMORY.md` 索引
  - **更新 9 份文件**：CLAUDE.md（規則 10/11 + 同步表 3 列 + 索引）/ conventions.md（API 實作約定段）/ feature-development.md（§1.5 + §6.5 + DoD 3 條）/ qa-testing.md（Legacy coverage 稽核段）/ api-design.md（實作規範段）/ backend-design.md（業務邏輯表加 coverage 連結 + 檢核清單）/ infrastructure.md（三層覆蓋範本 + Secret 管理規則 + 環境表 DB 行）/ database-design.md（dev/prod 表）/ printing-reports.md（決策歷程）/ printing-reports-positions.md（適用範圍 callout 雙路徑都遵守）
  - 輸出：完整 plan 紀錄在 `~/.claude/plans/api-1-endpoint-mellow-sprout.md`

- [x] **Angular SPA 骨架完成（frontend/）** — Done 2026-05-27
  - 工具：Angular CLI 21.1.4、Angular 21.1、TypeScript 5.9、SCSS、Vitest（取代 Karma）
  - 安裝：`@angular/material` ^21.2.12（custom theme rose/orange palette + density -2）、`@ngrx/signals` ^21.1.0
  - **預設 zoneless**：Angular 21 預設無 Zone.js，`app.config.ts` 顯式加 `provideZonelessChangeDetection()`；router 用 `withHashLocation()`（為 Electron 預備）
  - **Claude 配色 theme**：`src/styles.scss` 完整搬入 mockup 的 18 個 `--c-*` token + 6 個字級 + 5 個間距 + 控件 / sidebar / modal 尺寸 + `--font-ui` / `--font-print`，與 [visual-design.md §色彩](design/visual-design.md) 一致
  - **資料夾結構**（對齊 [frontend-design.md](design/frontend-design.md) 桌面結構，但前期略過 `electron/`）：
    - `core/auth/`：`AuthStore`（signalStore，含 `isLoggedIn` / `adminId` / `displayName` computed + `login` / `logout` methods）、`authGuard` (CanActivateFn)、`auth.models.ts`
    - `core/layout/shell-layout/`：MainForm 對應的左側 sidebar（6 個 nav 項目：信眾維護 / 新增報名 / 報名查詢 / 載入預繳 / 法會類型 / 管理者）+ logout 按鈕 + content router-outlet
    - `features/login/`：LoginPage（Reactive Form + signal-based submitting / errorMessage，目前直連 AuthStore mock）
    - `features/dashboard/`：DashboardPage（4 個快捷入口 tile，inline template + styles）
    - `shared/placeholder-page/`：通用 stub，從 route `data` 取 `breadcrumb` / `form` 名稱顯示「尚未實作」
  - **路由**：11 條 lazy-loaded route 全部通；`/login` 為獨立頁、其餘走 `ShellLayout` + `authGuard`；含 wildcard `'**' → ''`。每個 route 含 `title` (browser tab) + `data.breadcrumb` / `data.form`（mapping 至舊 WinForms Form 名）
  - **驗證**：`ng serve --port 4200 --host 127.0.0.1` 在背景啟動，bundle 0.948s 生成（lazy chunks: shell-layout 10.88kB / login-page 10.71kB / dashboard-page 7.16kB / placeholder-page 6.49kB）；curl HTTP 200 + styles.css 含 5 處 `--c-primary`/`#CC785C` token
  - **取捨**：
    - 暫不建 11 個 feature 個別 component，全用一個 `PlaceholderPage` + route data 驅動，避免「先建好十個空殼」的死碼；實作期一條條換 loadComponent
    - `provideHttpClient(withInterceptors([]))` 預留 interceptor 陣列（auth / error 之後再填）
    - 暫不導入 ESLint：Angular 21 預設無 lint，等定下 frontend-coding-style 細節再 `ng add @angular-eslint/schematics`
  - 輸出：[frontend/](../frontend/) 完整 Angular workspace；可在 http://127.0.0.1:4200/ 跑

- [x] **RDLC 規格文件強化（嚴格 1:1 規範 + audit 修正錯誤 + 變體選擇從推測改為 code ground truth）** — Done 2026-05-27
  - 起因：客戶強調列印實作必須與舊系統一模一樣；audit [printing-reports-positions.md](blueprints/printing-reports-positions.md) 對照 19 個 RDLC 原始 XML 發現多項錯誤
  - **重大錯誤修正**：
    - **紙張尺寸 3 處錯標**：v1 doc 把 `tmpTabletOne / tmpTablet_One / tmpTablet_Two` 標為「36.5×26.2cm 橫向超寬」，**實際全部都是 11.5×25.4cm 窄長**（與其他 6 個牌位變體相同）。所有 9 個牌位變體皆 11.5×25.4cm
    - **PhotoAddress 錯置**：v1 doc 寫 `tmpTabletOne 含 PhotoAddress`，**實際 PhotoAddress 只在 tmpText / tmpTextTwo**
    - **tmpWorship 漏記 3 個 Textbox**：v1 doc 只列 4 個 LivingName 位置；實際 6 個（Textbox11/12/13 對應 LivingNameSix/Four/Three），構成 2 列 × 3 欄矩陣
    - **變體選擇邏輯**：v1 doc 是「推測，需確認」表格；**已從 [SignupForm.cs:1148-1228](../reference/old/Ceremony/SignupForm.cs#L1148-L1228) / :1335-1357 / :1554-1593 完整擷取 code ground truth**，含 `if/else if` 順序、`name?.Trim() != ""` 判定、`DeadNameOne.Length > 7` 動態 ParaFontSize 邏輯
  - **新增章節**：
    - **「⚠️ 嚴格執行條款」**（檔首 CRITICAL section）：7 條零容忍規則（座標 ±0.05cm 容差、不得改字型/字色、變體選擇不得優化合併、必跑 checklist）；含 v1.x 因「字級 0.8→0.75cm 看起來更精緻」導致 200 張牌位錯位重印的歷史 incident
    - **「紙張尺寸總覽（必查表）」**：19 個 RDLC 的 page size 一覽，避免實作時誤判
    - **「對位驗收 Checklist」**：A 靜態檢查 / B 動態量測（產 PDF + mutool/pdftotext 抽座標 + Python diff）/ C 實體列印對位（紋飾紙疊放透光）/ D 57 組 fixture matrix（45 牌位 + 6 文牒 + 6 普桌）。每個列印 PR 必跑並貼結果
    - **「已知陷阱與邊界 case」**：10 條實作陷阱（`null vs Trim()==""`、Textbox 名 ≠ Field 名、ParaFontSize 對 3+ 亡者場景無動態、tmpReceipt Tablix 跨頁、HallName「．」全形占位等）
  - **強化 QuestPDF 還原指引**：補上「禁止用 Row/Column 自然流」「字型不可 fallback 微軟正黑體」「PhotoAddress 保留舊 Library.DrawText 邏輯」「背景圖不可四捨五入」「禁用 CanGrow」「Fee 不加千分位」等具體禁則
  - **frontmatter 強化**：`status: CRITICAL — single source of truth；任何偏差需 PR review 通過`；`related_agents` 加 qa-test-engineer
  - 文件規模 467 行 → 664 行（+42%）
  - 輸出：[docs/blueprints/printing-reports-positions.md](blueprints/printing-reports-positions.md) 為新版 QuestPDF 列印實作的唯一規格來源

- [x] **UI Mockup v4（樣式統一、信眾/管理者改 Modal、新增報名單表、5 份列印 1:1 對齊 RDLC）** — Done 2026-05-27
  - **CSS 變數化**：新增 `--sidebar-width / --believer-edit-width / --grid-max-height / --modal-width-{sm,md,lg} / --print-color / --print-bg`；既有 `--button-large-height` 從 99px 改為 64px
  - **Utility classes** 取代常見 inline 樣式：`.req .cb-end .w-full .mt-sm/.mt-md .panel-flush .panel-header .panel-footer .field-w-sm .search-form .modal-md .modal-lg .stat-num .dialog-title .text-center .prepay-arrow`
  - **信眾維護頁改造**：
    - 搜尋條件改用 `.search-form`（`grid-template-columns: repeat(auto-fit, minmax(160px, 1fr))`）整齊化，搜尋按鈕改 `.btn-sm`（高度從 99px → control-height 28px）
    - 右側「信眾資料」panel 移除，改為 `#believer-edit-modal`（`.modal.modal-lg` = 720px）；雙擊列或「＋ 新增」開啟
  - **新增報名合併單一表單**：移除 `.wizard` 兩步驟拆分，所有欄位放同一 `<div class="panel">`：上方 `.search-form` 含法會/年份/類型/信眾搜尋/預繳；下方為基本資料 → 寄件/文牒地址（雙欄）→ 往生/陽上（雙欄）→ 備註 → 按鈕列
  - **管理者維護頁改造**：右側 panel 移除，改為 `#admin-edit-modal`（標準 380px modal）；雙擊列或「＋ 新增」開啟
  - **5 份列印預覽 1:1 對齊 RDLC**（核心改動）：
    - 新增 `.rdlc-paper` 系統：以 **cm 為 CSS 單位**直接給 width/height（CSS 原生支援 `cm`）
    - 5 種紙張尺寸：`.size-datacard` (21×14.8cm) / `.size-receipt` (21×59.4cm Tablix 全長) / `.size-tablet` (11.5×25.4cm) / `.size-text` (36.5×26.2cm) / `.size-worship` (21×29.6cm + worship2.png 背景)
    - 每個 `.rdlc-field` 用 `position: absolute` + `top/left/width/height (cm)` 對應 RDLC TextBox 座標（取自 [printing-reports-positions.md](blueprints/printing-reports-positions.md)）
    - 字級 class：`.rdlc-fs-{6,7,8,10,20,30,14pt,16pt}` 對應 RDLC FontSize；`.rdlc-bold .rdlc-center .rdlc-right .rdlc-vertical` 對應對齊
    - 牌位/普桌/文牒的窄長直書欄位用 `writing-mode: vertical-rl`（對應 RDLC 直書文字）
    - DataCard 兩條 Line 用 `.rdlc-line-dashed / .rdlc-line-solid` class
    - 普桌背景圖直接引用 `../reference/extracted-images/worship2.png` 並用 cm 定位（top 0.261cm, left 0.42cm, 20.047 × 28.884cm）
    - Zoom 控制改用 CSS `zoom` 屬性（會改變 layout box，避免 `transform: scale` 留白問題）；預設 50%
  - **取捨記錄**：
    - mockup 中 5 個列印模板只挑「基本版」實作（datacard/receipt/tablet/text/worship），舊系統 19 個變體（tabletOne~TwoTwo / worshipOne~Five）的模板選擇邏輯放實作期處理
    - tmpReceipt Tablix 跨頁 59.4cm 在 mockup 用 single paper 完整呈現（實際 PDF 會分頁）
    - tmpText 的 PhotoAddress（25×605px 垂直地址 PNG）在 mockup 用虛框 placeholder 模擬，實作期由 QuestPDF Canvas 重畫
  - inline styles 由 178 → 152，其中 RDLC 必要的 cm 絕對座標佔 63 個（每欄唯一，無法 class 化）
  - 輸出：[mockup/index.html](../mockup/index.html) 12 sections + 3 modals + 5 份 cm 對齊的列印預覽

- [x] **UI Mockup v3（補齊舊系統 12 個 Form 對應頁 + 3 處位置修正）** — Done 2026-05-27
  - 起因：盤點發現 mockup 只有 8 頁，舊系統 12 個 Form 中有 4 個沒對應頁、3 個位置不符
  - 補頁（皆為獨立 `data-page` section，sidebar 子流程新增入口）：
    - `edit-signup` → EditSignupForm（五列式：編號/年份/法會/類型/費用 → 信眾/堂號/員工/姓名/電話 → 寄件/文牒地址雙欄 → 往生/陽上雙欄 → 預繳+備註）
    - `signup-log` → SignupLogForm（全頁單一 DataGridView，對齊舊版 800×450 唯讀快照清單）
    - `print-dialog` → CustomDialogForm（列印格式 PDF / 預覽列印 兩按鈕並排，346×171 dialog 樣式）
    - `message-dialog` → CustomMessageForm（通用訊息 + 單一關閉按鈕；新版功能流程多改 snackbar，本頁保留作對位參考）
  - 位置修正：
    - **MainForm 按鈕順序**改回舊版 Y=12/63/114/165/216/267：信眾→新增(藍底)→報名→載入→備份→管理者（原 mockup 把新增搬到第一格、備份搬到最後）
    - **AdminsForm** 加「＋ 新增」按鈕於 grid 右上（對齊舊版 btnInsert (334,48) 位於 grid 與編輯 panel 之間）
    - **LoadPrepay modal** 加紅色「至」分隔 + 來源/目標 fieldset 分組（對齊舊版 label4 紅字置中 Y=106）
  - 取捨記錄：
    - **NewSignupForm 兩步驟**：用戶要求改回橫向，但實測 mockup `.wizard` CSS 已是 `grid-template-columns: 200px 1fr`（橫向），不需動
    - **LoadPrepay 仍為 modal**（不改回獨立 Form）：舊版是 dialog (337×259) 本就 modal-like，符合 Web 慣例
    - **CustomDialog/Message 作為獨立頁**：方便 design review 比對舊版位置；實際運行時仍可用 modal/snackbar 實作
  - 輸出：[mockup/index.html](../mockup/index.html) 共 12 個 `data-page` section（+1 個 prepay-modal）對應舊系統 12 個 Form
  - 一致性原則沿用 [visual-design.md §驗收標準](design/visual-design.md)：欄位位置誤差 ≤ 8px、按鈕文字 verbatim

- [x] **UI Mockup v2（Claude 配色 + 列印預覽頁）** — Done 2026-05-26
  - 套用 Claude 暖米/珊瑚橘配色（取代原 WinForms 灰藍）：[visual-design.md](design/visual-design.md) 色彩段全面改寫
  - 加入列印預覽頁（[mockup/index.html](../mockup/index.html) `#print-preview`）：含 5 種報表（資料卡/收據/薦牌/文牒/普桌）切換、zoom toolbar、A4/A5/牌位紙模擬
  - 決策：**僅打包 Windows**、**桌面 icon 沿用舊系統**、**先 Angular 後 Electron** → 寫入 [infrastructure.md](design/infrastructure.md) + [frontend-design.md](design/frontend-design.md)
  - 新增 [reference/icons/README.md](../reference/icons/README.md) 待客戶上傳 .ico

- [x] **UI Mockup v1（單頁多 tab 純 HTML/CSS）** — Done 2026-05-26
  - 7 視圖 + 載入預繳 modal：[mockup/index.html](../mockup/index.html)
  - 按鈕文字 verbatim；避4 顯示「3-1」；右鍵 context menu 示意

- [x] **第 7 輪 — 建立待確認清單 + 進度看板** — Done 2026-05-26
  - 新增 [docs/pending-business-input.md](pending-business-input.md)：27 項待業務/DBA/客戶確認項目，分 A/B/C/D 四類含確認進度看板
  - 更新 [status.md](status.md) Backlog：P0 兩項（DB 數據回填 + 業務需求會議）、P1 兩項（實作骨架 + 列印 PoC）
  - 本檔加「目前文件化進度」區塊，會話開始即可看到全貌與下一步
- [x] **第 6 輪營運層補完** — Done 2026-05-26
  - [workflows/qa-testing.md](workflows/qa-testing.md) 大幅擴充：4 層測試金字塔（靜態 / 單元 / 整合 / E2E）+ 列印對位驗收 + 效能測試 + 安全測試 + 跨平台 + UX 回歸 + 業務驗收 + 測試資料策略
  - [infrastructure.md](design/infrastructure.md) 補完：Electron 簽章（Win/Mac/Linux）、auto-update（electron-updater）、Sentry self-hosted、Log 結構標準、災難復原演練（季度/年度）、Rollback 流程（schema 凍結→零資料風險）、環境設定速查表
  - [security.md](design/security.md) 補完：個資法（台灣 PDPA）合規、資料保留與銷毀政策、每月加密與授權審計 review
  - [performance.md](design/performance.md) 補完：Cache 失效策略（IMemoryCache invalidate 範例）、多 client 失效未來方案
  - 新增 [workflows/user-training.md](workflows/user-training.md)：上線前訓練計畫（4 個 module、教材、上線後支援、訓練回饋）
- [x] **第 5 輪缺口補完（業務語意 + 變體邏輯 + 隱含規則）** — Done 2026-05-26
  - 新增 [docs/glossary.md](glossary.md)：法會 / 信眾 / 陽上 / 往生 / 文牒 / 薦牌 / 普桌 / 觀音會 / 寺方 / 郵撥 / NumberTitle / 民國年 / 避4 / 預繳 / 載入預繳 / 變更紀錄 等業務術語完整解釋（含宗教文化背景與 13 條常見誤解）
  - 新增 [docs/business-rules-implicit.md](business-rules-implicit.md)：16 條舊系統 code 內隱含但未文件化的業務規則（編號生成、避4 邊界、Believer/Signup 兩級欄位、年份限制、法會雙重刪除限制、信眾刪除整批中止、LoadPrepay 無 idempotency 等）
  - 補完 [docs/blueprints/printing-reports.md](blueprints/printing-reports.md)：19 個 RDLC 變體選擇邏輯（薦牌 3×3 矩陣 / 文牒 2 變體 / 普桌依最高 LivingName 位置 / 字級 ParaFontSize 規則）— **完整反推自 SignupForm.cs**
  - 更正 [docs/blueprints/printing-reports-positions.md](blueprints/printing-reports-positions.md)：6 個 worship RDLC 全用同一張 `worship2`（不是 worship2/3/4/5 分別對應）
  - 補完 [docs/blueprints/prepay-loading.md](blueprints/prepay-loading.md)：舊系統無 idempotency 的具體行為；新版必修
  - 補完 [docs/design/database-design.md](design/database-design.md)：上線前要對 DB 跑的 6 段 SQL（取 view DDL、資料量、既有索引、跨年法會、密碼長度、SQL Server 版本、備份策略）
  - 提取 RDLC 內嵌圖檔到 [reference/extracted-images/](../reference/extracted-images/)：worship2.png（普桌背景）+ 其他死資源備查
  - 探索報告 [scratch/07](../.scratch/explore/07-rdlc-variants-avoid4-loadprepay-rules.md) 完整保存
- [x] **重構決策 Iteration 4（最終）** — Done 2026-05-26
  - 客戶最終裁定：(1) DB 結構**完全不動** (2) 密碼**用明碼**（不加密）(3) **無 migration**
  - JWT 仍保留（應用層 token，不動 DB）；Dapper 仍保留（無需 migration）；Signal-first 仍保留
  - 全面回退：[database-design.md](design/database-design.md)（完全凍結，無索引）、[backend-design.md](design/backend-design.md)（移除 DbUp / Ceremony.Migrations 專案）、[security.md](design/security.md)（明文比對）、[auth-and-admin.md](blueprints/auth-and-admin.md)、[performance.md](design/performance.md)（移除所有 index migration，純應用層手段：分頁/cache/debounce/UPDLOCK/限縮搜尋組合）、[data-migration.md](blueprints/data-migration.md)（重新標記 deprecated）、[infrastructure.md](design/infrastructure.md)（DB 區塊改「完全不動」）、[signup-management.md](blueprints/signup-management.md)（效能要點純應用層）
- [x] **重構決策 Iteration 3** — Done 2026-05-26
  - 新決策：(1) RDLC 完整規範入文件（位置/形狀/字體/字大小）(2) DB 結構大致不變，密碼改 Argon2id 加密 + JWT (3) ORM 用 **Dapper + DbUp migration** (4) 效能優先（索引、虛擬滾動、UPDLOCK 編號） (5) Angular 全 **Signal-first**（signalStore）
  - 新增 [docs/design/performance.md](design/performance.md)：效能基準、索引、查詢策略、DataGrid 虛擬化、Signal 優化
  - 強化 [docs/blueprints/printing-reports-positions.md](blueprints/printing-reports-positions.md)：補上每個 RDLC 的字體（標楷體）、字級（0.6cm-3cm）、Bold/Italic/Align/Padding/Border/Line/Rectangle、EmbeddedImage（worship2-5）、ReportParameter (ParaFontSize)、QuestPDF 還原指引
  - 大幅改寫：[database-design.md](design/database-design.md) (Dapper + DbUp migration scripts 全寫好)、[backend-design.md](design/backend-design.md) (Dapper repo pattern)、[security.md](design/security.md) (Argon2id + JWT 漸進升級)、[auth-and-admin.md](blueprints/auth-and-admin.md) (hash 比對 + 後門保留)、[frontend-design.md](design/frontend-design.md) (signalStore + 反模式)、[signup-management.md](blueprints/signup-management.md) (效能要點)
  - 新增 [data-migration blueprint](blueprints/data-migration.md) 改寫為 DbUp migration 工具（非 ETL）
- [x] **DB schema 凍結決策 + RDLC 位置完整萃取** — Done 2026-05-26
  - 決策：新系統直接連既有 `Ceremony` DB，schema 完全凍結（含明文密碼欄位）；連 sa 改為應用專用帳號、Pooling=False 改 enabled 等屬於設定變更而非 schema 變更
  - 影響的 docs：database-design.md（重寫為 schema 凍結版）、backend-design.md（Database First / Scaffold，無 Migration）、security.md（明文密碼列為已知接受風險、後門保留）、auth-and-admin.md（明文比對、無 RBAC）、signup-management.md（無 action 欄位）、data-migration.md（標記 deprecated，僅留切換流程）、infrastructure.md
  - 新增 [printing-reports-positions.md](blueprints/printing-reports-positions.md)：19 個 RDLC 模板逐欄位精確 cm 座標（Top/Left/Width/Height/FontSize），為 QuestPDF 還原版面的 single source of truth
  - 列印重要性：牌位 / 普桌 / 文牒印在預印格式紙上，欄位偏差 ±0.2cm 內否則套印錯位
- [x] **舊系統完整文件化 → 新系統重構藍圖** — Done 2026-05-26
  - Outcome: 完成 7 份 design doc 更新（database/backend/frontend/api/visual/security/infrastructure）+ 7 個 blueprint（auth-and-admin / believer / category / signup / prepay / printing / data-migration）+ 6 份 scratch explore 報告（[.scratch/explore/](../.scratch/explore/)）；目標技術棧 C# ASP.NET Core + Electron + Angular/Vue + MSSQL；UI 編排對齊原 WinForms（誤差 ≤ 8px、列印 ≤ 0.2cm）
- [x] **對齊 OpenAI Harness Engineering 四項關鍵能力** — Done 2026-05-07
  - Outcome: 新增 [evals.md](evals.md)、[research-plan-execute-verify.md](workflows/research-plan-execute-verify.md)、[permissions-sandbox.md](design/permissions-sandbox.md)、[tools-and-skills.md](design/tools-and-skills.md)；CLAUDE.md 加 RPEV 規則與 4 條同步規則
- [x] **Coding Style 詳盡指南** — Done 2026-05-07
  - Outcome: [frontend-coding-style.md](design/frontend-coding-style.md) + [backend-coding-style.md](design/backend-coding-style.md) + conventions.md 工具基礎設施段
- [x] **Status 追蹤規則** — Done 2026-05-07
  - Outcome: 本檔（status.md）+ CLAUDE.md 狀態追蹤規則
- [x] **Memory 與專案隔離 + 討論結果自動記錄規則** — Done 2026-05-07
  - Outcome: CLAUDE.md 兩個新區塊
- [x] **Harness 文件骨架建立** — Done 2026-05-07
  - Outcome: 完整 [docs/](.) 結構（design / blueprints / workflows）+ CLAUDE.md TOC

## 🗄 Archive

> 早期完成項目摘要；詳細紀錄保留在對應 blueprint

- 已上線功能：見 [blueprints/README.md](blueprints/README.md) 中 status=shipped 的項目
